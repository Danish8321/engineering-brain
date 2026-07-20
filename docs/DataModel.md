# 07 — Data Model & Storage Strategy

How knowledge is physically stored across five stores, and why each exists. The design rule: **Neo4j holds the truth about relationships; the other stores are derived indices and supporting data that can be rebuilt from source + graph.**

## Storage map

| Store | Holds | Rebuildable? |
|-------|-------|--------------|
| Neo4j | Knowledge graph: all knowledge objects + typed relationships + provenance | Rebuildable from source (re-ingest) |
| Qdrant / pgvector | Embeddings of code, docs, features, workflows | Yes, from graph + source |
| OpenSearch | Inverted index of symbols, text, identifiers | Yes, from graph + source |
| PostgreSQL | Operational system of record: tenants, users, repos, jobs, indexing state, audit, feedback, insights | **No — authoritative** |
| Azure Blob | Raw cloned files, generated diagrams, large artifacts, embeddings backups | Partially (raw is re-cloneable) |
| Redis | Cache of hot queries, sessions, dedup locks | Yes, ephemeral |

## Neo4j — the knowledge graph

Node labels mirror the [Domain Model](./DomainModel.md) catalog: `Organization, Application, Repository, Branch, Commit, Class, Interface, Method, UIComponent, Endpoint, Controller, Service, RepositoryComponent, Module, Layer, Database, Table, Column, StoredProcedure, Queue, Event, ExternalSystem, PackageVersion, Vulnerability, BusinessCapability, Feature, Workflow, BusinessRule, Document, ADR, PRD, Diagram, Team, Developer, Release, PullRequest, Issue`.

**Common properties on every node**
```
id            : string (stable canonical ID)
tenantId      : string (partition key for isolation)
name          : string
kind          : label-specific enum
sourceRepo    : string
sourceCommit  : string
sourceFile    : string
startLine/end : int
extractor     : enum {roslyn, treesitter, graphify, sql, doc, llm, manual}
confidence    : float (1.0 = fact, <1.0 = inferred)
firstSeen     : datetime
lastConfirmed : datetime
status        : enum {active, stale, orphaned, deprecated}
```

**Relationship types** carry the same provenance triplet (`extractor, confidence, sourceCommit`) so an edge can be cited and aged. Representative edges: `OWNS, HAS_REPOSITORY, CONTAINS, DECLARES, CALLS, IMPLEMENTS, DEPENDS_ON, IMPORTS, EXPOSES, USES, READS, WRITES, PERSISTS_TO, REFERENCES, MODIFIES, PUBLISHES, SUBSCRIBES_TO, CALLS_EXTERNAL, REALIZED_BY, IMPLEMENTED_BY, PARTICIPATES_IN, STEP, ENFORCED_BY, SPANS, EXPLAINS, DECIDES, USES_PACKAGE, HAS_VULNERABILITY, UPGRADES_TO, AUTHORED, INCLUDES`.

**Indexing & partitioning.** Index on `(tenantId, id)`, `(tenantId, name)`, and label-specific keys (FQN for code, route for endpoints, canonical name for features). `tenantId` on every node/edge enforces isolation at query time. Hot traversal paths (feature subgraph, dependency closure) are validated against realistic depth to keep them bounded.

**Example queries the model must serve efficiently**
```cypher
// "How does authentication work?" — feature subgraph
MATCH (f:Feature {name:'User Login', tenantId:$t})
MATCH (f)-[:IMPLEMENTED_BY]->(impl)
OPTIONAL MATCH (f)-[:PARTICIPATES_IN]->(w:Workflow)-[s:STEP]->(step)
OPTIONAL MATCH (f)<-[:EXPLAINS]-(d:Document)
RETURN f, collect(impl), w, collect(step) ORDER BY s.order, d;

// "If I change this table, what breaks?" — reverse impact closure
MATCH (t:Table {id:$tableId, tenantId:$t})
MATCH (t)<-[:READS|WRITES|MODIFIES|PERSISTS_TO*1..4]-(x)
RETURN DISTINCT x, labels(x);

// "Which applications participate in KYC?"
MATCH (c:BusinessCapability {name:'KYC', tenantId:$t})-[:REALIZED_BY]->(:Feature)-[:SPANS]->(a:Application)
RETURN DISTINCT a;
```

## Qdrant / pgvector — semantic layer

The vector store is chosen once per deployment, not switchable at runtime: **Qdrant** for standard/cloud deployments, **pgvector** for the reduced-footprint small/on-prem variant (see [ADR 0006](./ADRs/0006-polyglot-persistence.md)). "Qdrant / pgvector" throughout this section names the two sanctioned options, not an interchangeable pair within one running deployment — switching stores is a migration, not a config flag.

**Not** the primary store — one index among several. Collections (all `tenantId`-partitioned via payload filter):
- `code_chunks` — method/class-level chunks, payload links to the Neo4j node id.
- `doc_chunks` — document sections, payload links to Document node id.
- `feature_summaries` — embedded natural-language descriptions of features/workflows for high-level semantic hits.

Every vector payload carries `nodeId`, `tenantId`, `sourceFile`, `kind`, so a vector hit resolves straight back to a graph node and its provenance. Embeddings are versioned by model; a model change triggers controlled re-embed, not a schema change.

## OpenSearch — keyword/exact layer

Indexes symbols (`TreasuryServiceOrchestrator`, `IdentityId`), routes, table/column names, and full text of documents. Tuned for exact-identifier recall where vectors are weak. Documents carry `nodeId` + `tenantId` for the same resolve-to-graph behavior.

## PostgreSQL — operational system of record

Authoritative, relational, transactional. Core tables (sketch):

```
tenant(id, name, settings, residency, created_at)
app_user(id, tenant_id, email, role, ...)
connector(id, tenant_id, type, config_secret_ref, status)
application(id, tenant_id, name, description, owner_team_id)
repository(id, tenant_id, application_id, url, default_branch, provider)
index_job(id, tenant_id, repo_id, type[full|incremental], status,
          started_at, finished_at, stats_json, error)
ingestion_state(repo_id, last_commit_indexed, last_full_index, lag_seconds)
audit_log(id, tenant_id, user_id, action, target, evidence_ref, ts)
qa_interaction(id, tenant_id, user_id, question, intent, answer_ref,
               citations_json, rating, cost, latency_ms, ts)
feature_feedback(id, tenant_id, feature_id, action[confirm|correct],
                 user_id, note, ts)
insight(id, tenant_id, type, severity, target_ref, status, created_at)
glossary_term(id, tenant_id, canonical, aliases_json, capability_id)
```

Why relational and not in the graph: this is high-write, transactional, and query-by-key data (jobs, audit, feedback). Keeping it out of Neo4j keeps the graph clean and the operational plane robust.

**Exception: `feature_feedback`'s outcome is mirrored onto the graph node.** A `confirm`/`correct` action updates the target Feature node's own `confidence` and `lastConfirmed` properties (DomainModel.md's provenance sub-model) — so the confidence bump survives even if Postgres is lost, since it's now part of the rebuildable-from-Neo4j knowledge, not solely operational history. The full audit trail (`user_id`, `note`, `ts`, every past action) stays Postgres-only — that detail is operational record-keeping, not graph truth.

## Azure Blob — object storage

Raw cloned source (for snippet retrieval and re-processing), generated sequence/architecture diagrams, large binary artifacts, and periodic embedding/index backups. Blobs are addressed by content hash + tenant; graph nodes reference blob URIs rather than embedding large content.

## Redis — cache

Caches resolved graph subgraphs, hybrid-search results, session state, and holds dedup/idempotency locks during ingestion. Everything here is reconstructable; TTLs tuned per access pattern.

## Consistency, freshness & rebuild

- **Source of truth precedence:** source code → Neo4j graph → derived indices (vector/keyword). On conflict, re-derive from the higher tier.
- **Incremental updates:** a changed-files event updates only affected nodes/edges and re-embeds/re-indexes only those chunks; `ingestion_state.lag_seconds` tracks freshness (target: minutes).
- **Full rebuild:** the graph and all indices are reproducible from source + PostgreSQL config. This is deliberate — indices are disposable, config is precious.
- **Staleness marking:** nodes not re-confirmed after a commit that touched their source are marked `stale`; this powers drift/health insights rather than silent deletion.
- **Idempotency:** ingestion writes are keyed by canonical ID so replays converge; a bad extractor version can be re-run cleanly.

## Multi-tenancy in the data layer

`tenantId` is mandatory on every node, edge, vector payload, search doc, and Postgres row, and is applied as a filter on every read. Options range from shared stores with row/label partitioning (cost-efficient) to dedicated graph/index instances per tenant (isolation-strong) — selectable per deployment (see [Security.md](./Security.md) and [Deployment.md](./Deployment.md)).

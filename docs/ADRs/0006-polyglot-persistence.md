# ADR 0006 — Polyglot persistence

**Status:** Accepted

## Context
Atlas has genuinely different data needs: relationship traversal, semantic similarity, exact text lookup, transactional operational data, and large binary artifacts. No single database serves all well.

## Decision
Use **polyglot persistence** with clear roles: **Neo4j** (knowledge graph, source of truth), **Qdrant/pgvector** (embeddings), **OpenSearch** (keyword/full-text), **PostgreSQL** (operational system of record: tenants, jobs, audit, feedback, insights), **Azure Blob** (raw files, diagrams, artifacts), **Redis** (cache). Derived stores are rebuildable from source + graph; PostgreSQL is authoritative for operational data.

## Alternatives considered
- **Single database for everything** (e.g., Postgres + pgvector + graph extension). Considered as a *simplification path for the MVP/small tenants*; pgvector is an accepted substitute for Qdrant. Rejected as the general answer because native graph traversal (Neo4j) and tuned keyword search (OpenSearch) materially outperform bolt-ons at scale.

## Consequences
- (+) Each workload uses the right engine; strong performance per query type.
- (+) Clear rebuild story: indices disposable, truth in graph, config in Postgres.
- (−) More infrastructure to operate, back up, and keep consistent.
- (−) Consistency across stores requires the ingestion pipeline to fan out writes carefully (idempotent, provenance-tagged).

## Note
For small/on-prem deployments, a reduced footprint (Postgres + pgvector + Neo4j) is a sanctioned variant; OpenSearch and separate Qdrant are added when scale warrants.

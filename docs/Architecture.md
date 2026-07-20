# 04 — System Architecture

High-level architecture of Atlas. The guiding rule from the Vision holds throughout: **the knowledge layer is stable and central; the AI layer is pluggable; the UI is one of several consumers.**

## Architectural principles

1. **Knowledge core, pluggable edges.** Storage and the knowledge model are the durable center. AI providers, source connectors, and UIs plug in around them and can change without touching the core.
2. **Event-driven ingestion.** Source changes emit events; enrichers react. No monolithic batch job owns indexing.
3. **Separation of extraction, storage, and reasoning.** Extraction writes to storage; reasoning reads. They scale and fail independently.
4. **Everything cites its source.** Provenance flows through every layer so the API can return evidence.
5. **Multi-tenant from day one in design**, even if MVP runs single-tenant — tenancy is expensive to retrofit.

## System context (C4 level 1)

```
        ┌──────────────┐   ┌──────────────┐   ┌───────────────┐
        │  Git hosts   │   │  Doc sources │   │  Design/APIs  │
        │ GitHub/GitLab│   │ Wiki/Obsidian│   │ Swagger/Figma │
        └──────┬───────┘   └──────┬───────┘   └──────┬────────┘
               └──────────────────┼──────────────────┘
                                  ▼
                        ┌───────────────────┐
                        │       ATLAS       │
                        │  knowledge core + │
                        │  AI reasoning     │
                        └─────────┬─────────┘
                                  ▼
        ┌───────────────┬─────────────────┬───────────────────┐
        │ Angular UI    │  IDE / CLI      │  CI/CD & webhooks │
        │ (humans)      │  (developers)   │  (automation)     │
        └───────────────┴─────────────────┴───────────────────┘
```

## Container view (C4 level 2)

```
┌────────────────────────────────────────────────────────────────────┐
│                          Angular Dashboard                          │
│  Dashboard · App Explorer · Feature Explorer · Graph · AI Workspace │
└───────────────────────────────┬────────────────────────────────────┘
                                │  HTTPS / REST + WebSocket (streaming)
                        ┌───────▼────────┐
                        │   API Gateway  │  authN/Z, routing, rate limit
                        └───────┬────────┘
        ┌───────────────┬───────┼────────────┬──────────────┐
        ▼               ▼       ▼            ▼              ▼
┌──────────────┐ ┌───────────┐ ┌──────────┐ ┌──────────┐ ┌───────────┐
│ Repository & │ │ Ingestion │ │  Graph   │ │  Search  │ │ AI Gateway│
│ Connector Svc│ │  Service  │ │ Service  │ │ Service  │ │ (orchestr)│
└──────┬───────┘ └─────┬─────┘ └────┬─────┘ └────┬─────┘ └─────┬─────┘
       │               │            │            │             │
       │        ┌──────▼──────┐     │            │       ┌─────▼─────┐
       │        │  Enrichers  │     │            │       │  Agents   │
       │        │ Roslyn/TS/  │     │            │       │ (special- │
       │        │ Graphify/LLM│     │            │       │  ized)    │
       │        └──────┬──────┘     │            │       └─────┬─────┘
       │               │            │            │             │
   ┌───▼───────────────▼────────────▼────────────▼─────────────▼───┐
   │                       Event Bus (RabbitMQ / ASB)               │
   └───┬───────────────┬────────────┬────────────┬─────────────┬───┘
       ▼               ▼            ▼            ▼             ▼
┌───────────┐   ┌───────────┐ ┌──────────┐ ┌──────────┐ ┌───────────┐
│PostgreSQL │   │  Neo4j    │ │  Qdrant  │ │OpenSearch│ │Azure Blob │
│(metadata, │   │ (knowledge│ │ (vectors)│ │(keyword) │ │(raw files,│
│ jobs,audit│   │  graph)   │ │          │ │          │ │ diagrams) │
└───────────┘   └───────────┘ └──────────┘ └──────────┘ └───────────┘
                         │  Redis (cache) spans all read paths
```

## Backend services (bounded contexts)

**Repository & Connector Service.** Registers source systems, holds credentials (via secret store), clones repos, receives webhooks, and emits `RepositoryChanged` events. Owns the catalog of applications ↔ repositories.

**Ingestion Service.** Orchestrates the enrichment pipeline (see [IngestionPipeline.md](./IngestionPipeline.md)). Coordinates enrichers, tracks per-repo indexing state, supports incremental (changed-files) and full re-index. Emits `KnowledgeExtracted` events.

**Enrichers (pluggable workers).** Roslyn (.NET), Tree-sitter (multi-language), Graphify (relationships), SQL analyzer, document parser, package analyzer, and the LLM-backed **Feature/Workflow discovery** enricher. Each consumes work from the bus, emits extracted facts to Graph Service (never writes storage directly), and is independently deployable/scalable.

**Graph Service.** The gatekeeper to Neo4j — the sole write path. Exposes typed operations to create/update knowledge objects and to traverse (dependency paths, feature subgraphs, impact sets). All graph mutation goes through here, applying the identity/deduplication rules and provenance sub-model (see [DomainModel.md](./DomainModel.md)) in one place — enrichers never touch Neo4j directly.

**Search Service.** Owns vector (Qdrant) and keyword (OpenSearch) indices and the **hybrid fusion** logic that merges graph, vector, and keyword results into a single ranked evidence set.

**AI Gateway / Orchestration Service.** Model-agnostic front to LLM providers. Runs the reasoning pipeline (intent → entities → traversal → retrieval → assembly → generate → cite), hosts the specialized agents, enforces prompt budgets, caching, and evaluation hooks. This is the only place model-specific code lives.

**Feature & Workflow Service.** Serves the business-layer views (Feature Explorer, Application Explorer, sequence diagrams) by querying the graph; also exposes confirm/correct endpoints that feed the feedback loop.

**Insight Service.** Runs scheduled/triggered analyses for proactive intelligence (stale docs, duplicated rules, drift, orphan docs) and publishes insights to the dashboard.

**User / Admin / Notification Services.** Identity, permissions, tenant/connector/provider configuration, and delivery of insights and job status.

## Data stores and why each exists

| Store | Role | Why not fold into another |
|-------|------|---------------------------|
| Neo4j | Knowledge graph — source of truth for structure & relationships | Relationship traversal is the core query; relational joins can't match it at depth |
| Qdrant / pgvector | Semantic vectors for meaning-based retrieval | Graph & keyword can't answer "what handles JWT?" |
| OpenSearch | Exact symbol / keyword / full-text | Vectors are weak at exact identifiers |
| PostgreSQL | System of record: tenants, jobs, indexing state, audit, feedback | Operational/transactional data doesn't belong in the graph |
| Azure Blob | Raw files, generated diagrams, large artifacts | Keep heavy blobs out of graph/DB |
| Redis | Cache for hot queries, sessions, dedup | Latency/cost |

Rationale for the three-index split and Neo4j-as-truth is recorded in the [ADRs](./ADRs/).

## Request flow: an AI question, end to end

1. UI sends the question over the API Gateway to the AI Gateway (WebSocket for streaming).
2. AI Gateway runs **intent detection** and **entity extraction** (which capabilities/features/objects are referenced?).
3. It calls **Graph Service** to traverse from those entities (feature subgraph, dependency paths).
4. It calls **Search Service** for hybrid retrieval (vector + keyword) scoped by the graph result.
5. It **assembles context** — graph paths + code snippets + doc chunks + API/DB objects — each tagged with provenance.
6. It calls the configured **LLM** to generate an answer constrained to the assembled evidence.
7. It attaches **citations** (nodes → source files/lines/docs), validates the answer against evidence, streams the result, and logs the interaction for evaluation and cost tracking.

## Consumers (interfaces)

- **Angular dashboard** — primary human interface (explorers, graph, AI workspace, health).
- **IDE/CLI** (later) — ask Atlas from where developers work.
- **CI/CD & webhooks** — automation: post impact analysis on PRs, gate on drift.
- **Public/internal API** — everything the UI can do is available as an API (see [APIContracts.md](./APIContracts.md)).

## Cross-cutting concerns

- **Security & tenancy** — enforced at the gateway and re-checked at data access; object-level filtering on graph/search results (see [Security.md](./Security.md)).
- **Observability** — tracing across services, ingestion-lag and retrieval-quality metrics, per-query cost (see [Deployment.md](./Deployment.md)).
- **Extensibility** — enrichers, connectors, agents, and languages are plugins registered with the relevant service; adding one does not modify the core.
- **Idempotency & replay** — ingestion events are idempotent and replayable so a bad extractor run can be re-processed without corrupting the graph.

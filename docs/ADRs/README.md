# Architecture Decision Records

ADRs capture the *why* behind the major technical choices, in a stable, reviewable form. Each records context, the decision, alternatives considered, and consequences. New structural decisions — especially changes to the knowledge ontology — must be added here.

| ADR | Title | Status |
|-----|-------|--------|
| [0001](./0001-knowledge-graph-as-source-of-truth.md) | Knowledge graph as the source of truth | Accepted |
| [0002](./0002-hybrid-search-over-vector-only.md) | Hybrid search (graph + vector + keyword) over vector-only | Accepted |
| [0003](./0003-features-as-first-class-entities.md) | Features as first-class entities | Accepted |
| [0004](./0004-pluggable-ai-provider-layer.md) | Pluggable, model-agnostic AI provider layer | Accepted |
| [0005](./0005-event-driven-incremental-ingestion.md) | Event-driven incremental ingestion | Accepted |
| [0006](./0006-polyglot-persistence.md) | Polyglot persistence (Neo4j + Qdrant + OpenSearch + Postgres + Blob) | Accepted |
| [0007](./0007-evidence-backed-answers.md) | Evidence-backed, grounded answers | Accepted |
| [0008](./0008-uicomponent-node-type.md) | UIComponent as a distinct node type | Accepted |

Format: a trimmed MADR (Markdown ADR). Status is one of Proposed / Accepted / Superseded.

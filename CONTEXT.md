# Context: Atlas

Glossary of canonical domain terms. Devoid of implementation detail — see `docs/DomainModel.md` and `docs/KnowledgeOntology.md` for graph schema and mapping rules.

## Terms

### UIComponent
A frontend UI component (Angular/React/etc.) — e.g. `login.component.ts`. Distinct from `Class`: has template/bindings, no Roslyn-style method set. Sits in the Code dimension of the Knowledge Object catalog alongside `Class`, `Interface`, `DTO`.
Resolved: worked-example gap — catalog had no type for frontend components; `Class` reuse was rejected as insufficiently distinct. See [ADR 0008](docs/ADRs/0008-uicomponent-node-type.md).

### Edge direction
All relationship types in the catalog (`EXPLAINS`, `OWNS`, `IMPLEMENTED_BY`, etc.) are declared in one canonical direction only. There is no separate `EXPLAINED_BY`/`OWNED_BY` edge type — Neo4j traverses relationships in either direction natively, so reverse traversal never needs a second stored edge type. Docs and diagrams must always name the canonical (forward) direction, never invent an inverse-named edge.
Resolved: worked example in DomainModel.md previously used `EXPLAINED_BY`/`OWNED_BY`, implying a second edge type existed. Corrected to canonical direction.

### Graph write path
Graph Service is the sole write path to Neo4j. Enrichers (Roslyn, Tree-sitter, Graphify, SQL analyzer, document parser, package analyzer, LLM feature-discovery) never write storage directly — they emit extracted facts, and Graph Service applies identity/deduplication and the provenance sub-model before persisting.
Resolved: Architecture.md previously said both "enrichers write to storage" and "all graph mutation goes through Graph Service" — contradictory. Enrichers-emit / Graph-Service-writes chosen so invariants (dedup, provenance) can't be bypassed. IngestionPipeline.md's Stage 8 ("Knowledge Graph Assembly") is Ingestion Service handing extracted facts to Graph Service for the actual merge/dedup write — not a second direct writer.

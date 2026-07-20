# ADR 0001 — Knowledge graph as the source of truth

**Status:** Accepted

## Context
Atlas must answer relationship-heavy questions ("what depends on this?", "show the flow from Angular to SQL", "which apps participate in KYC?"). These are graph traversals. We also want the platform to outlive any particular AI model. We need one authoritative representation of organizational software knowledge.

## Decision
The **Neo4j knowledge graph is the single source of truth.** All other stores (vector, keyword, relational indices) are derived and rebuildable from source + graph. The LLM is a consumer/reasoner over the graph, not a store of knowledge.

## Alternatives considered
- **Vector DB as primary** (naive RAG). Rejected: vectors don't represent dependency trees, call hierarchy, ownership, or architecture; degrades badly at scale.
- **Relational-only.** Rejected: deep, variable-depth relationship traversal is awkward and slow in SQL.
- **Document store.** Rejected: loses typed relationships entirely.

## Consequences
- (+) Relationship queries are first-class and fast; answers can traverse structure before retrieving text.
- (+) Model-agnostic: swapping LLMs doesn't touch the knowledge layer.
- (+) Indices are disposable and rebuildable; disaster recovery is re-derivation.
- (−) Requires disciplined graph modeling and a Graph Service gatekeeper to enforce invariants/provenance.
- (−) Graph write throughput must be managed during large ingestions.

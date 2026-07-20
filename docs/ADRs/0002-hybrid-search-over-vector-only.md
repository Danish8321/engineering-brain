# ADR 0002 — Hybrid search (graph + vector + keyword) over vector-only

**Status:** Accepted

## Context
Retrieval must serve three different question shapes: structural ("what calls this?"), semantic ("what handles JWT?"), and exact ("find `TreasuryServiceOrchestrator`"). No single retriever is strong at all three.

## Decision
Use **hybrid retrieval**: graph traversal selects structurally relevant nodes; Qdrant provides semantic matches; OpenSearch provides exact/keyword matches. Results are fused (Reciprocal Rank Fusion initially, learned reranker later), with intent-dependent weights. **Graph traversal runs before retrieval** so vector/keyword search is scoped to structurally relevant nodes.

## Alternatives considered
- **Vector-only.** Rejected: weak on exact identifiers and blind to structure/relationships.
- **Keyword-only.** Rejected: no semantic understanding.
- **Graph-only.** Rejected: can't answer fuzzy natural-language "what handles X" without semantics.

## Consequences
- (+) High precision: each retriever covers the others' blind spots.
- (+) Scoping retrieval by graph traversal dramatically improves relevance vs. global top-k.
- (−) Three indices to maintain and keep consistent with the graph.
- (−) Fusion weighting needs tuning per intent and ongoing evaluation.

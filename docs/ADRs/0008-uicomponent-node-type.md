# ADR 0008 — UIComponent as a distinct node type

**Status:** Accepted

## Context
DomainModel.md's worked example ("User Login" feature) showed a frontend object (`login.component.ts`) implementing a Feature, but the Knowledge Object catalog had no node type for it — a gap surfaced while grilling the domain model against its own worked example.

## Decision
Add `UIComponent` as its own Knowledge Object type in the Code dimension, alongside `Class`, `Interface`, `DTO`. Tree-sitter (Stage 3 of the ingestion pipeline) extracts it distinctly from backend `Class` nodes.

## Alternatives considered
- **Reuse `Class` for frontend components.** Rejected: Angular/React components have templates and bindings, not a Roslyn-style method set — forcing them into `Class` would mean the extractor either fabricates a method list that doesn't exist or the `Class` type silently means two different things depending on which enricher wrote it. Both erode the "one canonical identity, one meaning per type" modeling philosophy (DomainModel.md).

## Consequences
- (+) Frontend objects (component-implements-Feature links) are queryable/citable without overloading `Class`.
- (+) Tree-sitter's UI-framework output has a home that matches what it actually parses (template + bindings), not a backend-shaped approximation.
- (−) One more node type to keep in sync across DomainModel.md's catalog and DataModel.md's Neo4j label list (already done as part of this change).

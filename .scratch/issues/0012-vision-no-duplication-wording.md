---
title: Vision.md "no fact lives in two places" — reword to exempt derived/rebuildable indices?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

Vision.md's principle 1 ("Knowledge is never duplicated") is stated absolutely, but the polyglot design deliberately stores the same fact (e.g. a Feature's description) in Neo4j, embeds it in Qdrant, and indexes it in OpenSearch. ADR 0006/DataModel.md frame the copies as "derived and rebuildable," a reasonable resolution — but Vision.md's text never states that exemption. Should Vision.md's principle be reworded to explicitly exempt derived/rebuildable indices?

## Resolution

Reworded. Principle 1 now names Neo4j as the one authoritative fact and explicitly exempts derived/rebuildable indices (Qdrant/pgvector, OpenSearch) as projections regenerated from the graph, not competing copies of truth.

---
title: EXPLAINED_BY / OWNED_BY — real inverse edge types or prose shorthand?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

DomainModel.md's worked example used `EXPLAINED_BY` and `OWNED_BY`, inverse of the declared `EXPLAINS`/`OWNS` edges. AIArchitecture.md's traversal list repeated the same pattern (`explained-by`, `owned-by`). Are these real distinct stored edge types, or shorthand for reverse traversal of the canonical edge?

## Resolution

Prose shorthand only — no inverse edge types exist or are needed; Neo4j traverses relationships in either direction natively. Fixed both worked example (DomainModel.md) and traversal list (AIArchitecture.md) to use canonical (forward) direction only. Rule captured in CONTEXT.md ("Edge direction") so it doesn't recur.

---
title: "UI" object in worked example — real graph label or gap?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

DomainModel.md's worked example ("User Login" feature) lists `UI: login.component.ts` implementing the Feature. No `UI` (or any frontend) node type exists in the catalog. Add a dedicated type, reuse `Class`, or fix the example to drop it?

## Resolution

Added `UIComponent` as a new Code-dimension type — distinct from `Class` (template/bindings, no Roslyn-style method set). Catalog updated (DomainModel.md), worked example fixed to `UIComponent: login.component.ts`, Neo4j label list synced (DataModel.md). New node type → ADR required per governance rule: [ADR 0008](../../docs/ADRs/0008-uicomponent-node-type.md).

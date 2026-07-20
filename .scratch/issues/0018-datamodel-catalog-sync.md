---
title: DataModel.md node label list and relationship list out of sync with DomainModel.md
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

DataModel.md's Neo4j node label list (line 18) was missing `UIComponent` (added to DomainModel.md's catalog this pass, ADR 0008). Its relationship-types list (line 37) was missing `PERSISTS_TO`, used in DataModel.md's own example Cypher query and declared in DomainModel.md line 115.

## Resolution

Mechanical sync fix, no design question. Added `UIComponent` to the node label list and `PERSISTS_TO` to the relationship-types list in DataModel.md.

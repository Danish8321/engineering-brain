---
title: Feature-confirmation feedback — mirror into Neo4j, or stay solely Postgres-resident?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

DataModel.md and ADR 0006 call Postgres "authoritative, not rebuildable," and `feature_feedback` (human confirmations that raise confidence in the graph) lives there. But that confidence-raising knowledge arguably belongs to the graph, not the operational plane — if Postgres is lost, confirmed-feature confidence gains vanish even though Neo4j is "the truth." Should feedback/confirmation state be mirrored into Neo4j node properties instead of (or in addition to) Postgres?

## Resolution

Both, split by purpose. `feature_feedback`'s outcome (confidence bump, `lastConfirmed`) mirrors onto the Feature node's own existing provenance properties in Neo4j — so it survives a Postgres loss. The full audit trail (who, note, every historical action) stays Postgres-only as operational record-keeping. DataModel.md now states this split explicitly.

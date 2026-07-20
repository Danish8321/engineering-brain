---
title: Tenant — first-class entity with relationships, or bare partition key?
labels: [wayfinder:grilling]
status: closed
parent: 0000
blocked_by: [0001]
---

## Question

DataModel.md's `tenant(id, name, settings, residency)` table implies entity-hood, but DomainModel.md has no `Tenant` node in its Knowledge Object catalog. Is `Tenant` a first-class entity (its own node + edges, e.g. `Tenant -[:OWNS]-> Organization`), or purely a partition key carried as a scalar field?

## Resolution

Partition key only — no Tenant graph node. DomainModel.md's Tenancy sub-model section now states explicitly: `Tenant` has no Neo4j node, no outgoing relationships; identity/name/settings/residency live solely in Postgres's `tenant` table (DataModel.md), reaching the graph only via the `tenantId` scalar filter. Rationale: tenant metadata is operational/billing data, not knowledge-graph content — matches DataModel.md's existing framing.

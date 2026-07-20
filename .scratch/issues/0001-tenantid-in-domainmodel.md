---
title: tenantId — add to DomainModel canonical schema, or leave as infra metadata?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

DataModel.md and Security.md mandate `tenantId` on every node/edge; DomainModel.md's provenance sub-model never lists it. Should `tenantId` be added to DomainModel.md's canonical node/edge schema, or is it deliberately infrastructure metadata that stays outside the domain model?

## Resolution

Added. DomainModel.md gains a new "Tenancy sub-model" section (right after Provenance sub-model, ~line 155): `tenantId` mandatory non-nullable on every node/edge, framed as distinct from provenance (provenance = where a fact came from, tenancy = who it belongs to). Storage mechanics stay owned by DataModel.md/Security.md — this just fixes that the field is a domain-level concept, not storage-only.

Unblocks [[0002-tenant-entity-or-partition-key]].

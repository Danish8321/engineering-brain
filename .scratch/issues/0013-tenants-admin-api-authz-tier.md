---
title: /tenants admin API — define a distinct platform-admin authorization tier?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

Security.md states "cross-tenant queries are structurally impossible in the API," but APIContracts.md's Admin API (`GET/POST /tenants`) is by definition cross-tenant-scoped, and no doc specifies how its authorization model differs from the rest of the tenant-scoped API. Should Security.md define a distinct "platform-admin" authorization tier for `/tenants` and similar cross-tenant admin endpoints?

## Resolution

Added. Security.md's blanket "no cross-tenant override" claim now scoped to the tenant-scoped API specifically; a new bullet defines the `platform-admin` role — separate from per-tenant RBAC, held only by Atlas operators, fully audited — as the gate for `/tenants` and other cross-tenant Admin API endpoints.

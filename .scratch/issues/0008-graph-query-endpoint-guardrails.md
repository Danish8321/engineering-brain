---
title: "/graph/query guarded Cypher passthrough — spell out guardrails in Security.md?"
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

APIContracts.md's `/graph/query` is a guarded raw-Cypher passthrough. Security.md's authorization section covers object-level filtering for graph queries/vector hits/keyword hits generally, but never addresses this endpoint's distinct risk surface. What specific guardrails (query allowlist, complexity limits, mandatory tenant-filter injection) apply, and should Security.md spell them out?

## Resolution

Spelled out. Security.md's Authorization section gains a dedicated bullet for `/graph/query`: read-only clause allowlist (no CREATE/DELETE/MERGE/SET/admin procs), mandatory server-side `tenantId` injection the caller can't override, max traversal depth, result-row cap, query timeout — plus the same object-level filtering already applied to `/graph/traverse`.

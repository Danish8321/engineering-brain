---
title: Qdrant vs pgvector — fixed per-deployment choice, or dynamically switchable?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

README/Vision say "Qdrant (or pgvector)"; Architecture.md's container diagram shows only Qdrant; ADR 0006 sanctions pgvector as a small/on-prem variant; DataModel.md writes "Qdrant / pgvector" throughout as if interchangeable within the same deployment. Is the vector-store choice fixed once per deployment (pick one), or something the platform can switch dynamically? This decision gates [[0007-deployment-pgvector-topology]].

## Resolution

Fixed per deployment. DataModel.md's "Qdrant / pgvector" section header now states explicitly: chosen once at deployment time (Qdrant standard/cloud, pgvector reduced-footprint on-prem per ADR 0006), no runtime switching — a store change is a migration, not a config flag. Unblocks [[0007-deployment-pgvector-topology]].

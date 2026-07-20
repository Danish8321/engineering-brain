---
title: Enrichers write to storage directly, or only via Graph Service?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

Architecture.md said both "[enrichers] writes to storage" (direct) and "Graph Service... all graph mutation goes through here" (sole gatekeeper) — contradictory. IngestionPipeline.md's Stage 8 ("Knowledge Graph Assembly") independently described canonical-ID dedup and conflict handling — the same job assigned to Graph Service. Is Stage 8 Ingestion Service calling Graph Service's write API, or a second direct writer?

## Resolution

Graph Service is the sole write path to Neo4j. Enrichers emit extracted facts; Graph Service applies identity/dedup and the provenance sub-model before persisting. Stage 8 is Ingestion Service handing extracted facts to Graph Service for that write, not an independent writer. Fixed Architecture.md (Enrichers + Graph Service bullets) and IngestionPipeline.md (Stage 8 wording). Rule captured in CONTEXT.md ("Graph write path").

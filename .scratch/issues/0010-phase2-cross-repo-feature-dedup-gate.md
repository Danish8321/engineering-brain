---
title: Phase 2 exit criteria — add explicit cross-repo feature-level dedup gate?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

Roadmap.md's Phase 2 exit criteria requires "features correctly span multiple repos," which needs cross-repo feature-level dedup (aliasing "Login"/"Sign-in" across repos). IngestionPipeline.md's Stage 8 dedup mechanism is introduced under Phase 1's code-object canonical-ID dedup, not tied to a Phase 2 feature-level check. Should Phase 2 get its own explicit exit criterion for cross-repo feature dedup, distinct from Phase 1's code-level dedup?

## Resolution

Added. Roadmap.md's Phase 2 exit criteria now names cross-repo feature-level dedup explicitly (the "Login"/"Sign-in" example), calling out that it's distinct from Phase 1's code-object canonical-ID dedup.

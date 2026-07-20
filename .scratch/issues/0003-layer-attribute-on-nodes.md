---
title: KnowledgeOntology's 4-layer model — explicit node property or docs-only construct?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

KnowledgeOntology.md's Business/Behavioral/Logical/Physical layers aren't reflected as a field anywhere — layer membership is only implicit by node label. Should every node/edge carry an explicit `layer` attribute (to make "show me everything in Layer 2" directly queryable), or stay a pure documentation construct?

## Resolution

Docs-only. No `layer` property added. KnowledgeOntology.md now states explicitly that layer is derived from node label via a fixed lookup (spelled out inline: BusinessCapability/Feature/BusinessRule→Business, Workflow/Step→Behavioral, Module/Service/Endpoint/Component/Event→Logical, Class/Method/Table/Procedure/Queue/Package/Config→Physical), not stored state — avoids a field that could drift from the label mapping.

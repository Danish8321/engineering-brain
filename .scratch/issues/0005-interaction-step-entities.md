---
title: "Interaction" ontology concept — add to DomainModel, or drop it?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

KnowledgeOntology.md's Layer 2 is "Workflow → Step → Interaction," but DomainModel.md has no `Step` or `Interaction` node — `STEP` only exists as a relationship (`Workflow -[:STEP]-> Endpoint|Service|ExternalSystem`), and `Interaction` never appears anywhere else in any doc. Is `Interaction` a dropped/aspirational concept, or should DomainModel.md gain it?

## Resolution

Dropped. KnowledgeOntology.md's Layer 2 line changed from "Workflow → Step → Interaction" to "Workflow → Step" — Step-as-relationship (DomainModel.md's `STEP` edge) already covers ordered execution; Interaction added no distinct semantics and was unused everywhere else.

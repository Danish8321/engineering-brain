---
title: "Component" — real graph label or informal ontology vocabulary?
labels: [wayfinder:grilling]
status: closed
parent: 0000
---

## Question

KnowledgeOntology.md defines "Component" (Layer 3: a concrete class fulfilling a role — controller, repository, middleware, handler), but DomainModel.md's catalog has no `Component` node type — only `Class`, `Controller`, `RepositoryComponent`. Architecture.md's worked example uses "Component: JwtValidationMiddleware" directly. Pick one canonical answer: is `Component` a real graph label, or informal vocabulary mapping onto `Class`/`Controller`/`RepositoryComponent`?

## Resolution

Informal vocabulary only. KnowledgeOntology.md's Component definition now states it's a role, not a graph label, and names which concrete DomainModel.md type plays it (`Controller`, `RepositoryComponent`, or plain `Class` for middleware/handlers). Fixed the actual mismatch: DomainModel.md's worked example (line 173) said "Component: JwtValidationMiddleware" — changed to "Class: JwtValidationMiddleware" to match its own catalog.

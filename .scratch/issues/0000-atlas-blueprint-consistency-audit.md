---
title: Atlas blueprint consistency audit
labels: [wayfinder:map]
status: closed
---

## Destination

Full consistency audit of the Atlas blueprint (docs/ folder, 13 docs + ADRs). Not building yet — find gaps/contradictions across DomainModel, KnowledgeOntology, Architecture, IngestionPipeline, AIArchitecture, DataModel, APIContracts, Security, Deployment, Roadmap, and ADRs, and produce a decision list to fix the blueprint itself.

## Notes

- Domain: enterprise software intelligence platform blueprint (design docs only, no code).
- Skills to consult: domain-modeling (for entity/relationship reconciliation), grill-with-docs (for producing ADR/glossary updates as tickets resolve).
- Standing preference: any entity/relationship fix must stay reconciled across DomainModel.md, KnowledgeOntology.md, and Architecture.md simultaneously (per project CLAUDE.md).
- A new structural decision surfaced here that lacks an ADR should get one (docs/ADRs/000N-*.md, trimmed MADR format).

## Decisions so far

- [tenantId in DomainModel](.scratch/issues/0001-tenantid-in-domainmodel.md) — added as new "Tenancy sub-model" section in DomainModel.md, mandatory non-nullable field distinct from provenance; unblocks Tenant-entity ticket (0002)
- [Tenant entity or partition key](.scratch/issues/0002-tenant-entity-or-partition-key.md) — partition key only, no Tenant graph node; DomainModel.md now states this explicitly, tenant metadata stays Postgres-only
- [Layer attribute on nodes](.scratch/issues/0003-layer-attribute-on-nodes.md) — docs-only; KnowledgeOntology.md now spells out the label→layer lookup explicitly, no stored `layer` field
- [Component entity mapping](.scratch/issues/0004-component-entity-mapping.md) — informal vocabulary only, not a graph label; fixed DomainModel.md's worked example ("Component: JwtValidationMiddleware" → "Class: JwtValidationMiddleware")
- [Interaction/Step entities](.scratch/issues/0005-interaction-step-entities.md) — dropped Interaction from KnowledgeOntology.md's Layer 2 line, Workflow → Step is sufficient
- [Vector store choice fixed or switchable](.scratch/issues/0006-vector-store-choice-fixed-or-switchable.md) — fixed per deployment, not runtime-switchable; DataModel.md now states this explicitly, unblocks 0007
- [Deployment pgvector topology](.scratch/issues/0007-deployment-pgvector-topology.md) — added "On-prem / small (reduced-footprint)" environment to Deployment.md, drops Qdrant/OpenSearch/RabbitMQ, keeps Neo4j mandatory
- [/graph/query endpoint guardrails](.scratch/issues/0008-graph-query-endpoint-guardrails.md) — Security.md now spells out clause allowlist, mandatory tenantId injection, depth/row/timeout caps for this endpoint specifically
- [Feedback state graph or Postgres](.scratch/issues/0009-feedback-state-graph-or-postgres.md) — split: confidence bump mirrors onto Neo4j node, full audit trail stays Postgres-only
- [Phase 2 cross-repo feature dedup gate](.scratch/issues/0010-phase2-cross-repo-feature-dedup-gate.md) — Roadmap.md Phase 2 exit criteria now names cross-repo feature dedup explicitly
- [AI agent table phase tags](.scratch/issues/0011-ai-agent-table-phase-tags.md) — added Phase column (all Phase 5), intro line states table is entirely Phase 5 scope
- [Vision "no duplication" wording](.scratch/issues/0012-vision-no-duplication-wording.md) — reworded to name Neo4j as sole authoritative fact, exempt derived/rebuildable indices
- [/tenants admin API authz tier](.scratch/issues/0013-tenants-admin-api-authz-tier.md) — added platform-admin role tier, separate from tenant-scoped RBAC, fully audited
- [UIComponent node type](.scratch/issues/0014-uicomponent-node-type.md) — new Code-dimension type for frontend components, distinct from Class; ADR 0008
- [Inverse edge naming (EXPLAINED_BY/OWNED_BY)](.scratch/issues/0015-inverse-edge-naming.md) — prose shorthand only, no inverse edge types; fixed DomainModel.md worked example and AIArchitecture.md traversal list
- [Graph Service write path](.scratch/issues/0016-graph-service-write-path.md) — Graph Service is sole writer to Neo4j; enrichers emit facts, don't write storage directly; fixed Architecture.md and IngestionPipeline.md Stage 8
- [Webhook node type](.scratch/issues/0017-webhook-node-type.md) — reuse Controller, no new type; fixed IngestionPipeline.md Stage 5 example
- [DataModel.md catalog sync](.scratch/issues/0018-datamodel-catalog-sync.md) — mechanical fix, added UIComponent + PERSISTS_TO to DataModel.md's label/relationship lists

## Status

Second scan pass (IngestionPipeline.md, AIArchitecture.md, DataModel.md, APIContracts.md, Security.md gone through stage-by-stage/section-by-section) resolved 5 more tickets (0014-0018), all closed. Security.md, APIContracts.md checked clean against prior decisions. ADRs 0001-0005/0007 reconciliation pass (`.scratch/plans/0001-adr-reconciliation-pass.md`) complete — all 6 checked clean, no drift, no new tickets. Third pass: Deployment.md, Roadmap.md, PRD.md, Vision.md scanned — all clean, no new tickets (Vision.md already carries 0012's fix, Deployment.md already carries 0006/0007's pgvector-topology fix).

## Not yet specified

Nothing — all 13 docs + ADRs scanned across three passes. Audit complete.

## Frontier tickets (13, from first scan)

- [tenantId in DomainModel](.scratch/issues/0001-tenantid-in-domainmodel.md)
- [Tenant entity or partition key](.scratch/issues/0002-tenant-entity-or-partition-key.md) — blocked by 0001
- [Layer attribute on nodes](.scratch/issues/0003-layer-attribute-on-nodes.md)
- [Component entity mapping](.scratch/issues/0004-component-entity-mapping.md)
- [Interaction/Step entities](.scratch/issues/0005-interaction-step-entities.md)
- [Vector store choice fixed or switchable](.scratch/issues/0006-vector-store-choice-fixed-or-switchable.md)
- [Deployment pgvector topology](.scratch/issues/0007-deployment-pgvector-topology.md) — blocked by 0006
- [/graph/query endpoint guardrails](.scratch/issues/0008-graph-query-endpoint-guardrails.md)
- [Feedback state: graph or Postgres](.scratch/issues/0009-feedback-state-graph-or-postgres.md)
- [Phase 2 cross-repo feature dedup gate](.scratch/issues/0010-phase2-cross-repo-feature-dedup-gate.md)
- [AI agent table phase tags](.scratch/issues/0011-ai-agent-table-phase-tags.md)
- [Vision "no duplication" wording](.scratch/issues/0012-vision-no-duplication-wording.md)
- [/tenants admin API authz tier](.scratch/issues/0013-tenants-admin-api-authz-tier.md)

## Out of scope

- Writing production code (Phase 1+) — this audit stays within docs/.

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

## Status

All 13 frontier tickets from the first scan resolved and closed. Audit complete for this pass — see "Not yet specified" above for scan areas not yet covered (full IngestionPipeline stage-by-stage, APIContracts endpoint-by-endpoint, Deployment scaling/observability, remaining ADRs 0001-0005/0007 individually). A second scan pass would be a fresh wayfinder charting session, not a continuation of this map's frontier.

## Not yet specified

Initial scan (see below) covered entity/relationship mismatches, tech-stack drift, tenancy, provenance, ADR-vs-body-doc alignment, and roadmap/pipeline coverage. Not yet scanned: IngestionPipeline.md's 9 stages in detail (beyond dedup), full APIContracts.md endpoint-by-endpoint pass, Deployment.md scaling/observability section, and ADRs 0001-0005/0007+ individually against their referencing docs (only ADR 0006 got deep scrutiny this pass). Expect more tickets to graduate once those get their own pass.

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

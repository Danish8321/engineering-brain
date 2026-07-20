# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repo is

Design blueprint for **Atlas**, an Enterprise Software Intelligence Platform — ingests repos/docs/APIs into a knowledge graph (features, workflows, code, DB objects, docs) and layers a pluggable AI reasoning engine on top. Core thesis: **the graph is the source of truth; the LLM is a pluggable reasoning engine over it, not the product.**

**Status: Phase 0 — Product Discovery. No production code exists yet.** The entire repo is `docs/` — a set of blueprint documents an enterprise architecture team would produce before writing code. Any "build X" request first needs to identify which phase/doc it belongs to (see Roadmap.md) — don't jump to implementation without checking this is in scope.

## Reading order / where things live

`docs/README.md` is the index. Read in order for full narrative:

00 Vision → 01 PRD → 02 DomainModel → 03 KnowledgeOntology → 04 Architecture → 05 IngestionPipeline → 06 AIArchitecture → 07 DataModel → 08 APIContracts → 09 Security → 10 Deployment → 11 Roadmap → 12 ADRs/

- **DomainModel.md / KnowledgeOntology.md** — canonical entities (Feature, Capability, Workflow) and how they map to code. Any new entity or relationship must reconcile with these, not silently duplicate them.
- **Architecture.md** — C4-level system/container view, bounded-context service list, data-store rationale, the AI-question request flow (intent → entity extraction → graph traversal → hybrid retrieval → assembly → generate → cite).
- **ADRs/** — the *why* behind major technical choices (graph-as-truth, hybrid search, features-as-entities, pluggable AI, event-driven ingestion, polyglot persistence, evidence-backed answers). A new structural decision, especially anything touching the knowledge ontology, must get an ADR here, not just a code change.
- **Roadmap.md** — phase sequencing and MVP definition. Governs what's in/out of scope right now (currently: Phase 0 discovery only; Phase 1 is deterministic code-graph extraction on a handful of real repos).

## Non-negotiable design principles (from Vision.md / Architecture.md)

1. **Knowledge is never duplicated** — everything references one canonical knowledge object.
2. **Features are first-class entities** — not files, not symbols. This is the single most important design decision in the blueprint; it shapes the ontology, the graph schema, and the retrieval strategy.
3. **Graph before AI, deterministic before inferred** — Roslyn/Tree-sitter/SQL facts must be solid before leaning on LLM-inferred features.
4. **Everything cites its source** — provenance flows through every layer; unsupported model output is a defect, not a style issue.
5. **AI provider layer is pluggable and model-agnostic** — model-specific code lives only in the AI Gateway/Orchestration Service; swapping models must not touch the knowledge layer.
6. **Multi-tenant in design even though MVP runs single-tenant** — don't design retrieval/storage in a way that forecloses tenancy later.

## Reference tech stack (target, not yet implemented)

.NET 10 (backend) · Angular 22+ (UI) · Neo4j (graph, source of truth) · Qdrant/pgvector (vectors) · OpenSearch/Elasticsearch (keyword) · PostgreSQL (system of record: tenants, jobs, audit) · Azure Blob (raw artifacts) · RabbitMQ/Azure Service Bus (events) · Redis (cache) · Graphify + Roslyn + Tree-sitter (code extraction).

## Working in this repo

- There is no build/lint/test tooling — it's markdown only.
- Changes to entities/relationships must be consistent across DomainModel.md, KnowledgeOntology.md, and Architecture.md simultaneously; don't edit one without checking the others.
- A new major technical decision needs a new ADR (`docs/ADRs/000N-*.md`, trimmed MADR format: context, decision, alternatives, consequences, status).

---
title: ADR 0001-0005/0007 reconciliation pass
status: done
parent: .scratch/issues/0000-atlas-blueprint-consistency-audit.md
---

## Result

All 6 tasks checked, all clean, no drift found, no new tickets needed.

- Task 1 (ADR 0001): DataModel.md L3/L111 states Neo4j-truth/derived-indices precedence matching ADR. Clean.
- Task 2 (ADR 0002): AIArchitecture.md L66-69 — graph-before-retrieval, Qdrant/OpenSearch/RRF fusion story matches ADR exactly. Clean.
- Task 3 (ADR 0003): KnowledgeOntology.md L34-40 Feature definition (one Capability, SPAN, IMPLEMENTED_BY, confidence) matches ADR. Clean.
- Task 4 (ADR 0004): Architecture.md L82 "AI Gateway... only place model-specific code lives" matches ADR. Clean.
- Task 5 (ADR 0005): IngestionPipeline.md L75/77 incremental-default/webhook/changed-file story matches. Stage 8 (L67-68) already states Graph Service is sole writer (0016 fix applied) — no assumption of enrichers writing directly survives. Clean.
- Task 6 (ADR 0007): AIArchitecture.md evidence/citation/validation/insufficient-evidence language (L56, 59, 94, 112) matches ADR's grounding + validation-step + refusal-preference decision. Clean.

# Plan: verify ADRs 0001-0005 and 0007 against current doc state

Doc-reconciliation work (Phase 0, docs/ only — no code). Each task is: read the ADR, read the docs it should be reflected in, check its Decision/Consequences still match, fix drift if found, log a `.scratch/issues/00XX-*.md` ticket per fix (same pattern as 0001-0018).

Each task independently small — dispatch each to `task-executor` (or do inline if a task turns up nothing to fix).

## Task 1 — ADR 0001: Knowledge graph as source of truth
- File(s): `docs/ADRs/0001-knowledge-graph-as-source-of-truth.md` vs `docs/DomainModel.md`, `docs/DataModel.md`, `docs/Vision.md` (principle 1)
- Change: confirm "Neo4j is sole authoritative fact, indices are derived/rebuildable" claim still matches DataModel.md's storage map and Vision.md's reworded principle (0012). Fix any drift.
- Verify: grep each doc for `source of truth` / `rebuildable` claims, confirm wording agrees with the ADR's Decision section.

## Task 2 — ADR 0002: Hybrid search over vector-only
- File(s): `docs/ADRs/0002-hybrid-search-over-vector-only.md` vs `docs/AIArchitecture.md` (hybrid fusion section), `docs/DataModel.md` (Qdrant/OpenSearch)
- Change: confirm the three-retriever fusion story (graph/vector/keyword) is consistent between ADR and both docs.
- Verify: grep for `Reciprocal Rank Fusion`, `hybrid` across the three files, confirm no contradicting fusion description.

## Task 3 — ADR 0003: Features as first-class entities
- File(s): `docs/ADRs/0003-features-as-first-class-entities.md` vs `docs/KnowledgeOntology.md` (Feature definition), `docs/DomainModel.md` (Feature catalog entry)
- Change: confirm Feature's defining properties (belongs to one Capability, may span Applications, IMPLEMENTED_BY, confidence-scored) match across all three.
- Verify: grep `Feature` definitions in ADR + KnowledgeOntology.md, diff by eye for contradiction.

## Task 4 — ADR 0004: Pluggable AI provider layer
- File(s): `docs/ADRs/0004-pluggable-ai-provider-layer.md` vs `docs/AIArchitecture.md` (Model-agnostic provider layer section), `docs/Architecture.md` (AI Gateway bullet)
- Change: confirm "model-specific code lives only in AI Gateway" claim holds in both referencing docs.
- Verify: grep `model-specific`, `AI Gateway`, `provider` across the three files.

## Task 5 — ADR 0005: Event-driven incremental ingestion
- File(s): `docs/ADRs/0005-event-driven-incremental-ingestion.md` vs `docs/IngestionPipeline.md` (Incremental vs full section), `docs/Architecture.md` (event bus / Ingestion Service)
- Change: confirm incremental-by-default, webhook-triggered, changed-files-only story matches; also re-check against this session's Stage 8 fix (Graph Service as sole writer) — does the ADR's Decision text assume enrichers write directly? Fix if so.
- Verify: grep `incremental`, `webhook`, `changed-file` across the three files; confirm no wording implies enrichers write Neo4j directly.

## Task 6 — ADR 0007: Evidence-backed answers
- File(s): `docs/ADRs/0007-evidence-backed-answers.md` vs `docs/AIArchitecture.md` (Evidence validation, Hallucination mitigation), `docs/APIContracts.md` (evidence envelope)
- Change: confirm citation/evidence-envelope shape and "unsupported claim = defect" framing consistent across all three.
- Verify: grep `evidence`, `citation`, `provenance` across the three files.

## Exit criteria
All 6 tasks checked off. Any drift found gets fixed in the doc and logged as a new `.scratch/issues/00XX-*.md` ticket (numbering continues from 0018), then referenced back into `.scratch/issues/0000`'s decision list — same convention used for 0001-0018.

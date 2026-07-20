# 11 — Roadmap

Atlas is highly feasible **only if built in phases.** The failure mode is trying to solve everything at once. This roadmap sequences the work so each phase delivers standalone value and de-risks the next. The through-line: prove the differentiator (feature-aware, evidence-backed knowledge) on real repos early, then widen and harden.

## Guiding sequencing rules

1. **Graph before AI.** A rich knowledge graph is the moat; the chat is a consumer. Build extraction and the graph first.
2. **Deterministic before inferred.** Get Roslyn/Tree-sitter/SQL facts solid before leaning on LLM feature inference.
3. **Depth on few repos before breadth on many.** Prove end-to-end value on a small real set, then scale ingestion.
4. **Evidence from day one.** Even the earliest Q&A must cite sources; trust is the product.

## Phase 0 — Product Discovery *(this blueprint)*
Vision, PRD, domain model, knowledge ontology, architecture, AI architecture, data model, API contracts, security, deployment, roadmap, ADRs. **Output: this blueprint.** No production code. *Status: in progress / delivered here.*

## Phase 1 — Knowledge Extraction (foundation)
**Goal:** turn a handful of real repositories into a connected code graph.
- Repository ingestion + connector (GitHub) + clone/metadata.
- Static analysis: Roslyn (.NET), Tree-sitter (Angular/TS), SQL analyzer, Graphify integration.
- Architecture extraction (layers, modules, dependencies, external systems).
- Neo4j graph assembly with provenance and canonical-ID dedup.
- Incremental indexing on push (webhook → changed files).
**Exit criteria:** for the seed repos, the graph correctly represents classes, methods, endpoints, tables, call/dependency edges, with source-line provenance; incremental updates land in minutes.

## Phase 2 — Knowledge Platform
**Goal:** make the graph explorable and searchable, and add the business layer.
- Graph service + hybrid search (vector Qdrant + keyword OpenSearch + graph fusion).
- **Business feature extraction** and **workflow discovery** (the differentiator) — inferred, confidence-scored, human-confirmable.
- Document ingestion & linking (README, ADRs, wiki, OpenAPI, Obsidian).
- Application Explorer and Feature Explorer UI; interactive graph view.
- Cross-repository linking (shared libs, external systems, app-to-app).
**Exit criteria:** a user can open an application and see its features/architecture/APIs/DB, search across repos, and features correctly span multiple repos — including cross-repo feature-level dedup (e.g. "Login" in one repo and "Sign-in" in another resolve to one Feature), distinct from Phase 1's code-object canonical-ID dedup.

## Phase 3 — AI Layer
**Goal:** evidence-backed question answering over the graph.
- Reasoning pipeline: intent → entity grounding → graph traversal → hybrid retrieval → assembly → generation → **citation & validation**.
- AI Workspace UI (conversation + evidence + graph + generated sequence diagrams).
- Cross-repository reasoning and workflow explanations.
- Pluggable AI provider layer; evaluation framework + benchmark question set + regression gate.
**Exit criteria:** ≥ the target accuracy on the benchmark set with citations on every answer; "explain this feature/authentication end-to-end" works with evidence.

## Phase 4 — Engineering Intelligence
**Goal:** proactive value beyond Q&A.
- Impact analysis ("if I change this table/API, what breaks?").
- Architecture drift detection (implementation vs. documented/diagram).
- Duplicate business-logic / duplicate-rule detection across repos.
- Dependency analytics; knowledge-health scoring (stale docs, orphan docs, missing tests).
- Insight surfacing in the dashboard.
**Exit criteria:** Atlas surfaces correct, actionable insights unprompted; architects gate real changes on impact analysis.

## Phase 5 — Enterprise Platform
**Goal:** production-grade, multi-tenant, integrated.
- Multi-tenant isolation + repository/object-level permissions (retrieval-time authorization).
- Incremental indexing at scale; backpressure/prioritization.
- CI/CD integration (impact analysis on PRs, drift gates), IDE/CLI access.
- Specialized AI agents (repository/architecture/database/business/migration/security/review) with an orchestrator.
- Observability, cost controls, on-prem/VPC deployment, compliance/audit.
**Exit criteria:** safe for broad enterprise use across many teams/tenants with governance and SLAs.

## Future capabilities (post-Phase 5, all cheap because they reuse the graph)
AI-generated architecture diagrams; automatic sequence diagrams from code; migration/modernization planner; AI-generated onboarding guides; architecture-aware code generation following house conventions; automated review suggestions; security/tech-debt insight expansion.

## MVP definition (the smallest thing worth shipping)

The MVP is a **slice through Phases 1–3**, not all of any phase:

**In scope**
- Ingest 3–5 real, related repositories (e.g., an Angular app + its .NET API + its SQL).
- Deterministic code graph (Roslyn + Tree-sitter + SQL) in Neo4j with provenance.
- Hybrid search (graph + vector + keyword).
- **Feature extraction on those repos** — enough to prove features span repos and link to code/APIs/DB (the differentiator, even if rough and confidence-scored).
- Evidence-backed Q&A for a focused question set ("explain authentication", "how does <feature> work", "where is <symbol>"), every answer cited.
- Minimal Application/Feature Explorer + AI Workspace UI.

**Explicitly out of scope for MVP**
- Multi-tenancy (run single-tenant), full permissions, all languages, all connectors.
- Proactive insights, impact analysis, agents, code generation, CI/CD integration.
- On-prem packaging.

**MVP success test:** a developer who has never seen the seed repos can ask "How does authentication work here?" and get a correct, cited, end-to-end explanation that crosses the Angular→API→DB boundary — something neither repo search nor plain RAG delivers. If that lands, the thesis is proven and the rest of the roadmap is justified.

## Biggest risks & how the roadmap addresses them

- **Feature extraction quality (the whole bet).** Mitigated by keeping features inferred + confidence-scored + human-confirmable, and by proving it on few repos in the MVP before scaling.
- **Scale cliffs.** Mitigated by incremental indexing and rebuildable indices from Phase 1.
- **Trust/hallucination.** Mitigated by evidence-first answers and the eval regression gate from Phase 3.
- **Over-scoping.** Mitigated by the strict MVP slice and phase exit criteria.

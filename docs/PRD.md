# 01 — Product Requirements Document (PRD)

## Purpose

This document defines *what* Atlas must do and the constraints it must satisfy. It is deliberately implementation-agnostic; the *how* lives in Architecture, DataModel, and AIArchitecture.

## Personas

**Priya — New Engineer (primary user).** Joined last week, assigned to the Payments team, has never seen the codebase. Needs to understand a feature end-to-end before touching it. Success = productive first change in days, not weeks.

**Sam — Senior/Staff Engineer.** Owns changes that ripple across services. Needs impact analysis and dependency maps before merging. Success = confident "what breaks if I change this?" answers.

**Ada — Solution Architect.** Responsible for architectural coherence across the estate. Needs cross-repository views, drift detection, and dependency analytics. Success = catches architectural erosion early.

**Marco — Engineering Manager / Tech Lead.** Cares about onboarding cost, key-person risk, documentation health, and technical debt. Success = dashboards that quantify the health of the software estate.

**Rina — Modernization / Migration Lead.** Planning a .NET Framework → .NET 10 or monolith → services migration. Needs to know what exists, what depends on what, and what's duplicated. Success = an evidence-backed migration plan.

**Dev — Platform Admin (secondary/operator).** Configures repositories, connectors, permissions, and AI providers. Cares about security, tenancy, and cost.

## Functional requirements

### FR-1 Repository & source ingestion
- Connect to Git providers (GitHub first; GitLab/Azure DevOps/Bitbucket later) and register repositories.
- Clone, read metadata (branches, commits, contributors, timestamps), and detect languages.
- Support incremental, event-driven re-indexing on push/merge (webhooks) and scheduled full re-scans.

### FR-2 Static analysis & code graph
- Extract types, methods, interfaces, call graphs, and dependency edges via Roslyn (.NET), Tree-sitter (multi-language), and Graphify.
- Handle C#, TypeScript/Angular, SQL at launch; extensible to Java, Python, others.

### FR-3 Architecture extraction
- Infer layers, modules, architectural style, and inter-service dependencies from code and config.

### FR-4 Business feature extraction (differentiator)
- Infer business features (e.g., "User Login", "Card Issuance", "Settlement", "Refund Processing") and link the code, APIs, DB objects, and documents that implement each.
- Features are first-class, cross-repository entities.

### FR-5 Workflow discovery
- Reconstruct end-to-end flows (e.g., Angular → Keycloak → JWT → API → DB) and represent them as traversable sequences.

### FR-6 Document ingestion & linking
- Ingest README, wiki, Markdown, Obsidian vaults, ADRs, PRDs, RFCs, meeting notes, Swagger/OpenAPI, DB schemas/scripts, IaC (Terraform/K8s/Docker), Postman collections, diagrams, and design-tool links.
- Automatically link documents to the code, APIs, and features they describe.

### FR-7 Package intelligence
- Index every NuGet/npm package: version, why installed, where used, known vulnerabilities, upgrade guidance, breaking changes, replacement candidates.

### FR-8 Knowledge graph
- Persist all knowledge objects and relationships in a graph store as the source of truth.

### FR-9 Hybrid search
- Provide graph traversal + vector semantic search + keyword/exact search, fused into one query interface.

### FR-10 AI question answering
- Answer business, technical, architecture, database, feature, impact, and operational questions.
- Every answer must include supporting evidence: links to code, documents, APIs, DB objects, and graph relationships.
- Reasoning pipeline: intent detection → entity extraction → graph traversal → hybrid retrieval → assembly → LLM → cited answer.

### FR-11 Application explorer
- Per-application view: business features, architecture, modules, REST APIs, database, external systems, queues, packages, dependencies, sequence diagrams, business rules, known risks, owners, related applications.

### FR-12 Feature explorer
- Search a feature (e.g., "Payment") and see its description, participating applications, modules, APIs, DB objects, queues, external systems, sequence diagram, documentation, and related features — knowledge, not raw code.

### FR-13 Interactive knowledge graph
- Zoomable, filterable graph UI. Click any node to see source code, docs, related APIs, commits, and discussions.

### FR-14 AI workspace
- Conversation panel alongside evidence, graph view, related APIs/features, and generated sequence diagrams.

### FR-15 Proactive intelligence
- Surface insights unprompted: stale documentation, duplicated business logic across repos, undocumented architecture changes, orphan documents, broken links, missing tests.

### FR-16 Impact analysis
- "If I change X (API/table/method), what depends on it and what breaks?" answered via graph traversal.

### FR-17 Administration
- Manage tenants, repositories, connectors, permissions, AI provider configuration, and indexing status.

## Non-functional requirements

**Accuracy & trust (highest priority).** Answers must be evidence-backed and traceable. A confident, unsourced answer is worse than "I don't know." Hallucination mitigation and citation are first-class (see AIArchitecture).

**Freshness.** Incremental indexing keeps knowledge within minutes of the latest merge for changed files; full re-index bounded and schedulable.

**Scale.** Must handle hundreds of applications and tens of millions of lines of code; graph and indices must degrade gracefully, not cliff-edge.

**Performance.** Interactive queries (explorer, search) target sub-second to a few seconds; AI answers target a small number of seconds with streaming.

**Security & tenancy.** Repository-level and object-level access control; multi-tenant isolation; audit of every query and answer. Respect source-system permissions.

**Model-agnostic.** AI providers are pluggable; swapping models requires no change to the knowledge layer.

**Extensibility.** New languages, connectors, enrichers, and agents are added as plugins without core changes.

**Observability.** Full telemetry on ingestion, indexing lag, retrieval quality, answer latency, and cost per query.

**Cost control.** Embedding and LLM spend is measured and capped per tenant; caching reduces repeat cost.

**Privacy & residency.** Support on-prem / VPC deployment and configurable data residency; no code leaves the tenant boundary unless explicitly allowed.

## Scope guardrails

The MVP does **not** attempt all seventeen functional areas. It proves the differentiator — repository ingestion, code graph, feature extraction, hybrid search, and evidence-backed Q&A on a small set of real repositories. Everything else is sequenced in the [Roadmap](./Roadmap.md).

## Acceptance signals for the product (not the MVP)

- The benchmark question set (see Vision success metrics) is answered correctly with evidence ≥ 90% of the time.
- A new engineer can self-serve "explain this application/feature" without a human guide.
- Architects trust impact analysis enough to gate real changes on it.

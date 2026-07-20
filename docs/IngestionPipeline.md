# 05 — Ingestion Pipeline

How a repository becomes knowledge. This is the engine of the "Knowledge Extraction Platform" — it runs continuously, and its quality caps the quality of every answer Atlas gives. Each repository passes through a chain of enrichers; every stage adds nodes and edges (with provenance) to the graph.

> Design rule: **embeddings come last.** Structure and relationships are extracted first; the vector index is a derived layer, never the primary source.

## Pipeline overview

```
 Stage 1  Repository Discovery & Clone
 Stage 2  Language Detection
 Stage 3  Static Analysis        (Roslyn · Tree-sitter · Graphify)
 Stage 4  Architecture Extraction
 Stage 5  Business Feature Extraction   ← AI starts helping here
 Stage 6  Workflow Discovery
 Stage 7  Document Linking
 Stage 8  Knowledge Graph Assembly
 Stage 9  Embeddings & Index Build
```

Stages 1–4 are deterministic (facts). Stages 5–6 are inferred (LLM-assisted, confidence-scored). Stages 7–9 connect and index. This ordering is what elevates Atlas from "finds code" to "understands what the application does."

## Stage 1 — Repository discovery & clone
Register the repo via the connector, clone it, and read metadata: branches, commits, authors, timestamps, file inventory. Emit `RepositoryCloned`. For incremental runs, compute the changed-file set from the webhook payload / commit diff so later stages process only what moved.

## Stage 2 — Language detection
Detect languages and frameworks per file (C#, TypeScript/Angular, SQL at launch; Java/Python/others via plugin). Route each file to the correct analyzer in Stage 3. Detect project/solution structure (.csproj, angular.json, package.json) to seed module boundaries.

## Stage 3 — Static analysis (deterministic ground truth)
Extract the physical + logical layers precisely:
- **Roslyn** for .NET: namespaces, classes, interfaces, methods, properties, call graph, DI registrations, attributes, controllers/routes.
- **Tree-sitter** for multi-language (Angular/TS, others): components, services, imports, call relationships.
- **Graphify** for relationship extraction and cross-symbol graph edges.
- **SQL analyzer** for tables, columns, FKs, stored procedures, views, and (where possible) proc→table read/write edges.

Output: `Class, Method, Interface, Endpoint, Controller, Service, RepositoryComponent, Table, Column, StoredProcedure` nodes and `CALLS, IMPLEMENTS, DEPENDS_ON, EXPOSES, READS/WRITES` edges — all confidence 1.0 with exact file/line provenance.

## Stage 4 — Architecture extraction
Infer structure from the facts: layers (API/application/domain/data), modules, architectural style (e.g., clean/onion, CQRS, microservice), and inter-service dependencies (HTTP clients, message publishers/subscribers, shared libraries). Also detect `ExternalSystem` integrations (Circle, Keycloak, payment rails) and `Queue/Event` usage. Output: `Module, Layer, ArchitectureStyle, ExternalSystem, Queue, Event` nodes and dependency edges.

## Stage 5 — Business feature extraction (the differentiator)
Here the AI earns its place. Cluster the deterministic objects into **business features** using multiple signals — naming (`Payment*`, `*Refund*`), namespace/directory grouping, route grouping (`/payments/*`), call-graph cohesion, shared data access, and documentation mentions — then have the LLM name and describe each cluster and propose `IMPLEMENTED_BY` links.

Example: instead of leaving `CreatePaymentIntentAsync()` as a bare method, Atlas creates:
```
Feature: Payment Intent
  IMPLEMENTED_BY → Service: PaymentService
                 → Controller: PaymentsController
                 → Table: PaymentIntents
                 → Endpoint: POST /payments/intent
                 → Controller: CircleWebhookController
  REALIZED_BY   ← BusinessCapability: Payments
```
Every feature node and link is **inferred**, carries a confidence score, and is subject to human confirmation (feedback loop). Low-confidence proposals are staged, not published as fact.

## Stage 6 — Workflow discovery
Reconstruct ordered end-to-end flows by following call graphs, event publish/subscribe pairs, and cross-service HTTP calls. Example:
```
Workflow: User Login
  Angular → Keycloak → JWT issue → .NET middleware → Authorization policy → Identity DB → Audit log
```
Each step binds to a real Layer-3/4 object so the workflow renders as a sequence diagram and answers "show me the flow from Angular to SQL." Also inferred, also confidence-scored.

## Stage 7 — Document linking
Ingest and connect all knowledge documents — README, wiki, Markdown, Obsidian vaults, ADRs, PRDs, RFCs, meeting notes, Swagger/OpenAPI, DB schema docs, IaC, Postman, diagrams. Link each document to the code/API/feature it describes via name/path/route matches plus embedding similarity above threshold. Output: `Document, ADR, PRD, Diagram` nodes and `EXPLAINS, DECIDES, REFERENCES` edges. This is what lets an answer cite the *design decision*, not just the code.

## Stage 8 — Knowledge graph assembly
Ingestion Service hands everything extracted so far to Graph Service, the sole write path into Neo4j (see [Architecture.md](./Architecture.md)). Graph Service performs canonical-ID deduplication (one node per real thing across repos), cross-repository linking (shared libraries, shared external systems, app-to-app calls/events), and conflict handling (deterministic facts never silently overwritten by inference). Mark nodes whose source changed but weren't re-confirmed as `stale`. This stage produces the single connected organizational graph.

## Stage 9 — Embeddings & index build
Only now: chunk code/docs/feature-summaries, embed them (versioned by model), and write to Qdrant; build the OpenSearch keyword index for symbols/text. Every vector/keyword entry carries the originating `nodeId` so retrieval always resolves back to the graph and its provenance. Embeddings are one index over the truth, not the truth.

## Incremental vs. full indexing

**Incremental (default, event-driven).** Webhook → changed-file set → re-run only affected files through Stages 2–9, updating just the touched nodes/edges and re-embedding only changed chunks. Target lag: minutes. Old edges from removed code are marked stale/removed; features touching changed code are re-evaluated.

**Full re-index (scheduled / on-demand).** Whole-repo pass — used on onboarding a repo, after an extractor upgrade, or to repair drift. Bounded and schedulable; idempotent so it converges with incremental state.

## Reliability properties

- **Idempotent & replayable** — writes keyed by canonical ID; a stage can be re-run without corrupting the graph.
- **Isolated failure** — enrichers are independent workers on the event bus; one failing (e.g., SQL analyzer) doesn't block the rest.
- **Versioned extractors** — each node records the extractor version; upgrading an extractor can trigger targeted re-processing.
- **Backpressure & prioritization** — recently-changed and frequently-queried repos are prioritized; large historical backfills run at lower priority.
- **Observability** — per-stage metrics (throughput, failures, confidence distributions) and per-repo `ingestion_state` feed the health dashboard and drift insights.

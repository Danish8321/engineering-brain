# Atlas — Enterprise Software Intelligence Platform

> Convert legacy and living software into organizational knowledge — searchable, explainable, and continuously updated.

Atlas ingests every repository, document, and design artifact an organization owns and builds a **knowledge graph** of how the software is actually connected: features, workflows, APIs, services, database objects, packages, and the documents that explain them. An AI reasoning layer sits on top of that graph so anyone — a new hire or a principal architect — can understand any application in minutes instead of weeks.

The core thesis: **this is not an LLM product. It is a knowledge platform.** The graph is the source of truth; the LLM is a pluggable reasoning engine over it.

---

## The blueprint

This folder is the full end-to-end design blueprint, organized as the artifacts an enterprise architecture team would produce before writing production code.

| # | Document | What it answers |
|---|----------|-----------------|
| 00 | [Vision.md](./Vision.md) | Why Atlas exists, mission, goals, principles, success metrics |
| 01 | [PRD.md](./PRD.md) | Personas, functional & non-functional requirements, scope |
| 02 | [DomainModel.md](./DomainModel.md) | Every entity and every relationship in the system |
| 03 | [KnowledgeOntology.md](./KnowledgeOntology.md) | Semantic model: Feature, Capability, Workflow, and how they map to code |
| 04 | [Architecture.md](./Architecture.md) | High-level system architecture and services |
| 05 | [IngestionPipeline.md](./IngestionPipeline.md) | How repositories become knowledge (9 enrichment stages) |
| 06 | [AIArchitecture.md](./AIArchitecture.md) | Retrieval, graph traversal, agents, evaluation, hallucination control |
| 07 | [DataModel.md](./DataModel.md) | Storage strategy across graph, vector, search, relational, blob |
| 08 | [APIContracts.md](./APIContracts.md) | Internal and external API surface |
| 09 | [Security.md](./Security.md) | AuthN/AuthZ, tenancy, governance, data protection |
| 10 | [Deployment.md](./Deployment.md) | Infrastructure, scaling, observability, environments |
| 11 | [Roadmap.md](./Roadmap.md) | Phased plan, MVP definition, milestones |
| 12 | [ADRs/](./ADRs/) | Architecture Decision Records for the major technical choices |

Read them in order for the full narrative, or jump to [Roadmap.md](./Roadmap.md) for what gets built first.

---

## The one-paragraph pitch

Every enterprise with long-lived software has the same wound: millions of lines of code that nobody fully understands anymore. Original authors leave, docs go stale, business logic lives only in the code, and features sprawl across many applications. Atlas treats each application as a book to be understood, not just searched. It extracts **business features** ("Customer Onboarding", "Card Issuance", "Settlement") as first-class entities and links the code, APIs, database objects, and documents that implement each one — across every repository. The result answers questions vector search alone cannot: *"If I change this table, what breaks?"*, *"Show every application involved in authentication,"* *"Which business rules are duplicated across repos?"*

## The single most important design decision

**Features are first-class entities — not files, not symbols.** Most systems index files; some index symbols; very few index business capabilities. If Atlas knows that "Customer Onboarding" spans five repositories, twelve APIs, twenty-three tables, and three external systems, it has stopped being a search engine and become a system that understands how the business is implemented in software. Everything else in this blueprint serves that idea.

---

## Reference technology stack

| Layer | Choice | Rationale (see ADRs) |
|-------|--------|----------------------|
| Backend services | .NET 10 | Team fluency, Roslyn access, performance |
| Web UI | Angular 22+ | Existing standard, enterprise ergonomics |
| Graph database | Neo4j | Native relationship traversal — the architectural brain |
| Vector database | Qdrant (or pgvector) | Semantic retrieval |
| Full-text search | OpenSearch / Elasticsearch | Exact-symbol lookup |
| Relational / metadata | PostgreSQL | System of record for jobs, tenants, audit |
| Object storage | Azure Blob Storage | Raw artifacts, diagrams, large blobs |
| Event bus | RabbitMQ / Azure Service Bus | Event-driven incremental indexing |
| Cache | Redis | Hot paths, query results, sessions |
| Code extraction | Graphify + Roslyn + Tree-sitter | Multi-language static analysis |
| AI providers | Pluggable (Claude / OpenAI / Gemini / OSS) | Model-agnostic by design |

Status: **Phase 0 — Product Discovery.** No production code yet. This blueprint is the deliverable.

# 10 — Deployment & Infrastructure

How Atlas runs, scales, and is observed. The architecture is a set of independently deployable services around shared stores, so deployment is container-orchestrated with room to scale the expensive parts (enrichers, AI) independently of the cheap parts.

## Environments

- **Local/dev** — docker-compose bringing up Neo4j, Qdrant, OpenSearch, PostgreSQL, Redis, RabbitMQ, and the services. Small seed repos for fast iteration.
- **Staging** — production-like, used for eval regression gates and load tests before release.
- **Production** — Kubernetes (AKS or equivalent), multi-AZ, autoscaling.
- **On-prem / VPC** — the same Helm/Kustomize deploy targeting a customer cluster, for tenants requiring data residency and "no external model."
- **On-prem / small (reduced-footprint)** — same Helm/Kustomize deploy, sanctioned by [ADR 0006](./ADRs/0006-polyglot-persistence.md) for small or resource-constrained on-prem tenants: drops Qdrant, OpenSearch, and RabbitMQ/Service Bus. Semantic search runs on **pgvector** inside the existing PostgreSQL instance; keyword search falls back to Postgres full-text; ingestion events run in-process/synchronous instead of over a message bus. Neo4j stays mandatory — it's the source of truth in every topology. Chosen at deployment time, not switchable later without a migration (see [DataModel.md](./DataModel.md)).

## Topology (Kubernetes)

```
Ingress / API Gateway  ──►  stateless service pods (HPA):
    repository-svc · ingestion-svc · graph-svc · search-svc ·
    ai-gateway · feature-svc · insight-svc · user/admin-svc
                        │
            enrichers (KEDA-scaled workers): roslyn · treesitter ·
            graphify · sql · doc · package · feature-discovery
                        │
            message bus: RabbitMQ / Azure Service Bus
                        │
   stateful sets / managed services:
     Neo4j (causal cluster) · Qdrant · OpenSearch · PostgreSQL (HA) ·
     Redis · Blob (managed)
```

## Scaling strategy

- **Stateless services** scale horizontally on CPU/latency (HPA). The AI Gateway scales on concurrent conversations and provider rate limits.
- **Enrichers** scale on queue depth (KEDA) — a large onboarding backlog spins up many workers, then scales to zero. Feature-discovery (LLM-backed) is rate/cost-capped separately from deterministic enrichers.
- **Neo4j** runs as a causal cluster (one leader for writes, read replicas for traversal-heavy query load); the graph is read-dominant at serving time.
- **Qdrant / OpenSearch** shard by tenant/collection; scale read replicas for query load.
- **PostgreSQL** HA primary + replicas; it's the operational SoR, not on the hot answer path.
- **Redis** caches hot subgraphs and search/answer results to cut cost and latency.

## Cost control

Ingestion (embeddings) and AI answering are the cost centers. Controls: per-tenant embedding/LLM budgets; cheap-model routing for intent detection and re-cheap tasks, strong model only for final reasoning; aggressive caching of resolved subgraphs and answers; incremental (not full) re-index by default; and per-query cost accounting surfaced in the admin dashboard. Enrichers scaling to zero avoids idle spend.

## CI/CD

- Trunk-based with PR checks: build, unit/integration tests, container scan, and — critically — the **AI evaluation regression gate** (retrieval/prompt/ontology changes can't merge if they regress the benchmark question set).
- Progressive delivery: canary/blue-green for services; schema/graph migrations run as versioned, reversible jobs.
- IaC (Terraform) for infra; Helm/Kustomize for app deploy; the same charts target cloud and on-prem.
- Atlas indexes its own repositories (dogfooding) — the team uses Atlas to understand Atlas.

## Observability

- **Tracing** across the answer path (question → traversal → retrieval → generation) so slow/expensive answers are diagnosable end to end.
- **Product/knowledge metrics:** ingestion throughput, **indexing lag** (commit → knowledge freshness), coverage %, confidence distributions, retrieval recall/precision, answer correctness & citation coverage (from eval), refusal calibration.
- **Ops metrics:** service latency/error rates, queue depths, store health, cache hit rates.
- **Cost metrics:** tokens and USD per query, per tenant, per intent.
- **Alerting** on ingestion-lag SLO breach, eval regression, store saturation, and budget overrun.

## Reliability & DR

- **Rebuildable indices:** Neo4j is the truth; Qdrant/OpenSearch are reproducible from source + graph. Backups: PostgreSQL (SoR) and Neo4j are backed up on schedule; vector/keyword indices can be rebuilt if lost.
- **Idempotent, replayable ingestion** means recovery is re-processing, not manual repair.
- **Multi-AZ** for stateful services; documented RTO/RPO per store (tightest for PostgreSQL and Neo4j).
- **Graceful degradation:** if the vector store is down, hybrid search falls back to graph+keyword; if the AI provider is down, explorers and search still work (the platform is useful without the chat).

## Rollout of the platform itself

Deployment follows the [Roadmap](./Roadmap.md): start single-tenant on a handful of real repositories (prove ingestion + graph + feature extraction + cited Q&A), then harden multi-tenancy, permissions, incremental indexing, and CI/CD integration before offering to broader enterprise use.

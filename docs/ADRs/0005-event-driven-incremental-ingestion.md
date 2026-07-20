# ADR 0005 — Event-driven incremental ingestion

**Status:** Accepted

## Context
Repositories change constantly. A monolithic nightly batch re-index would leave knowledge stale for hours and waste compute re-processing unchanged code. The Vision requires "every commit updates Atlas" with minutes-scale freshness.

## Decision
Ingestion is **event-driven and incremental.** Git webhooks emit change events; enrichers are independent workers consuming from a message bus (RabbitMQ / Azure Service Bus). A push re-processes only the changed-file set through the affected pipeline stages, updating only touched nodes/edges and re-embedding only changed chunks. Full re-index remains available on-demand/scheduled (onboarding, extractor upgrades, drift repair).

## Alternatives considered
- **Batch-only re-index.** Rejected: stale knowledge, wasteful, doesn't scale to many repos.
- **Synchronous inline indexing on webhook.** Rejected: couples source events to heavy work; no backpressure control.

## Consequences
- (+) Minutes-scale freshness; compute proportional to change.
- (+) Enrichers scale independently (KEDA on queue depth) and fail in isolation.
- (+) Idempotent, replayable events → clean recovery and extractor re-runs.
- (−) Requires careful canonical-ID keying and stale-node handling.
- (−) Distributed pipeline is more complex to operate and observe than a batch job.

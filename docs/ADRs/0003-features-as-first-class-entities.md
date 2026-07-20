# ADR 0003 — Features as first-class entities

**Status:** Accepted

## Context
Most code-intelligence tools index files or symbols. The organization reasons in **business capabilities and features** ("Customer Onboarding", "Card Issuance") that span multiple repositories, APIs, tables, and external systems. The core problem Atlas solves is "understand what the application *does*," not "find code."

## Decision
Model **Feature** (and BusinessCapability, Workflow, BusinessRule) as first-class graph entities with explicit links down to code, APIs, database objects, and documents. A dedicated **Feature Extraction** stage in the ingestion pipeline infers features and their implementing objects, with confidence scores and human confirmation.

## Alternatives considered
- **Index files/symbols only.** Rejected: cannot answer business/architecture questions or cross-repo "which apps implement KYC?".
- **Manual feature tagging.** Rejected: doesn't scale, goes stale immediately — violates the "knowledge continuously evolves" principle.

## Consequences
- (+) Enables the differentiating question class (business, feature, cross-repo, impact).
- (+) One model powers Explorer, Q&A, impact analysis, onboarding, migration.
- (−) Feature inference is probabilistic; requires confidence scoring, human-in-the-loop confirmation, and evaluation to stay trustworthy.
- (−) The ontology (what counts as a feature vs. module) must be governed carefully.

This is the platform's central bet; the roadmap validates it on a few repos in the MVP before scaling.

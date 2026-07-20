# ADR 0004 — Pluggable, model-agnostic AI provider layer

**Status:** Accepted

## Context
LLM capability moves fast. Tying Atlas to one provider risks obsolescence and lock-in, and some tenants require "no external model" for data-sensitivity reasons. The Vision principle is explicit: the LLM is a replaceable reasoning engine, not the product.

## Decision
Introduce a thin **provider abstraction** (chat, embeddings, function-calling) behind which Claude, OpenAI, Gemini, or open-source models are configuration. Support **per-task model routing** (cheap model for intent detection, strong model for final reasoning) and a per-tenant provider policy including on-prem/self-hosted models.

## Alternatives considered
- **Single hard-wired provider.** Rejected: lock-in, obsolescence, fails data-residency needs.
- **Fully abstract every AI call generically.** Partially adopted, but we allow task-specific routing rather than a lowest-common-denominator interface.

## Consequences
- (+) Upgrading models improves fluency without destabilizing correctness (answers are graph-grounded).
- (+) Cost optimization via routing; regulatory flexibility via on-prem models.
- (−) Must normalize behavior differences (function calling, context limits) across providers.
- (−) Evaluation must run per active provider to catch behavior drift.

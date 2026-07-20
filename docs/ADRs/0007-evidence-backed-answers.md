# ADR 0007 — Evidence-backed, grounded answers

**Status:** Accepted

## Context
The platform's value collapses if users can't trust its answers. Enterprises won't gate real changes on a system that confidently hallucinates. A plausible but unsourced answer is worse than "I don't know."

## Decision
Every AI answer must be **grounded in retrieved evidence and carry citations** to source code (file/line), documents, APIs, database objects, and graph relationships. The generation prompt forbids claims not supported by provided evidence; a post-generation **validation step** checks citation coverage and strips/flags unsupported statements; answers must **prefer "insufficient evidence" over guessing.** The ontology's fact / derived / inferred distinction is reflected in answers. An **evaluation framework** with a benchmark question set gates changes to retrieval, prompts, or ontology.

## Alternatives considered
- **Free-form LLM answers without mandatory citations.** Rejected: untrustworthy, unauditable, unsafe for enterprise decisions.
- **Retrieve-then-generate without validation.** Rejected: retrieval alone doesn't guarantee the model stays grounded.

## Consequences
- (+) Auditable, trustworthy answers; the UI evidence panel makes grounding verifiable by humans.
- (+) Doubles as a security control against prompt injection (ingested content is evidence, not instructions).
- (−) Higher engineering cost: citation plumbing, validation pass, and an eval harness with regression gates.
- (−) Some answers will be "insufficient evidence" — correct behavior, but requires setting user expectations.

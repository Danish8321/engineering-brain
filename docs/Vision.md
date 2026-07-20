# 00 — Vision

## Product name

**Atlas — Enterprise Software Intelligence Platform.**

The name is deliberate: Atlas *holds up the world* and Atlas is a *book of maps*. The platform holds the whole software estate and turns it into a navigable map of how everything connects.

## Mission

Enable anyone — from a first-day developer to a solution architect — to understand any enterprise application within minutes instead of weeks.

## The problem, stated honestly

The surface complaint is "we have too many repositories to search." The real problem is deeper:

> We own millions of lines of code that nobody fully understands anymore.

This is nearly universal in organizations with long-lived software — banks, insurers, telecom, healthcare, government, fintech. After ten to twenty years:

- Original authors have left, taking undocumented context with them.
- Documentation drifted out of sync with the code long ago.
- Business logic exists *only* in code — never written down as rules.
- Features span multiple applications, so no single repo tells the whole story.
- Nobody can confidently say what depends on what.

Onboarding a new engineer takes weeks of tribal knowledge. Impact analysis before a change is guesswork. Modernization projects stall because no one can map what they're modernizing.

## The reframing that changes everything

Atlas is **not** a developer search tool and **not** a chatbot over a codebase.

> The software is not the product. **The knowledge extracted from the software is the product.**

And that knowledge is never "done" — it must be continuously extracted, connected, validated, and enriched as the code evolves. So the correct framing is not *Knowledge Base* but **Knowledge Extraction Platform**. The value compounds because every commit teaches Atlas something new, automatically.

## What "understanding" means here

A search tool finds `CreatePaymentIntentAsync()`. Atlas understands that this method *implements part of* the **Circle Payment** feature, which participates in a **Settlement** workflow, which touches the **Ledger** and fires a **Notification**, is owned by the **Treasury** team, and is documented by a specific ADR. Understanding is the graph of relationships, not the text of a file.

## Long-term goals — the questions Atlas must answer

Atlas is successful when it answers, with traceable evidence, questions like:

**Business**
- How does Customer Onboarding work?
- Which applications participate in KYC?
- Which APIs create virtual cards?

**Technical**
- Explain authentication end-to-end.
- Where is JWT validated?
- Show me the flow from Angular to SQL.

**Architecture**
- Which applications depend on Treasury?
- Which modules use Redis?

**Migration**
- Which .NET Framework applications can move to .NET 10?

**Operations**
- Which services call RabbitMQ?

**AI-assisted**
- Build a new API that follows our existing architecture and conventions.

None of these are "code search" questions. They are **organizational knowledge** questions.

## Core principles

These are settled before a line of code is written; every later decision must be consistent with them.

1. **Knowledge is never duplicated.** Everything references a single canonical knowledge object — Neo4j holds the one authoritative fact. Derived, rebuildable indices (Qdrant/pgvector embeddings, OpenSearch documents) are exempt: they're projections of the canonical fact for retrieval speed, not competing copies of truth, and are regenerated from the graph rather than edited independently.
2. **Knowledge continuously evolves.** Every commit updates Atlas. There is no manual documentation step to fall out of date.
3. **Everything is connected.** We model `Feature → Module → Service → Database → Document → API → Owner → Business Capability`, not just `Controller → Service → Repository`.
4. **AI reasons over relationships, not files.** Graph traversal happens *before* retrieval.
5. **The graph is the source of truth. The LLM is the reasoning engine.** If a better model appears tomorrow, only the pluggable AI layer changes; the knowledge layer is stable.

## Why this beats "vector DB only"

Naive RAG (git repo → embed → vector search → LLM) works until repositories get large, then degrades — because vectors do not understand dependency trees, architecture, ownership, call hierarchy, or design decisions. Atlas combines three retrieval methods so each covers the others' blind spots:

- **Graph** for structure and relationships (the architectural brain).
- **Vector** for semantic meaning ("what handles JWT?").
- **Keyword** for exact symbols (`TreasuryServiceOrchestrator`).

Hybrid retrieval, orchestrated by graph traversal, beats any single method. This is the durable differentiator — many tools offer AI chat; very few reason over a rich knowledge graph.

## Who the customer is

The customer is **the organization**, not an individual developer. The buyer feels the pain as onboarding cost, key-person risk, failed modernizations, and slow, risky change. Individual developers are users; the org is the customer.

## Success metrics

**Answer quality**
- ≥ 90% of benchmark questions answered correctly with evidence links (code, docs, APIs, DB objects, graph paths).
- Every answer carries citations; unsupported model text is treated as a defect.

**Time-to-understanding**
- New-engineer time to first productive change reduced by a target of 50%+.
- "Explain this application" produces a usable overview in under 2 minutes.

**Coverage & freshness**
- % of repositories ingested and graphed.
- Median lag between a merged commit and updated knowledge (target: minutes, not days).
- Knowledge health: % of features with linked documentation, % of docs consistent with implementation.

**Proactive value**
- Number of actionable insights surfaced without being asked (stale docs, duplicated logic, undocumented architecture changes).

## What Atlas becomes once the graph is rich

The chatbot is one interface. The same knowledge model unlocks, over time: architecture explorer, dependency explorer, impact analyzer, code navigator, automatic documentation generator, onboarding assistant, migration/modernization planner, security analysis, and technical-debt insights. All of these are cheap to add *because they share one underlying model* — which is exactly why the model, not the chat, is the product.

## Non-goals (for now)

- Not an IDE or code editor.
- Not a replacement for source control, CI, or issue tracking — it reads from them.
- Not a general-purpose internet chatbot — it answers from *your* organization first.
- Not a code-execution or deployment tool in v1.

# 06 — AI Architecture

The AI layer's job is to *reason over the knowledge graph*, not to answer from its own parameters. This document defines the retrieval-and-reasoning pipeline, the agent model, evaluation, and — most importantly — how Atlas earns trust through evidence and hallucination control.

> Design invariant: **the graph is the source of truth; the LLM is a replaceable reasoning engine.** No answer may contain a claim that isn't grounded in retrieved evidence.

## Why not plain RAG

Naive RAG — embed the question, fetch top-k chunks, stuff into the prompt — fails on large codebases because it retrieves *textually similar* fragments, not *structurally relevant* ones. It can't follow a call chain, can't cross a repository boundary via a shared event, and can't distinguish the one authoritative definition from ten similar snippets. Atlas fixes this by making **graph traversal happen before retrieval**, so retrieval is scoped by structure.

## The reasoning pipeline

```
Question
   │
1  Intent Detection        → question type (business / technical / architecture /
   │                          database / impact / operational / generative)
2  Entity Extraction       → resolve mentioned capabilities, features, apps,
   │                          classes, endpoints, tables to graph node IDs
3  Graph Traversal         → expand from those nodes: feature subgraph,
   │                          dependency paths, workflow steps, impact set
4  Hybrid Retrieval        → vector + keyword, SCOPED to the traversal result
   │                          (fetch code/docs/APIs/DB objects for those nodes)
5  Context Assembly        → rank & pack evidence with provenance tags;
   │                          fit to token budget; drop low-value duplicates
6  Reasoning / Generation  → LLM answers, constrained to assembled evidence
7  Evidence Validation     → check each claim maps to a citation; flag/strip
   │                          unsupported statements
8  Cited Answer            → stream answer + evidence panel (code, docs,
                              graph paths, sequence diagram)
```

Steps 1–3 are what make Atlas better than a chunk retriever. Step 7 is what makes it trustworthy.

### 1. Intent detection
Classify the question to choose a retrieval strategy and answer template. Business questions favor the Feature/Workflow layer; impact questions favor dependency traversal; database questions favor table/proc subgraphs. A small, fast model (or the main model with a tight prompt) does this.

### 2. Entity extraction / grounding
Map natural-language mentions to canonical graph nodes using the glossary, alias sets, keyword search, and embedding match. "auth", "login", "sign-in" → the `User Login` feature node. Unresolved mentions are surfaced ("did you mean…") rather than guessed.

### 3. Graph traversal (the differentiator)
From the grounded nodes, run typed traversals appropriate to the intent:
- **Explain feature** → feature subgraph (implemented-by, participates-in, explained-by, owned-by).
- **Show flow X→Y** → ordered workflow steps between the endpoints.
- **Impact of change** → reverse-dependency closure from the target (who `CALLS`/`DEPENDS_ON`/`PERSISTS_TO` it).
- **Which apps do Z** → capability→feature→application spans.
Traversal depth is bounded and cost-aware.

### 4. Hybrid retrieval, scoped by the graph
For the nodes the traversal returned, fetch supporting evidence: code snippets (from blob/source), doc chunks (vector), exact symbol matches (keyword). Because retrieval is scoped to graph-selected nodes, precision is far higher than global top-k. Fusion ranking (see below) orders the evidence.

### 5. Context assembly
Pack the highest-value evidence into the prompt within budget: prefer authoritative definitions over usages, deduplicate, and always keep the graph path (so the model can narrate structure). Every item carries a provenance tag the model is instructed to cite.

### 6. Generation
The LLM writes the answer under a system prompt that enforces: answer only from provided evidence; cite every claim; separate fact from inference; say "not enough evidence" when the context doesn't support an answer. Answers stream token-by-token.

### 7. Evidence validation
A post-step checks that claims are supported: citation coverage, and (for high-stakes intents) a verification pass that re-checks key assertions against the evidence. Unsupported sentences are removed or flagged. This is the primary hallucination control.

## Hybrid search fusion

Three retrievers, one ranked list:

- **Graph** contributes *structurally selected* candidates (highest trust for relationships).
- **Vector** (Qdrant) contributes *semantic* matches for meaning-based questions.
- **Keyword** (OpenSearch) contributes *exact* matches for identifiers.

Fusion uses Reciprocal Rank Fusion (or a learned reranker later), with weights tuned per intent (impact questions weight graph heavily; "what handles X" weights vector; exact-symbol lookups weight keyword). The fused set feeds context assembly.

## Multi-agent model (phased)

v1 is a single orchestrated pipeline (Phases 1–3 per Roadmap.md). The table below is **Phase 5** scope — specialized agents land only once the graph and single-pipeline reasoning are mature; nothing in it is MVP or early-implementation scope:

| Agent | Knows | Typical questions | Phase |
|-------|-------|-------------------|-------|
| Repository Agent | code structure | "Explain PaymentService" | 5 |
| Architecture Agent | dependencies, layers | "What depends on Treasury?" | 5 |
| Database Agent | schema, procs | "Which procs modify balance?" | 5 |
| Documentation Agent | docs, ADRs, PRDs | "What was decided about auth?" | 5 |
| Business Agent | features, capabilities | "How does refund work?" | 5 |
| Migration Agent | frameworks, versions | "What can move to .NET 10?" | 5 |
| Security Agent | vulns, auth flows | "Where are known CVEs used?" | 5 |
| Review Agent | conventions, standards | "Does this follow our patterns?" | 5 |

An **orchestrator** routes a question to the relevant agent(s), merges their evidence-backed findings, and produces one cited answer. Agents share the same retrieval primitives and graph; they differ in traversal strategy and prompt.

## Generative tasks (write, not just read)

Beyond Q&A, the AI layer supports architecture-aware generation: "add a new Circle API following our pattern." Here graph traversal supplies the *existing* pattern (the Services/Repositories/Controllers/DTOs/Tests shape for similar features), and the model generates code consistent with it. The same grounding discipline applies — the pattern is retrieved, not imagined.

## Prompt construction

Layered prompt: (a) system rules (grounding, citation, fact/inference separation, refusal-on-insufficient-evidence); (b) organizational context (coding standards, naming, glossary, conventions — retrieved, not hard-coded); (c) assembled evidence with provenance; (d) the user question and intent. Organizational context is what makes Atlas answer "from your company, not the internet."

## Evaluation framework

Trust requires measurement. Atlas maintains:

- **A benchmark question set** (the Vision success questions, expanded per tenant) with graded expected answers and required evidence.
- **Automated eval** on every change to prompts, retrieval, or ontology: correctness, citation coverage, groundedness (claims supported by evidence), and refusal calibration (does it say "I don't know" when it should?).
- **Retrieval metrics**: recall of the correct nodes into context, precision of the evidence set.
- **Regression gates**: retrieval/prompt changes can't ship if they regress the benchmark.
- **Cost & latency** tracked per query and per intent.

## Hallucination mitigation (summary of the whole strategy)

1. Ground everything in retrieved evidence; forbid unsupported claims by prompt.
2. Scope retrieval by graph traversal so the *right* evidence is present.
3. Separate fact / derived / inferred in the ontology and reflect it in answers.
4. Validate claims against evidence post-generation; strip or flag the unsupported.
5. Prefer "insufficient evidence" over guessing; measure refusal calibration.
6. Always show the evidence panel so humans can verify — the UI makes the grounding auditable.

## Feedback loop

Every answer can be rated; every inferred feature/link can be confirmed or corrected in the UI. Confirmations raise confidence and correct groupings in the graph; corrections become eval cases. Over time the graph gets truer and the benchmark gets harder — the platform compounds.

## Model-agnostic provider layer

A thin provider abstraction wraps Claude / OpenAI / Gemini / OSS models behind one interface (chat, embeddings, function-calling). Model choice is configuration; per-task routing is allowed (cheap model for intent detection, strong model for final reasoning). Because reasoning is grounded in the graph, upgrading the model improves fluency without destabilizing correctness — exactly the property the Vision demands.

# 03 — Knowledge Ontology

This is arguably the most important deliverable in the blueprint. The Domain Model says *what entities exist*; the ontology defines *what they mean*, how the semantic (business) layer maps onto the technical (code) layer, and the rules by which Atlas reasons over both. Everything the AI can and cannot answer is ultimately bounded by this ontology.

## Why the ontology matters more than the schema

A graph schema is just node and edge types. An ontology adds **meaning and rules**: what counts as a Feature, how a Feature is distinguished from a Module, when two flows are the "same" Workflow, and how confident Atlas may be about an inferred link. Without this, feature extraction produces noise and the AI produces confident nonsense. With it, Atlas can explain *why* it grouped code into a feature and defend the grouping with evidence.

## The four semantic layers

Atlas reasons across four layers, top (business) to bottom (physical). The magic is the **vertical links** between them.

```
Layer 1  BUSINESS      Business Capability → Feature → Business Rule
                              │  (realized by / implemented by)
Layer 2  BEHAVIORAL     Workflow → Step
                              │  (executed by)
Layer 3  LOGICAL        Module → Service → API → Component → Event
                              │  (backed by)
Layer 4  PHYSICAL       Class/Method → Table/Proc → Queue → Package → Config
```

Most tools live entirely in Layer 4 (and maybe 3). Atlas's differentiation is Layers 1–2 and, above all, the **links down to 3–4** so every business statement is backed by physical evidence.

**Layer is derived, not stored.** No node or edge carries a `layer` property (see [DomainModel.md](./DomainModel.md)'s Provenance/Tenancy sub-models — layer isn't among them). Layer membership is a fixed lookup from node label: `BusinessCapability/Feature/BusinessRule` → Business, `Workflow/Step` → Behavioral, `Module/Service/Endpoint/Component/Event` → Logical, `Class/Method/Table/Procedure/Queue/Package/Config` → Physical. A query that wants "everything in Layer 2" filters on that label set, not on a stored field — one canonical mapping, not duplicated state that could drift from it.

## Core concept definitions

### Business Capability
The highest-level unit of *what the organization does*, independent of implementation. Examples: Identity, Payments, Treasury, Billing, Reporting, Notification. Stable over years; rarely changes even as code is rewritten. A capability is `REALIZED_BY` one or more Features.

**Test:** if you renamed every class and rewrote the service, would this concept survive? If yes, it's a capability.

### Feature
A cohesive, nameable unit of business functionality that delivers value and can be reasoned about as a whole. Examples: "User Login", "Card Issuance", "Refund Processing", "KYC Verification". A Feature:
- belongs to exactly one `BusinessCapability`;
- may `SPAN` multiple Applications/repositories;
- is `IMPLEMENTED_BY` a set of code, API, data, and messaging objects;
- may `PARTICIPATE_IN` one or more Workflows;
- carries an inferred description, an owner, and a confidence score.

**Feature vs. Module:** a Module is a *code organization* unit (Layer 3); a Feature is a *business* unit (Layer 1). One Feature may be implemented across several Modules; one Module may contribute to several Features. They are linked, never conflated.

### Workflow
An ordered, end-to-end path of execution that accomplishes something observable, expressed as a sequence of steps across systems. Example — Login: `Angular → Keycloak → JWT issue → .NET middleware → Authorization policy → Identity DB → Audit log`. A Workflow:
- is an ordered list of `Step`s, each bound to a Layer-3/4 object (an Endpoint, Service, ExternalSystem, Queue…);
- can be rendered directly as a sequence diagram;
- is how Atlas answers "show me the flow from X to Y".

**Feature vs. Workflow:** a Feature is *what*; a Workflow is *how it runs, in order*. "Card Issuance" (Feature) may contain the "Create Card" and "Activate Card" Workflows.

### Business Rule
A constraint or decision encoded in the software. Example: "A refund cannot exceed the original captured amount." A rule is `ENFORCED_BY` one or more Methods/StoredProcedures and `BELONGS_TO` a Feature. Rules are high-value because they are usually undocumented and live only in code — extracting them is a headline capability. Duplicate rules across repos are a headline *insight*.

### Module / Service / API / Component (logical layer)
Standard technical building blocks, defined structurally: a **Module** groups related code; a **Service** encapsulates a use-case/application-service; an **API/Endpoint** is an externally reachable operation; a **Component** is a role a concrete class fulfills (controller, repository, middleware, handler) — not its own graph label. "Component" is vocabulary for talking about this role; the actual node is whichever concrete DomainModel.md type plays it: `Controller`, `RepositoryComponent`, or plain `Class` for middleware/handlers with no dedicated label.

### Physical objects
Classes, methods, tables, columns, procedures, queues, events, packages, configs — the deterministically parseable substrate. These are Atlas's *ground truth*; everything above is inference anchored to them.

## The mapping rules (how layers connect)

This is the heart of the ontology — the rules the ingestion pipeline and AI use to build and traverse vertical links.

**Feature → Code (Layer 1 → 4).** A Feature is `IMPLEMENTED_BY` a code object when evidence links them: naming signals (`Payment*`, `*Refund*`), directory/namespace grouping, call-graph cohesion (objects that call each other and share data), route grouping (`/payments/*`), and documentation mentions. Each link gets a confidence score; low-confidence links are proposals awaiting confirmation.

**API → Workflow (Layer 3 → 2).** An Endpoint becomes a Workflow `Step` when call-graph and event-flow analysis show it participates in an ordered path (e.g., endpoint publishes an event that another service subscribes to → next step).

**Document → Code/Feature (Layer 4/1).** A Document `EXPLAINS` an object when it references the object by name, path, or route, or when embedding similarity plus a confirmed name match crosses threshold. ADRs `DECIDE` architecture/package/module choices when they name them.

**Application communication.** Two Applications are linked when one calls the other's Endpoint, publishes an Event the other consumes, shares a Database/Table, or depends on a shared library. These edges build the cross-repository map.

**Capability → Application.** A Capability `SPANS` an Application when any Feature realizing it is implemented there. This is what lets Atlas answer "which applications participate in KYC?".

## Confidence and provenance semantics

The ontology distinguishes three epistemic classes, and the AI layer must respect them:

1. **Fact** — deterministically parsed (a method calls another; a table has a column). Confidence 1.0. Stated plainly.
2. **Derived** — computed from facts by defined rules (a Workflow assembled from a call graph). High confidence; explainable by replaying the rule.
3. **Inferred** — LLM-proposed groupings (this cluster of code is the "Refund" Feature). Confidence < 1.0; presented as "Atlas believes…" and improvable by feedback.

Answers must visibly separate these. "JWT is validated in `JwtValidationMiddleware.Invoke()` (fact)" vs. "these five objects appear to implement Refund Processing (inferred, 0.82)".

## Ontology governance

- The ontology is versioned (it evolves; migrations are tracked as ADRs).
- New node/edge types require an ADR — the ontology is not extended casually.
- A **glossary** of canonical capability/feature names with aliases is maintained per organization; it seeds feature naming and deduplication.
- Human confirmation of inferred features feeds back to raise confidence and correct groupings (see AIArchitecture feedback loop).

## Why this unlocks everything else

Once the ontology holds — features linked to code, workflows to APIs, docs to features, rules to methods, apps to apps — the same graph answers business, technical, architecture, database, impact, and operational questions without bespoke logic per question type. New capabilities (impact analysis, drift detection, onboarding guides, migration planning) become *queries and traversals* over one model rather than new subsystems. The ontology is the leverage.

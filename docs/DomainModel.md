# 02 — Domain Model

This is the entity–relationship backbone of Atlas. Get this right and everything downstream (graph schema, ingestion, AI reasoning) follows. Spend real time here — the ontology in the next document builds directly on it.

## Modeling philosophy

- **Knowledge Objects, not files.** We do not index files; we index *things the organization cares about* and connect them.
- **Single canonical identity.** Every object has one stable ID. The same class referenced from ten places is one node, not ten.
- **Relationships carry meaning.** Edges are typed and directional (`CALLS`, `IMPLEMENTS`, `DEPENDS_ON`), never generic "related to".
- **Provenance on everything.** Every object and edge records where it came from (repo, commit, file, line, extractor, confidence) so answers can cite evidence.

## Entity hierarchy (containment spine)

```
Organization
  └── Application
        └── Repository
              └── Branch
                    └── Commit
                          └── Knowledge Objects (below)
```

`Application` is a logical product (e.g., "Payments") and may map to one *or several* repositories. This separation is essential — features and workflows cross repository boundaries, and the org reasons in applications, not repos.

## Knowledge Object catalog

Grouped by dimension. Each is a node type in the graph.

**Code dimension**
- `Namespace / Package (code)`
- `Class`
- `Interface`
- `Method`
- `Property / Field`
- `Enum`
- `DTO / Model`
- `Configuration` (appsettings, env, feature flags)
- `UIComponent` (Angular/React/etc. component — template, bindings, no Roslyn-style method set)

**API dimension**
- `Controller`
- `Endpoint / API` (route, verb, request/response shape)
- `ApiContract` (OpenAPI/Swagger operation)

**Service / architecture dimension**
- `Service` (application service / use-case)
- `RepositoryComponent` (data-access repository — named to avoid clash with the Git `Repository`)
- `Module`
- `Layer`
- `ArchitectureStyle`

**Data dimension**
- `Database`
- `Table`
- `Column`
- `ForeignKey`
- `StoredProcedure`
- `View`
- `Migration / Script`

**Messaging / integration dimension**
- `Queue / Topic`
- `Event / Message`
- `ExternalSystem` (Circle, Keycloak, payment rails, third-party APIs)
- `Integration`

**Dependency dimension**
- `Package (NuGet/npm)` with `PackageVersion`
- `Vulnerability`

**Business / semantic dimension (the differentiator)**
- `BusinessCapability` (top-level, e.g., "Payments", "Identity")
- `Feature` (e.g., "Card Issuance")
- `Workflow` (an ordered end-to-end flow)
- `BusinessRule`

**Documentation & decision dimension**
- `Document` (README, wiki, Markdown, meeting notes)
- `ADR` (architecture decision record)
- `PRD` (product requirements)
- `RFC`
- `Diagram`

**People & process dimension**
- `Team`
- `Developer / Owner`
- `Release`
- `Issue`
- `PullRequest`

## Relationship catalog

Edges are typed and directional. Representative set (extensible):

**Containment**
- `Organization -[:OWNS]-> Application`
- `Application -[:HAS_REPOSITORY]-> Repository`
- `Repository -[:HAS_BRANCH]-> Branch -[:HAS_COMMIT]-> Commit`
- `Application -[:CONTAINS]-> Feature`
- `Feature -[:CONTAINS]-> Module`
- `Class -[:DECLARES]-> Method`

**Code behavior**
- `Method -[:CALLS]-> Method`
- `Class -[:IMPLEMENTS]-> Interface`
- `Class -[:DEPENDS_ON]-> Class`
- `Namespace -[:IMPORTS]-> Namespace`
- `Controller -[:EXPOSES]-> Endpoint`
- `Service -[:USES]-> RepositoryComponent`

**Data**
- `RepositoryComponent -[:READS/WRITES]-> Table`
- `Table -[:HAS_COLUMN]-> Column`
- `Table -[:REFERENCES]-> Table` (FK)
- `StoredProcedure -[:MODIFIES]-> Table`
- `Endpoint -[:PERSISTS_TO]-> Table`

**Messaging**
- `Service -[:PUBLISHES]-> Event`
- `Service -[:SUBSCRIBES_TO]-> Event`
- `Service -[:CALLS_EXTERNAL]-> ExternalSystem`

**Business linkage (the payoff)**
- `BusinessCapability -[:REALIZED_BY]-> Feature`
- `Feature -[:IMPLEMENTED_BY]-> Class | Endpoint | Table | StoredProcedure`
- `Feature -[:PARTICIPATES_IN]-> Workflow`
- `Workflow -[:STEP]-> (ordered) Endpoint | Service | ExternalSystem`
- `BusinessRule -[:ENFORCED_BY]-> Method | StoredProcedure`
- `Feature -[:SPANS]-> Application` (cross-repo)

**Documentation**
- `Document -[:EXPLAINS]-> Feature | Class | Endpoint | Workflow`
- `ADR -[:DECIDES]-> ArchitectureStyle | Package | Module`
- `Document -[:REFERENCES]-> Document`

**Dependency**
- `Application -[:USES_PACKAGE]-> PackageVersion`
- `PackageVersion -[:HAS_VULNERABILITY]-> Vulnerability`
- `PackageVersion -[:UPGRADES_TO]-> PackageVersion`

**People & process**
- `Team -[:OWNS]-> Application | Feature`
- `Developer -[:AUTHORED]-> Commit`
- `PullRequest -[:MODIFIES]-> Class | Endpoint`
- `Release -[:INCLUDES]-> Commit`

## Provenance sub-model (attached to every node and edge)

Every object and relationship records:

- `sourceRepo`, `sourceCommit`, `sourceFile`, `startLine`/`endLine`
- `extractor` (Roslyn | TreeSitter | Graphify | LLM-inference | manual)
- `confidence` (0–1; deterministic extractors = 1.0, LLM-inferred features < 1.0)
- `firstSeen`, `lastConfirmed` timestamps (for freshness and drift detection)

This is what makes every answer citable and lets Atlas distinguish *fact* (deterministically parsed) from *inference* (LLM-suggested feature grouping) — critical for trust.

## Tenancy sub-model (attached to every node and edge)

Every object and relationship also carries `tenantId` (mandatory, non-nullable) — the partition key enforcing isolation at query time. Distinct from the provenance sub-model above: provenance answers "where did this fact come from," tenancy answers "who does this fact belong to." Storage-layer mechanics (indexing, per-tenant instance vs. shared-store partitioning) are owned by [DataModel.md](./DataModel.md) and [Security.md](./Security.md); this model just fixes that the field exists on every entity and relationship, not only in storage.

**`Tenant` is deliberately not a knowledge-graph entity.** It has no Neo4j node and no outgoing relationships (no `Tenant -[:OWNS]-> Application`). Tenant identity, name, settings, and residency are operational/billing data — they live solely in PostgreSQL's `tenant` table (see [DataModel.md](./DataModel.md)) and reach the graph only as the `tenantId` scalar filter above.

## Worked example — the "User Login" feature as a graph

```
BusinessCapability: Identity
   REALIZED_BY
Feature: User Login  ──SPANS──> [CLM-Angular, Identity-API]
   IMPLEMENTED_BY
   ├── Endpoint:  POST /auth/login        (Identity-API)
   ├── Class:     AuthController           (Identity-API)
   ├── Class:     KeycloakTokenService     (Identity-API)
   ├── Class:     JwtValidationMiddleware  (Identity-API)
   ├── Table:     Users, AuditLog          (Identity DB)
   └── UIComponent: login.component.ts     (CLM-Angular)
   PARTICIPATES_IN
Workflow: Login Flow
   Angular → Keycloak → JWT issue → .NET middleware validate → Authorization policy → Identity DB → Audit log

Document: adr-0007-auth.md, identity-readme.md  ──EXPLAINS──> Feature: User Login
Team: Identity                                  ──OWNS──────> Feature: User Login
```

One question — "How does authentication work?" — is answered by traversing this subgraph and letting the LLM narrate it *with citations to each node's source*. That is the entire product thesis in one picture.

## Identity & deduplication rules

- Code objects keyed by fully-qualified name + repository + (stable) symbol signature.
- Features/workflows keyed by canonical name within a `BusinessCapability`, with alias sets (so "Login", "Sign-in", "User Login" resolve to one node).
- Cross-repo merge: identical external systems, packages, and shared libraries resolve to single nodes referenced by many applications.
- Deterministic objects never merge with inferred ones without confirmation; conflicts are flagged for review, not silently resolved.

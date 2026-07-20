# 08 — API Contracts

Everything the UI can do is available as an API — the Angular dashboard is just the first consumer. APIs are grouped by bounded context. Shapes below are illustrative contracts, not final OpenAPI; every response that makes a claim carries **evidence** with provenance.

## Conventions

- Base: `/api/v1`. JSON. Auth: OAuth2/OIDC bearer token (see [Security.md](./Security.md)).
- Every request is tenant-scoped by the token; `tenantId` is never trusted from the body.
- List endpoints are paginated (`?page`, `?pageSize`, `?cursor`) and filterable.
- Long-running work (ingestion, full re-index) returns a `jobId`; progress via polling or WebSocket.
- AI answers stream over WebSocket/SSE; a non-streaming variant exists for automation.

## Standard evidence envelope

Any answer or knowledge response can embed evidence:
```json
{
  "evidence": [
    {
      "nodeId": "csharp:Identity-API:JwtValidationMiddleware.Invoke",
      "kind": "Method",
      "sourceRepo": "Identity-API",
      "sourceFile": "src/Auth/JwtValidationMiddleware.cs",
      "startLine": 42, "endLine": 78,
      "commit": "a1b2c3d",
      "confidence": 1.0,
      "epistemic": "fact",
      "url": "https://git.example.com/Identity-API/blob/a1b2c3d/src/Auth/JwtValidationMiddleware.cs#L42"
    }
  ]
}
```

## Repository & Connector API
```
POST   /connectors                      register a source (GitHub/GitLab/…)
GET    /connectors
POST   /applications                    define a logical application
GET    /applications
POST   /applications/{id}/repositories  attach a repo
GET    /repositories/{id}
POST   /repositories/{id}/index         trigger full re-index → {jobId}
GET    /repositories/{id}/index-state   last commit indexed, lag, status
POST   /webhooks/{provider}             receive push/merge events (incremental)
```

## Ingestion / Jobs API
```
GET    /jobs/{jobId}                     status, stats, errors
GET    /jobs?repoId=&status=             list jobs
WS     /jobs/{jobId}/stream              live progress
```

## Graph API
```
GET    /graph/nodes/{id}                          node + provenance
GET    /graph/nodes/{id}/neighbors?rel=&depth=    typed traversal
POST   /graph/traverse                            structured traversal query
POST   /graph/impact                              reverse-dependency closure
       body: { targetId, relTypes[], maxDepth }   → affected nodes + paths
GET    /graph/path?from=&to=                       shortest/annotated path
POST   /graph/query                               constrained Cypher (guarded)
```

## Search API
```
POST   /search
       body: { query, mode: hybrid|vector|keyword|graph, filters, topK }
       → ranked results, each resolvable to a graph node + evidence
GET    /search/symbols?q=                exact identifier lookup
```

## AI / Q&A API
```
POST   /ai/ask                           non-streaming answer + evidence
WS     /ai/ask/stream                    streaming answer + evidence panel
       body: { question, scope?: {applicationId|repoId|featureId},
               intentHint?, includeDiagram?: bool }
POST   /ai/generate                      architecture-aware code generation
       body: { instruction, targetApplicationId, patternFeatureId? }
POST   /ai/explain                       explain a node (class/feature/workflow)
POST   /ai/feedback                      rate an answer / confirm-correct a link
GET    /ai/providers                     configured models (admin)
```

Answer response (non-streaming):
```json
{
  "question": "How does authentication work?",
  "intent": "technical.explain",
  "answer": "Authentication is handled by ... [1]. The JWT is validated in ... [2].",
  "citations": [ { "marker": "[1]", "nodeId": "...", "epistemic": "fact" } ],
  "graphPath": [ "Feature:User Login", "IMPLEMENTED_BY", "Method:...Invoke" ],
  "sequenceDiagram": "sequenceDiagram\n  Angular->>Keycloak: ...",
  "evidence": [ /* envelope */ ],
  "cost": { "tokens": 5120, "usd": 0.031 }, "latencyMs": 2400
}
```

## Application & Feature Explorer API
```
GET /applications/{id}/overview     features, architecture, modules, APIs,
                                    database, external systems, queues,
                                    packages, dependencies, owners, risks
GET /applications/{id}/dependencies inbound/outbound app dependencies
GET /features?q=                    search features
GET /features/{id}                  description, spans[], implementedBy[],
                                    workflows[], docs[], relatedFeatures[]
GET /features/{id}/sequence         generated sequence diagram
GET /workflows/{id}                 ordered steps + diagram
GET /capabilities                   business capabilities + realizing features
```

## Packages API
```
GET /packages?application=          packages in use + versions
GET /packages/{name}                usage across apps, why installed,
                                    vulnerabilities, upgrade guidance
GET /packages/{name}/vulnerabilities
```

## Insights API (proactive intelligence)
```
GET  /insights?type=&severity=      stale docs, duplicated rules, drift,
                                    orphan docs, missing tests
POST /insights/{id}/resolve         mark handled / dismiss
```

## Admin API
```
GET/POST /tenants                   tenant management
GET/POST /users, /roles             identity & RBAC
GET/POST /permissions               repo/object-level access
GET/POST /ai-config                 provider, model routing, budgets
GET      /health, /metrics          liveness, ingestion lag, retrieval quality
```

## Internal service contracts (event bus)

Services communicate asynchronously via typed events, in addition to the sync APIs above:
```
RepositoryCloned      { tenantId, repoId, commit }
RepositoryChanged     { tenantId, repoId, changedFiles[], commit }
KnowledgeExtracted    { tenantId, repoId, nodeIds[], stage }
FeatureProposed       { tenantId, featureId, confidence }
IndexBuilt            { tenantId, repoId, indices[] }
InsightRaised         { tenantId, insightId, type, severity }
```
Events are idempotent (keyed by `tenantId + canonicalId + commit`) and replayable, per the ingestion reliability rules.

## Versioning & stability

The **knowledge model and API are the stable contract**; the AI provider behind `/ai/*` can change without breaking consumers. Breaking API changes go through `/api/v2` with a deprecation window; the event schema is versioned per message type.

# 09 — Security & Governance

Atlas concentrates an organization's entire software knowledge in one place — which makes it both extremely valuable and a high-value target. Security is not a late add-on; tenancy, access control, and auditability are designed in from the start (even if the MVP runs single-tenant).

## Threat model (what we defend against)

- **Over-broad knowledge exposure.** A user asking a question must not receive evidence from repositories or objects they aren't allowed to see. Atlas must never become a bypass around source-system permissions.
- **Tenant leakage.** In multi-tenant deployments, no query, embedding, or cache entry may cross tenant boundaries.
- **Credential compromise.** Connector credentials (Git tokens, DB read creds) are high value; leakage exposes source.
- **Prompt injection via ingested content.** Malicious text in a repo/doc could try to manipulate the LLM. Answers are grounded and evidence-validated, and ingested content is treated as data, never as instructions.
- **Data exfiltration via the AI provider.** If using an external model, code/knowledge must not leak beyond policy; on-prem/VPC options exist for sensitive tenants.
- **Audit gaps.** Every answer and access must be traceable for compliance.

## Authentication

- OAuth2 / OIDC; integrate with the org IdP (Keycloak / Entra ID / Okta). SSO first-class.
- Service-to-service auth via short-lived tokens / mTLS inside the cluster.
- No long-lived static secrets in services; connector credentials live in a secret store (Azure Key Vault / Vault), referenced by id.

## Authorization (the hard part)

Atlas mirrors and never exceeds source-system access.

- **RBAC** for platform roles (admin, architect, engineer, viewer).
- **Repository-level ACLs** synced from the Git provider — a user sees a repo in Atlas only if they can see it upstream.
- **Object-level filtering.** Because knowledge is a graph, authorization is enforced at *retrieval and traversal time*: graph queries, vector hits, and keyword hits are filtered by the caller's allowed repository/object set **before** anything reaches the LLM or the response. Evidence the user can't see is never assembled into context.
- **Feature/workflow visibility** is derived: a cross-repo feature is shown only with the slices the user may see; restricted slices are marked "restricted", not silently included.
- **Answer-time re-check.** Even cached answers are re-authorized against the current user's permissions before return.
- **`/graph/query` (guarded Cypher passthrough)** carries a distinct risk surface from the structured graph/search endpoints above and gets its own guardrails: a clause allowlist (read-only — `MATCH`/`WHERE`/`RETURN`/`WITH`/`ORDER BY`/`LIMIT`; no `CREATE`/`DELETE`/`MERGE`/`SET`/`CALL {apoc/admin procs}`), server-side `tenantId` injection into every query the caller cannot override or omit, a max traversal depth, a result-row cap, and a query timeout. Same object-level filtering as `/graph/traverse` still applies on top.

This "authorize the evidence, not just the endpoint" rule is the central security invariant.

## Multi-tenancy

- `tenantId` is mandatory on every node, edge, vector payload, search doc, Postgres row, and cache key; applied as a mandatory filter on every read (defense in depth beyond app logic).
- Isolation strength is deployment-selectable:
  - **Shared stores, partitioned** (cost-efficient) — logical isolation via tenant filters + row/label security.
  - **Dedicated graph/index instances per tenant** (strong isolation) — for regulated customers.
- Cross-tenant queries are structurally impossible in the tenant-scoped API — there is no endpoint that accepts a tenant override.
- **Platform-admin tier.** `GET/POST /tenants` and other cross-tenant Admin API endpoints (APIContracts.md) are, by definition, exempt from the tenant-scoped rule above — they're gated by a separate `platform-admin` role (distinct from the per-tenant RBAC roles), held only by Atlas operators, never by tenant users. Every platform-admin action is fully audited (`audit_log`); no tenant-scoped role can reach these endpoints regardless of permissions.

## Data protection

- **In transit:** TLS everywhere (external and internal).
- **At rest:** encrypted volumes for Neo4j, Qdrant, OpenSearch, Postgres, Blob; envelope encryption for secrets.
- **Data residency:** configurable region pinning; on-prem/VPC deployment supported so code never leaves the tenant boundary.
- **Minimization:** Atlas stores what it needs to reason; raw source retention is configurable and can be pointer-only (fetch on demand) for the most sensitive tenants.
- **Right to delete / offboarding:** removing a repo/tenant purges its nodes, embeddings, index entries, blobs, and caches (rebuildable design makes this clean).

## AI-specific governance

- **Grounding as a safety control.** The prompt forbids acting on instructions found in ingested content; retrieved documents are framed as evidence to cite, not commands to follow. This is the primary defense against prompt injection.
- **Provider policy.** Per-tenant choice of AI provider and a "no external model" mode for sensitive data; provider calls are logged with token/cost accounting.
- **PII/secret scanning.** Ingestion scans for secrets/keys and PII; detected secrets are flagged (and surfaced as insights) rather than embedded/echoed.
- **No silent code execution.** v1 does not execute or deploy code; generative output is a suggestion for human review.

## Auditability

Every security-relevant action is written to `audit_log`: who asked what, which evidence was returned, which nodes were accessed, admin/config changes, connector changes, and permission changes. AI interactions are separately logged (`qa_interaction`) with question, intent, citations, cost, and rating. Logs are tamper-evident and exportable for compliance (SOC 2 / ISO 27001-style controls).

## Governance & ontology integrity

- Changes to the knowledge ontology (new node/edge types) require an ADR and admin approval — the meaning of the graph is governed, not ad hoc.
- Human confirmation of inferred features/links is itself audited (who confirmed what), so trust in the graph is accountable.
- Insight suppression/dismissal is tracked to prevent silently hiding risks.

## Secure SDLC for Atlas itself

- Dependency scanning (Atlas eats its own dog food — package intelligence on its own repos).
- Least-privilege connector scopes (read-only source access by default).
- Secrets never logged; evidence URLs respect upstream auth.
- Regular review of retrieval-time authorization (the highest-risk code path).

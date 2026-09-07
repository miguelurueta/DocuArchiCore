# jira-scrum-392 Specification

## Purpose
TBD - created by archiving change scrum-392-lista-contexto-global-radicado. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-392.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-392

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Canonical document context endpoint
The system MUST expose authenticated `GET /api/gestor-documental/radicados/{radicado}/contexto-documental` and return `AppResponses<ContextoDocumentalRadicadoDto>` in camelCase with `message=OK`, `meta.status=ok`, the real `requestId`, `responseVersion=1.0`, and an empty errors array on success.

#### Scenario: Valid canonical context
- **WHEN** an authorized caller supplies a non-empty radicado and a valid explicit `resolutionSource`
- **THEN** the endpoint returns exactly one canonical context with `sourceModule=CONSULTA`, `codigoImpl=consulta`, and `documentRelationScope=documentsOnly`

#### Scenario: Invalid request or authentication
- **WHEN** authentication is absent or the parameter combination is invalid
- **THEN** the API returns 401 or 400 respectively using the catalogued and sanitized error envelope

### Requirement: Explicit and exclusive resolution source
The system MUST require `resolutionSource=RADICACION|WORKFLOW`, invoke only the selected resolver, and MUST NOT infer, cascade, or fall back between sources.

#### Scenario: Radicacion resolution
- **WHEN** `resolutionSource=RADICACION` and zero, one equivalent, or multiple different contexts are found
- **THEN** the system returns 404, 200, or 409 respectively without selecting an arbitrary row or restricting the lookup to the caller's active state

#### Scenario: Workflow resolution
- **WHEN** `resolutionSource=WORKFLOW` is selected
- **THEN** positive route/task identifiers and `defaulaliaswf` are required, `tipo` is rejected, the dynamic table name comes only from a trusted catalog and strict allowlist, and route/task/radicado mismatches return 409

### Requirement: Radicacion type is a filter
For Radicación, `tipo` MUST be normalized to trim/lowercase and treated only as a filter over the persisted value.

#### Scenario: Omitted or mismatching type
- **WHEN** `tipo` is omitted with distinct incoming/outgoing contexts, invalid/empty, or valid but not matching
- **THEN** the system returns 409, 400, or 404 respectively without revealing that the radicado exists under another type

### Requirement: CONSULTA is read-only and fail-closed
The system MUST centralize `CONSULTA -> consulta`, calculate configured viewer permissions with precedence `override > active profile > implementation default > deny`, and then intersect the result with `{pdf.view,pdf.zoom}`.

#### Scenario: Elevated configured permission
- **WHEN** a profile or override enables download, print, rotate, sign, a mutation, or a future permission
- **THEN** CONSULTA keeps that permission false after the maximum allowlist is applied

#### Scenario: Missing configuration
- **WHEN** the `consulta` implementation is absent or inactive
- **THEN** access fails closed and no client-supplied module or implementation can bypass the denial

### Requirement: Every sensitive boundary reauthorizes
Listing, visualization, and every persistent mutation MUST independently validate authenticated identity, canonical context, resource membership, and the specific backend capability; PDF permissions MUST NOT authorize writes.

#### Scenario: Client parameter tampering
- **WHEN** a caller changes sourceModule, codigoImpl, cabinet, route, task, radicado, or document identifiers
- **THEN** the server recomputes trusted values and rejects cross-context access without leaking resource existence

#### Scenario: CONSULTA document access
- **WHEN** an authorized CONSULTA caller lists or views a belonging document
- **THEN** listing exposes no mutable actions and visualization emits the existing user-bound expiring URL only after `pdf.view` succeeds

### Requirement: Governed MySQL 5.1 persistence
Repository changes MUST use `DapperCrudEngine` plus `QueryOptions`, parameterized projections without `SELECT *`, and the approved idempotent MySQL 5.1 script; no new tables are allowed.

#### Scenario: Repeatable seed
- **WHEN** schema/key prechecks pass and the seed is executed twice in a transaction
- **THEN** implementation `consulta`, its defaults, and the standalone LECTOR profile remain unique and no users receive mass assignments

#### Scenario: Infrastructure failure
- **WHEN** a database operation fails
- **THEN** the failure is distinguishable from not-found and is returned as a sanitized 500 response

### Requirement: Catalogued errors and observability
The feature MUST use `ErrorCatalog`, `ErrorDescriptor`, and `ErrorResponseFactory` with the SCRUM-392 functional codes and structured logs free of secrets, tokens, SQL, physical paths, or document content.

#### Scenario: Domain or unexpected failure
- **WHEN** validation, forbidden access, absence, ambiguity, mismatch, invalid configuration, or an unexpected fault occurs
- **THEN** HTTP status and functional code follow the specified mapping and public messages never expose raw exception details

### Requirement: Version-one trust boundary
Version one MUST NOT create or accept a `contextToken`, reuse the temporary download token as context authorization, or depend on legacy session state.

#### Scenario: Consumer calls a sensitive API
- **WHEN** any consumer invokes listing, visualization, or mutation APIs
- **THEN** that API revalidates the current server-side context rather than trusting prior context output

### Requirement: Verifiable delivery
The implementation MUST include focal unit, contract, DI, repository, integration, security, regression, Swagger, and E2E evidence proportional to the cross-repository impact.

#### Scenario: Final integration gate
- **WHEN** all compatible satellite PRs are merged
- **THEN** the coordinator performs one immutable full reconstruction, runs required tests, validates documentation and Mermaid diagrams, and records architecture review evidence tied to HEAD


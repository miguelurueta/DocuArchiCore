# jira-scrum-294 Specification

## Purpose
TBD - created by archiving change scrum-294-agente-resp-context-history-api-tool-cal. Update Purpose after archive.
## Requirements
### Requirement: Tool-calling historical context query endpoint
The system MUST expose a stable query-only endpoint for historical response context at `POST api/GestionCorrespondencia/respuestas/contexto-historico`.

#### Scenario: Successful context query
- **GIVEN** an authenticated caller with valid `defaulalias` and numeric `usuarioid` claims
- **AND** a valid `RespuestaHistoricalContextRequestDto`
- **WHEN** the caller posts to `api/GestionCorrespondencia/respuestas/contexto-historico`
- **THEN** the API returns `AppResponses<RespuestaHistoricalContextResponseDto>`
- **AND** the response includes a `requestId`
- **AND** the response includes `contextStatus`
- **AND** the controller delegates business logic to `IRespuestaHistoricalContextService`

#### Scenario: Controller contract is API-safe
- **WHEN** the endpoint is inspected
- **THEN** the controller uses `[ApiController]`
- **AND** the controller uses `[Authorize]`
- **AND** the controller does not contain SQL
- **AND** the controller does not access repositories directly
- **AND** Swagger/OpenAPI documents request, response, HTTP codes and sanitized examples

### Requirement: Claim and request validation
The endpoint MUST reject requests that do not include required identity and minimum query criteria.

#### Scenario: Missing default database alias
- **GIVEN** the authenticated caller does not include `defaulalias`
- **WHEN** the caller posts a context request
- **THEN** the API returns a functional `AppResponses<RespuestaHistoricalContextResponseDto>` error
- **AND** the error includes `requestId`, `Code`, `UserMessage` and `meta.Status`

#### Scenario: Invalid user id
- **GIVEN** the authenticated caller has a missing, non-numeric or non-positive `usuarioid` claim
- **WHEN** the caller posts a context request
- **THEN** the API returns a functional error with sanitized metadata
- **AND** the service is not called with an invalid user id

#### Scenario: Missing filters
- **GIVEN** a request without enough filters to query historical context
- **WHEN** the service validates the request
- **THEN** it returns a functional error instead of executing an unbounded repository query

### Requirement: Backward-compatible request contract
`RespuestaHistoricalContextRequestDto` MUST remain backward-compatible and support tool-calling filters and limits.

#### Scenario: Supported request fields
- **WHEN** the request DTO is used by the API
- **THEN** it supports `TramiteDocumento`, `Radicado`, `IdTareaWf`, `IdRespuestaRadicado`, `MaxRespuestas`, `MaxDocumentos`, `IncluirResumen`, `IncluirFragmentos`, `IncluirUrlsTemporales` and `Modo`
- **AND** `IncluirResumen` defaults to `true`
- **AND** `IncluirFragmentos` defaults to `true`
- **AND** `IncluirUrlsTemporales` defaults to `false`
- **AND** `Modo` defaults to `contexto`

### Requirement: Query-only historical context behavior
The service MUST consult only prepared read models and MUST NOT perform document processing or administrative operations during the request.

#### Scenario: Query does not process documents online
- **WHEN** the service handles a context request
- **THEN** it does not read physical documents
- **AND** it does not execute OCR
- **AND** it does not convert Office or PDF files
- **AND** it does not extract document text online
- **AND** it does not return bytes, physical paths or temporary URLs by default

#### Scenario: Query does not trigger administrative work
- **WHEN** the service handles a context request
- **THEN** it does not start backfill, reindexing, reconciliation or retry operations
- **AND** it does not call the administrative `contexto-historico/indexacion/*` APIs as part of the normal tool-calling flow
- **AND** it does not execute transactional side effects

### Requirement: Limits and classifier semantics
The service MUST apply deterministic internal limits and treat `TRAMITE_DOCUMENTO` as a classifier, not as a unique identifier.

#### Scenario: Internal limits are applied
- **GIVEN** a request with high or missing `MaxRespuestas` or `MaxDocumentos`
- **WHEN** the service normalizes the request
- **THEN** it clamps response and document limits to configured safe maximums
- **AND** the response reports the applied limits

#### Scenario: Only tramite document filter
- **GIVEN** the only business filter is `TramiteDocumento`
- **WHEN** the service queries historical context
- **THEN** it applies stricter limits than specific identifier searches
- **AND** it includes a warning that `TramiteDocumento` is a classifier and not a unique case identifier

### Requirement: Tool-calling response shape
`RespuestaHistoricalContextResponseDto` MUST be deterministic, structured and stable for tool-calling.

#### Scenario: Response contains required top-level sections
- **WHEN** the API returns a successful response
- **THEN** the payload includes `requestId`
- **AND** it includes `contextStatus`
- **AND** it includes classification data with `posibleMalaClasificacion`
- **AND** it includes response sources and document sources through `fuentes` or a documented equivalent
- **AND** it includes `respuestas`
- **AND** it includes `documentos`
- **AND** it includes `datosFaltantes`
- **AND** it includes `warnings`
- **AND** it includes `limits`
- **AND** it includes `sourceCoverage`

#### Scenario: Context status is classified
- **WHEN** the service evaluates query results
- **THEN** it sets `contextStatus` to one of `ready`, `partial`, `empty` or `stale`
- **AND** it maps unavailable or failed prepared context to a functional error or compatible non-public status mapping documented in the implementation

### Requirement: Source traceability
Every returned source MUST be auditable with stable source identifiers suitable for generated-agent citations.

#### Scenario: Top-level sources are present
- **WHEN** the preferred response shape is implemented
- **THEN** `RespuestaHistoricalContextResponseDto` includes `Fuentes`
- **AND** each source includes `SourceId`, `StableSourceId`, `FragmentId` when applicable, `SourceType`, optional response/document identifiers, `Usage` and `Truncated`

#### Scenario: Equivalent source traceability is documented
- **WHEN** backward compatibility prevents adding top-level `Fuentes`
- **THEN** `respuestas[]` and `documentos[]` explicitly document and test their `sourceId`, `stableSourceId` and `fragmentId` fields as the functional equivalent

#### Scenario: Fragment traceability
- **WHEN** fragments are included in the response
- **THEN** every fragment can be associated with a `fragmentId`
- **AND** the fragment can be traced back to a stable source id

### Requirement: Source coverage and missing data
The response MUST describe the coverage and limitations of the prepared historical context.

#### Scenario: Source coverage is reported
- **WHEN** the service returns context
- **THEN** `sourceCoverage` reports found responses, found documents, pending documents, failed documents when applicable, read-model-only usage, truncation, omitted fragments, omitted summaries and unsupported assertions

#### Scenario: Required warning is always included
- **WHEN** the API returns historical context
- **THEN** `warnings` includes that historical context is institutional reference or operational precedent
- **AND** it states that historical context does not prove facts of the current case
- **AND** it states that historical context must not be the only source for factual claims in a draft response

### Requirement: Include flags are honored
The service MUST honor request flags that control summaries, fragments and temporary URLs.

#### Scenario: Fragments omitted
- **GIVEN** `IncluirFragmentos` is `false`
- **WHEN** the service builds the response
- **THEN** fragment content is omitted
- **AND** `sourceCoverage.fragmentosOmitidos` is `true`

#### Scenario: Summaries omitted
- **GIVEN** `IncluirResumen` is `false`
- **WHEN** the service builds the response
- **THEN** summary content is omitted
- **AND** `sourceCoverage.resumenOmitido` is `true`

#### Scenario: Temporary URLs disabled by default
- **GIVEN** `IncluirUrlsTemporales` is omitted or `false`
- **WHEN** the service builds the response
- **THEN** the response does not include temporary URLs

### Requirement: Repository uses prepared read models safely
The repository MUST use the existing Dapper-based infrastructure and parameterized queries against prepared read models.

#### Scenario: Repository infrastructure is preserved
- **WHEN** the repository is inspected
- **THEN** it uses `IDapperCrudEngine`, `DapperCrudEngine` and `QueryOptions`
- **AND** it does not introduce Entity Framework
- **AND** it queries prepared read models such as `ra_context_history_context_index` and `ra_context_history_document_index`

#### Scenario: Multi-value filters are parameterized
- **WHEN** the repository filters by a list of response or document ids
- **THEN** it uses `QueryOptions` multi-value filters, raw parameters or an equivalent parameterized mechanism
- **AND** it does not concatenate values from the request into raw SQL conditions

#### Scenario: Repository does not expose unsafe storage data
- **WHEN** the repository returns records for the service
- **THEN** it does not return bytes
- **AND** it does not return physical paths
- **AND** it does not return temporary URLs by default

### Requirement: Functional errors are sanitized and traceable
The API MUST use the module error catalog, descriptors and response factory for functional errors.

#### Scenario: Functional error shape
- **WHEN** a validation, service or repository functional error occurs
- **THEN** the response includes `requestId`, `Code`, `UserMessage` and `meta.Status`
- **AND** it is produced through `RespuestaHistoricalContextErrorCatalog`, `RespuestaHistoricalContextErrorDescriptor` and `RespuestaHistoricalContextErrorResponseFactory` or their existing module equivalents

#### Scenario: Error sanitization
- **WHEN** an error is returned or logged
- **THEN** it does not expose tokens, passwords, connection strings, sensitive SQL, physical paths, bytes, full document text or unnecessary internal details

### Requirement: Observability for tool-calling queries
The implementation MUST log operational metadata needed to diagnose and audit tool-calling queries without exposing sensitive content.

#### Scenario: Successful or failed query logging
- **WHEN** the endpoint handles a request
- **THEN** logs include `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`, used filters, `contextStatus`, counts for responses, documents, sources, fragments and truncations, and whether fragments or summaries were omitted
- **AND** logs do not include tokens, passwords, connection strings, full document content, sensitive SQL, bytes, physical paths, extracted full text or temporary URLs

### Requirement: Traceability to Jira and backend rules
The change artifacts MUST preserve traceability to Jira issue SCRUM-294 and backend architecture rules.

#### Scenario: Change references source issue and rules
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal, design or tasks identify Jira issue SCRUM-294
- **AND** they reference `openspec/context/OPSXJ_BACKEND_RULES.md`
- **AND** they reference the backend architecture review standard before publication


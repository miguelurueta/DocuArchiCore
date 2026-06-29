# jira-scrum-304 Specification

## Purpose
TBD - created by archiving change scrum-304-implementacion-resolver-contexto-tipolog. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-304.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-304

### Requirement: Canonical context values
The tipologias endpoint MUST accept only the canonical context values `PRODUCCION`, `RADICACION`, `WORKFLOW`, `TRD_SERIE`, `TRD_SUBSERIE` and `MIGRACION` after trimming and uppercasing input.

#### Scenario: Legacy kebab context is not accepted silently
- **WHEN** the request sends `radicacion-tramite`
- **THEN** the service returns a functional validation error instead of translating silently

#### Scenario: Canonical context is accepted
- **WHEN** the request sends `workflow`
- **THEN** the service normalizes it to `WORKFLOW`

### Requirement: Public request supports external resolution
The request contract MUST support workflow and external resolution inputs without changing the public response contract.

#### Scenario: Workflow resolution parameters are supplied by frontend
- **WHEN** the request includes `Contexto=WORKFLOW`, `IdTareaWf` and `IdRutaWf` without `NombreRutaWorkflow`
- **THEN** the service resolves `NombreRutaWorkflow` from `rutas_workflow` and can resolve the missing `IdTipoTramite` before querying tipologias

#### Scenario: External expediente parameters are supplied
- **WHEN** the request includes `RadicadoExterno`
- **THEN** the resolver can obtain `IdExpediente` from `ra_relacion_radicado_externo_expediente`

#### Scenario: SII cache parameters are supplied
- **WHEN** the request includes `Matricula` and `NombreGabinete`
- **THEN** the resolver can obtain `IdExpediente` from `ra_sii_cache_exepediente`

### Requirement: Direct SCRUM-303 behavior remains compatible
Existing SCRUM-303 requests MUST keep working with `AppResponses<List<ResponseDropdownDto>>` and canonical `tipo_doc_series.Id_Tipo_Doc_Series` as the public `Id`.

#### Scenario: Direct radicacion by tramite
- **WHEN** the request includes `Contexto=RADICACION` and `IdTipoTramite > 0`
- **THEN** the service dispatches the existing radicacion tipologias query

#### Scenario: Direct workflow by tramite
- **WHEN** the request includes `Contexto=WORKFLOW` and `IdTipoTramite > 0`
- **THEN** the service dispatches the existing workflow tipologias query

#### Scenario: Direct produccion by expediente
- **WHEN** the request includes `Contexto=PRODUCCION` and `IdExpediente > 0`
- **THEN** the service dispatches the existing expediente/TRD query

#### Scenario: Direct TRD by serie or subserie
- **WHEN** the request includes `TRD_SERIE`, `TRD_SUBSERIE` or `MIGRACION` with positive identifiers
- **THEN** the service preserves the current dispatch rules

### Requirement: idTipoTramite zero is never valid
The system MUST NOT use `IdTipoTramite = 0` as a valid value, fallback or silent no-op.

#### Scenario: Zero tramite id is received
- **WHEN** the request includes `IdTipoTramite=0`
- **THEN** the service returns a functional validation error

#### Scenario: Resolver cannot find tramite
- **WHEN** workflow/external lookup does not resolve a positive tramite id
- **THEN** the service tries the configured fallbacks and returns `TIPDOC-CTX-NOT-RESOLVED` if none apply

### Requirement: Workflow resolver reads dynamic route safely
The resolver MUST support workflow tramite resolution through `rutas_workflow`, `configuracion_listado_ruta` and `dat_adic_tar{NombreRutaWorkflow}` using validated identifiers and `DapperCrudEngine + QueryOptions`.

#### Scenario: Workflow route name is resolved by backend
- **WHEN** `IdRutaWf` points to a row in `rutas_workflow`
- **THEN** the resolver reads `Nombre_Ruta`, validates it as a safe identifier and uses it as `NombreRutaWorkflow`

#### Scenario: Workflow field is configured
- **WHEN** `IdRutaWf` points to a row in `configuracion_listado_ruta` with `campo_tramite = 1`
- **THEN** the resolver reads the configured `Nombre_Campo` after identifier validation

#### Scenario: Workflow value is read from dynamic table
- **WHEN** backend-resolved `NombreRutaWorkflow` passes `^[A-Za-z0-9_]+$`
- **THEN** the resolver builds the physical table `dat_adic_tar{NombreRutaWorkflow}` through the centralized dynamic table helper and queries by `INICIO_TAREAS_WORKFLOW_ID_TAREA`

#### Scenario: Invalid dynamic table is rejected
- **WHEN** `NombreRutaWorkflow` contains space, semicolon, quote, dash, slash, dot or SQL comment token
- **THEN** the resolver rejects it before building `QueryOptions`

#### Scenario: Invalid dynamic column is rejected
- **WHEN** `Nombre_Campo` from configuration contains an unsafe identifier
- **THEN** the resolver rejects it before adding it to `RawSelect` or `Columns`

### Requirement: External tramite fallback
The resolver MUST attempt external tramite lookup by `tipo_doc_entrante.nombre_tramite` and `tipo_tramite = 2` when the workflow description does not resolve through the primary description path.

#### Scenario: Description lookup fails
- **WHEN** workflow reads a tramite name but primary `Descripcion_Doc` lookup returns no positive id
- **THEN** the resolver queries `tipo_doc_entrante` by `nombre_tramite` and `tipo_tramite = 2`

### Requirement: Expediente fallback dispatches as PRODUCCION
When the resolver obtains `IdExpediente` from external relation, SII/cache or explicit input, the final context MUST be `PRODUCCION`.

#### Scenario: Radicado externo resolves expediente
- **WHEN** `RadicadoExterno` exists in `ra_relacion_radicado_externo_expediente`
- **THEN** the service dispatches the existing produccion expediente tipologias query

#### Scenario: SII cache resolves expediente
- **WHEN** `Matricula` and `NombreGabinete` exist in `ra_sii_cache_exepediente`
- **THEN** the service dispatches the existing produccion expediente tipologias query

### Requirement: Functional errors are explicit and sanitized
Context resolution failures MUST produce functional errors with request traceability instead of returning an empty successful list.

#### Scenario: No context can be resolved
- **WHEN** required identifiers and fallback inputs are absent or no lookup resolves
- **THEN** the API returns a bad request `AppResponses<List<ResponseDropdownDto>>` with code `TIPDOC-CTX-NOT-RESOLVED`, `requestId` and sanitized user message

#### Scenario: Technical exception occurs
- **WHEN** repository or resolver throws
- **THEN** the service logs a sanitized error and returns the established repository failure error contract

### Requirement: DapperCrudEngine and QueryOptions are mandatory
Every new or modified data access path for this change MUST use `DapperCrudEngine + QueryOptions`.

#### Scenario: Existing tipologias repository is touched
- **WHEN** `SolicitaListaTipologiasDocumentalesRepository` is modified for SCRUM-304
- **THEN** it is refactored away from direct `IDbConnectionFactory`/`Dapper.QueryAsync` to `IDapperCrudEngine.GetAllAsync` with `QueryOptions`

#### Scenario: Dynamic table needs identifiers
- **WHEN** a dynamic table or column is required
- **THEN** a reusable helper such as `DynamicTableQueryOptions` validates and centralizes identifier construction before `QueryOptions` execution

### Requirement: Modular DI only
New services and repositories MUST be registered through the existing modular dependency injection extension.

#### Scenario: Dependencies are added
- **WHEN** `IContextoTipologiaResolverService` or repository dependencies are introduced
- **THEN** they are registered in `DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs` or an equivalent module extension

#### Scenario: Program.cs is reviewed
- **WHEN** the change is reviewed
- **THEN** `Program.cs` has no new direct `AddScoped`, `AddTransient`, `AddSingleton` or `AddHostedService` registration for this module

### Requirement: Observability records resolution source
The resolver MUST emit structured logs sufficient to reconstruct context resolution without exposing SQL or sensitive data.

#### Scenario: Resolution starts
- **WHEN** the service starts context resolution
- **THEN** it logs `tipologias.context.resolve.start` with `requestId`, `usuarioId`, `alias`, `contextoSolicitado` and available identifiers

#### Scenario: Resolution succeeds
- **WHEN** a source resolves context
- **THEN** it logs `contextoFinal`, `fuenteResolucion`, positive ids and `durationMs`

#### Scenario: Query completes
- **WHEN** tipologias are queried
- **THEN** it logs `tipologias.query.result` with `rows`, `metaStatus`, `contextoFinal` and `fuenteResolucion`

### Requirement: Tests cover resolver and security behavior
The implementation MUST include focused tests for compatibility, resolver branches, DI and dynamic identifier validation.

#### Scenario: Unit and integration tests run
- **WHEN** focal tests are executed
- **THEN** they cover direct `IdTipoTramite`, workflow dynamic resolution, external tramite fallback, radicado externo, SII/cache, unresolved context, zero ids, DTO public shape, DI registration and error sanitization

#### Scenario: Dynamic identifiers are tested
- **WHEN** tests feed invalid route or column identifiers
- **THEN** names with space, semicolon, quotes, dash, slash, dot and SQL comments are rejected

### Requirement: E2E is live and opt-in
The E2E evidence MUST use real authentication, real API calls and real data lookups.

#### Scenario: Live E2E is enabled
- **WHEN** `RUN_TIPDOC_CONTEXT_LIVE_E2E=1`
- **THEN** the E2E logs in, calls the deployed/local API and writes `Tools/e2e-agent/reports/summary.json`

#### Scenario: SII data is unavailable
- **WHEN** no live SII/cache fixture exists
- **THEN** the E2E performs a real diagnostic query and records the no-data justification in the report instead of mocking the scenario

### Requirement: Technical documentation is mandatory
The change MUST create SCRUM-304 documentation and update existing SCRUM-303/provider RADICACION documentation when affected.

#### Scenario: Documentation is reviewed
- **WHEN** `opsxj prompt-review` is executed
- **THEN** documentation includes implementation detail, query parameters, returns, repositories, official flow, observability, tests, E2E, risks, compatibility and code documentation map


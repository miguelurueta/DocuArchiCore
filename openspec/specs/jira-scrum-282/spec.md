# jira-scrum-282 Specification

## Purpose
TBD - created by archiving change scrum-282-integracion-provider-radicacion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The change MUST keep traceability between OpenSpec artifacts and Jira issue SCRUM-282.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the proposal, design, spec or tasks
- **THEN** the artifacts identify Jira issue SCRUM-282 and the RADICACION Cabinet Index Provider integration scope

### Requirement: Service-scoped Cabinet Index resolution
RADICACION storage flow MUST resolve Cabinet Index data after building `StorageContext` and before invoking the existing storage orchestrator.

#### Scenario: Seeded request enriches StorageContext before storage orchestration
- **GIVEN** a RADICACION storage request includes `CabinetIndexSeed`
- **WHEN** the service builds `StorageContext`
- **THEN** Cabinet Index resolution is executed before the storage orchestrator is called
- **AND** `StorageContext.CabinetIndexResolution` is populated
- **AND** `StorageContext.StorageEffectiveCamposIndexacion` is populated

#### Scenario: Request-only flow remains compatible
- **GIVEN** a storage request does not include `CabinetIndexSeed`
- **WHEN** the service builds `StorageContext`
- **THEN** no provider is executed
- **AND** effective fields are derived from request index fields only
- **AND** the existing storage orchestrator is still invoked with compatible context

### Requirement: Single provider execution
The integration MUST select one provider through policy/provider resolvers and MUST execute `BuildAsync` at most once per request.

#### Scenario: RADICACION provider executes once
- **GIVEN** `CabinetIndexSeed.ProviderKey` is `RADICACION`
- **AND** a matching policy and provider exist
- **WHEN** Cabinet Index resolution runs
- **THEN** exactly one provider is resolved
- **AND** provider `BuildAsync` is called exactly once
- **AND** no automatic retry executes another provider call

#### Scenario: Provider resolution failure stops storage
- **GIVEN** the policy points to a missing or duplicated provider
- **WHEN** Cabinet Index resolution runs
- **THEN** a controlled Cabinet Index validation error is produced
- **AND** the storage orchestrator is not invoked

### Requirement: RADICACION seed payload boundaries
RADICACION MUST use `CabinetIndexSeed.Payload` only for specialized provider parameters not already present in the common storage contract.

#### Scenario: Specialized payload is accepted
- **GIVEN** `CabinetIndexSeed.Payload` contains `ModoResolucion` and optional origin fallback fields
- **WHEN** the execution context is built
- **THEN** common storage data remains in common context
- **AND** specialized payload data remains in `SpecializedPayload`

#### Scenario: Common data duplicated in payload fails
- **GIVEN** `CabinetIndexSeed.Payload` contains common fields such as `IdRespuestaRadicado`, `IdTareaWorkflow`, `IdRutaWorkflow`, `IdExpediente`, `IdTipoDocumento` or TRD area/serie/subserie fields
- **WHEN** seed validation runs
- **THEN** the request fails before provider execution
- **AND** the storage orchestrator is not invoked

### Requirement: RADICACION TRD and document type ownership
RADICACION integration MUST preserve frontend document type fields and MUST allow provider/fallback TRD fields according to existing ownership policy.

#### Scenario: Frontend document type is preserved
- **GIVEN** frontend sends `Trd.IdTipoDocumento` and `Trd.NombreTipoDocumento`
- **AND** the provider resolution contains conflicting document type values
- **WHEN** effective fields are built
- **THEN** the frontend document type values are preserved
- **AND** a non-blocking warning is recorded

#### Scenario: Inherited TRD values are used when source exists
- **GIVEN** expediente or origin document source resolves area, serie or subserie fields
- **WHEN** effective fields are built
- **THEN** provider values are used for those fields according to `ProviderOwnedWhenSourceExists`

#### Scenario: Provider locates expediente from document origin
- **GIVEN** the request does not send `Expediente.IdExpediente`
- **AND** RADICACION legacy context resolves an origin cabinet/document from workflow, radicado, respuesta or fallback payload
- **AND** the origin document index contains `ID_EXPEDIENTE`
- **WHEN** the RADICACION source service resolves inheritable fields
- **THEN** it reads the document-origin index first
- **AND** it resolves `expediente_archivo` using the discovered `ID_EXPEDIENTE`
- **AND** expediente data becomes the primary inheritable source

#### Scenario: Provider locates expediente through legacy RADICACION order
- **GIVEN** the request includes RADICACION common context such as `Inventario.Radicado`, `Workflow.IdTareaWorkflow`, `Workflow.IdRutaWorkflow` or `AnexoRespuesta.IdRespuestaRadicado`
- **WHEN** the RADICACION provider resolves sources
- **THEN** it attempts expediente resolution using the legacy order from `SolicitaEstructuraExpedienteDocumentoVinculante`
- **AND** direct request expediente has priority
- **AND** internal radicado/template expediente is checked before workflow relation fallback
- **AND** external/SII fallback is checked when its specialized context exists
- **AND** source document `ID_EXPEDIENTE` is used only after higher-priority sources do not resolve an expediente

#### Scenario: External radicado resolution uses provider-specific strategy
- **GIVEN** a RADICACION request represents an external radicado integration
- **AND** `CabinetIndexSeed.Payload` contains `ProveedorExterno` and optional provider-specific values such as `MatriculaSII` or `RadicadoExterno`
- **WHEN** the RADICACION provider resolves expediente sources
- **THEN** it uses a provider-specific external resolver strategy instead of hardcoded storage or transaction logic
- **AND** `ProveedorExterno = "SII"` resolves through `ra_sii_cache_exepediente` when `MatriculaSII` is present
- **AND** external radicado relation resolves through `ra_relacion_radicado_externo_expediente` when applicable
- **AND** future providers can be added by registering another provider-specific strategy without changing controllers, storage transaction or physical storage

#### Scenario: Provider returns expediente as structured result
- **GIVEN** any RADICACION strategy resolves an expediente
- **WHEN** the provider builds its result
- **THEN** the result exposes gabinete `CamposIndexacion`
- **AND** it exposes a structured `ExpedienteResolved` result containing `IdExpediente`, `IdTipoExpediente`, `Expediente` and inherited TRD/unidad fields when available
- **AND** it records source trace identifying which strategy resolved the expediente
- **AND** the storage integration point can copy the structured expediente into `StorageContext` before orchestration
- **AND** downstream inventory, expediente rules and electronic index do not depend on parsing dynamic gabinete fields to discover the expediente

#### Scenario: Provider maps radication template fields into target cabinet
- **GIVEN** the request contains a radicado that exists in `ra_registro_general_radicacion`
- **AND** the radicado resolves `Nombre_plantilla_radicado`
- **AND** `system_plantilla_radicado` and `system1` resolve the template id and target cabinet id
- **AND** `ra_relacion_plantilla_gabinete` defines field mappings for the target cabinet
- **WHEN** the RADICACION provider builds index fields
- **THEN** it reads values from the dynamic radication template table by `Consecutivo_Rad`
- **AND** it emits mapped target cabinet fields such as `NIT`, `BENEFICIARIO` or other configured fields without requiring them in `CamposIndexacion`

#### Scenario: Provider fills radicado and ENLASE fields
- **GIVEN** a RADICACION request includes a common radicado
- **AND** the target cabinet metadata identifies a radicado field through `CAMPO_RADICADO`
- **WHEN** effective fields are built
- **THEN** the radicado cabinet field is filled from the common radicado
- **AND** `ENLASE` is filled from the same radicado when that field exists in target cabinet metadata
- **AND** neither value is required as manual `CamposIndexacion` input

#### Scenario: Provider-only fields are constrained by target cabinet metadata
- **GIVEN** the provider returns a field inherited from source data
- **AND** that field is absent from target cabinet metadata
- **WHEN** effective fields are built
- **THEN** the provider-only field is skipped before merge
- **AND** hidden fields that exist in target metadata remain valid
- **AND** request-sent unknown fields are still rejected by storage validation

#### Scenario: Seed fallback completes TRD when no source exists
- **GIVEN** no inheritable TRD source is found
- **AND** seed/request contains allowed area, serie or subserie values
- **WHEN** effective fields are built
- **THEN** seed values are used as allowed fallback
- **AND** a warning is recorded when fallback is used

### Requirement: Runtime validation before downstream storage
The integration MUST validate seed, policy, provider, resolution, merge and effective fields before downstream storage phases consume the context.

#### Scenario: Policy failure stops flow
- **GIVEN** policy is missing or ambiguous
- **WHEN** Cabinet Index resolution runs
- **THEN** the operation fails with `CABIDX_POLICY_NOT_FOUND` or `CABIDX_POLICY_AMBIGUOUS`
- **AND** downstream storage phases are not invoked

#### Scenario: Invalid resolution stops flow
- **GIVEN** provider `BuildAsync` returns null, incomplete metadata, empty fields or fields without logical names
- **WHEN** resolution validation runs
- **THEN** the operation fails with a controlled Cabinet Index validation error
- **AND** downstream storage phases are not invoked

#### Scenario: Invalid effective fields stop flow
- **GIVEN** merge produces empty effective fields or required effective fields with empty values
- **WHEN** effective field validation runs
- **THEN** the operation fails with a controlled Cabinet Index validation error
- **AND** downstream storage phases are not invoked

#### Scenario: Non-visible backend fields are valid metadata fields
- **GIVEN** an effective field such as `ID_TIPODOCUMENTO` exists in gabinete metadata but is not visible to the user
- **WHEN** storage validation compares effective fields against gabinete metadata
- **THEN** the field is recognized as valid metadata
- **AND** `VISIBLE` is treated only as UI visibility, not field existence
- **AND** validation continues to type, length, required and physical-column checks

### Requirement: No API, upload, persistence or storage coordinator drift
SCRUM-282 MUST keep the integration internal to the service/storage context boundary unless implementation evidence requires a documented exception.

#### Scenario: Implementation stays internal
- **WHEN** the final diff is reviewed
- **THEN** no controller, endpoint, Swagger document, public JSON contract, upload temporal behavior, repository, SQL or persistence behavior is introduced
- **AND** `StorageTransactionCoordinator`, `StoragePhysicalPhaseExecutor`, `StorageIdentityReservationCoordinator` and `StorageDocumentMetadataAnalyzer` do not resolve or recalculate Cabinet Index fields

#### Scenario: Exception becomes necessary
- **WHEN** implementation evidence proves API, DTO, repository or persistence changes are unavoidable
- **THEN** design, spec and tasks are updated before implementation continues
- **AND** the exception follows `openspec/context/OPSXJ_BACKEND_RULES.md` and the backend architecture review standard

#### Scenario: Read-only metadata exception preserves hidden backend fields
- **WHEN** storage validation loads gabinete metadata
- **THEN** the metadata query does not filter by `VISIBLE = 1`
- **AND** no controller, endpoint, public JSON contract, upload temporal behavior, transaction coordinator or physical persistence behavior changes

### Requirement: Observability for Cabinet Index integration
The service-scoped integration MUST emit structured logs for resolution, warnings and failures without leaking sensitive data.

#### Scenario: Successful resolution is logged
- **GIVEN** Cabinet Index resolution succeeds
- **WHEN** storage orchestration is invoked
- **THEN** logs include requestId, usuarioId, providerName, providerVersion, cabinetName, sourceModule, fieldsResolved, warningsCount and durationMs when available

#### Scenario: Failure is logged safely
- **GIVEN** policy, provider, build, merge or validation fails
- **WHEN** the failure is logged
- **THEN** the log includes errorCode and metaStatus
- **AND** tokens, passwords, connection strings, document content, raw SQL and sensitive SQL values are not logged

### Requirement: Tests, documentation and mandatory E2E evidence
The change MUST include focused tests, technical documentation and mandatory E2E evidence with real persistence.

#### Scenario: Focused tests cover the integration boundary
- **WHEN** tests are executed
- **THEN** they cover seeded resolution before orchestration, request-only compatibility, provider called once, fail-fast failures and context enrichment

#### Scenario: Technical documentation exists
- **WHEN** documentation is reviewed
- **THEN** it exists under `Docs/GestorDocumental/AlmacenamientoDocumental/Core/ProviderRadicacion/SCRUM-282-integracion-provider-radicacion/`
- **AND** it documents flow, functions, contracts, tests, observability, E2E evidence or blocker and residual risks

#### Scenario: E2E persists storage rows and anexo relation
- **WHEN** the change is prepared for publish
- **THEN** an E2E run in `Tools/e2e-agent/` is attached
- **AND** `POST /api/gestor-documental/almacenamiento` returns HTTP 200
- **AND** the documentation records rows persisted in the target gabinete table
- **AND** the documentation records the inventory row
- **AND** when `AnexoRespuesta` is sent, the documentation records the `ra_anexos_respuesta` row
- **AND** the E2E seed does not manually provide provider-owned inherited fields in `CamposIndexacion`
- **AND** the E2E main path does not rely on explicit `Payload.NombreGabineteOrigen`, `Payload.IdDocumentoOrigen` or `Payload.IdImagenOrigen`


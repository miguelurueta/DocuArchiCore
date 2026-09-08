# jira-scrum-343 Specification

## Purpose
TBD - created by archiving change scrum-343-actualizacion-api-id-clase-documento. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-343.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-343

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Provider resolved expediente clase fallback
When a CabinetIndex provider resolves `StorageExpediente.IdExpediente` and does not resolve `StorageExpediente.IdClaseDocumento`, the storage backend MUST complete `IdClaseDocumento` from `StorageTrd.IdTipoDocumento` when the TRD value is present and greater than zero.

#### Scenario: Provider resolves expediente without clase and TRD provides tipo documento
- **GIVEN** the request does not send `StorageExpediente`
- **AND** CabinetIndex provider resolution returns `ResolvedExpediente.IdExpediente > 0`
- **AND** `ResolvedExpediente.IdClaseDocumento` is null or less than or equal to zero
- **AND** `StorageTrd.IdTipoDocumento > 0`
- **WHEN** the resolved expediente is applied to the storage command
- **THEN** the effective command uses `StorageExpediente.IdClaseDocumento = StorageTrd.IdTipoDocumento`
- **AND** validation MUST NOT fail with `EXP_CLASE_REQUIRED`

#### Scenario: Provider resolves clase documento
- **GIVEN** CabinetIndex provider resolution returns `ResolvedExpediente.IdClaseDocumento > 0`
- **AND** `StorageTrd.IdTipoDocumento` has a different value
- **WHEN** the resolved expediente is applied
- **THEN** the provider value MUST be preserved
- **AND** the TRD fallback MUST NOT overwrite it

#### Scenario: Request already carries clase documento
- **GIVEN** the request carries `StorageExpediente.IdClaseDocumento > 0`
- **WHEN** provider resolution is merged with the current command
- **THEN** the request value MUST remain authoritative
- **AND** the fallback MUST NOT overwrite it

#### Scenario: No valid TRD fallback exists
- **GIVEN** provider resolution returns `ResolvedExpediente.IdExpediente > 0`
- **AND** no valid `ResolvedExpediente.IdClaseDocumento` exists
- **AND** `StorageTrd.IdTipoDocumento` is null or less than or equal to zero
- **WHEN** the resolved expediente is applied
- **THEN** the backend MUST NOT invent `IdClaseDocumento`
- **AND** existing validation rules MAY reject the command with the current validation contract

### Requirement: Fallback observability
When the backend applies `IdClaseDocumento` fallback from TRD, it MUST emit a sanitized informational log that identifies the fallback source without logging secrets or document content.

#### Scenario: Fallback log emitted
- **WHEN** the backend completes `IdClaseDocumento` from `StorageTrd.IdTipoDocumento`
- **THEN** the log includes `requestId`, `usuarioId`, `stage`, `durationMs`, provider, gabinete, `idExpediente`, `idClaseDocumento`, `source=StorageTrd.IdTipoDocumento`, `metaStatus`
- **AND** the log MUST NOT include tokens, passwords, connection strings, SQL sensitive text or document content

### Requirement: Unidad conserva required only when unidad exists
The storage backend MUST require `UNIDAD_CONSERVA` classification only when the expediente plan includes `IdUnidadConservacion`.

#### Scenario: Expediente-only storage with clase without unidad conserva
- **GIVEN** the effective command has `StorageExpediente.IdExpediente > 0`
- **AND** it does not have `StorageExpediente.IdUnidadConservacion > 0`
- **AND** the resolved clase documental does not map to `DIGITALIZADO` or `ELECTRONICO`
- **WHEN** expediente legacy handling runs
- **THEN** it MUST update expediente folios without throwing `Tipo de unidad de conservación no determinado`

#### Scenario: Unidad conservacion storage still requires unidad conserva
- **GIVEN** the effective command has `StorageExpediente.IdUnidadConservacion > 0`
- **AND** the resolved clase documental does not map to `DIGITALIZADO` or `ELECTRONICO`
- **WHEN** expediente legacy handling runs
- **THEN** it MUST preserve the current failure `Tipo de unidad de conservación no determinado`

### Requirement: Real E2E regression
The change MUST be validated with the existing real E2E regression using the Gestion Respuesta `CORRESPO` anexo data.

#### Scenario: Gestion Respuesta anexo E2E succeeds
- **GIVEN** the API is running with the SCRUM-343 backend change
- **AND** `RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E=1`
- **WHEN** `npm.cmd --prefix Tools/e2e-agent test -- test/gestionRespuestaAnexoCorrespo.live.e2e.test.js` runs
- **THEN** upload temporal init/chunk/status/complete succeeds
- **AND** `POST /api/gestor-documental/almacenamiento` returns HTTP 200
- **AND** the report does not contain `EXP_CLASE_REQUIRED`, `STO-VAL-DOCUMENTOS-REQUIRED` or `IdClaseDocumento requerido cuando se informa IdExpediente`


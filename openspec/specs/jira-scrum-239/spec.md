# jira-scrum-239 Specification

## Purpose

Define the implemented delete override policy for Gestor Documental storage deletion, including safe override rules, never-override restrictions, runtime validation, observability, E2E coverage and documentation evidence for Jira issue SCRUM-239.

## Requirements

### Requirement: Traceability to Jira issue

The change MUST keep traceability between OpenSpec artifacts and Jira issue `SCRUM-239`.

#### Scenario: Change references Jira issue

- **WHEN** a reviewer opens the change artifacts
- **THEN** `proposal.md`, `design.md`, `tasks.md`, and `sync.md` identify Jira issue `SCRUM-239`
- **AND** the artifacts reference the technical source document `SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`

### Requirement: Backend update rules baseline

Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints

- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route preservation, dependency boundary, DI registration, `AppResponses` compatibility, try/catch/runtime validation and test requirements

### Requirement: Central delete override policy

The delete restriction pipeline MUST use a central `IDeleteOverridePolicy` as the only authority for real override decisions.

#### Scenario: Override policy contract exists

- **WHEN** SCRUM-239 is implemented
- **THEN** `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/IDeleteOverridePolicy.cs` exists
- **AND** it exposes `CanOverrideAsync(string ruleCode, StorageDeleteRestrictionContext context, CancellationToken cancellationToken = default)`
- **AND** it returns `DeleteOverrideDecision`

#### Scenario: Policy does not own response mapping

- **WHEN** `DeleteOverridePolicy` returns a decision
- **THEN** it does not build `AppResponses`
- **AND** it does not build `AppError`
- **AND** it does not know MVC/HTTP status types
- **AND** it does not change public error messages, technical messages, fields, codes or `meta.status`

### Requirement: Default deny and runtime validation

`DeleteOverridePolicy` MUST deny by default and handle invalid runtime input without throwing to the restriction pipeline.

#### Scenario: Invalid runtime input

- **WHEN** `ruleCode` is null, empty or unknown
- **OR** `context` is null
- **OR** `sourceModule` is null, empty or invalid
- **OR** `requestId` is missing
- **THEN** the policy returns `Allowed=false`
- **AND** records a deny reason
- **AND** does not throw an exception to the caller

#### Scenario: Unexpected policy exception

- **WHEN** policy evaluation encounters an unexpected internal exception
- **THEN** the policy returns `Allowed=false`
- **AND** logs an error with request context
- **AND** the delete pipeline does not produce an unexpected 500 from the policy itself

### Requirement: NeverOverride rules

The policy MUST deny all NeverOverride restrictions even when the user has master permissions.

#### Scenario Outline: NeverOverride always denies

- **WHEN** `CanOverrideAsync` is called for `<ruleCode>`
- **AND** the user has any of `GA_ELIMINA_DOCUMENTOS`, `MASTER_ELIMINAR_REGISTRO`, `ELIMINAR_REGISTRO` or `gd.firma.master.elimina.documento`
- **THEN** the decision is `Allowed=false`

Examples:

| ruleCode |
|---|
| `DELETE_NOT_FOUND` |
| `DELETE_ALREADY_REMOVED` |
| `DEL-BIZ-SHARED-ACTIVE` |
| `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` |
| `DELETE_WORKFLOW_BLOCKED` |
| `DELETE_EXPEDIENTE_BLOCKED` |
| `DELETE_SNAPSHOT_INCONSISTENT` |
| `DELETE_DB_INCONSISTENT_STATE` |

### Requirement: Override allow matrix

The policy MUST allow only the explicit override cases defined by the matrix.

#### Scenario: Radicado inventory override from Produccion

- **WHEN** the rule code is `DELETE_RADICADO_INVENTORY_BLOCKED`
- **AND** `sourceModule` normalizes to `PRODUCCION`
- **AND** the user has `MASTER_ELIMINAR_REGISTRO`
- **THEN** the decision is `Allowed=true`

#### Scenario: Radicado inventory override from non-Produccion

- **WHEN** the rule code is `DELETE_RADICADO_INVENTORY_BLOCKED`
- **AND** `sourceModule` does not normalize to `PRODUCCION`
- **AND** the user has `MASTER_ELIMINAR_REGISTRO`
- **THEN** the decision is `Allowed=false`

#### Scenario: Signed document override

- **WHEN** the rule code is `DELETE_SIGNED_DOCUMENT_BLOCKED`
- **AND** the user has `gd.firma.master.elimina.documento`
- **THEN** the decision is `Allowed=true`

#### Scenario: Signed versions override

- **WHEN** the rule code is `DELETE_SIGNED_VERSIONS_BLOCKED`
- **AND** the user has `gd.firma.master.elimina.documento`
- **THEN** the decision is `Allowed=true`

#### Scenario: Master registro does not override signed documents

- **WHEN** the rule code is `DELETE_SIGNED_DOCUMENT_BLOCKED` or `DELETE_SIGNED_VERSIONS_BLOCKED`
- **AND** the user has `MASTER_ELIMINAR_REGISTRO`
- **AND** the user does not have `gd.firma.master.elimina.documento`
- **THEN** the decision is `Allowed=false`

### Requirement: Surgical adoption in restriction rules

Only override-capable restriction rules MUST call `IDeleteOverridePolicy`.

#### Scenario: Adopted rules call policy

- **WHEN** `DeleteRadicadoInventarioRule`, `DeleteSignedDocumentRule` or `DeleteSignedVersionsRule` detects its blocking condition
- **THEN** it calls `IDeleteOverridePolicy.CanOverrideAsync`
- **AND** returns allow when the decision is allowed
- **AND** preserves the original block code when the decision is denied

#### Scenario: Ownership remains base authorization

- **WHEN** `DeleteOwnershipRule` evaluates a request
- **THEN** it does not delegate ownership authorization to `IDeleteOverridePolicy`
- **AND** existing ownership behavior remains compatible

#### Scenario: DocuArchi gabinete permission remains base authorization

- **WHEN** `DeleteDocuarchiGabinetePermissionRule` evaluates a request
- **THEN** it does not become a pure override
- **AND** it preserves `IdUsuarioDa`, `nombreGabinete` and `usuarioid` error fields

#### Scenario: Workflow remains never override

- **WHEN** `DeleteWorkflowStateRule` evaluates a workflow-blocked document
- **THEN** SCRUM-239 does not alter workflow/logdocuarchi logic
- **AND** `DELETE_WORKFLOW_BLOCKED` remains non-overridable

### Requirement: Canonical source modules and legacy aliases

The policy and updated rules MUST compare source modules using canonical values.

#### Scenario: Canonical source modules

- **WHEN** source module is evaluated internally
- **THEN** comparisons use normalized values `PRODUCCION`, `WORKFLOW` or `DOCUARCHI`
- **AND** normalization is performed with `DeleteSourceModuleCatalog.TryNormalize`

#### Scenario: Legacy aliases remain compatible

- **WHEN** source module is `GD_PRODUCCION`
- **THEN** it is treated as `PRODUCCION`
- **AND** when source module is `DA_CONSULTA_LIBRE`
- **THEN** it is treated as `DOCUARCHI`

### Requirement: Observability

Override decisions MUST be auditable through structured logs.

#### Scenario: Override decision is logged

- **WHEN** `DeleteOverridePolicy` evaluates a rule
- **THEN** logs include `requestId`, `sourceModule`, `ruleCode`, `permissionCode`, `overrideRequested`, `overrideGranted`, `overrideDenied`, `decisionReason`, `usuarioId`, `idAlmacen`, `nombreGabinete` and `durationMs`

### Requirement: DI registration

The API composition root MUST register the override policy.

#### Scenario: Dependency injection resolves policy

- **WHEN** `DocuArchi.Api` starts
- **THEN** `IDeleteOverridePolicy` resolves to `DeleteOverridePolicy`
- **AND** no service depends on API/MVC types for the policy implementation

### Requirement: E2E Agent coverage

The change MUST provide explicit E2E fixtures for observable delete override scenarios.

#### Scenario: E2E fixtures exist

- **WHEN** SCRUM-239 implementation is complete
- **THEN** `Tools/e2e-agent/fixtures/` contains `scrum-215-delete-override-*.inputs.json` fixtures for the observable matrix
- **AND** each fixture documents expected HTTP status, expected code, source module, permissions and data preconditions

#### Scenario: Destructive allow cases are guarded

- **WHEN** an E2E fixture expects HTTP 200 / delete success
- **THEN** the fixture identifies disposable seed data
- **AND** execution is skipped or documented if safe seed data is unavailable

### Requirement: Complete E2E matrix from source document

The OpenSpec change MUST track the full E2E Agent matrix required by `SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`.

#### Scenario Outline: Required E2E fixture is declared

- **WHEN** the E2E Agent fixture matrix is reviewed
- **THEN** fixture `<fixture>` exists or is explicitly marked pending with reason
- **AND** the fixture describes scenario `<scenario>`
- **AND** it defines source module `<sourceModule>`
- **AND** it declares expected HTTP `<httpStatus>`
- **AND** it declares expected code `<expectedCode>`
- **AND** it declares override decision `<overrideDecision>`

Examples:

| fixture | scenario | sourceModule | httpStatus | expectedCode | overrideDecision |
|---|---|---|---|---|---|
| `scrum-215-delete-not-found.inputs.json` | Documento inexistente | `PRODUCCION` | `404` | `DELETE_NOT_FOUND` | `Deny` |
| `scrum-215-delete-already-removed.inputs.json` | Documento ya eliminado | `PRODUCCION` | `409` | `DELETE_ALREADY_REMOVED` | `Deny` |
| `scrum-215-delete-shared-active.inputs.json` | Compartido activo | `PRODUCCION` | `409` | `DEL-BIZ-SHARED-ACTIVE` | `Deny` |
| `scrum-215-delete-production-radicado-active.inputs.json` | Produccion + radicado activo | `PRODUCCION` | `409` | `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE` | `Deny` |
| `scrum-215-delete-workflow-blocked-produccion.inputs.json` | Workflow activo desde produccion | `PRODUCCION` | `409` | `DELETE_WORKFLOW_BLOCKED` | `Deny` |
| `scrum-215-delete-workflow-blocked-docuarchi.inputs.json` | Workflow activo desde DocuArchi | `DOCUARCHI` | `409` | `DELETE_WORKFLOW_BLOCKED` | `Deny` |
| `scrum-215-delete-radicado-inventory-deny.inputs.json` | Inventario/radicado sin master | `PRODUCCION` | `409` | `DELETE_RADICADO_INVENTORY_BLOCKED` | `Deny` |
| `scrum-215-delete-radicado-inventory-allow.inputs.json` | Inventario/radicado con master | `PRODUCCION` | `200` | `DELETE_OK` | `Allow` |
| `scrum-215-delete-radicado-inventory-docuarchi-deny.inputs.json` | Inventario/radicado modulo incorrecto | `DOCUARCHI` | `409/403` | `no debe permitir override` | `Deny` |
| `scrum-215-delete-expediente-blocked-master.inputs.json` | Expediente cerrado con master | `PRODUCCION` | `409` | `DELETE_EXPEDIENTE_BLOCKED` | `Deny` |
| `scrum-215-delete-expediente-blocked-firma.inputs.json` | Expediente cerrado con permiso firma | `PRODUCCION` | `409` | `DELETE_EXPEDIENTE_BLOCKED` | `Deny` |
| `scrum-215-delete-signed-document-deny.inputs.json` | Documento firmado sin firma master | `PRODUCCION` | `409` | `DELETE_SIGNED_DOCUMENT_BLOCKED` | `Deny` |
| `scrum-215-delete-signed-document-allow.inputs.json` | Documento firmado con firma master | `PRODUCCION` | `200` | `DELETE_OK` | `Allow` |
| `scrum-215-delete-signed-document-master-deny.inputs.json` | Documento firmado con master registro | `PRODUCCION` | `409` | `DELETE_SIGNED_DOCUMENT_BLOCKED` | `Deny` |
| `scrum-215-delete-signed-versions-deny.inputs.json` | Versiones firmadas sin firma master | `PRODUCCION` | `409` | `DELETE_SIGNED_VERSIONS_BLOCKED` | `Deny` |
| `scrum-215-delete-signed-versions-allow.inputs.json` | Versiones firmadas con firma master | `PRODUCCION` | `200` | `DELETE_OK` | `Allow` |
| `scrum-215-delete-signed-versions-master-deny.inputs.json` | Versiones firmadas con master registro | `PRODUCCION` | `409` | `DELETE_SIGNED_VERSIONS_BLOCKED` | `Deny` |
| `scrum-215-delete-snapshot-inconsistent.inputs.json` | Snapshot inconsistente | `PRODUCCION` | `409` | `DELETE_SNAPSHOT_INCONSISTENT` | `Deny` |
| `scrum-215-delete-workflow-owner-allow.inputs.json` | WORKFLOW owner login match | `WORKFLOW` | `200` | `DELETE_OK` | `No aplica` |
| `scrum-215-delete-workflow-owner-deny.inputs.json` | WORKFLOW no owner sin master | `WORKFLOW` | `403` | `DELETE_FORBIDDEN_OWNER` | `No aplica` |
| `scrum-215-delete-docuarchi-eliminar-registro.inputs.json` | DOCUARCHI permiso normal | `DOCUARCHI` | `200` | `DELETE_OK` | `No aplica` |
| `scrum-215-delete-docuarchi-master.inputs.json` | DOCUARCHI master registro | `DOCUARCHI` | `200` | `DELETE_OK` | `No aplica` |
| `scrum-215-delete-docuarchi-no-idusuario.inputs.json` | DOCUARCHI sin IdUsuarioDa | `DOCUARCHI` | `403` | `DELETE_FORBIDDEN_OWNER` | `No aplica` |
| `scrum-215-delete-docuarchi-no-gabinete-permission.inputs.json` | DOCUARCHI sin permiso gabinete | `DOCUARCHI` | `403` | `DELETE_FORBIDDEN_OWNER` | `No aplica` |
| `scrum-215-delete-produccion-alias.inputs.json` | Alias legacy produccion | `GD_PRODUCCION` | `same-as-produccion` | `normalizado` | `Compat` |
| `scrum-215-delete-docuarchi-alias.inputs.json` | Alias legacy DocuArchi | `DA_CONSULTA_LIBRE` | `same-as-docuarchi` | `normalizado` | `Compat` |
| `scrum-215-delete-source-invalid-radicacion.inputs.json` | Modulo invalido | `RADICACION` | `400` | `DELETE_RUNTIME_INVALID` | `Deny` |

### Requirement: E2E execution evidence

E2E execution evidence MUST separate agent unit validation, dry-run planning and destructive real execution.

#### Scenario: Agent suite evidence is available

- **WHEN** SCRUM-239 validation is reviewed
- **THEN** `npm.cmd --prefix Tools/e2e-agent test` result is recorded
- **AND** failures are reported before archive

#### Scenario: Dry-run cannot authenticate

- **WHEN** dry-run cannot authenticate against local API
- **THEN** the report path and failure reason are documented
- **AND** no mutation is treated as executed
- **AND** the archive remains blocked unless the E2E gap is formally accepted

#### Scenario: Real E2E skipped for missing disposable seed

- **WHEN** a real E2E delete scenario lacks disposable seed data
- **THEN** the fixture is marked skipped with reason
- **AND** the expected preconditions are documented
- **AND** no successful delete is executed against non-disposable data

### Requirement: Technical documentation compliance

StorageEngine documentation MUST be audit-ready against the source ticket.

#### Scenario: Documentation maps source requirements to artifacts

- **WHEN** `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-DeleteOverridePolicy.md` is reviewed
- **THEN** it includes objective, surgical scope, base authorization vs override, decision diagram, policy contract, default deny, `NeverOverride`, DI and residual risks
- **AND** it includes a compliance table against `SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md`

#### Scenario: E2E documentation is complete

- **WHEN** `SCRUM-215-E2E-Agent-DeleteOverridePolicy.md` is reviewed
- **THEN** it lists all required fixtures
- **AND** it lists preconditions, commands, expected response, report paths, classifications and skipped reasons

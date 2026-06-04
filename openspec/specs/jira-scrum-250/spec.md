# jira-scrum-250 Specification

## Purpose
TBD - created by archiving change scrum-250-implementacion-anexo-respuesta-almacenam. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-250.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-250

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in `openspec/context/OPSXJ_BACKEND_RULES.md`.

#### Scenario: Missing implementation constraints
- **WHEN** proposal, design, or tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, `AppResponses` response shape, try/catch handling and test requirements

### Requirement: Optional response-radicado attachment metadata in storage request
The StorageEngineV2 storage request MUST accept optional response-radicado attachment metadata without breaking existing storage clients.

#### Scenario: Existing storage request remains compatible
- **WHEN** `AlmacenarDocumentoRequest.AnexoRespuesta` is null
- **THEN** the existing storage flow behaves as before
- **AND** no row is inserted in `ra_anexos_respuesta`

#### Scenario: Valid anexo metadata is accepted
- **WHEN** `AnexoRespuesta` contains a valid `IdRespuestaRadicado` and resolvable file metadata
- **THEN** the request proceeds to transactional storage

#### Scenario: Functional metadata is not persisted
- **WHEN** `TipoAdjunto` or `Observacion` are sent
- **THEN** they are treated as non-persistent functional metadata
- **AND** no implementation adds or writes non-existing columns for those values

### Requirement: Source-of-truth table constraints are enforced
The implementation MUST persist only the real columns from `ra_anexos_respuesta` and MUST validate the known table shape before mutating when schema validation is available.

#### Scenario: Persisted columns are limited to real table
- **WHEN** an anexo relation is inserted
- **THEN** only `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`, `id_imagen_gabinete`, `nombre_gabinete`, and `nombre_archivo` are persisted

#### Scenario: Table schema mismatch blocks mutation
- **WHEN** runtime validation detects a mismatch against the documented PK, FK, NOT NULL or length constraints
- **THEN** storage is rejected before commit
- **AND** no partial document, inventory, expediente, index, workflow or audit artifacts remain

### Requirement: Runtime validation for anexo response metadata
The system MUST validate all required request and transaction fields before inserting the anexo relation.

#### Scenario: Invalid anexo payload is rejected
- **WHEN** `AnexoRespuesta` is present with `IdRespuestaRadicado <= 0`
- **THEN** the system returns a controlled validation error with code `STORAGE_ANEXO_RESPUESTA_INVALID`

#### Scenario: Invalid storage metadata is rejected
- **WHEN** `idAlmacen <= 0`, `nombreGabinete` is blank or longer than 10, or `nombreArchivo` is blank
- **THEN** the system returns a controlled validation error with code `STORAGE_ANEXO_RESPUESTA_INVALID`

#### Scenario: Long frontend filename is normalized
- **WHEN** `AnexoRespuesta.NombreArchivo` exceeds the `ra_anexos_respuesta.nombre_archivo` limit
- **THEN** the backend trims and truncates the value to 120 characters before insert
- **AND** the storage request is not rejected only because the original device filename was longer than 120 characters

#### Scenario: Invalid filename characters are rejected
- **WHEN** `nombreArchivo` contains invalid control or path characters
- **THEN** the system returns a controlled validation error
- **AND** no anexo relation is inserted

### Requirement: Parent response validation
The system MUST validate that `IdRespuestaRadicado` references an existing eligible `ra_respuesta_radicado` record before inserting the relation.

#### Scenario: Response does not exist
- **WHEN** the parent response is not found
- **THEN** the system returns `STORAGE_ANEXO_RESPUESTA_NOT_FOUND`
- **AND** the full storage transaction rolls back

#### Scenario: Response is inactive or not eligible
- **WHEN** repository validation determines the response is inactive, anulled, cancelled or does not admit anexos
- **THEN** the system returns `STORAGE_ANEXO_RESPUESTA_INACTIVE`
- **AND** the full storage transaction rolls back

### Requirement: Duplicate anexo relation is blocked
The system MUST prevent duplicate `ra_anexos_respuesta` rows for the same response, storage id and cabinet.

#### Scenario: Duplicate relation
- **WHEN** a row already exists for `IdRespuestaRadicado + id_imagen_gabinete + nombre_gabinete`
- **THEN** the operation returns HTTP 409
- **AND** `meta.status` is `business`
- **AND** the error code is `STORAGE_ANEXO_RESPUESTA_DUPLICATED`
- **AND** the full storage transaction rolls back

### Requirement: Anexo relation participates in StorageEngineV2 transaction
The anexo relation insert MUST use the same `IDbConnection` and `IDbTransaction` used by `StorageTransactionCoordinator`.

#### Scenario: Valid relation commits atomically
- **WHEN** storage succeeds with valid `AnexoRespuesta`
- **THEN** the document storage artifacts and the `ra_anexos_respuesta` row are committed together

#### Scenario: Anexo insert failure rolls back all storage artifacts
- **WHEN** validation, FK, duplicate or insert failure occurs during anexo relation insertion
- **THEN** the transaction rolls back
- **AND** no cabinet, inventory, expediente, index, workflow or audit orphan remains

#### Scenario: Earlier storage failure does not insert anexo
- **WHEN** inventory, expediente, index or workflow storage fails before anexo insertion
- **THEN** no `ra_anexos_respuesta` row is inserted

### Requirement: Optional cabinet metadata for TRD, expediente and unidad
StorageEngineV2 MUST treat TRD, expediente and unidad-conservacion cabinet metadata as optional nullable metadata, even when the cabinet supports those columns through legacy options.

#### Scenario: TRD applies but frontend sends no TRD values
- **WHEN** `APLICA_TRD = 1` for the cabinet
- **AND** `Trd` is null or its fields are null
- **THEN** storage validation does not reject the request only for missing TRD values

#### Scenario: Expediente/unidad applies but frontend sends no values
- **WHEN** `ASIGNA_UNIDAD = 1` for the cabinet
- **AND** `Expediente` is null or contains null IDs
- **THEN** storage validation does not reject the request only for missing expediente/unidad values

#### Scenario: Expediente and unidad are sent together
- **WHEN** `IdExpediente > 0` and `IdUnidadConservacion > 0` are sent in the same request
- **THEN** validation allows both values
- **AND** the transaction updates both legacy counters when legacy processing applies
- **AND** cabinet metadata maps `IdExpediente` to `ID_EXPEDIENTE`, `NombreExpediente` to `EXPEDIENTE`, `IdUnidadConservacion` to `ID_UNIDAD_CONSERVACION`, and `NombreUnidadConservacion` to `UNIDADCONSERVA`

#### Scenario: Informed expediente or unidad lacks class
- **WHEN** `IdExpediente > 0` or `IdUnidadConservacion > 0`
- **AND** `IdClaseDocumento` is missing or not greater than zero
- **THEN** validation returns the corresponding class-required error before transaction

### Requirement: DapperCrudEngine and QueryOptions only
The new repository write path MUST use `DapperCrudEngine` and `QueryOptions` and MUST NOT use manual SQL execution.

#### Scenario: Repository implementation is reviewed
- **WHEN** the anexo write repository is inspected
- **THEN** it does not use direct `ExecuteAsync`, `QueryAsync`, `ExecuteScalarAsync`, SQL interpolation, or SQL concatenation
- **AND** all DB access goes through `IDapperCrudEngine` with `QueryOptions`

### Requirement: Error catalog and AppResponses contract
The system MUST expose controlled anexo response storage errors using an explicit catalog and the existing `AppResponses` response shape.

#### Scenario: Known business error
- **WHEN** a known anexo validation or duplicate condition occurs
- **THEN** the response includes a catalog code, user-safe message, HTTP status and `meta.status`

#### Scenario: Unexpected error
- **WHEN** an unexpected exception occurs
- **THEN** the response uses `STORAGE_ANEXO_RESPUESTA_UNEXPECTED`
- **AND** stack traces and SQL details are not returned to clients

### Requirement: Mutation report and observability
The system MUST produce an operational mutation report and structured logs for the anexo relation path.

#### Scenario: Successful relation creation is logged
- **WHEN** an anexo relation is created
- **THEN** logs include request id, id storage, cabinet, response id, filename, rows affected, duration and created flag

#### Scenario: Rollback is logged
- **WHEN** anexo validation or insert failure causes rollback
- **THEN** logs include rollback flag, mutation step, error code and duration

### Requirement: Documentation and ADR
The change MUST include technical documentation and an ADR for future delete behavior.

#### Scenario: Technical docs are complete
- **WHEN** SCRUM-250 is ready for publish
- **THEN** docs include architecture, detailed implementation, frontend integration, tests, observability, metadata, ADR and Mermaid sequence/classes/states diagrams

#### Scenario: Delete behavior is documented
- **WHEN** the ADR is reviewed
- **THEN** it defines whether delete cleans, blocks, cascades or preserves historical evidence for `ra_anexos_respuesta`

### Requirement: Automated and E2E evidence
The implementation MUST include unit, contract, integration or skipped-with-reason, and E2E evidence where fixtures are available.

#### Scenario: Unit and contract tests cover core behavior
- **WHEN** tests run
- **THEN** they cover null anexo, valid anexo, partial DTOs, invalid lengths, parent not found, inactive parent, duplicate, FK invalid and rollback

#### Scenario: Integration tests use real MySQL or document skip reason
- **WHEN** Docker/Testcontainers is available
- **THEN** integration tests validate real insert, FK, duplicate and rollback with `ra_respuesta_radicado` and `ra_anexos_respuesta`
- **WHEN** Docker/Testcontainers is unavailable
- **THEN** tests are skipped with an explicit reason and documented evidence

#### Scenario: E2E verifies real storage relation
- **WHEN** `Tools/e2e-agent` runs against a configured local API and fixtures
- **THEN** it verifies cabinet storage, inventory/expediente when applicable, `logdocuarchi`, and `ra_anexos_respuesta`


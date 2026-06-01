# jira-scrum-236 Specification

## Purpose
Define the corrected source of truth and expected business behavior for DeleteDocumento expediente restrictions, ensuring closed or inactive expedientes block deletion after resolving the production document record from `idAlmacen + nombreGabinete`.

## Requirements
### Requirement: Traceability to Jira issue
The change artifacts MUST keep traceability between this OpenSpec change and Jira issue SCRUM-236.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-236

### Requirement: Expediente delete validation source of truth
The delete restriction flow MUST resolve expediente state from the production document record, not directly from `idAlmacen`.

#### Scenario: Resolve expediente from production document record
- **GIVEN** a delete request with `idAlmacen` and `nombreGabinete`
- **WHEN** expediente state is resolved
- **THEN** the system first resolves `registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL` using `ID_DOCUMENTO_DOCUARCHI_ALMACEN = idAlmacen` and `NOMBRE_GABINETE = nombreGabinete`
- **AND** uses that production record id to query `ra_cert_indice_expediente`
- **AND** uses the linked `expediente_archivo_ID_EXPEDIENTE` to query `expediente_archivo`

#### Scenario: Do not use idAlmacen as production record id
- **WHEN** resolving expediente state for delete
- **THEN** the system MUST NOT query `ra_cert_indice_expediente.registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL` with raw `idAlmacen`

### Requirement: Closed or inactive expediente blocks delete
The delete restriction flow MUST block deletion when any linked expediente is closed, inactive, or has no active state.

#### Scenario: Closed expediente blocks delete
- **GIVEN** a document has a production record linked to an expediente
- **AND** `expediente_archivo.ESTADO_EXPEDIENTE != 1`
- **WHEN** the delete restriction pipeline evaluates the request
- **THEN** deletion is blocked
- **AND** the response contains code `DELETE_EXPEDIENTE_BLOCKED`
- **AND** the HTTP status maps to `409`
- **AND** the business message is `Documento asociado a expediente cerrado o inactivo. Eliminación bloqueada.`

#### Scenario: Null expediente state blocks delete
- **GIVEN** a document has a production record linked to an expediente
- **AND** `expediente_archivo.ESTADO_EXPEDIENTE` is null
- **WHEN** the delete restriction pipeline evaluates the request
- **THEN** deletion is blocked with `DELETE_EXPEDIENTE_BLOCKED`

#### Scenario: Active expediente allows expediente rule
- **GIVEN** a document has a production record linked to an expediente
- **AND** all linked expedientes have `ESTADO_EXPEDIENTE = 1`
- **WHEN** the delete restriction pipeline evaluates the expediente rule
- **THEN** the expediente rule allows the request to continue

### Requirement: Missing expediente relation does not block
The expediente rule MUST allow the request to continue when the document has no resolvable expediente relation.

#### Scenario: Production document record does not exist
- **GIVEN** no `registro_producion_documental` row exists for `idAlmacen` and `nombreGabinete`
- **WHEN** the expediente state is resolved
- **THEN** the resolver treats the document as having no expediente relation
- **AND** the expediente rule allows the request to continue

#### Scenario: Production document exists without expediente index
- **GIVEN** a production document record exists
- **AND** no `ra_cert_indice_expediente` row exists for that production record id
- **WHEN** the expediente state is resolved
- **THEN** the expediente rule allows the request to continue

#### Scenario: Expediente index points to missing expediente
- **GIVEN** an expediente index row exists
- **AND** the referenced `expediente_archivo` row does not exist
- **WHEN** the expediente state is resolved
- **THEN** the system records a warning/inconsistency signal
- **AND** the expediente rule does not block solely because the expediente row is missing

### Requirement: Data access and runtime validation
The implementation MUST follow repository data-access constraints and validate runtime inputs before querying.

#### Scenario: QueryOptions only
- **WHEN** repository code is implemented for SCRUM-236
- **THEN** it uses `DapperCrudEngine` with `QueryOptions`
- **AND** it does not use raw SQL, SQL string concatenation, `QueryAsync`, or `ExecuteAsync`

#### Scenario: Invalid runtime inputs
- **WHEN** `idAlmacen <= 0`, `nombreGabinete` is empty, or `nombreGabinete` is not a valid SQL identifier
- **THEN** the resolver returns a controlled validation/failure path consistent with existing repository patterns
- **AND** does not execute unsafe database access

### Requirement: Compatibility with existing delete restrictions
The SCRUM-236 change MUST preserve existing delete restriction codes, response contracts, endpoint route, and pipeline ordering.

#### Scenario: Existing restriction codes remain unchanged
- **WHEN** SCRUM-236 is implemented
- **THEN** the following codes retain their existing behavior outside expediente resolution: `DELETE_NOT_FOUND`, `DELETE_FORBIDDEN_OWNER`, `DELETE_WORKFLOW_BLOCKED`, `DELETE_RADICADO_INVENTORY_BLOCKED`, `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`, `DELETE_SIGNED_DOCUMENT_BLOCKED`, and `DELETE_SIGNED_VERSIONS_BLOCKED`

#### Scenario: API boundary remains unchanged
- **WHEN** clients call `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`
- **THEN** the route, query parameters, and response contract shape remain unchanged

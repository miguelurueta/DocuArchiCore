## ADDED Requirements

### Requirement: Traceability to Jira issue
The change artifacts MUST keep traceability between this OpenSpec change and Jira issue SCRUM-238.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-238

### Requirement: Workflow delete source of truth
DeleteDocumento workflow blocking MUST be based on `dat_adic_tar{nombreRuta}` functional relation data and MUST NOT block solely because `logdocuarchi.ID_TAREA_WF > 0`.

#### Scenario: Audit task id without workflow relation allows delete evaluation to continue
- **GIVEN** `logdocuarchi.ID_TAREA_WF > 0`
- **AND** no matching row exists in `dat_adic_tar{nombreRuta}` for `INICIO_TAREAS_WORKFLOW_ID_TAREA`
- **WHEN** the workflow delete restriction is evaluated
- **THEN** the workflow rule allows the request to continue
- **AND** `DELETE_WORKFLOW_BLOCKED` is not emitted by that condition

#### Scenario: Functional workflow relation is resolved from route table
- **GIVEN** a delete request has `idAlmacen`, `nombreGabinete`, `idTareaWorkflow`, and `nombreRuta`
- **WHEN** workflow relation is resolved
- **THEN** the resolver queries `dat_adic_tar{nombreRuta}` using `INICIO_TAREAS_WORKFLOW_ID_TAREA = idTareaWorkflow`
- **AND** uses `RADICADO`, `ID_IMAGEN`, and `ID_GABINETE` from that row to determine workflow relation state

### Requirement: Principal workflow document blocking
The workflow rule MUST block only when the document is the principal workflow image and deletion cannot safely maintain the workflow relation.

#### Scenario: Non-principal workflow relation allows delete
- **GIVEN** `dat_adic_tar{nombreRuta}.ID_IMAGEN` exists
- **AND** `ID_IMAGEN != idAlmacen`
- **WHEN** the workflow delete restriction is evaluated
- **THEN** the workflow rule allows the request to continue

#### Scenario: Null or zero workflow image allows delete
- **GIVEN** a matching workflow relation row exists
- **AND** `ID_IMAGEN` is null or `0`
- **WHEN** the workflow delete restriction is evaluated
- **THEN** the workflow rule allows the request to continue

#### Scenario: Principal document without replacement blocks
- **GIVEN** `dat_adic_tar{nombreRuta}.ID_IMAGEN = idAlmacen`
- **AND** no valid replacement document exists in `<nombreGabinete>` for the same `RADICADO`
- **WHEN** the workflow delete restriction is evaluated
- **THEN** deletion is blocked with `DELETE_WORKFLOW_BLOCKED`
- **AND** the HTTP response maps to `409`
- **AND** the message explains that the document is the principal workflow document and has no replacement

#### Scenario: Principal document from non-WORKFLOW source blocks
- **GIVEN** `dat_adic_tar{nombreRuta}.ID_IMAGEN = idAlmacen`
- **AND** a valid replacement document exists
- **AND** `sourceModule` is not `WORKFLOW`
- **WHEN** the workflow delete restriction is evaluated
- **THEN** deletion is blocked with `DELETE_WORKFLOW_BLOCKED`
- **AND** the message explains that the principal workflow document must be deleted from module `WORKFLOW`

### Requirement: Workflow replacement update
When a principal workflow document is deleted from `sourceModule=WORKFLOW` and a valid replacement exists, the delete flow MUST update the workflow relation to the replacement document inside the delete transaction.

#### Scenario: Principal document with replacement from WORKFLOW allows delete
- **GIVEN** `dat_adic_tar{nombreRuta}.ID_IMAGEN = idAlmacen`
- **AND** a valid replacement document exists in `<nombreGabinete>` for the same `RADICADO`
- **AND** `sourceModule = WORKFLOW`
- **WHEN** the workflow delete restriction is evaluated
- **THEN** the workflow rule allows the request to continue
- **AND** the snapshot marks `WorkflowRequiresReplacementUpdate = true`
- **AND** the snapshot carries the replacement document id

#### Scenario: Replacement update happens in delete transaction
- **GIVEN** `WorkflowRequiresReplacementUpdate = true`
- **WHEN** the delete transaction executes
- **THEN** `dat_adic_tar{nombreRuta}.ID_IMAGEN` is updated to `WorkflowReplacementDocumentId`
- **AND** the update uses the same transaction as the logical delete mutations

#### Scenario: Workflow update failure rolls back delete
- **GIVEN** `WorkflowRequiresReplacementUpdate = true`
- **AND** the workflow relation update fails
- **WHEN** the delete transaction executes
- **THEN** the transaction rolls back
- **AND** the document is not partially deleted

### Requirement: Runtime validation for dynamic workflow relation access
The implementation MUST validate all dynamic inputs before DB access and return controlled errors for unsafe or incomplete runtime state.

#### Scenario: Invalid route table name is rejected
- **GIVEN** `nombreRuta` is empty or does not match `^[A-Za-z0-9_]+$`
- **WHEN** workflow relation resolution is attempted
- **THEN** DB access is not executed
- **AND** the request is blocked with `DELETE_RUNTIME_INVALID`

#### Scenario: Invalid gabinete table name is rejected
- **GIVEN** `nombreGabinete` is empty or does not match `^[A-Za-z0-9_]+$`
- **WHEN** replacement lookup is attempted
- **THEN** DB access is not executed
- **AND** the request is blocked with `DELETE_RUNTIME_INVALID`

#### Scenario: Replacement document already deleted is not valid
- **GIVEN** a replacement candidate exists for the workflow radicado
- **AND** that candidate is already deleted or has inconsistent delete state
- **WHEN** the workflow delete restriction is evaluated
- **THEN** the candidate is not used as replacement
- **AND** the principal document remains blocked if no other valid replacement exists

### Requirement: Data access policy
Workflow delete relation implementation MUST use `DapperCrudEngine` and `QueryOptions` only.

#### Scenario: Repository uses approved data access
- **WHEN** workflow relation repository methods read or update workflow relation data
- **THEN** they use `DapperCrudEngine` with `QueryOptions`
- **AND** they do not use raw SQL, direct `QueryAsync`, direct `ExecuteAsync`, SQL interpolation, or unvalidated SQL identifiers

### Requirement: Delete pipeline compatibility
SCRUM-238 MUST preserve DeleteDocumento endpoint, AppResponses contract, existing error codes, and rule ordering outside the workflow decision change.

#### Scenario: API boundary remains unchanged
- **WHEN** clients call `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`
- **THEN** the route, query parameters, authentication expectations, and AppResponses shape remain unchanged

#### Scenario: Other delete restrictions remain unchanged
- **WHEN** SCRUM-238 is implemented
- **THEN** unrelated restrictions continue to emit their existing codes and messages
- **AND** expediente, radicado/inventory, signed-document, shared-document, already-deleted, not-found, and ownership behavior are not changed

### Requirement: Observability and controlled failures
Workflow relation resolution and replacement update MUST log structured operational evidence and avoid leaking stack traces to API clients.

#### Scenario: Successful workflow relation resolution logs context
- **WHEN** workflow relation is resolved
- **THEN** logs include request id, document id, gabinete, source module, workflow task id, route id/name, relation status, replacement status, replacement id, and duration

#### Scenario: Resolution failure returns controlled error
- **GIVEN** workflow relation resolution fails unexpectedly
- **WHEN** the workflow delete restriction is evaluated
- **THEN** the API returns a controlled failure response
- **AND** the public response does not include a stack trace
- **AND** technical details are captured in structured logs

### Requirement: Existing technical documentation is kept current
SCRUM-238 MUST update the existing DeleteDocumento StorageEngine technical documentation and final architecture diagrams, not only create a ticket-specific note.

#### Scenario: Architecture documentation reflects workflow relation resolver
- **WHEN** SCRUM-238 implementation is completed
- **THEN** the documentation under `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/` reflects `WorkflowDeleteRelationResolver`, `IWorkflowDeleteRelationRepository`, `dat_adic_tar{nombreRuta}`, and transactional replacement update where applicable

#### Scenario: Rule and transaction function docs are updated
- **WHEN** `DeleteWorkflowStateRule` and `StorageDeleteTransactionCoordinator` behavior changes
- **THEN** their function READMEs under `Arquitectura-Final/10-DeleteWorkflowStateRule-EvaluateAsync/` and `Arquitectura-Final/14-StorageDeleteTransactionCoordinator-ExecuteAsync/` are updated with the new workflow decision and rollback behavior

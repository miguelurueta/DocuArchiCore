# jira-scrum-358 Specification

## Purpose
Define the SCRUM-358 behavior that blocks deleting an external tercero/remitente once it is referenced by a radicacion.

## Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-358.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-358

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Delete tercero must block radicacion references
The `DELETE /api/PlantillaRadicado/terceros/{idRegistro}` flow MUST block deletion when the tercero/remitente externo is already used by a radicacion template related to the request `idScript`.

#### Scenario: External tercero is stored in radicacion template
- **GIVEN** `ra_script_actividades` resolves a radicacion template for the `idScript`
- **AND** that dynamic radicacion table contains a row with `Destinatario_Externo_id_Dest_Ext = idRegistro`
- **WHEN** the delete tercero endpoint is executed
- **THEN** the service returns a functional delete-block response
- **AND** the dynamic validation record is not deleted

#### Scenario: Internal destinatario column does not contain tercero id
- **GIVEN** the radicacion row contains `Destinatario_Externo_id_Dest_Ext = idRegistro`
- **AND** `remit_dest_interno_id_remit_dest_int` is null, empty, or contains another value
- **WHEN** the repository checks radicacion references
- **THEN** it still detects the reference through `Destinatario_Externo_id_Dest_Ext`
- **AND** it does not rely on `remit_dest_interno_id_remit_dest_int` as the primary criterio for external tercero deletion

### Requirement: Existing delete contract remains stable
The API MUST keep the existing controller, DTO, service, DI and error contract for tercero deletion.

#### Scenario: Tercero has no related guides, radicados or validation-radicacion relation
- **WHEN** the delete endpoint succeeds
- **THEN** it returns `AppResponses<TerceroOperacionResponseDto>`
- **AND** includes `rowTom` for frontend selector cleanup

#### Scenario: Tercero has related radicacion template
- **WHEN** the delete endpoint blocks because a radicacion template references the tercero
- **THEN** it returns a sanitized `AppResponses<TerceroOperacionResponseDto>` error
- **AND** includes `Code`, `UserMessage`, `requestId` and `metaStatus`
- **AND** does not expose SQL, physical paths, stack traces, tokens or raw `ex.Message`

### Requirement: Real E2E evidence
The change MUST include real E2E evidence for the reported regression using API, JWT and MySQL data.

#### Scenario: SCRUM-358 live E2E blocks delete after radicacion
- **WHEN** `RUN_SCRUM358_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum358BloqueoEliminarTerceroRadicado.live.e2e.test.js` runs against a configured local API
- **THEN** it creates a tercero through `POST /api/PlantillaRadicado/terceros`
- **AND** it registers a real radicacion through `POST /api/radicacion/registrar-entrante`
- **AND** it verifies `Destinatario_Externo_id_Dest_Ext = idRegistro` in the dynamic radicacion table
- **AND** deleting the tercero returns `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES`
- **AND** the tercero remains persisted until cleanup runs

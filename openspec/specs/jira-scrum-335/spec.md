# jira-scrum-335 Specification

## Purpose
TBD - created by archiving change scrum-335-implementacion-api-eliminar-tercero. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-335.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-335

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Delete tercero API
The system MUST expose `DELETE /api/PlantillaRadicado/terceros/{idRegistro}` to delete a tercero/remitente record from the validation template resolved by `idScript`.

#### Scenario: Successful delete returns selector cleanup data
- **GIVEN** the caller has claim `defaulalias` and permission `ra.interna.tercero.eliminar`
- **AND** `idRegistro` and request body `idScript` are greater than zero
- **AND** the active script resolves one validation template with a configured primary key
- **AND** exactly one record exists for that primary key
- **WHEN** the caller sends `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`
- **THEN** the API returns `200 OK` with `AppResponses<TerceroOperacionResponseDto>`
- **AND** the response includes `idScript`, `idRegistro`, `rowTom.idValue` and `rowTom.texValue` when display fields are available
- **AND** the record is deleted using repository access based on `DapperCrudEngine` and `QueryOptions`

#### Scenario: Invalid request is rejected
- **WHEN** `idRegistro <= 0`, `idScript <= 0` or claim `defaulalias` is missing
- **THEN** the API returns `400 BadRequest`
- **AND** the body includes `requestId`, functional `Code`, `UserMessage` and `meta.Status`.

#### Scenario: Missing permission is rejected
- **WHEN** the caller does not have `ra.interna.tercero.eliminar`
- **THEN** the API returns `400 BadRequest`
- **AND** no repository delete operation is executed.

#### Scenario: Record consistency is enforced before delete
- **WHEN** the target record does not exist
- **THEN** the API returns a controlled functional error `TERCEROS_ELIMINAR_NOT_FOUND`
- **WHEN** the primary key lookup returns more than one record
- **THEN** the API returns a controlled functional error `TERCEROS_ELIMINAR_DUPLICATED_PK`

#### Scenario: Delete is blocked when the tercero has envio guides
- **GIVEN** the caller has claim `defaulalias` and permission `ra.interna.tercero.eliminar`
- **AND** `idRegistro` and request body `idScript` are greater than zero
- **AND** the target record exists exactly once in the validation template
- **AND** `ra_guia_interna` contains at least one row where `Destinatario_Ext` equals `idRegistro`
- **WHEN** the caller sends `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`
- **THEN** the API returns `400 BadRequest`
- **AND** the body includes functional code `TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO`
- **AND** no repository delete operation is executed.

#### Scenario: Delete is blocked when radicacion templates reference the tercero
- **GIVEN** the caller has claim `defaulalias` and permission `ra.interna.tercero.eliminar`
- **AND** `idRegistro` and request body `idScript` are greater than zero
- **AND** the target record exists exactly once in the validation template
- **AND** one or more radicacion templates are resolved from `ra_script_actividades` for `idScript`
- **AND** at least one resolved radicacion template has `remit_dest_interno_id_remit_dest_int` equal to `idRegistro`
- **WHEN** the caller sends `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`
- **THEN** the API returns `400 BadRequest`
- **AND** the body includes functional code `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES`
- **AND** metadata includes the referenced template names when available
- **AND** no repository delete operation is executed.

#### Scenario: Delete is blocked when validation template is related to radicacion
- **GIVEN** the caller has claim `defaulalias` and permission `ra.interna.tercero.eliminar`
- **AND** `idRegistro` and request body `idScript` are greater than zero
- **AND** the target record exists exactly once in the validation template
- **AND** `ra_relacion_pla_validacion_pla_radicacion` contains at least one row for the resolved `id_plantilla_validacion` and `id_registro_plantilla_validacion = idRegistro`
- **WHEN** the caller sends `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`
- **THEN** the API returns `400 BadRequest`
- **AND** the body includes functional code `TERCEROS_ELIMINAR_HAS_RADICACION_RELATION`
- **AND** no repository delete operation is executed.


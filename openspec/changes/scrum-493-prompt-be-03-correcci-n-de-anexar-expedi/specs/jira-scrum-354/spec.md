## MODIFIED Requirements

### Requirement: Consulta previa relation actions
The system MUST expose backend actions to annex an expediente and relate radicados from Consulta Previa without using legacy WebForms controls.

#### Scenario: Annex expediente dry-run
- **WHEN** a user posts `radicadoOrigen`, `radicadoDestino`, `modo=agrega` and `confirmar=false` to `/api/radicacion/consulta-previa/anexar-expediente`
- **THEN** the API validates the persisted origin and destination identities against their configured documentary tables without selecting an arbitrary matching row
- **AND** returns `AppResponses<ConsultaPreviaRadicadoAnexarExpedienteResponseDto>`
- **AND** `aplicado=false`
- **AND** `requiereConfirmacion=true`

#### Scenario: Relate radicados dry-run
- **WHEN** a user posts `radicadoOrigen`, `radicadoDestino`, `modo=agrega`, `tipoRelacion=relacionado` and `confirmar=false` to `/api/radicacion/consulta-previa/relacionar`
- **THEN** the API validates origin and destination against real data
- **AND** returns `AppResponses<ConsultaPreviaRadicadoRelacionResponseDto>`
- **AND** does not persist changes

#### Scenario: Confirmed relation is transactional
- **WHEN** `confirmar=true`
- **THEN** the repository writes the relation inside an explicit transaction
- **AND** commits only if all writes succeed
- **AND** rolls back on repository errors

#### Scenario: Duplicate relation in agrega mode
- **WHEN** the same origin/destination/type relation already exists and mode is `agrega`
- **THEN** the API returns a controlled response with `duplicadoEvitado=true`
- **AND** does not create another duplicate row

#### Scenario: Invalid request is cataloged
- **WHEN** mode or relation type is invalid
- **THEN** the API returns `400` with a `CONSULTA_PREVIA_RELACION_*` code and `requestId`

#### Scenario: Missing or insufficient authorization
- **WHEN** the token is missing
- **THEN** the API returns `401`
- **WHEN** the token lacks the required RA permission or compatible `ra.radicado.editar`
- **THEN** the API returns `403`

#### Scenario: Sanitized errors
- **WHEN** the repository or database returns a technical error
- **THEN** public errors MUST NOT expose SQL, physical paths, tokens, passwords or connection strings

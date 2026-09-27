# jira-scrum-409 Specification

## Purpose
TBD - created by archiving change scrum-409-fix-contexto-pendiente-radicacion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-409.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-409

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Estado activo exposes canonical tipo plantilla tramite
`GET /api/radicacion/pendientes/estado-activo` MUST include `ContextoDocumental.TipoPlantillaTramite` when an active radicacion state exists and its persisted direction is canonical.

#### Scenario: Active incoming radicacion
- **GIVEN** `ra_rad_estados_modulo_radicacion.estado = 0`
- **AND** `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado = 1`
- **WHEN** the authenticated user calls `GET /api/radicacion/pendientes/estado-activo`
- **THEN** the response remains `AppResponses<RadicacionPendienteEstadoActivoDto>`
- **AND** `data.ContextoDocumental.TipoPlantillaTramite` is `RADICACION ENTRANTE`

#### Scenario: Active outgoing radicacion
- **GIVEN** `ra_rad_estados_modulo_radicacion.estado = 0`
- **AND** `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado = 2`
- **WHEN** the authenticated user calls `GET /api/radicacion/pendientes/estado-activo`
- **THEN** `data.ContextoDocumental.TipoPlantillaTramite` is `RADICACION SALIENTE`

#### Scenario: Non canonical persisted direction
- **GIVEN** `ra_rad_estados_modulo_radicacion.estado = 0`
- **AND** `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado` is null, 0, or another unsupported value
- **WHEN** the authenticated user calls `GET /api/radicacion/pendientes/estado-activo`
- **THEN** the endpoint MUST NOT infer the direction from `system_plantilla_radicado.Tipo_Plantilla`
- **AND** `data.ContextoDocumental.TipoPlantillaTramite` is null
- **AND** the endpoint keeps the current success behavior when the rest of the active state is valid

#### Scenario: No active radicacion
- **GIVEN** no `ra_rad_estados_modulo_radicacion.estado = 0` row exists for the resolved radicador user and default plantilla
- **WHEN** the authenticated user calls `GET /api/radicacion/pendientes/estado-activo`
- **THEN** `data.TieneActivoEstado0` is false
- **AND** `data.ContextoDocumental` is null

### Requirement: IdTipoTramite source remains canonical
`ContextoDocumental.IdTipoTramite` MUST continue to be resolved from `tipo_doc_entrante.tipo_tramite` through `ra_rad_estados_modulo_radicacion.tipo_doc_entrante_id_Tipo_Doc_Entrante`.

#### Scenario: Active radicacion includes tipo tramite
- **GIVEN** an active row points to `tipo_doc_entrante.id_Tipo_Doc_Entrante`
- **WHEN** estado-activo maps the response
- **THEN** `data.ContextoDocumental.IdTipoTramite` equals `tipo_doc_entrante.tipo_tramite`
- **AND** the implementation does not use request query/body values to set this field

### Requirement: Estado activo remains read-only and backward compatible
The SCRUM-409 change MUST be additive and MUST NOT mutate radicacion, workflow, or document state.

#### Scenario: Read-only estado activo call
- **WHEN** estado-activo is invoked
- **THEN** no endpoint, controller action, workflow creation, pending state transition, or database schema change is introduced
- **AND** existing fields remain available for current consumers


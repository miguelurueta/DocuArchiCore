# jira-scrum-319 Specification

## Purpose
TBD - created by archiving change scrum-319-api-estado-radicado-activo-contexto. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-319.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-319

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Consulta de estado activo de radicacion
El sistema MUST exponer `GET /api/radicacion/pendientes/estado-activo` para consultar si el usuario autenticado tiene un tramite activo en `ra_rad_estados_modulo_radicacion.estado = 0`.

#### Scenario: Usuario con tramite activo
- **WHEN** el usuario autenticado tiene un registro estado 0 para la plantilla default
- **THEN** la API responde `AppResponses<RadicacionPendienteEstadoActivoDto>` con `success=true`
- **AND** `TieneActivoEstado0=true`
- **AND** `DestinoPostRegistro=documentos`
- **AND** `TieneTramiteDocumentalActivoEstado0=true`
- **AND** incluye `IdEstadoRadicado`, `ConsecutivoRadicado`, `IdTareaWorkflow` y `ContextoDocumental` cuando las fuentes lo permiten

#### Scenario: Usuario sin tramite activo
- **WHEN** no existe registro estado 0 para usuario radicador y plantilla default
- **THEN** la API responde `success=true`
- **AND** `TieneActivoEstado0=false`
- **AND** `DestinoPostRegistro=resumen`
- **AND** `TieneTramiteDocumentalActivoEstado0=false`

#### Scenario: Multiples activos estado 0
- **WHEN** existen multiples registros estado 0 para el mismo usuario radicador y plantilla
- **THEN** la API retorna el registro mas reciente
- **AND** `meta.Status=multiple-active-warning`
- **AND** no cambia estados ni toma pendientes

### Requirement: Seguridad, capas y persistencia
La API MUST validar claims `defaulalias` y `usuarioid`, resolver usuario radicador y plantilla default en service, y consultar persistencia mediante repository con `DapperCrudEngine + QueryOptions`.

#### Scenario: Claims invalidos
- **WHEN** falta `defaulalias` o `usuarioid`, o `usuarioid` no es numerico
- **THEN** la API retorna error controlado sin exponer detalles tecnicos
- **AND** incluye `requestId`, `Code` y `UserMessage`

#### Scenario: Persistencia segura
- **WHEN** el repository construye la consulta
- **THEN** todos los valores dinamicos viajan parametrizados en `RawParameters`
- **AND** no usa SQL concatenado con datos de usuario
- **AND** no usa ASMX ni Session legacy


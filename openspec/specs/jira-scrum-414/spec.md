# jira-scrum-414 Specification

## Purpose
TBD - created by archiving change scrum-414-actualizacion-permisos-expedediente-radi. Update Purpose after archive.
## Requirements
### Requirement: Capacidades derivadas del usuario autenticado
El sistema MUST calcular capacidades únicamente con `ICurrentUserService` y MUST NOT aceptar usuario, alias, permisos o scope desde HTTP.

#### Scenario: Proyección de permisos
- **WHEN** un usuario autenticado consulta `GET /api/gestion-expedientes/capabilities`
- **THEN** `puedeCrear` corresponde a `gd.exp.registrar`
- **AND** `puedeEditar` corresponde a `gd.exp.editar OR gd.manager.gestion`
- **AND** `puedeVerInstrumentosGlobales` corresponde a `gd.manager.gestion`

#### Scenario: Consultar y relacionar
- **WHEN** los endpoints vigentes sólo exigen autenticación
- **THEN** `puedeConsultar` y `puedeRelacionar` son verdaderos
- **AND** la documentación explica que no provienen de una columna legacy inferida

### Requirement: Alcance archivístico efectivo
El sistema MUST resolver `scopeInstrumentos` con `IInstrumentoArchivisticoScopePolicy.ResolveAsync(alias)` y MUST return `ScopeEfectivo`.

#### Scenario: Gestor global
- **WHEN** la política resuelve `GLOBAL`
- **THEN** la respuesta publica `scopeInstrumentos=GLOBAL`

#### Scenario: Áreas autorizadas
- **WHEN** la política resuelve `AREAS_AUTORIZADAS`
- **THEN** la respuesta publica ese valor sin inventar `ORGANIGRAMA`

#### Scenario: Scope no resoluble
- **WHEN** la política rechaza o retorna un scope no soportado
- **THEN** la API responde 403 con `EXPEDIENTE_CAPABILITIES_SCOPE_UNRESOLVED`

### Requirement: Contrato seguro y asíncrono
El endpoint MUST conservar `[Authorize]` y `AppResponses<ExpedienteCapabilitiesDto>`, MUST propagar cancelación y MUST producir errores estables con `Code`, `UserMessage` y requestId sanitizado.

#### Scenario: Contexto inválido
- **WHEN** usuario o alias no pueden resolverse
- **THEN** responde 400 con `EXPEDIENTE_CAPABILITIES_CONTEXT_INVALID`

#### Scenario: Fallo inesperado
- **WHEN** ocurre una excepción no controlada
- **THEN** responde 500 con `EXPEDIENTE_CAPABILITIES_UNEXPECTED_ERROR`
- **AND** no expone SQL, tokens, connection strings, stack traces ni rutas físicas

#### Scenario: Cancelación
- **WHEN** se cancela la solicitud
- **THEN** `OperationCanceledException` se propaga

### Requirement: Sin persistencia adicional
El FIX MUST NOT crear tablas, modelos ni repositorios y MUST NOT consultar directamente `remit_dest_interno_perfil_produccion` desde capabilities.

#### Scenario: Claims ya emitidos
- **WHEN** se modifican permisos persistidos
- **THEN** el usuario debe renovar su JWT para observar claims nuevos

### Requirement: Evidencia verificable
La entrega MUST cumplir `openspec/context/OPSXJ_BACKEND_RULES.md` y MUST incluir matriz unitaria, contrato/DI, prueba documental estructural y E2E real reutilizando `Tools/e2e-agent`.

#### Scenario: Validación documental
- **WHEN** se ejecuta `Scrum414DocumentationContractTests`
- **THEN** falla por diagramas ausentes, sintaxis inválida, tipos inexistentes o firmas incompatibles

#### Scenario: E2E
- **WHEN** se ejecuta el runner contra la API aislada
- **THEN** verifica Swagger, 401 sin token y 200 coherente con los claims del JWT


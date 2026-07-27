## Purpose
Expose and document the Consulta Previa Radicado searchable field structure API for SCRUM-350, including fixed fields, dynamic plantilla metadata, layered backend boundaries, validation, observability and live E2E evidence.

## Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-350.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-350

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Consulta previa estructura endpoint
The system MUST expose a secured REST endpoint to obtain dynamic searchable field metadata for ConsultaPreviaRadicado by plantilla and tipo.

#### Scenario: Successful estructura lookup
- **GIVEN** an authenticated request with valid `defaulalias` and `usuarioid` claims
- **AND** `idPlantilla` references a configured plantilla
- **AND** `tipo` is `entrante` or `saliente`
- **WHEN** `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo={tipo}` is executed
- **THEN** the API returns `200 OK`
- **AND** the body is `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`
- **AND** `data.campos` is an array, never null
- **AND** every campo includes `nombreCampo`, `nombreCanonico`, `etiqueta`, `tipoDato`, `operador`, `orden`, `visible`, `requerido`, `permiteRango`, `esFijo`, `origen` and `opciones`.
- **AND** the response includes fixed searchable fields for `radicado`, `codigoBarras`, `fechaRadicacion`, `remitente`, `destinatario`, `cargoDestinatario`, `areaDestinatario`, `asunto`, `expedienteRelacionado` and `descripcionTramite`.

#### Scenario: Invalid plantilla id
- **WHEN** the endpoint receives `idPlantilla <= 0`
- **THEN** the API returns `400 BadRequest`
- **AND** the functional error code is `CONSULTA_PREVIA_ESTRUCTURA_ID_PLANTILLA_INVALIDO`.

#### Scenario: Invalid tipo
- **WHEN** the endpoint receives a `tipo` different from `entrante` or `saliente`
- **THEN** the API returns `400 BadRequest`
- **AND** the functional error code is `CONSULTA_PREVIA_ESTRUCTURA_TIPO_INVALIDO`.

#### Scenario: Missing required data claim
- **WHEN** the request lacks the required `defaulalias` claim for data access
- **THEN** the API returns a cataloged sanitized error
- **AND** the functional error code is `CONSULTA_PREVIA_ESTRUCTURA_CLAIM_REQUIRED`.

### Requirement: Legacy field normalization
The system MUST normalize legacy Consulta Previa field names to modern canonical names for frontend rendering.

#### Scenario: Legacy names are mapped to canonical names
- **WHEN** metadata contains legacy fields such as `CONSECUTIVO_RADICADO`, `CODIGO_BARRAS`, `FECHA_RADICACION`, `REMITENTE`, `DESTINATARIO`, `CITARADICADO`, `FECHALIMITERESPUESTA`, `Tipo_de_Poblacion`, `Tipo_de_Recepcion`, `CODIGOCLIENTE` or `CAMPO_PLACA`
- **THEN** the public response preserves the original value in `nombreCampo` when needed for later data queries
- **AND** exposes the React-facing canonical value in `nombreCanonico`
- **AND** marks constant fields with `esFijo=true` and `origen=constante`
- **AND** does not expose WebForms control ids or event names.

#### Scenario: WebForms artifacts are not leaked
- **WHEN** the endpoint returns success or error payloads
- **THEN** the payload does not contain `GridView`, `UpdatePanel`, `Hidden`, `Button_`, `REE_`, `FindControl`, `__doPostBack` or HTML WebForms fragments.

### Requirement: Layered backend implementation
The system MUST implement ConsultaPreviaRadicado using Controller -> Service -> Repository boundaries and modular DI.

#### Scenario: Controller delegates to service
- **WHEN** the controller handles the estructura request
- **THEN** it validates route/query parameters and claims
- **AND** delegates business behavior to `IConsultaPreviaRadicadoService`
- **AND** does not contain SQL or direct repository access.

#### Scenario: Service maps metadata to DTO
- **WHEN** the service receives repository metadata
- **THEN** it validates the request, normalizes tipo and legacy field names, maps fields to DTOs and returns `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`.

#### Scenario: Repository uses safe data access
- **WHEN** the repository queries estructura metadata
- **THEN** it uses `DapperCrudEngine` and `QueryOptions`
- **AND** parametrizes `idPlantilla` and `tipo`
- **AND** does not accept table names, column names, SQL, where clauses or order by values from frontend input.

#### Scenario: Dependency injection is modular
- **WHEN** the API starts
- **THEN** `AddConsultaPreviaRadicado(builder.Configuration)` registers the controller dependencies through an extension method
- **AND** `Program.cs` does not grow with individual service/repository registrations for this component.

### Requirement: Error catalog and observability
The system MUST use a ConsultaPreviaRadicado error catalog, descriptor and response factory for public errors.

#### Scenario: Cataloged errors are returned
- **WHEN** validation, repository or unexpected errors occur
- **THEN** the response includes a functional code, user message, requestId and meta status
- **AND** public messages are sanitized.

#### Scenario: Sensitive details are not exposed
- **WHEN** technical exceptions include SQL, paths, tokens, passwords, connection strings or stack traces
- **THEN** the public response omits those details
- **AND** logs remain structured with `requestId`, `usuarioId`, `defaultDbAlias`, `idPlantilla`, `tipo`, `stage`, `durationMs`, `errorCode`, `metaStatus` and `cantidadCampos` when available.

### Requirement: Documentation and validation evidence
The system MUST maintain enterprise documentation, tests and E2E evidence for the new API.

#### Scenario: Technical documentation exists
- **WHEN** the implementation is reviewed
- **THEN** documentation exists under `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-350-estructura-campos-consulta-previa/`
- **AND** it includes requirements model, technical changes, functions, API contract, frontend document, tests, observability, risks and Mermaid diagrams.

#### Scenario: Validation is executed or explicitly blocked by environment
- **WHEN** the change is prepared for publish
- **THEN** build, focal tests, contract/DI tests, OpenSpec validation and the live E2E command are executed and documented
- **OR** any non-executed live E2E has a concrete environment blocker, attempted command, evidence, residual risk and rerun plan documented.

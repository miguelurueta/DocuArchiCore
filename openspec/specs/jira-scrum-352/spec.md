# jira-scrum-352 Specification

## Purpose
TBD - created by archiving change scrum-352-api-detalle-radicado-consulta-previa. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-352.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-352

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Detalle vertical de radicado
The system MUST expose `GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla={idPlantilla}&tipo=entrante|saliente` returning `AppResponses<ConsultaPreviaRadicadoDetalleDto>`.

#### Scenario: Detalle exitoso
- **WHEN** the caller provides a real `radicado`, valid `idPlantilla`, valid `tipo`, JWT and required claims
- **THEN** the response is `200 OK`
- **AND** `success=true`
- **AND** `data.Radicado`, `data.IdPlantilla`, `data.Tipo`, `data.Campos[]`, `data.AccionesDisponibles` and `data.RequestId` are present
- **AND** `data.Campos[]` is never null.

#### Scenario: Validaciones negativas
- **WHEN** `radicado` is empty, `idPlantilla <= 0`, `tipo` is not `entrante|saliente`, or required claims are missing
- **THEN** the API returns a cataloged sanitized error with `requestId`, `Code`, `UserMessage` and `meta.Status`.

#### Scenario: Radicado inexistente
- **WHEN** the radicado does not exist for the selected template and type
- **THEN** the API returns `404` with code `CONSULTA_PREVIA_DETALLE_NOT_FOUND`.

#### Scenario: Detalle desde tabla acreditada sin listado previo
- **WHEN** el documento pertenece a una plantilla con tabla documental diferente y dirección compatible
- **THEN** se contrasta su identidad persistida y se obtiene el detalle desde esa tabla sin query previo ni sustitución por la plantilla operativa

### Requirement: Campos visibles desde metadata
The detail endpoint MUST build visible fields from the existing Consulta Previa structure metadata and MUST NOT expose hidden fields, documents, WebForms artifacts or mutation actions.

#### Scenario: Campos visibles y destacados
- **WHEN** a detail response is built
- **THEN** only visible/consultable fields from the dynamic whitelist are projected
- **AND** hidden metadata fields do not appear in `Campos[]`
- **AND** frequent visible fields such as radicado, fecha, remitente, destinatario, asunto and expediente are marked `Destacado=true` only when present.

#### Scenario: No legacy payload
- **WHEN** a caller inspects the response
- **THEN** it contains no `GridView`, `UpdatePanel`, `Hidden`, `FindControl`, `__doPostBack`, HTML WebForms, SQL, physical paths, tokens, passwords or connection strings.

### Requirement: Repository seguro con DapperCrudEngine
The repository MUST use `DapperCrudEngine` with `QueryOptions`, parameterized values and a service-built whitelist of columns.

#### Scenario: Query segura
- **WHEN** the repository queries the detail
- **THEN** `radicado`, `idPlantilla` and the resolved document ID are bound as parameters; `tipo` is contrasted with accredited configuration direction, never with document modality
- **AND** table/column/alias/where/order SQL are never accepted from frontend input.

### Requirement: E2E real obligatorio
SCRUM-352 MUST include a live E2E test in `Tools/e2e-agent/test/consultaPreviaRadicadoDetalle.live.e2e.test.js`.

#### Scenario: E2E ejecutado
- **WHEN** `RUN_CONSULTA_PREVIA_DETALLE_LIVE_E2E=1` is set and API/DB/auth are available
- **THEN** the test calls the real API with a real JWT and a real radicado discovered from the accredited template configuration and its document table, without assuming rad_gestion or deriving direction from modality
- **AND** writes evidence under `Tools/e2e-agent/reports/consulta-previa-radicado-detalle/`.


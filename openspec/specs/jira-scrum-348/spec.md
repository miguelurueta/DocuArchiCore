# jira-scrum-348 Specification

## Purpose
TBD - created by archiving change scrum-348-implementacion-pruebas-ubicacion-tercero. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-348.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-348

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Ubicacion conditional test hardening
The system MUST include automated tests that protect the conditional location behavior for terceros/remitentes without changing the production API contract.

#### Scenario: Service validates location inputs
- **WHEN** idScript, idPais or idDepartamento are invalid
- **THEN** the service returns AppResponses<T> with TERCEROS_UBICACION_* meta status and requestId
- **AND** repositories are not called for invalid cascade inputs

#### Scenario: Enabled location with incomplete metadata
- **WHEN** Habilita_Ubicacion is enabled but visible location fields are missing
- **THEN** the service returns a controlled functional error
- **AND** it does not throw NullReferenceException

#### Scenario: Historical visible values are not mapped to fake IDs
- **WHEN** an existing tercero stores a visible location value that is not present in the catalog
- **THEN** the response preserves valorActual
- **AND** idValorActual remains null

### Requirement: Contract and Swagger guard
The system MUST test the public backend contract for location metadata and cascade endpoints.

#### Scenario: Controller exposes location endpoints consistently
- **WHEN** tests inspect TercerosPlantillaValidacionController
- **THEN** it has ApiController, Authorize, the canonical terceros route and location HttpGet endpoints
- **AND** each location endpoint documents AppResponses<List<TerceroCampoOpcionDto>> for 200, 400 and 500 responses

#### Scenario: DTO contract remains modern
- **WHEN** tests serialize AppResponses<TerceroFormularioResponseDto> with location metadata
- **THEN** the JSON exposes nombreCampoLegacy, nombreCanonico, etiqueta, control, opciones and dependencia
- **AND** it does not expose drowlist or legacy infrastructure DTO names

### Requirement: Legacy debt guard
The system MUST fail tests if modern production code reintroduces legacy WebForms or drowlist terms in the tercero location implementation.

#### Scenario: Forbidden terms are scanned in production files
- **WHEN** tests scan controller, DTO, service, repository and DI files for tercero location
- **THEN** FindControl, UpdatePanel, Hidden, HiddenField, HtmlInputHidden, DropDownList, drowlist and drowlis are absent
- **AND** Departemento is allowed only as compatibility text, not as modern class, method or DTO name

#### Scenario: DI remains modular
- **WHEN** tests inspect Program.cs and the DI extension
- **THEN** Program.cs calls AddTercerosPlantillaValidacion
- **AND** Program.cs does not register tercero location services/repositories individually


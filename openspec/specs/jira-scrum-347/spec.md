# jira-scrum-347 Specification

## Purpose
TBD - created by archiving change scrum-347-implementacion-tercero-ubicacion. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-347.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-347

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Conditional tercero location metadata
The tercero/remitente form response MUST expose location metadata only from backend configuration and MUST NOT require the frontend to hardcode legacy field names.

#### Scenario: Location disabled by template
- **WHEN** `Habilita_Ubicacion` is not `1` for the `idScript`
- **THEN** the form response contains `ubicacion.habilitada = false` or omits selectable options

#### Scenario: Location enabled by template
- **WHEN** `Habilita_Ubicacion = 1` for the `idScript`
- **THEN** the form response contains `ubicacion.habilitada = true`
- **AND** includes canonical field names `pais`, `departamento`, `municipio`
- **AND** includes legacy field names for persistence compatibility

### Requirement: Cascading catalog endpoints
The API MUST expose controlled catalog endpoints for country, department and municipality options when location is enabled.

#### Scenario: Countries requested
- **WHEN** a caller requests `GET /api/PlantillaRadicado/terceros/ubicacion/paises?idScript={idScript}`
- **THEN** the API validates `idScript`, claim `defaulalias`, permissions and the location gate
- **AND** returns `AppResponses<List<TerceroCampoOpcionDto>>`

#### Scenario: Departments requested by country
- **WHEN** a caller requests departments with `idPais`
- **THEN** the repository filters `depart_radicacion` by `Pais_Radicacion_Id_Pais_Radicacion`

#### Scenario: Municipalities requested by department
- **WHEN** a caller requests municipalities with `idDepartamento`
- **THEN** the repository filters `municipio_radicacion` by `Depart_Radicacion_Id_Depart_Radicacion`

### Requirement: Legacy debt exclusion
The implementation MUST NOT introduce WebForms or drowlist technical debt.

#### Scenario: Productive code review
- **WHEN** productive code is searched
- **THEN** it does not introduce `FindControl`, `UpdatePanel`, `Hidden`, `DropDownList`, `drowlist` or `drowlis`


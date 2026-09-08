## Purpose

Define the backend contract and architecture guarantees for the SCRUM-303 tipologias documentales endpoint used by document upload flows.

## Requirements

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-303.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-303

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements

### Requirement: Standard tipologias documentales endpoint
The system MUST expose `GET /api/gestor-documental/tipologias-documentales` from DocuArchi.Api and return `AppResponses<List<ResponseDropdownDto>>`.

#### Scenario: API receives valid TRD_SERIE request
- **WHEN** the caller sends `contexto=TRD_SERIE` and `idSerie`
- **THEN** the response contains dropdown rows with `Id` and `Descripcion`

### Requirement: Canonical module contexts
The system MUST accept only these canonical uppercase contexts: `PRODUCCION`, `RADICACION`, `WORKFLOW`, `TRD_SERIE`, `TRD_SUBSERIE`, `MIGRACION`.

#### Scenario: Legacy slug context is sent
- **WHEN** the caller sends `radicacion-tramite`
- **THEN** the service rejects the request with `TIPDOC-VAL-CONTEXT-INVALID`

### Requirement: Context parameter validation
The system MUST validate required query parameters per context before querying storage.

#### Scenario: Required context parameter is missing
- **WHEN** `contexto=PRODUCCION` is sent without `idExpediente`
- **THEN** the service returns an AppResponses validation error for `idExpediente`

### Requirement: Canonical public identifier
The system MUST always return `tipo_doc_series.Id_Tipo_Doc_Series` as public `Id` and `tipo_doc_series.Descripcion_Documento` as `Descripcion`.

#### Scenario: Tramite list uses checklist table
- **WHEN** RADICACION or WORKFLOW filters through `ra_dig_tipos_docum_lista_chequeo`
- **THEN** `ID_TIPO_DOCUMENTAL_CHEQUEO` is not exposed or mapped as public `Id`

### Requirement: Modular backend layering
The system MUST keep Controller, DTO, Service, Repository and DI responsibilities in their corresponding projects.

#### Scenario: Dependency injection is reviewed
- **WHEN** composition is inspected
- **THEN** tipologias services are registered from `AddGestorDocumental` and not directly in `Program.cs`

### Requirement: Safe error contract
The system MUST return sanitized AppResponses errors without SQL text, stack traces, local paths or secrets.

#### Scenario: Repository throws an exception
- **WHEN** the repository fails during a tipologias query
- **THEN** the service logs the exception and returns a sanitized error response

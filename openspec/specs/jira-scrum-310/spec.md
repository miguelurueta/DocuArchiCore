# jira-scrum-310 Specification

## Purpose
TBD - created by archiving change scrum-310-servicio-oficce-modelos-dto. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-310.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-310

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Backend constraints are respected
- **WHEN** the implementation is reviewed
- **THEN** Office persistence models live in `MiApp.Models`, DTOs in `MiApp.DTOs`, services in `MiApp.Services`, repositories in `MiApp.Repository`, and DI in a module extension under `DocuArchi.Api`
- **AND** the change does not add public controllers or direct registrations in `Program.cs`

### Requirement: Office persistence model
The system MUST provide typed persistence models for `ra_office_engine_config`, `ra_office_profile_config`, `ra_office_job`, `ra_office_artifact`, and `ra_office_text_chunk`.

#### Scenario: Models represent ra_office tables
- **WHEN** Office data access is implemented
- **THEN** code can reference `OfficeEngineConfig`, `OfficeProfileConfig`, `OfficeJob`, `OfficeArtifact`, and `OfficeTextChunk`

### Requirement: Office configuration resolution
The system MUST resolve an effective Office extraction configuration using active DB profile and active DB engine when available.

#### Scenario: Active DB profile exists
- **WHEN** `IOfficeConfigurationResolver.ResolveAsync` receives a valid request with compatible extension
- **THEN** it returns success with DB `Provider`, `ProfileKey`, `EngineConfigId`, `ProfileConfigId`, and `UsedFallback=false`

#### Scenario: DB profile or engine is unavailable
- **WHEN** no active compatible profile exists or the configured engine is inactive/missing
- **THEN** resolver returns success using `RespuestaHistoricalOfficeExtractionOptions` fallback and `UsedFallback=true`

### Requirement: Office job preparation
The system MUST create Office jobs in `prepared` state without executing real extraction in this increment.

#### Scenario: Prepared job is created
- **WHEN** `CreatePreparedJobAsync` receives a valid request
- **THEN** it persists `ra_office_job` with selected configuration snapshot JSON and returns `OfficeJobId`

### Requirement: Office repositories
Office repositories MUST use `DapperCrudEngine` and `QueryOptions` instead of ad-hoc SQL or EF.

#### Scenario: Repository data access
- **WHEN** Office repositories read or write `ra_office_*`
- **THEN** they build `QueryOptions` with explicit table names, columns, filters and validation fields

### Requirement: Office DI
The system MUST register Office configuration, job, artifact and text chunk services through `AddDocumentProcessing`.

#### Scenario: Dependency injection composition
- **WHEN** `AddDocumentProcessing` is invoked
- **THEN** `IOfficeConfigurationRepository`, `IOfficeJobRepository`, `IOfficeArtifactRepository`, `IOfficeTextChunkRepository`, and `IOfficeConfigurationResolver` are registered as scoped services


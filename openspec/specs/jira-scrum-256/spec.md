# jira-scrum-256 Specification

## Purpose
TBD - created by archiving change scrum-256-desacople-docuarchicore-web. Update Purpose after archive.
## Requirements
### Requirement: Traceability to Jira issue
The change MUST keep traceability between OpenSpec artifacts and Jira issue SCRUM-256.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-256
- **AND** the implementation documentation references the same issue key

### Requirement: DocuArchiCore.Web decoupled from principal solution
The principal solution MUST exclude `DocuArchiCore.Web` when analysis confirms it is not a runtime/productive dependency of the principal build.

#### Scenario: Web shell removed from solution membership
- **GIVEN** `DocuArchiCore.Web` has no required ProjectReference relationship from `DocuArchi.Api`, `DocuArchiCore`, `MiApp.Services`, `MiApp.Repository`, `MiApp.Models`, or `MiApp.DTOs`
- **WHEN** `dotnet sln DocuArchiCore.sln list` is executed after the change
- **THEN** `..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` is not listed
- **AND** the physical `..\DocuArchiCore.Web\DocuArchiCore.Web.csproj` file remains present

#### Scenario: Principal solution still includes productive projects
- **WHEN** `dotnet sln DocuArchiCore.sln list` is executed after the change
- **THEN** the solution still lists `DocuArchiCore.csproj`
- **AND** it still lists `..\DocuArchi.Api\DocuArchi.Api.csproj`
- **AND** it still lists `..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj`
- **AND** it still lists `..\MiApp.DTOs\MiApp.DTOs.csproj`
- **AND** it still lists `..\MiApp.Models\MiApp.Models.csproj`
- **AND** it still lists `..\MiApp.Repository\MiApp.Repository.csproj`
- **AND** it still lists `..\MiApp.Services\MiApp.Services.csproj`

### Requirement: No cross-project Razor dependency to DocuArchiCore.Web
`DocuArchiCore.csproj` MUST NOT depend on Razor support files from `DocuArchiCore.Web`.

#### Scenario: Cross-project _ViewImports link removed
- **WHEN** `DocuArchiCore.csproj` is inspected
- **THEN** it does not include `..\DocuArchiCore.Web\_ViewImports.cshtml`
- **AND** it does not link `_ViewImports.cshtml` from `DocuArchiCore.Web`

#### Scenario: Razor imports preserved locally when required
- **GIVEN** `DocuArchiCore` requires `_ViewImports.cshtml` for local views
- **WHEN** the cross-project link is removed
- **THEN** a local `DocuArchiCore/_ViewImports.cshtml` exists or an equivalent local Razor configuration is documented
- **AND** no dependency back to `DocuArchiCore.Web` is introduced

### Requirement: DocuArchiCore.Abstractions preserved as session contract boundary
The change MUST preserve `DocuArchiCore.Abstractions` and the existing `ISesion*` contracts.

#### Scenario: Session contracts remain available
- **WHEN** the codebase is searched for `ISesionActual`, `ISesionGeneral`, `ISesionDocuArchi`, `ISesionGestionDocumental`, `ISesionRadicacion`, and `ISesionWorkflow`
- **THEN** those contracts remain in `DocuArchiCore.Abstractions`
- **AND** their namespaces are unchanged

#### Scenario: Session DI remains intact
- **WHEN** the application composition roots are reviewed
- **THEN** `SesionActual` remains registered for the existing `ISesion*` interfaces
- **AND** no login/session behavior is changed by this ticket

#### Scenario: Productive projects keep Abstractions references
- **WHEN** project references are listed for `DocuArchi.Api`, `DocuArchiCore`, `MiApp.Services`, and `MiApp.Repository`
- **THEN** required references to `DocuArchiCore.Abstractions` remain
- **AND** no migration to `DocuArchi.Contracts` is performed in SCRUM-256

### Requirement: No functional API or business behavior changes
The change MUST be limited to solution/build hygiene, project reference cleanup, and documentation.

#### Scenario: API contracts unchanged
- **WHEN** the implementation diff is reviewed
- **THEN** no controllers, routes, request DTOs, response DTOs, AppResponses contracts, business services, or repositories are changed for functional behavior

#### Scenario: Web shell not deleted
- **WHEN** the repository is inspected after the change
- **THEN** the `DocuArchiCore.Web` directory and project file still exist outside the principal solution

### Requirement: Build and test validation evidence
The change MUST include reproducible build/test evidence for the decoupling.

#### Scenario: Principal builds pass
- **WHEN** validation is executed
- **THEN** `dotnet build DocuArchiCore.sln --no-restore` passes after any required restore
- **AND** `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` passes
- **AND** `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore` passes
- **AND** `dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore` passes

#### Scenario: Available regression tests pass
- **WHEN** `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore` is executed
- **THEN** tests pass
- **OR** any inability to execute is documented with the exact technical blocker

### Requirement: Audit-ready architecture documentation
The change MUST produce documentation that explains the decision and residual risk.

#### Scenario: Documentation created
- **WHEN** the change is complete
- **THEN** `Docs/Architecture/MultiRepo/SCRUM-256-Desacople-DocuArchiCore-Web.md` exists
- **AND** `Docs/Architecture/MultiRepo/SCRUM-256-Decision-DocuArchiCore-Abstractions.md` exists
- **AND** `Docs/Architecture/MultiRepo/SCRUM-256-Build-Hygiene-Resultado.md` exists

#### Scenario: Documentation contains required evidence
- **WHEN** the documentation is reviewed
- **THEN** it includes before/after reference graphs
- **AND** it includes command results for reference discovery, build, and tests
- **AND** it records warnings and residual risks
- **AND** it states that migration from `DocuArchiCore.Abstractions` to a future shared contracts package is out of scope


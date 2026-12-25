# Multi-Repo Context

- Generated: 2026-12-25T16:16:54.355Z
- OpenSpec root: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\openspec
- Scan root: D:\imagenesda\GestorDocumental\DocuArchiCore
- Repositories found: 7
- Generation: canonical catalog and tracked source inventory; temporary/build directories excluded before inspection.

## Repository Inventory

### DocuArchiCore

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
- Role: coordinator-api-core
- Branch: scrum-454-05-ocr-almacenamiento-integracion-con-co
- Last commit: 03403689c80a5ed2d0dc314ee245b03db0b1887b
- Remote: https://github.com/miguelurueta/DocuArchiCore.git
- Build artifacts:
  - DocuArchiCore.csproj
  - DocuArchiCore.sln
  - Tools/MySqlToSqlServerMigration/MySqlToSqlServerMigration.csproj
  - Tools/documentation-tests/package.json
  - Tools/documentation-tests/source-contract/SourceContract.csproj
  - Tools/e2e-agent/Scrum496.BarreraMySql/Scrum496.BarreraMySql.csproj
  - Tools/e2e-agent/azure-servicebus-probe/AzureServiceBusProbe.csproj
  - Tools/e2e-agent/helpers/Scrum428FixtureToken/Scrum428FixtureToken.csproj
  - Tools/e2e-agent/helpers/Scrum508ExistingData/Scrum508ExistingData.csproj
  - Tools/e2e-agent/helpers/Scrum508Fixture/Scrum508Fixture.csproj
  - Tools/e2e-agent/package.json
  - Tools/email-attachments-ops/EmailAttachmentOps.csproj
  - Tools/email-worker-probe/EmailWorkerProbe.csproj
  - Tools/iis-deploy/package.json
  - Tools/jira-open/code-readability/CodeReadability.csproj
  - Tools/jira-open/package.json
  - tests/EmailRepository.Tests/EmailRepository.Tests.csproj
  - tests/PlantillaPredeterminadaDireccion.Tests/PlantillaPredeterminadaDireccion.Tests.csproj
  - tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj
  - tests/WorkflowRealFaultHost/WorkflowRealFaultHost.csproj
  - wwwroot/MDBLibrary/package.json

### DocuArchi.Api

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api
- Role: api-boundary
- Branch: main
- Last commit: 28ac64260d3fe21f9a35ad24f7630452c9ce3bfe
- Remote: https://github.com/miguelurueta/DocuArchi.Api.git
- Build artifacts:
  - DocuArchi.Api.csproj
  - Tools/jira-open/package.json
  - tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj

### DocuArchiCore.Abstractions

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore.Abstractions
- Role: abstractions-contracts
- Branch: main
- Last commit: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- Remote: https://github.com/miguelurueta/DocuArchiCore.Abstractions.git
- Build artifacts:
  - DocuArchiCore.Abstractions.csproj

### MiApp.DTOs

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs
- Role: dto-contracts
- Branch: main
- Last commit: fae07eef39f63f5e6c7f1b2bf9c5e638c0d80030
- Remote: https://github.com/miguelurueta/MiApp.DTOs.git
- Build artifacts:
  - MiApp.DTOs.csproj
  - Tools/jira-open/package.json
  - tests/MiApp.DTOs.Tests/MiApp.DTOs.Tests.csproj

### MiApp.Models

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models
- Role: domain-data-models
- Branch: main
- Last commit: 80ef130b6d8269de13663deed2429275430db209
- Remote: https://github.com/miguelurueta/MiApp.Models.git
- Build artifacts:
  - MiApp.Models.csproj
  - Tools/jira-open/package.json

### MiApp.Repository

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository
- Role: persistence
- Branch: main
- Last commit: 79fe934c705734be372f7243f0062ae31f6600f5
- Remote: https://github.com/miguelurueta/MiApp.Repository.git
- Build artifacts:
  - MiApp.Repository.csproj
  - Tools/jira-open/package.json
  - tests/MiApp.Repository.Tests/MiApp.Repository.Tests.csproj

### MiApp.Services

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
- Role: application-services
- Branch: main
- Last commit: a505454240cd2442294dc3695ac5fcfd94969c0f
- Remote: https://github.com/miguelurueta/MiApp.Services.git
- Build artifacts:
  - MiApp.Services.csproj
  - Tools/jira-open/package.json
  - tests/MiApp.Services.Tests/MiApp.Services.Tests.csproj

## Coordination Rules

- Reference this file in cross-repository proposals and designs.
- Resolve implementation dependencies and exact commits in the change manifest; do not create empty satellite PRs.
- Preserve local user configuration and untracked work in sibling repositories.
- Keep APIs in DocuArchi.Api, services in MiApp.Services, persistence in MiApp.Repository, models in MiApp.Models and DTOs in MiApp.DTOs.
- Use existing modular dependency injection, Dapper and shared document processing.
- Apply openspec/context/OPSXJ_BACKEND_RULES.md and the coordinator AGENTS.md.
- Carry DOC-01..08, radiografia-v1, LEG-01..08 and applicable ERR-01..08 explicitly in sibling handoffs.
- Local documentation validation does not replace functional tests or repository CI.
- Require CI for every repository with changed code, followed by immutable Core reconstruction and verified local delivery.

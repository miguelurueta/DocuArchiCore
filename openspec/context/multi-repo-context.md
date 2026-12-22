# Multi-Repo Context

- Generated: 2026-12-22T15:04:57.654Z
- OpenSpec root: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\openspec
- Repositories found: 7
- Scan root: D:\imagenesda\GestorDocumental\DocuArchiCore
- Generation: catalog and tracked source inventory; excludes .tmp, bin, obj and node_modules before inspection.

## Repository Inventory

### DocuArchiCore

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
- Branch: scrum-433-agente-redactor-respuesta-indexacion
- Last commit: ebd3ba2c071e2e5d56d53c9cc5c9584f4c37b578 | 2026-12-18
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
- Branch: scrum-433-agente-redactor-respuesta-indexacion
- Last commit: cf0723382b66f83c90ea4f21bb1437bb6c119af7 | 2026-12-22
- Remote: https://github.com/miguelurueta/DocuArchi.Api.git
- Build artifacts:
  - DocuArchi.Api.csproj
  - Tools/jira-open/package.json
  - tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj

### DocuArchiCore.Abstractions

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore.Abstractions
- Branch: main
- Last commit: d3208150e16bdebeeddbbb50b018fedd77f0fd65 | 2026-06-14
- Remote: https://github.com/miguelurueta/DocuArchiCore.Abstractions.git
- Build artifacts:
  - DocuArchiCore.Abstractions.csproj

### MiApp.DTOs

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs
- Branch: main
- Last commit: 77d66d1559bac087c4544ee1e71bb3c6146c0219 | 2026-12-17
- Remote: https://github.com/miguelurueta/MiApp.DTOs.git
- Build artifacts:
  - MiApp.DTOs.csproj
  - Tools/jira-open/package.json
  - tests/MiApp.DTOs.Tests/MiApp.DTOs.Tests.csproj

### MiApp.Models

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models
- Branch: scrum-433-agente-redactor-respuesta-indexacion
- Last commit: 63a190dbea0ac5af928f06aa7740c3f864b17c58 | 2026-12-22
- Remote: https://github.com/miguelurueta/MiApp.Models.git
- Build artifacts:
  - MiApp.Models.csproj
  - Tools/jira-open/package.json

### MiApp.Repository

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository
- Branch: scrum-433-agente-redactor-respuesta-indexacion
- Last commit: 52e6c392c660fa554da904ab259c8e0c08c3ecb2 | 2026-12-22
- Remote: https://github.com/miguelurueta/MiApp.Repository.git
- Build artifacts:
  - MiApp.Repository.csproj
  - Tools/jira-open/package.json
  - tests/MiApp.Repository.Tests/MiApp.Repository.Tests.csproj

### MiApp.Services

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
- Branch: scrum-433-agente-redactor-respuesta-indexacion
- Last commit: 0a51b529a0900ea428b94953356a6ce60b4860de | 2026-12-22
- Remote: https://github.com/miguelurueta/MiApp.Services.git
- Build artifacts:
  - MiApp.Services.csproj
  - Tools/jira-open/package.json
  - tests/MiApp.Services.Tests/MiApp.Services.Tests.csproj

## Cross-Repo Project References

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\DocuArchiCore.csproj:63: <ProjectReference Include="$(SatelliteRoot)\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\DocuArchiCore.csproj:64: <ProjectReference Include="$(SatelliteRoot)\MiApp.DTOs\MiApp.DTOs.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\DocuArchiCore.csproj:65: <ProjectReference Include="$(SatelliteRoot)\MiApp.Models\MiApp.Models.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\DocuArchiCore.csproj:66: <ProjectReference Include="$(SatelliteRoot)\MiApp.Repository\MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\DocuArchiCore.csproj:67: <ProjectReference Include="$(SatelliteRoot)\MiApp.Services\MiApp.Services.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\azure-servicebus-probe\AzureServiceBusProbe.csproj:10: <ProjectReference Include="../../../../MiApp.Services/MiApp.Services.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\helpers\Scrum428FixtureToken\Scrum428FixtureToken.csproj:3: <ItemGroup><FrameworkReference Include="Microsoft.AspNetCore.App" /><ProjectReference Include="../../../../../MiApp.Services/MiApp.Services.csproj" /></ItemGroup>
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\email-attachments-ops\EmailAttachmentOps.csproj:13: <ProjectReference Include="../../../MiApp.Services/MiApp.Services.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\email-attachments-ops\EmailAttachmentOps.csproj:14: <ProjectReference Include="../../../MiApp.Repository/MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\EmailRepository.Tests\EmailRepository.Tests.csproj:19: <ProjectReference Include="$(SatelliteRoot)/MiApp.Repository/MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\EmailRepository.Tests\EmailRepository.Tests.csproj:20: <ProjectReference Include="$(SatelliteRoot)/MiApp.Services/MiApp.Services.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\PlantillaPredeterminadaDireccion.Tests\PlantillaPredeterminadaDireccion.Tests.csproj:21: <ProjectReference Include="$(SatelliteRoot)\MiApp.Repository\MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj:35: <ProjectReference Include="..\..\DocuArchiCore.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj:36: <ProjectReference Include="$(DocuArchiApiProject)" Aliases="global,DocuArchiApi" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj:37: <ProjectReference Include="$(SatelliteRoot)\MiApp.Repository\MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj:38: <ProjectReference Include="$(SatelliteRoot)\MiApp.Services\MiApp.Services.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj:39: <ProjectReference Include="$(SatelliteRoot)\MiApp.DTOs\MiApp.DTOs.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj:40: <ProjectReference Include="$(SatelliteRoot)\MiApp.Models\MiApp.Models.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\WorkflowRealFaultHost\WorkflowRealFaultHost.csproj:9: <ProjectReference Include="../../../DocuArchi.Api/DocuArchi.Api.csproj" Aliases="DocuArchiApi" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\WorkflowRealFaultHost\WorkflowRealFaultHost.csproj:10: <ProjectReference Include="../../../MiApp.Repository/MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj:20: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj:21: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj:22: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj:23: <ProjectReference Include="..\MiApp.Repository\MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj:24: <ProjectReference Include="..\MiApp.Services\MiApp.Services.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\tests\DocuArchi.Api.Tests\DocuArchi.Api.Tests.csproj:19: <ProjectReference Include="..\..\DocuArchi.Api.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\tests\MiApp.DTOs.Tests\MiApp.DTOs.Tests.csproj:20: <ProjectReference Include="..\..\MiApp.DTOs.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\MiApp.Models.csproj:10: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\MiApp.Repository.csproj:19: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\MiApp.Repository.csproj:20: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\MiApp.Repository.csproj:21: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\tests\MiApp.Repository.Tests\MiApp.Repository.Tests.csproj:23: <ProjectReference Include="..\..\MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj:38: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj:39: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj:40: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj:41: <ProjectReference Include="..\MiApp.Repository\MiApp.Repository.csproj" />
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\tests\MiApp.Services.Tests\MiApp.Services.Tests.csproj:17: <ProjectReference Include="..\..\MiApp.Services.csproj" />

## Operating Rules

- Before cross-repo changes regenerate this context from actual checkouts.
- Proposals and design must reference openspec/context/multi-repo-context.md.
- Follow openspec/context/OPSXJ_BACKEND_RULES.md.
- Handoffs explicitly include AGENTS.md, LEG-01..08, DOC-01..08/radiografia-v1 and ERR-01..08 as applicable.
- Existing remote CI per code repository and immutable full reconstruction are required before merge.

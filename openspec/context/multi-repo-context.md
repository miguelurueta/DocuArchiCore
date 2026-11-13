# Multi-Repo Context

- Generated: 2026-11-13T12:17:56.445814+00:00
- OpenSpec root: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\openspec
- Scan root: D:\imagenesda\GestorDocumental\DocuArchiCore
- Source: openspec/context/repo-catalog.json; Git de cada checkout primario.
- Método: catálogo versionado y git ls-files; safe.directory limitado a cada repositorio.
- Repositories found: 7

## Repository Inventory

### DocuArchiCore

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
- Branch: scrum-491-prompt-be-01-resoluci-n-documental-compa
- Last commit: ae28d0c1bd3b90aa22a9ad0fd8759239a1cb848f
- origin/main: fb1e2b2e40767fd20f330f035db0ec84355de053
- Remote: https://github.com/miguelurueta/DocuArchiCore.git
- Working tree: con modificaciones locales
- Build artifacts:
  - DocuArchiCore.csproj
  - DocuArchiCore.sln
  - Tools/MySqlToSqlServerMigration/MySqlToSqlServerMigration.csproj
  - Tools/documentation-tests/source-contract/SourceContract.csproj
  - Tools/e2e-agent/Scrum496.BarreraMySql/Scrum496.BarreraMySql.csproj
  - Tools/e2e-agent/azure-servicebus-probe/AzureServiceBusProbe.csproj
  - Tools/e2e-agent/helpers/Scrum428FixtureToken/Scrum428FixtureToken.csproj
  - Tools/jira-open/code-readability/CodeReadability.csproj
  - tests/EmailRepository.Tests/EmailRepository.Tests.csproj
  - tests/PlantillaPredeterminadaDireccion.Tests/PlantillaPredeterminadaDireccion.Tests.csproj
  - tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj
  - tests/WorkflowRealFaultHost/WorkflowRealFaultHost.csproj
  - package.json: Tools/documentation-tests/package.json
  - package.json: Tools/e2e-agent/package.json
  - package.json: Tools/iis-deploy/package.json
  - package.json: Tools/jira-open/package.json
  - package.json: wwwroot/MDBLibrary/package.json

### DocuArchi.Api

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api
- Branch: main
- Last commit: 13b79caaede3e18df451945c55921fbc6586dca7
- origin/main: 13b79caaede3e18df451945c55921fbc6586dca7
- Remote: https://github.com/miguelurueta/DocuArchi.Api.git
- Working tree: con modificaciones locales
- Build artifacts:
  - DocuArchi.Api.csproj
  - tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj
  - package.json: Tools/jira-open/package.json

### DocuArchiCore.Abstractions

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore.Abstractions
- Branch: main
- Last commit: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- origin/main: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- Remote: https://github.com/miguelurueta/DocuArchiCore.Abstractions.git
- Working tree: limpio
- Build artifacts:
  - DocuArchiCore.Abstractions.csproj

### MiApp.DTOs

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs
- Branch: main
- Last commit: e954ae77480ea308e302566c3bd25538b05ec545
- origin/main: e954ae77480ea308e302566c3bd25538b05ec545
- Remote: https://github.com/miguelurueta/MiApp.DTOs.git
- Working tree: limpio
- Build artifacts:
  - MiApp.DTOs.csproj
  - tests/MiApp.DTOs.Tests/MiApp.DTOs.Tests.csproj
  - package.json: Tools/jira-open/package.json

### MiApp.Models

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models
- Branch: main
- Last commit: 789f296a5837ee4c8ccaad66b55331367afdd981
- origin/main: 789f296a5837ee4c8ccaad66b55331367afdd981
- Remote: https://github.com/miguelurueta/MiApp.Models.git
- Working tree: limpio
- Build artifacts:
  - MiApp.Models.csproj
  - package.json: Tools/jira-open/package.json

### MiApp.Repository

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository
- Branch: main
- Last commit: 95b01efc20bac8e9f96db7d23b2f3b13f05f82c7
- origin/main: 95b01efc20bac8e9f96db7d23b2f3b13f05f82c7
- Remote: https://github.com/miguelurueta/MiApp.Repository.git
- Working tree: limpio
- Build artifacts:
  - MiApp.Repository.csproj
  - tests/MiApp.Repository.Tests/MiApp.Repository.Tests.csproj
  - package.json: Tools/jira-open/package.json

### MiApp.Services

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
- Branch: main
- Last commit: 8912422aec2c714991b0f9be9ec32b6cff895360
- origin/main: 8912422aec2c714991b0f9be9ec32b6cff895360
- Remote: https://github.com/miguelurueta/MiApp.Services.git
- Working tree: limpio
- Build artifacts:
  - MiApp.Services.csproj
  - tests/MiApp.Services.Tests/MiApp.Services.Tests.csproj
  - package.json: Tools/jira-open/package.json

### DocuArchiCore.Web

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore.Web
- Estado: checkout no disponible; no se materializó por esta inspección.

## Cross-Repo Project References

- DocuArchiCore/DocuArchiCore.csproj:55: <ProjectReference Include="$(SatelliteRoot)\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- DocuArchiCore/DocuArchiCore.csproj:56: <ProjectReference Include="$(SatelliteRoot)\MiApp.DTOs\MiApp.DTOs.csproj" />
- DocuArchiCore/DocuArchiCore.csproj:57: <ProjectReference Include="$(SatelliteRoot)\MiApp.Models\MiApp.Models.csproj" />
- DocuArchiCore/DocuArchiCore.csproj:58: <ProjectReference Include="$(SatelliteRoot)\MiApp.Repository\MiApp.Repository.csproj" />
- DocuArchiCore/DocuArchiCore.csproj:59: <ProjectReference Include="$(SatelliteRoot)\MiApp.Services\MiApp.Services.csproj" />
- DocuArchiCore/Tools/e2e-agent/azure-servicebus-probe/AzureServiceBusProbe.csproj:10: <ProjectReference Include="../../../../MiApp.Services/MiApp.Services.csproj" />
- DocuArchiCore/Tools/e2e-agent/helpers/Scrum428FixtureToken/Scrum428FixtureToken.csproj:3: <ItemGroup><FrameworkReference Include="Microsoft.AspNetCore.App" /><ProjectReference Include="../../../../../MiApp.Services/MiApp.Services.csproj" /></ItemGroup>
- DocuArchiCore/tests/EmailRepository.Tests/EmailRepository.Tests.csproj:19: <ProjectReference Include="$(SatelliteRoot)/MiApp.Repository/MiApp.Repository.csproj" />
- DocuArchiCore/tests/EmailRepository.Tests/EmailRepository.Tests.csproj:20: <ProjectReference Include="$(SatelliteRoot)/MiApp.Services/MiApp.Services.csproj" />
- DocuArchiCore/tests/PlantillaPredeterminadaDireccion.Tests/PlantillaPredeterminadaDireccion.Tests.csproj:21: <ProjectReference Include="$(SatelliteRoot)\MiApp.Repository\MiApp.Repository.csproj" />
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj:34: <ProjectReference Include="..\..\DocuArchiCore.csproj" />
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj:35: <ProjectReference Include="$(SatelliteRoot)\DocuArchi.Api\DocuArchi.Api.csproj" Aliases="global,DocuArchiApi" />
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj:36: <ProjectReference Include="$(SatelliteRoot)\MiApp.Repository\MiApp.Repository.csproj" />
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj:37: <ProjectReference Include="$(SatelliteRoot)\MiApp.Services\MiApp.Services.csproj" />
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj:38: <ProjectReference Include="$(SatelliteRoot)\MiApp.DTOs\MiApp.DTOs.csproj" />
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj:39: <ProjectReference Include="$(SatelliteRoot)\MiApp.Models\MiApp.Models.csproj" />
- DocuArchiCore/tests/WorkflowRealFaultHost/WorkflowRealFaultHost.csproj:9: <ProjectReference Include="../../../DocuArchi.Api/DocuArchi.Api.csproj" Aliases="DocuArchiApi" />
- DocuArchiCore/tests/WorkflowRealFaultHost/WorkflowRealFaultHost.csproj:10: <ProjectReference Include="../../../MiApp.Repository/MiApp.Repository.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj:19: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj:20: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj:21: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj:22: <ProjectReference Include="..\MiApp.Repository\MiApp.Repository.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj:23: <ProjectReference Include="..\MiApp.Services\MiApp.Services.csproj" />
- DocuArchi.Api/tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj:18: <ProjectReference Include="..\..\DocuArchi.Api.csproj" />
- MiApp.DTOs/tests/MiApp.DTOs.Tests/MiApp.DTOs.Tests.csproj:20: <ProjectReference Include="..\..\MiApp.DTOs.csproj" />
- MiApp.Models/MiApp.Models.csproj:10: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- MiApp.Repository/MiApp.Repository.csproj:19: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- MiApp.Repository/MiApp.Repository.csproj:20: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- MiApp.Repository/MiApp.Repository.csproj:21: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- MiApp.Repository/tests/MiApp.Repository.Tests/MiApp.Repository.Tests.csproj:21: <ProjectReference Include="..\..\MiApp.Repository.csproj" />
- MiApp.Services/MiApp.Services.csproj:38: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- MiApp.Services/MiApp.Services.csproj:39: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- MiApp.Services/MiApp.Services.csproj:40: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- MiApp.Services/MiApp.Services.csproj:41: <ProjectReference Include="..\MiApp.Repository\MiApp.Repository.csproj" />
- MiApp.Services/tests/MiApp.Services.Tests/MiApp.Services.Tests.csproj:17: <ProjectReference Include="..\..\MiApp.Services.csproj" />

## Suggested OpenSpec Usage

- Reference this file from proposal and design docs for cross-repo changes.
- Regenerate before each relevant cross-repo change. This inventory does not certify runtime behavior.
- Se incluyen únicamente proyectos versionados del catálogo; no se recorren directorios de build ni temporales.

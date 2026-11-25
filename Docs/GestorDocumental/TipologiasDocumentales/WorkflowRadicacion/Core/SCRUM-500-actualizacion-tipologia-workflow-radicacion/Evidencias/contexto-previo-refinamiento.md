# Multi-Repo Context

- Generated: 2026-11-20T14:13:52.0084501Z
- Source: openspec/context/repo-catalog.json; inspeccion local acotada de checkouts primarios para SCRUM-500.
- Metodo: git branch/rev-parse/status y ProjectReference de proyectos del catalogo. Sin fetch ni cambios en repos hermanos.

## Repository Inventory

### DocuArchiCore

- Branch: scrum-500-prompt-04-api-workflow-radicaci-n-y-comp
- HEAD: ea656406b7df8267e7a66ad74eabb252f8bf6a72
- origin/main: 542ac80dba13691103186bcc7449e69fa57580cb
- Worktree changes: 0; conservar cambios ajenos.

### DocuArchi.Api

- Branch: main
- HEAD: c51c35f1150f73f97d57d55f43302f8b52701392
- origin/main: c51c35f1150f73f97d57d55f43302f8b52701392
- Worktree changes: 2; conservar cambios ajenos.

### DocuArchiCore.Abstractions

- Branch: main
- HEAD: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- origin/main: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- Worktree changes: 1; conservar cambios ajenos.

### MiApp.DTOs

- Branch: main
- HEAD: 7db250c3b093b08c340d863a7a2db25ac60ec5f1
- origin/main: 7db250c3b093b08c340d863a7a2db25ac60ec5f1
- Worktree changes: 0; conservar cambios ajenos.

### MiApp.Models

- Branch: main
- HEAD: ede0679275325b07ac94b05639323bfd1fb7166f
- origin/main: ede0679275325b07ac94b05639323bfd1fb7166f
- Worktree changes: 0; conservar cambios ajenos.

### MiApp.Repository

- Branch: main
- HEAD: c67b7f15dbaaea4d948a38465c511a97ad83aa4f
- origin/main: c67b7f15dbaaea4d948a38465c511a97ad83aa4f
- Worktree changes: 0; conservar cambios ajenos.

### MiApp.Services

- Branch: main
- HEAD: a34517ad3b5513878ddd06713b5a597e8de62465
- origin/main: a34517ad3b5513878ddd06713b5a597e8de62465
- Worktree changes: 0; conservar cambios ajenos.

## Cross-Repo Project References
- DocuArchiCore/DocuArchiCore.csproj: <ProjectReference Include="$(SatelliteRoot)\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- DocuArchiCore/DocuArchiCore.csproj: <ProjectReference Include="$(SatelliteRoot)\MiApp.DTOs\MiApp.DTOs.csproj" />
- DocuArchiCore/DocuArchiCore.csproj: <ProjectReference Include="$(SatelliteRoot)\MiApp.Models\MiApp.Models.csproj" />
- DocuArchiCore/DocuArchiCore.csproj: <ProjectReference Include="$(SatelliteRoot)\MiApp.Repository\MiApp.Repository.csproj" />
- DocuArchiCore/DocuArchiCore.csproj: <ProjectReference Include="$(SatelliteRoot)\MiApp.Services\MiApp.Services.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj: <ProjectReference Include="..\MiApp.Repository\MiApp.Repository.csproj" />
- DocuArchi.Api/DocuArchi.Api.csproj: <ProjectReference Include="..\MiApp.Services\MiApp.Services.csproj" />
- MiApp.Models/MiApp.Models.csproj: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- MiApp.Repository/MiApp.Repository.csproj: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- MiApp.Repository/MiApp.Repository.csproj: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- MiApp.Repository/MiApp.Repository.csproj: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- MiApp.Services/MiApp.Services.csproj: <ProjectReference Include="..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
- MiApp.Services/MiApp.Services.csproj: <ProjectReference Include="..\MiApp.DTOs\MiApp.DTOs.csproj" />
- MiApp.Services/MiApp.Services.csproj: <ProjectReference Include="..\MiApp.Models\MiApp.Models.csproj" />
- MiApp.Services/MiApp.Services.csproj: <ProjectReference Include="..\MiApp.Repository\MiApp.Repository.csproj" />

## Scope SCRUM-500

- API nueva de Workflow/Radicacion; contratos en DTOs, permisos en Models/Services/Repository, persistencia y auditoria en Repository, DI y HTTP en Api, pruebas/docs en Core.
- Produccion y Migracion tienen tickets SCRUM-501 y SCRUM-502; no implementar sus endpoints en SCRUM-500.
- Abstractions: consulta; modificar solo si el cierre tecnico demuestra necesidad. Web: fuera de alcance.
- Aplicar LEG-01..08, ERR-01..08 y DOC-01..08 del coordinador explicitamente en traspasos.

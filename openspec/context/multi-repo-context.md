# Multi-Repo Context

- Generated: 2026-11-23T13:36:07.8916029Z
- Source: openspec/context/repo-catalog.json; inspección acotada antes de cambios SCRUM-500.
- Método: git branch/rev-parse/status y ProjectReference. Sin fetch ni lectura de configuración sensible.

## DocuArchiCore
- Branch: scrum-500-prompt-04-api-workflow-radicaci-n-y-comp
- HEAD: ea656406b7df8267e7a66ad74eabb252f8bf6a72
- origin/main: 542ac80dba13691103186bcc7449e69fa57580cb
- Worktree changes: 38; conservar cambios ajenos.
- ProjectReference: $(SatelliteRoot)\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj
- ProjectReference: $(SatelliteRoot)\MiApp.DTOs\MiApp.DTOs.csproj
- ProjectReference: $(SatelliteRoot)\MiApp.Models\MiApp.Models.csproj
- ProjectReference: $(SatelliteRoot)\MiApp.Repository\MiApp.Repository.csproj
- ProjectReference: $(SatelliteRoot)\MiApp.Services\MiApp.Services.csproj

## DocuArchi.Api
- Branch: main
- HEAD: c51c35f1150f73f97d57d55f43302f8b52701392
- origin/main: c51c35f1150f73f97d57d55f43302f8b52701392
- Worktree changes: 2; conservar cambios ajenos.
- ProjectReference: ..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj
- ProjectReference: ..\MiApp.DTOs\MiApp.DTOs.csproj
- ProjectReference: ..\MiApp.Models\MiApp.Models.csproj
- ProjectReference: ..\MiApp.Repository\MiApp.Repository.csproj
- ProjectReference: ..\MiApp.Services\MiApp.Services.csproj

## DocuArchiCore.Abstractions
- Branch: main
- HEAD: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- origin/main: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- Worktree changes: 1; conservar cambios ajenos.

## MiApp.DTOs
- Branch: scrum-500-prompt-04-api-workflow-radicaci-n-y-comp
- HEAD: 7db250c3b093b08c340d863a7a2db25ac60ec5f1
- origin/main: 7db250c3b093b08c340d863a7a2db25ac60ec5f1
- Worktree changes: 1; conservar cambios ajenos.

## MiApp.Models
- Branch: scrum-500-prompt-04-api-workflow-radicaci-n-y-comp
- HEAD: ede0679275325b07ac94b05639323bfd1fb7166f
- origin/main: ede0679275325b07ac94b05639323bfd1fb7166f
- Worktree changes: 4; conservar cambios ajenos.
- ProjectReference: ..\MiApp.DTOs\MiApp.DTOs.csproj

## MiApp.Repository
- Branch: scrum-500-prompt-04-api-workflow-radicaci-n-y-comp
- HEAD: c67b7f15dbaaea4d948a38465c511a97ad83aa4f
- origin/main: c67b7f15dbaaea4d948a38465c511a97ad83aa4f
- Worktree changes: 1; conservar cambios ajenos.
- ProjectReference: ..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj
- ProjectReference: ..\MiApp.Models\MiApp.Models.csproj
- ProjectReference: ..\MiApp.DTOs\MiApp.DTOs.csproj

## MiApp.Services
- Branch: scrum-500-prompt-04-api-workflow-radicaci-n-y-comp
- HEAD: a34517ad3b5513878ddd06713b5a597e8de62465
- origin/main: a34517ad3b5513878ddd06713b5a597e8de62465
- Worktree changes: 15; conservar cambios ajenos.
- ProjectReference: ..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj
- ProjectReference: ..\MiApp.DTOs\MiApp.DTOs.csproj
- ProjectReference: ..\MiApp.Models\MiApp.Models.csproj
- ProjectReference: ..\MiApp.Repository\MiApp.Repository.csproj

## DocuArchiCore.Web
- Branch: main
- HEAD: 355b35769cac8493dcea05990e6caea6487796fd
- origin/main: f401a053d06d2c8e839ead4399bb29b9240eaf9f
- Worktree changes: 432; conservar cambios ajenos.

## Scope SCRUM-500
- API WF/RA y permisos nuevos WF/RA/PR; Migración existente se conserva. Endpoints 501/502 fuera de alcance.
- Abstractions y almacenamiento: sin modificaciones. LEG/ERR/DOC del coordinador se transportan explícitamente en 09-Traspaso-Repositorios.md.

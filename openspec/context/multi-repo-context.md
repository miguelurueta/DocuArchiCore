## SCRUM-248: preparacion local sin transporte, 2026-11-23

| Repositorio | HEAD | Alcance |
|---|---|---|
| DocuArchiCore | c56ee432cb13fdd455fde15e8e7c69eb00c3c2a7 | coordinacion/pruebas |
| MiApp.Repository | c67b7f15dbaaea4d948a38465c511a97ad83aa4f | implementacion repositorio |
| MiApp.Services | a34517ad3b5513878ddd06713b5a597e8de62465 | sin cambios |
| MiApp.Models | ede0679275325b07ac94b05639323bfd1fb7166f | sin cambios |
| MiApp.DTOs | 7db250c3b093b08c340d863a7a2db25ac60ec5f1 | sin cambios |
| DocuArchi.Api | c51c35f1150f73f97d57d55f43302f8b52701392 | sin cambios |
| DocuArchiCore.Abstractions | d3208150e16bdebeeddbbb50b018fedd77f0fd65 | sin cambios |

## Workspace principal reconciliado SCRUM-248

Ubicacion activa: carpeta principal DocuArchiCore y repositorios hermanos. Las instantaneas inferiores de copias aisladas son historicas.

| Repositorio | HEAD principal |
|---|---|
| DocuArchiCore | 95642552baad21d9d769aad19568a8635cf8e432 |
| MiApp.Services | a34517ad3b5513878ddd06713b5a597e8de62465 |
| MiApp.Repository | c67b7f15dbaaea4d948a38465c511a97ad83aa4f |
| MiApp.Models | ede0679275325b07ac94b05639323bfd1fb7166f |
| MiApp.DTOs | 7db250c3b093b08c340d863a7a2db25ac60ec5f1 |
| DocuArchi.Api | c51c35f1150f73f97d57d55f43302f8b52701392 |
| DocuArchiCore.Abstractions | d3208150e16bdebeeddbbb50b018fedd77f0fd65 |

Detalle: openspec/changes/scrum-248-comunicacion-certicamara-email-service/workspace-reconciliation.md.

## SCRUM-248 implementation discovery snapshot

Generated UTC: 2026-11-20T15:18:30.0234179Z
Local isolated composition; no new remote synchronization claimed.

| Repository | Local HEAD |
|---|---|
| DocuArchiCore | 95642552baad21d9d769aad19568a8635cf8e432 |
| MiApp.Services | 70004eeb1f24926c9d9d3788bbc70f9e5258df5a |
| MiApp.Repository | 363fa02822a0175834afcb2ffc904e9adc51cf26 |
| MiApp.Models | 673f1303713e4e5af1d7863bd018ae65d64b4110 |
| MiApp.DTOs | 832aa42183e3f6f966ce532f516fd372bf1e7ab8 |
| DocuArchi.Api | 4bda047f6f59d810d1ca9d7930f66a948101721a |

Responsibilities, inspected paths and external blockers: openspec/changes/scrum-248-comunicacion-certicamara-email-service/refinement.md.
Existing inventory below is preserved.

# Multi-Repo Context

- Generated: 2026-11-18T12:01:43.515068+00:00
- Source: openspec/context/repo-catalog.json; siete checkouts primarios antes de implementar SCRUM-495.
- Método: captura acotada por catálogo, git rev-parse/status y ProjectReference; sin recorrer temporales ni modificar repos hermanos.
- El generador recursivo Tools/Generate-OpenSpecMultiRepoContext.ps1 se interrumpió sin resultado por coste del recorrido; no se declara PASS de ese comando.

## Repository Inventory

### DocuArchiCore

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
- Branch: scrum-495-prompt-be-05-api-nueva-de-autocomplete-c
- HEAD: ee8ba7dffd1a3201ae8c3f5bea354f4a57694b82
- origin/main: 63d6e8f1a4153ec062edffd54efe6b4b950f8a87
- Worktree changes: 1; conservar cambios ajenos.

### DocuArchi.Api

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api
- Branch: main
- HEAD: 4e6a3e74a7674f8a66d19aea96eb8d9f10195309
- origin/main: eee6e0e1835ee16d7a363ba2b61223920b234d37
- Worktree changes: 2; conservar cambios ajenos.

### DocuArchiCore.Abstractions

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore.Abstractions
- Branch: main
- HEAD: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- origin/main: d3208150e16bdebeeddbbb50b018fedd77f0fd65
- Worktree changes: 1; conservar cambios ajenos.

### MiApp.DTOs

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs
- Branch: main
- HEAD: e954ae77480ea308e302566c3bd25538b05ec545
- origin/main: e954ae77480ea308e302566c3bd25538b05ec545
- Worktree changes: 0; conservar cambios ajenos.

### MiApp.Models

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models
- Branch: main
- HEAD: 3f7a94ae0eca86538438718f888a76b5d880128f
- origin/main: d654f0686def2662c614d72cdbed4b17fa208bd4
- Worktree changes: 0; conservar cambios ajenos.

### MiApp.Repository

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository
- Branch: main
- HEAD: d3b97336b0bb73a088c234f5725cd560b4ac335f
- origin/main: 6a2e4341a71dab8ceccaeaaed4c4b40dac1cc230
- Worktree changes: 0; conservar cambios ajenos.

### MiApp.Services

- Path: D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
- Branch: main
- HEAD: 2e79cd3d8f2a80d24ee5a0ac6f4c2981fb258eaa
- origin/main: 611480a0606506c9b33188ed65490e3d095a5611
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

## Scope and validation

- SCRUM-495: API, DTOs, Models, Repository, Services y coordinación Core. Abstractions sin código; React/Web fuera de implementación.
- Fuentes/HEAD/hashes: Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/inspeccion-fuentes-planificacion.json.
- Es una inspección de planificación; no acredita compilación, CI, E2E ni comportamiento del endpoint nuevo.

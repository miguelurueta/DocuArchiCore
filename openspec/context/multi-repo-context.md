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

Generado UTC: 2026-12-10T00:26:26.088057+00:00. SCRUM-505. Catálogo: `openspec/context/repo-catalog.json`.

| Repo | Rol | Rama | HEAD | Proyecto |
|---|---|---|---|---|
| DocuArchiCore | coordinator-api-core | scrum-505-rbac-02-gestionar-perfiles-y-asignacione | c9107228098db8601531fae400bae7042e6b9f23 | DocuArchiCore.csproj |
| DocuArchi.Api | api-boundary | main | d3bb3753fe26b8978d66947f2c259a20d2c3dd44 | DocuArchi.Api.csproj |
| DocuArchiCore.Abstractions | abstractions-contracts | main | d3208150e16bdebeeddbbb50b018fedd77f0fd65 | DocuArchiCore.Abstractions.csproj |
| MiApp.DTOs | dto-contracts | main | daddcc7ca357bcb9d43e9afdf420c5631dd01c90 | MiApp.DTOs.csproj |
| MiApp.Models | domain-data-models | main | bef1dac5208fcd103267be99b39c21a2324e8292 | MiApp.Models.csproj |
| MiApp.Repository | persistence | main | e089614cef42a049616723db2fa9732b3c3c317a | MiApp.Repository.csproj |
| MiApp.Services | application-services | main | 5510036ee9a4d6da49daa469c7cb9812bcfe1f4b | MiApp.Services.csproj |
| DocuArchiCore.Web | legacy-ui-shell | main | 355b35769cac8493dcea05990e6caea6487796fd | DocuArchiCore.Web.csproj |

Core coordina OpenSpec, documentación y pruebas. API/DTOs/Models/Services/Repository implementan SCRUM-505; Abstractions y Web no requieren cambios. React está expresamente excluido.
Se preservan configuración privada API, .csproj.user y packages.lock.json ajenos. No exportar secretos.
Rutas homólogas Administracion/Seguridad/Rbac; DI modular AddAdministracion. Soporte SCRUM-504 reutilizado, sin provisionamiento runtime.
Normas de traspaso: AGENTS.md, openspec/context/OPSXJ_BACKEND_RULES.md, Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08).
Instantánea local: Docs/Administracion/Seguridad/Core/SCRUM-505-gestion-perfiles-usuarios-rbac/evidencias/contexto-repos.json. No certifica runtime ni CI.

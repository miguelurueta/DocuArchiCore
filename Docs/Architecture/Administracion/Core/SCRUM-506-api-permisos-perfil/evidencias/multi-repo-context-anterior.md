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

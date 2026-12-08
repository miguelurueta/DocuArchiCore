# Multi-Repo Context

Generado UTC: 2026-12-08T18:21:47.701130+00:00. SCRUM-504. Fuente de alcance: `openspec/context/repo-catalog.json`.
Se inspeccionan solo los repositorios canónicos del catálogo; se excluyen worktrees históricos, copias temporales y frontend sin impacto en este ticket.

| Repo | Rol | Rama | HEAD | Proyecto |
|---|---|---|---|---|
| DocuArchiCore | coordinator-api-core | local-delivery/scrum-504 | fd455252337153d732a2ca90ce944842efe90b77 | DocuArchiCore.csproj |
| DocuArchi.Api | api-boundary | scrum-504-rbac-01-base-segura-y-consultas-administ | 255e5d6e64a765224b336bf0340447b559bae11d | DocuArchi.Api.csproj |
| DocuArchiCore.Abstractions | abstractions-contracts | main | d3208150e16bdebeeddbbb50b018fedd77f0fd65 | DocuArchiCore.Abstractions.csproj |
| MiApp.DTOs | dto-contracts | local-delivery/scrum-504 | ab402b97f5f9e2be99c20811d6ecf9ec7e904a19 | MiApp.DTOs.csproj |
| MiApp.Models | domain-data-models | local-delivery/scrum-504 | 9f3cb95c979ab7df027876176290f6877630dc38 | MiApp.Models.csproj |
| MiApp.Repository | persistence | local-delivery/scrum-504 | 301601d4f64db252d897fa45927640c161c9abd0 | MiApp.Repository.csproj |
| MiApp.Services | application-services | local-delivery/scrum-504 | 105362a27f446f12b2b6a639b3a652aa9ba08425 | MiApp.Services.csproj |
| DocuArchiCore.Web | legacy-ui-shell | main | 355b35769cac8493dcea05990e6caea6487796fd | DocuArchiCore.Web.csproj |

## Contratos y límites

Core coordina OpenSpec/documentación/pruebas; las fuentes productivas se ubican en API/DTOs/Models/Services/Repository conforme al catálogo. Abstractions y Web quedan sin implementación RBAC.
SCRUM-504 mantiene login/claims/menú; crea ocho GET R01..R07/R16 y soporte común. No ejecuta DML real ni publica/mergea automáticamente.
Cambios locales ajenos preservados: configuración API .csproj.user/appsettings.Development.json y packages.lock.json no rastreado en Abstractions. No inspeccionar ni exportar sus valores.
Normas: `openspec/context/OPSXJ_BACKEND_RULES.md` y `AGENTS.md`; traspasos incluyen ERR-01..08, LEG-01..08 y DOC-01..08 desde Docs/Architecture/Core/. Las reglas específicas del prompt prevalecen sobre ejemplos genéricos del baseline.
Rutas: Controllers/Administracion/Seguridad/Rbac; DTOs/Models/Service/Repositorio con área homóloga. DI en AddAdministracion.
Evidencia de esta instantánea: Docs/Architecture/Administracion/Core/SCRUM-504-base-segura-consultas-rbac/evidencias/contexto-repos.json.
El inventario acredita fuentes locales/commits, no bases desplegadas, fidelidad de comportamiento ni resultado de CI.

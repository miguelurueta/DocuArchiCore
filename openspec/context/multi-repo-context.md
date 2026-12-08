# Multi-Repo Context

Generado UTC: 2026-12-08T03:52:26.505225+00:00. SCRUM-504. Fuente de alcance: `openspec/context/repo-catalog.json`.
Se inspeccionan solo los repositorios canónicos del catálogo; se excluyen worktrees históricos, copias temporales y frontend sin impacto en este ticket.

| Repo | Rol | Rama | HEAD | Proyecto |
|---|---|---|---|---|
| DocuArchiCore | coordinator-api-core | scrum-504-rbac-01-base-segura-y-consultas-administ | fb92b8b0e22610134b4742e5accb042072dbd678 | DocuArchiCore.csproj |
| DocuArchi.Api | api-boundary | scrum-504-rbac-01-base-segura-y-consultas-administ | 915b43f2299e2f4da212b93b3bc9fa9c7267782e | DocuArchi.Api.csproj |
| DocuArchiCore.Abstractions | abstractions-contracts | main | d3208150e16bdebeeddbbb50b018fedd77f0fd65 | DocuArchiCore.Abstractions.csproj |
| MiApp.DTOs | dto-contracts | scrum-504-rbac-01-base-segura-y-consultas-administ | ca5b728ac8c3785930f42c8a654136ba3a1ee1dd | MiApp.DTOs.csproj |
| MiApp.Models | domain-data-models | scrum-504-rbac-01-base-segura-y-consultas-administ | 431b0fd27d11b764a3268fb27a72c20b98d7d829 | MiApp.Models.csproj |
| MiApp.Repository | persistence | scrum-504-rbac-01-base-segura-y-consultas-administ | 30d5d4cff265534f6939b528fd11e99c8a0b8a77 | MiApp.Repository.csproj |
| MiApp.Services | application-services | scrum-504-rbac-01-base-segura-y-consultas-administ | e5b862439afad83d66e3642eb05b94b6b61f6435 | MiApp.Services.csproj |
| DocuArchiCore.Web | legacy-ui-shell | main | 355b35769cac8493dcea05990e6caea6487796fd | DocuArchiCore.Web.csproj |

## Contratos y límites

Core coordina OpenSpec/documentación/pruebas; las fuentes productivas se ubican en API/DTOs/Models/Services/Repository conforme al catálogo. Abstractions y Web quedan sin implementación RBAC.
SCRUM-504 mantiene login/claims/menú; crea ocho GET R01..R07/R16 y soporte común. No ejecuta DML real ni publica/mergea automáticamente.
Cambios locales ajenos preservados: configuración API .csproj.user/appsettings.Development.json y packages.lock.json no rastreado en Abstractions. No inspeccionar ni exportar sus valores.
Normas: `openspec/context/OPSXJ_BACKEND_RULES.md` y `AGENTS.md`; traspasos incluyen ERR-01..08, LEG-01..08 y DOC-01..08 desde Docs/Architecture/Core/. Las reglas específicas del prompt prevalecen sobre ejemplos genéricos del baseline.
Rutas: Controllers/Administracion/Seguridad/Rbac; DTOs/Models/Service/Repositorio con área homóloga. DI en AddAdministracion.
Evidencia de esta instantánea: Docs/Architecture/Administracion/Core/SCRUM-504-base-segura-consultas-rbac/evidencias/contexto-repos.json.
El inventario acredita fuentes locales/commits, no bases desplegadas, fidelidad de comportamiento ni resultado de CI.

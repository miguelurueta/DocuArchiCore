# Cambios técnicos por repo

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `Tools/jira-open/opsxj.ps1` | Tooling PowerShell | Reconciliación `-Resume`, CI y AutoMerge. | Estado, PR, checks. | Estado/sync/JSON. | Implementación. |
| DocuArchiCore | `Tools/jira-open/test-opsxj-*.ps1` | Pruebas | Fixtures de publish/worktree/archive. | Repos y GitHub falsos. | PASS/FAIL. | Validación. |
| DocuArchi.Api | no_aplica | Controller | No endpoint ni controller. | no_aplica | no_aplica | Sin cambio. |
| MiApp.Services | no_aplica | Service | No caso de uso de negocio. | no_aplica | no_aplica | Sin cambio. |
| MiApp.Repository | no_aplica | Repository | No SQL/persistencia. | no_aplica | no_aplica | Sin cambio. |
| MiApp.DTOs | no_aplica | DTO / DI | No contrato HTTP ni registro DI. | no_aplica | no_aplica | Sin cambio. |

## Compatibilidad

| Invocación | Comportamiento |
|---|---|
| `orchestrate:publish` | Ruta histórica basada en diff; sin cambio de contrato. |
| `orchestrate:publish -Resume` | Estado + reconciliación GitHub + salida estructurada. |
| `orchestrate:publish -Resume -AutoMerge` | Igual a reanudación, con merge solo para `ready_to_merge`. |

No se cambia el formato de columnas de `sync.md`. Los campos nuevos del JSON son aditivos en `validation`.

# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-226`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-226`
- Summary: `ACTUALIZACION-API-VISUALIZA-DOCUMENTO-DETALLE-ERRORES`
- Coordinator change: `openspec/changes/scrum-226-actualizacion-api-visualiza-documento-de/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller de visualizacion sanitiza catch sin romper endpoint/claims | done | https://github.com/miguelurueta/DocuArchi.Api/pull/127 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central, pruebas y documentacion tecnica | done | https://github.com/miguelurueta/DocuArchiCore/pull/304 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | contrato publico actual se preserva sin cambios previstos | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | `VisualizacionDocumentoService` implementa multiruta, fallback, validaciones y mensajes | done | https://github.com/miguelurueta/MiApp.Services/pull/162 | pending | in_review |
| MiApp.Repository | yes | implementation_required | `StorageRouteRepository` agrega `GetRoutesAsync` con `QueryOptions` y ordenamiento | done | https://github.com/miguelurueta/MiApp.Repository/pull/94 | pending | in_review |
| MiApp.Models | yes | implementation_required | `StorageRouteModel` mapea `orden_rut` e `IDRUT` para trazabilidad/orden | done | https://github.com/miguelurueta/MiApp.Models/pull/62 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-226` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

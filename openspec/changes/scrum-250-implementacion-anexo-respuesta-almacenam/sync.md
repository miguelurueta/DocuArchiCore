# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-250`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-250`
- Summary: `IMPLEMENTACION-ANEXO-RESPUESTA-ALMACENAMIENTO`
- Coordinator change: `openspec/changes/scrum-250-implementacion-anexo-respuesta-almacenam/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registro DI y posible contrato API de almacenamiento existente | pending | pending | pending | todo |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/314 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | agrega `AnexoRespuestaStorageDto` y campo opcional en `AlmacenarDocumentoRequest` | pending | pending | pending | todo |
| MiApp.Services | yes | implementation_required | integra validacion, error catalog, mutation report y transaccion StorageEngineV2 | pending | pending | pending | todo |
| MiApp.Repository | yes | implementation_required | agrega write repository transaccional para `ra_anexos_respuesta` usando DapperCrudEngine/QueryOptions | pending | pending | pending | todo |
| MiApp.Models | yes | implementation_required | agrega modelo `ra_anexos_respuesta` y modelos operacionales de anexo respuesta | pending | pending | pending | todo |

## Operating Rule

Run `opsxj:new SCRUM-250` only in rows with `Impacta? = yes`.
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

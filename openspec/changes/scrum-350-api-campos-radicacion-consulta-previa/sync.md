# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-350`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-350`
- Summary: `API-CAMPOS-RADICACION-CONSULTA-PREVIA`
- Coordinator change: `openspec/changes/scrum-350-api-campos-radicacion-consulta-previa/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller, Swagger y DI modular para endpoint Consulta Previa | pending | pending | pending | pending |
| DocuArchiCore | yes | implementation_required | orquestador OpenSpec, documentacion tecnica, pruebas focales/E2E y revision arquitectonica | done | https://github.com/miguelurueta/DocuArchiCore/pull/459 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | DTOs publicos ConsultaPreviaRadicado | pending | pending | pending | pending |
| MiApp.Services | yes | implementation_required | fachada, servicio de estructura, catalogo/factory de errores y normalizacion | pending | pending | pending | pending |
| MiApp.Repository | yes | implementation_required | lectura parametrizada de metadata con DapperCrudEngine + QueryOptions | pending | pending | pending | pending |
| MiApp.Models | yes | implementation_required | modelos internos de metadata/query/normalizacion | pending | pending | pending | pending |

## Operating Rule

Run `opsxj:new SCRUM-350` only in rows with `Impacta? = yes`.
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

## Implementation Split

- `MiApp.DTOs`: contrato publico `ConsultaPreviaRadicadoEstructuraDto` y tipos relacionados.
- `MiApp.Models`: modelos internos para query, metadata y campos normalizados.
- `MiApp.Repository`: consulta segura de metadata de plantilla/campos.
- `MiApp.Services`: reglas funcionales, normalizacion, errores y mapping a DTO.
- `DocuArchi.Api`: controller, Swagger y composicion DI modular.
- `DocuArchiCore`: OpenSpec, documentacion tecnica, pruebas, E2E y revision final.

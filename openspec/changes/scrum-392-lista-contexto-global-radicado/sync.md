# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-392`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-392`
- Summary: `LISTA-CONTEXTO-GLOBAL-RADICADO`
- Coordinator change: `openspec/changes/scrum-392-lista-contexto-global-radicado/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint autenticado, Swagger, errores y DI modular | done | https://github.com/miguelurueta/DocuArchi.Api/pull/209 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | n/a | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato aditivo de contexto documental | done | https://github.com/miguelurueta/MiApp.DTOs/pull/154 | pending | in_review |
| MiApp.Services | yes | implementation_required | resolvers, política CONSULTA y observabilidad sanitizada | done | https://github.com/miguelurueta/MiApp.Services/pull/270 | pending | in_review |
| MiApp.Repository | yes | implementation_required | lecturas parametrizadas con DapperCrudEngine y QueryOptions | done | https://github.com/miguelurueta/MiApp.Repository/pull/165 | pending | in_review |
| MiApp.Models | yes | implementation_required | modelos internos y catálogo CONSULTA | done | https://github.com/miguelurueta/MiApp.Models/pull/120 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-392` only in rows with `Impacta? = yes`.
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

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DocuArchi.Api | development_dependency | merged_base | https://github.com/miguelurueta/DocuArchi.Api.git | 14cb957c9122bbad9b0533b6d8bdc5e42b5dd8d5 | n/a | merged | MERGED_BASELINE |
| MiApp.DTOs | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.DTOs.git | c93c64bab66fe41e27963189a96e41ec800d7a87 | n/a | merged | MERGED_BASELINE |
| MiApp.Models | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Models.git | 8e1f8a493238e2af116d352ebe24658bc12cc1cf | n/a | merged | MERGED_BASELINE |
| MiApp.Repository | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Repository.git | 54867d4d80f43f05312ae10af963856f170038bc | n/a | merged | MERGED_BASELINE |
| MiApp.Services | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Services.git | 913410d4f8b340c4687802913f567c5d47192a18 | n/a | merged | MERGED_BASELINE |

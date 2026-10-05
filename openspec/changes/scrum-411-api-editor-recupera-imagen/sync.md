# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-411`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-411`
- Summary: `API-EDITOR-RECUPERA-IMAGEN`
- Coordinator change: `openspec/changes/scrum-411-api-editor-recupera-imagen/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller autenticado, contrato binario y composición DI | done | https://github.com/miguelurueta/DocuArchi.Api/pull/233 | pending | blocked |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/648 | pending | blocked |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | se reutilizan AppResponses y AppError sin cambiar contratos | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | caso de uso, validaciones, errores seguros y observabilidad | done | https://github.com/miguelurueta/MiApp.Services/pull/300 | pending | in_review |
| MiApp.Repository | yes | implementation_required | lectura focal parametrizada con DapperCrudEngine y QueryOptions | done | https://github.com/miguelurueta/MiApp.Repository/pull/192 | pending | blocked |
| MiApp.Models | no | no_code_change | se reutiliza RaEditorDocumentImage sin modificar el modelo | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-411` only in rows with `Impacta? = yes`.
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
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |

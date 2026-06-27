# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-302`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-302`
- Summary: `API-ALMACENAMIENTO-EXTENSION-CONTRATO`
- Coordinator change: `openspec/changes/scrum-302-api-almacenamiento-extension-contrato/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | controller existente sin cambios; delega al use case | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/393 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato publico de salida y meta versionado | done | https://github.com/miguelurueta/MiApp.DTOs/pull/new/scrum-302-api-almacenamiento-extension-contrato | pending | branch_pushed |
| MiApp.Services | yes | implementation_required | mapeo de bloques y propagacion de evidencia existente | done | https://github.com/miguelurueta/MiApp.Services/pull/new/scrum-302-api-almacenamiento-extension-contrato | pending | branch_pushed |
| MiApp.Repository | no | no_code_change | no se cambia persistencia ni repositorios | n/a | n/a | n/a | n_a |
| MiApp.Models | yes | implementation_required | resultado interno y reporte de anexo respuesta | done | https://github.com/miguelurueta/MiApp.Models/pull/new/scrum-302-api-almacenamiento-extension-contrato | pending | branch_pushed |

## Operating Rule

Run `opsxj:new SCRUM-302` only in rows with `Impacta? = yes`.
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

# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-368`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-368`
- Summary: `FIX-CONTRATO-LISTA-DOCUMENTOS-RADICADOS`
- Coordinator change: `openspec/changes/scrum-368-fix-contrato-lista-documentos-radicados/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Controller de query/action: metadata del contrato y errores sanitizados | done | https://github.com/miguelurueta/DocuArchi.Api/pull/202 | pending | in_review |
| DocuArchiCore | yes | implementation_required | Coordinación OpenSpec, documentación y pruebas focales/contract | done | https://github.com/miguelurueta/DocuArchiCore/pull/490 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | DTO de request con SourceModule explícito | done | https://github.com/miguelurueta/MiApp.DTOs/pull/146 | pending | in_review |
| MiApp.Services | yes | implementation_required | Normalización de SourceModule, metadata CanDelete y acción DELETE cliente | done | https://github.com/miguelurueta/MiApp.Services/pull/261 | pending | in_review |
| MiApp.Repository | no | no_code_change | El ID existente ya corresponde a almacenamiento; no cambia query ni Dapper | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | No se requiere modelo de dominio para un campo de request/metadata dinámico | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-368` only in rows with `Impacta? = yes`.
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

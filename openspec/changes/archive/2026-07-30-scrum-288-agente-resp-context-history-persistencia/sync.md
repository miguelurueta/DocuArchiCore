# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-288`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-288`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-PERSISTENCIA`
- Coordinator change: `openspec/changes/scrum-288-agente-resp-context-history-persistencia/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registra DI de repositorios de persistencia contexto historico | done | https://github.com/miguelurueta/DocuArchi.Api/pull/146 | pending | merged |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/381 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se requieren contratos API nuevos para persistencia interna | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | no se agrega logica de negocio nueva; API actual consume repositorio read existente | n/a | n/a | n/a | n_a |
| MiApp.Repository | yes | implementation_required | agrega repositorios de escritura/operacion para read model contexto historico | done | https://github.com/miguelurueta/MiApp.Repository/pull/110 | pending | merged |
| MiApp.Models | yes | implementation_required | agrega modelos internos para tablas de read model contexto historico | done | https://github.com/miguelurueta/MiApp.Models/pull/83 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-288` only in rows with `Impacta? = yes`.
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

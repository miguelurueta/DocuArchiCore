# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-289`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-289`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-BACKFIL`
- Coordinator change: `openspec/changes/scrum-289-agente-resp-context-history-backfil/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | no se habilita API administrativa en este prompt; PR #147 cerrado por fuera de alcance | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/382 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se exponen contratos API nuevos en este prompt; PR #100 cerrado por fuera de alcance | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | agrega servicio/use case reentrante de backfill por lotes y observabilidad | done | https://github.com/miguelurueta/MiApp.Services/pull/191 | n/a | merged |
| MiApp.Repository | yes | implementation_required | agrega lectura de respuestas historicas y resolucion documental interna con `DapperCrudEngine` + `QueryOptions` sin modificar el engine | done | https://github.com/miguelurueta/MiApp.Repository/pull/111 | n/a | merged |
| MiApp.Models | yes | implementation_required | agrega modelos internos para opciones, fila fuente, candidato documental y resultado de lote | done | https://github.com/miguelurueta/MiApp.Models/pull/84 | n/a | merged |

## Operating Rule

Run `opsxj:new SCRUM-289` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos without code impact must stay as `no_code_change` to avoid publishing out-of-scope PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

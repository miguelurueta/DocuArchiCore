# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-290`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-290`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-INCREMENTAL`
- Coordinator change: `openspec/changes/scrum-290-agente-resp-context-history-incremental/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | technical_refactor | actualiza namespace/DI del servicio de consulta movido a `ContextoHistorico/Consulta`; no habilita API administrativa incremental | done | https://github.com/miguelurueta/DocuArchi.Api/pull/149 | pending | merged |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/383 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se exponen contratos API nuevos en este prompt | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required + technical_refactor | agrega servicio/use case incremental y reconciliacion por lotes; organiza consulta historica en carpeta `Consulta` | done | https://github.com/miguelurueta/MiApp.Services/pull/192 + https://github.com/miguelurueta/MiApp.Services/pull/194 | pending | merged |
| MiApp.Repository | yes | implementation_required | agrega lectura incremental por ID, soporte opcional por fecha y ventana de reconciliacion | done | https://github.com/miguelurueta/MiApp.Repository/pull/112 | pending | merged |
| MiApp.Models | yes | implementation_required | agrega modelos internos para opciones, modo incremental, candidatos y resultado | done | https://github.com/miguelurueta/MiApp.Models/pull/85 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-290` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos without code impact must stay as `no_code_change` to avoid publishing out-of-scope PRs.
`DocuArchi.Api` is impacted only by the consulta namespace/DI refactor; it MUST NOT add administrative incremental endpoints in this ticket.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

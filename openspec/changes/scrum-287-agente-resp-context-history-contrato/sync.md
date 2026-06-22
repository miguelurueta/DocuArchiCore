# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-287`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-287`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-CONTRATO`
- Coordinator change: `openspec/changes/scrum-287-agente-resp-context-history-contrato/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller, DI y wiring API del contrato de contexto historico | done | https://github.com/miguelurueta/DocuArchi.Api/pull/145 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central, documentacion, pruebas y PR final de integracion | done | https://github.com/miguelurueta/DocuArchiCore/pull/376 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | DTOs publicos de contexto historico y reorganizacion Core de DTO base | done | https://github.com/miguelurueta/MiApp.DTOs/pull/97 | pending | in_review |
| MiApp.Services | yes | implementation_required | service de contexto historico y reorganizacion Core de servicios base | done | https://github.com/miguelurueta/MiApp.Services/pull/189 | pending | in_review |
| MiApp.Repository | yes | implementation_required | repository de lectura contexto historico y reorganizacion Core de repositories base | done | https://github.com/miguelurueta/MiApp.Repository/pull/108 | pending | in_review |
| MiApp.Models | yes | implementation_required | modelos read model/query contexto historico y reorganizacion Core de modelos base | done | https://github.com/miguelurueta/MiApp.Models/pull/80 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-287` only in rows with `Impacta? = yes`.
Repos marked `implementation_required` must open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

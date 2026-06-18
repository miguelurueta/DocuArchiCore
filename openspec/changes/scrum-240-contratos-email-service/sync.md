# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-240`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-240`
- Summary: `CONTRATOS-EMAIL-SERVICE`
- Coordinator change: `openspec/changes/scrum-240-contratos-email-service/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | consumidor futuro de contratos Email; sin controller en SCRUM-240 | n/a | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | coordinacion OpenSpec, documentacion y PR final de integracion | done | https://github.com/miguelurueta/DocuArchiCore/pull/370 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | DTOs y contratos Email base: request/response, queue, DLQ, webhook y evidencia | pending | pending | pending | todo |
| MiApp.Services | yes | traceability_only | consumidor futuro SCRUMCORE-EMAIL-03; sin service en SCRUM-240 | n/a | n/a | pending | tracked |
| MiApp.Repository | yes | traceability_only | consumidor futuro SCRUMCORE-EMAIL-02; sin repository en SCRUM-240 | n/a | n/a | pending | tracked |
| MiApp.Models | yes | implementation_required | modelos C# base alineados a tablas MySQL creadas manualmente | pending | pending | pending | todo |

## Operating Rule

Run `opsxj:new SCRUM-240` only in rows with `Impacta? = yes`.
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

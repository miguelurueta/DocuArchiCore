# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-326`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-326`
- Summary: `CORRECION-MODULO-RADICADO-TIPO-MODULO-RADICACION`
- Coordinator change: `openspec/changes/scrum-326-correcion-modulo-radicado-tipo-modulo-ra/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | no_code_change | controller/contrato sin cambio funcional | n/a | n/a | n/a | n_a |
| DocuArchiCore | yes | implementation_required | OpenSpec, pruebas E2E/focales y documentacion tecnica | done | https://github.com/miguelurueta/DocuArchiCore/pull/423 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | contrato publico sin cambio | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/225 | pending | in_review |
| MiApp.Repository | no | no_code_change | builder Q07 sin diff funcional; cubierto por pruebas | n/a | n/a | n/a | n_a |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/101 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-326` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope
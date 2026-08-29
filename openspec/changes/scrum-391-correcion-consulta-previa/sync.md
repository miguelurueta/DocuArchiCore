# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-391`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-391`
- Summary: `CORRECION-CONSULTA-PREVIA`
- Coordinator change: `openspec/changes/scrum-391-correcion-consulta-previa/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | integración, pruebas y trazabilidad central | pending | n/a | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/150 | pending | in_review |
| MiApp.Services | yes | implementation_required | lista blanca y validación de referencias | pending | n/a | pending | todo |
| MiApp.Repository | yes | implementation_required | lecturas técnicas parametrizadas | pending | n/a | pending | todo |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/116 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-391` only in rows with `Impacta? = yes`.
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

- `MiApp.Models`: modelo interno (`21f8467`), PR #116; es la base de
  Repository y Services.
- `MiApp.DTOs`: contrato público (`858e51a`), PR #150; es la base de
  Services.
- `MiApp.Repository`: persistencia (`10eeb8a`), depende de `MiApp.Models`.
- `MiApp.Services`: caso de uso (`8573597`), depende de Models, DTOs y
  Repository.
- `DocuArchiCore`: integración final; depende de los cuatro satélites y reúne
  documentación, E2E y reconstrucción completa.

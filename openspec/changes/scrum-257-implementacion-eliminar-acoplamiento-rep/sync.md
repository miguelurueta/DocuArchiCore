# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-257`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-257`
- Summary: `IMPLEMENTACION-ELIMINAR-ACOPLAMIENTO-REPOSITORY-SERVICE`
- Coordinator change: `openspec/changes/scrum-257-implementacion-eliminar-acoplamiento-rep/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | revisar DI en Program.cs; abrir PR solo si el refactor exige ajuste de registros | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/324 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se esperan cambios de contrato DTO; solo validar consumidores | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | remover propiedad fisica de builders/policies o ajustar exclusiones si los archivos salen de Services | done | https://github.com/miguelurueta/MiApp.Services/pull/171 | pending | in_review |
| MiApp.Repository | yes | implementation_required | eliminar Compile Include cruzado y alojar codigo de persistencia/adapter en Repository | done | https://github.com/miguelurueta/MiApp.Repository/pull/100 | pending | in_review |
| MiApp.Models | no | no_code_change | no se esperan cambios de modelos; solo validar build | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-257` only in rows with `Impacta? = yes`.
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

# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-241`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-241`
- Summary: `DAPPER-REPOSITORIO-EMAIL-SERVICE`
- Coordinator change: `openspec/changes/scrum-241-dapper-repositorio-email-service/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | DI modular `AddEmailDispatchEngine` y registro de health check sin controller/API | done | https://github.com/miguelurueta/DocuArchi.Api/pull/144 | pending | in_review |
| DocuArchiCore | yes | implementation_required | OpenSpec, documentacion tecnica, pruebas focales y PR coordinador final | done | https://github.com/miguelurueta/DocuArchiCore/pull/375 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | n/a | n/a | pending | tracked |
| MiApp.Services | yes | traceability_only | fuera de alcance salvo brecha contractual confirmada | n/a | n/a | pending | tracked |
| MiApp.Repository | yes | implementation_required | `IRepositorioCorreo`, `RepositorioCorreo` y `RepositorioCorreoHealthCheck` usando `DapperCrudEngine` + `QueryOptions` | done | https://github.com/miguelurueta/MiApp.Repository/pull/107 | pending | in_review |
| MiApp.Models | yes | implementation_required | modelos Email alineados al DDL canonico de `Docs/DataModel/StorageEngine-Tables.md` por instruccion explicita del usuario | done | https://github.com/miguelurueta/MiApp.Models/pull/78 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-241` only in rows with `Impacta? = yes`.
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

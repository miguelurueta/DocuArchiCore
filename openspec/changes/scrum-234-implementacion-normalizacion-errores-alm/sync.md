# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-234`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-234`
- Summary: `IMPLEMENTACION-NORMALIZACION-ERRORES-ALMACENAMIENTO-DOCUMENTAL`
- Coordinator change: `openspec/changes/scrum-234-implementacion-normalizacion-errores-alm/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | normalizacion de errores en AlmacenamientoDocumentalController y upload temporal | done | https://github.com/miguelurueta/DocuArchi.Api/pull/128 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central, tests y documentacion tecnica | done | https://github.com/miguelurueta/DocuArchiCore/pull/305 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | possible_implementation | revisar compatibilidad AppError/AppResponses/AppMeta; cambiar solo si falta contrato aditivo | pending | n/a | pending | pending |
| MiApp.Services | yes | implementation_required | catalogo STO, normalizador y AlmacenarDocumentoUseCase | done | https://github.com/miguelurueta/MiApp.Services/pull/163 | pending | in_review |
| MiApp.Repository | no | no_code_change | no se esperan cambios DB/repositorios para este alcance | n/a | n/a | n/a | n_a |
| MiApp.Models | yes | possible_implementation | revisar StorageError/StoragePhase; cambiar solo si se requiere metadata aditiva | pending | n/a | pending | pending |

## Operating Rule

Run `opsxj:new SCRUM-234` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `possible_implementation` require a pre-implementation diff decision: if the existing contracts already support the scope, keep them as traceability/no-code; if not, open the repo change with a minimal additive diff.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-349`
- Summary: `VALIDACION-OBLI-CAMP-VISIBLE-TERCERO`
- Coordinator change: `openspec/changes/scrum-349-validacion-obli-camp-visible-tercero/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | controller y contrato se verifican, sin diff funcional esperado | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | orquestador OpenSpec, pruebas focales y documentacion tecnica | done | https://github.com/miguelurueta/DocuArchiCore/pull/457 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | no requiere contrato transversal nuevo | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | no hay UI en este repo | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | DTOs existentes se preservan sin cambios | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | cambio quirurgico en `ValidateCamposGuardar` | pending | pending | pending | in_progress |
| MiApp.Repository | yes | traceability_only | se verifica query de metadata, sin cambio de DapperCrudEngine/QueryOptions | pending | n/a | pending | tracked |
| MiApp.Models | no | no_code_change | no hay modelo nuevo ni cambio de estructura fisica | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-349` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.

## Implementation Split

- `MiApp.Services`: correccion productiva.
- `DocuArchiCore`: pruebas, OpenSpec, documentacion tecnica y revision arquitectonica.

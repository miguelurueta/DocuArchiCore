# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-268`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-268`
- Summary: `ORGANIZAR-MODELOS-ALMACENAMIENTO`
- Coordinator change: `openspec/changes/scrum-268-organizar-modelos-almacenamiento/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/137 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central, pruebas, fixtures E2E y documentacion tecnica | done | https://github.com/miguelurueta/DocuArchiCore/pull/343 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/91 | pending | in_review |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/176 | pending | in_review |
| MiApp.Repository | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Repository/pull/101 | pending | in_review |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/68 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-268` only in rows with `Impacta? = yes`.
Repos marked `implementation_required` must be checked for real diffs after implementation.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs unless evidence shows a required code/doc change.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## SCRUM-268 Specific Pattern

- `MiApp.Models`: primary implementation. This is where files move and namespaces change.
- `MiApp.Services`: likely implementation because services reference StorageEngine models.
- `MiApp.Repository`: likely implementation because repositories reference StorageEngine rows/models.
- `DocuArchi.Api`: validation and possible using fixes through compilation.
- `MiApp.DTOs`: traceability only unless a contract test proves direct reference impact.
- `DocuArchiCore`: OpenSpec, tests, E2E fixtures/evidence and documentation.
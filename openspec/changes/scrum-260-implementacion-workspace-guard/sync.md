# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-260`
- Summary: `IMPLEMENTACION-WORKSPACE-GUARD`
- Coordinator change: `openspec/changes/scrum-260-implementacion-workspace-guard/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | contiene OpenSpec, `Tools/jira-open/workspace-guard.ps1`, baseline, package script y documentacion | done | https://github.com/miguelurueta/DocuArchiCore/pull/334 | pending | in_review |
| DocuArchi.Api | no | no_code_change | sera inspeccionado por el guard mediante catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| DocuArchiCore.Abstractions | no | no_code_change | sera inspeccionado por el guard mediante catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo queda como repo opcional en catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | sera inspeccionado por el guard mediante catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| MiApp.Services | no | no_code_change | sera inspeccionado por el guard mediante catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| MiApp.Repository | no | no_code_change | sera inspeccionado por el guard mediante catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | sera inspeccionado por el guard mediante catalogo; sin diff funcional en este ticket | n/a | n/a | n/a | n_a |

## Operating Rule

Solo `DocuArchiCore` debe abrir branch/commit/PR para SCRUM-260. Los repos satelite pueden ser leidos por el guard en runtime local, pero no reciben cambios de codigo ni PRs.

## No Runtime Change Rule

Este cambio no debe modificar:

- `orchestrate:new`;
- `orchestrate:publish`;
- `orchestrate:archive`;
- `.sln`;
- `.csproj`;
- CI/Codespaces enforcement obligatorio.

## Future Follow-Up

- Prompt 2B: `ChangedOnly` avanzado + merge-base + output JSON para CI.
- Prompt 2C: secret scanner enterprise + baseline avanzado.
- Prompt 2D: CI/Codespaces enforcement obligatorio.


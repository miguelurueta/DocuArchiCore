# Repo Impact Plan

## Ticket

- Jira key: `SCRUM-390` (corrección posterior)
- Summary: Publicar Workflow Transition Preview en la API pública real
- Coordinator change: `openspec/changes/archive/2026-10-09-fix-scrum-390-workflow-preview-public-api/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `yes` | `implementation_required` | Controller público y DI preview | `n/a` | [#236](https://github.com/miguelurueta/DocuArchi.Api/pull/236) | `2026-10-09` | `merged` |
| `DocuArchiCore` | `yes` | `implementation_required` | Retiro del controller/DI, pruebas, documentación y coordinación OpenSpec | `n/a` | [#666](https://github.com/miguelurueta/DocuArchiCore/pull/666) | `2026-10-09` | `merged` |
| `DocuArchiCore.Abstractions` | `no` | `no_code_change` | Sin cambios contractuales | `n/a` | `n/a` | `n/a` | `n_a` |
| `DocuArchiCore.Web` | `no` | `no_code_change` | Frontend fuera de alcance | `n/a` | `n/a` | `n/a` | `n_a` |
| `MiApp.DTOs` | `no` | `no_code_change` | Se reutilizan DTOs existentes | `n/a` | `n/a` | `n/a` | `n_a` |
| `MiApp.Services` | `no` | `no_code_change` | Se reutilizan servicios existentes | `n/a` | `n/a` | `n/a` | `n_a` |
| `MiApp.Repository` | `no` | `no_code_change` | Se reutilizan repositorios y dialectos existentes | `n/a` | `n/a` | `n/a` | `n_a` |
| `MiApp.Models` | `no` | `no_code_change` | Se reutilizan modelos existentes | `n/a` | `n/a` | `n/a` | `n_a` |

## Operating Rule

Los cambios se realizan únicamente en worktrees aislados de `DocuArchi.Api` y `DocuArchiCore`, ambos basados en `origin/main`. No se incorporan diffs locales de SCRUM-412 ni se modifican artefactos de SCRUM-413.

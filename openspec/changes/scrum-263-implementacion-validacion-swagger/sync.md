# Repo Impact Plan

Use this template at the start of each Jira ticket (`SCRUM-263`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-263`
- Summary: `IMPLEMENTACION-VALIDACION-SWAGGER`
- Coordinator change: `openspec/changes/scrum-263-implementacion-validacion-swagger/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | no | validation_only | api:run resuelve y valida el proyecto desde catalogo; sin diff productivo esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| DocuArchiCore | yes | implementation_required | contiene Tools/jira-open, OpenSpec y documentacion del comando api:run | done | https://github.com/miguelurueta/DocuArchiCore/pull/338 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | validation_only | ProjectReferences pueden validarse para startup; sin diff esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| MiApp.Services | no | validation_only | ProjectReferences pueden validarse para startup; sin diff esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| MiApp.Repository | no | validation_only | ProjectReferences pueden validarse para startup; sin diff esperado ni PR satelite | n/a | n/a | n/a | validation_only |
| MiApp.Models | no | validation_only | ProjectReferences pueden validarse para startup; sin diff esperado ni PR satelite | n/a | n/a | n/a | validation_only |

## Operating Rule

Solo `DocuArchiCore` debe tener diff de implementacion en este SCRUM.

Los repos satelite se consideran `validation_only` porque el comando los inspecciona usando `repo-catalog.json`; por semantica de `opsxj:orchestrate:publish`, quedan con `Impacta? = no` para evitar PRs satelite vacios o falsos positivos por ramas historicas. Solo deben cambiar a `Impacta? = yes` si aparece un diff real aprobado.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

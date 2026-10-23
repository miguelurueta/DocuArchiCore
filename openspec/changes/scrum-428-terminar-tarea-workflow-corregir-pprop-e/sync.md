# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-428`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-428`
- Summary: `TERMINAR-TAREA-WORKFLOW-CORREGIR-PPROP-ERRORES`
- Coordinator change: `openspec/changes/scrum-428-terminar-tarea-workflow-corregir-pprop-e/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | existing HTTP correlation context, mapping and modular DI | done | https://github.com/miguelurueta/DocuArchi.Api/pull/249 | pending | merged |
| DocuArchiCore | yes | implementation_required | coordinator, tests, real E2E and own technical documentation | done | https://github.com/miguelurueta/DocuArchiCore/pull/730 | pending | ci_pending |
| DocuArchiCore.Abstractions | no | no_code_change | outside implementation scope | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | outside implementation scope | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | reuse AppResponses AppMeta Metadata and AppError without contract type changes | n/a | n/a | n/a | tracked |
| MiApp.Services | yes | implementation_required | typed cause propagation, existing error factory and correlated logs | done | https://github.com/miguelurueta/MiApp.Services/pull/322 | pending | merged |
| MiApp.Repository | yes | implementation_required | preserve read/write database causes and secondary rollback evidence without SQL or DDL changes | done | https://github.com/miguelurueta/MiApp.Repository/pull/211 | pending | merged |
| MiApp.Models | yes | implementation_required | internal diagnostic and server-only request correlation | done | https://github.com/miguelurueta/MiApp.Models/pull/133 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-428` only in rows with `Impacta? = yes`.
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

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DocuArchi.Api | development_dependency | merged_base | https://github.com/miguelurueta/DocuArchi.Api.git | 25fb1258ef3355e1433a7bf73b927cb5c36ef521 | n/a | merged | MERGED_BASELINE |
| MiApp.Models | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Models.git | 9c59b042c9f1045fb0ae2f83cb76769c790ed9ec | n/a | merged | MERGED_BASELINE |
| MiApp.Repository | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Repository.git | a24c1dfa99239f59d5100b501cfe3ae189fa7ebd | n/a | merged | MERGED_BASELINE |
| MiApp.Services | development_dependency | merged_base | https://github.com/miguelurueta/MiApp.Services.git | 2b2cfe2cbb9b3f79b31f994b40b9dce63c7e08ae | n/a | merged | MERGED_BASELINE |

## Integración definitiva SCRUM-428

La tabla Dependency Resolution anterior conserva el baseline de exploración, no la implementación final. Los SHAs de implementación fusionados están en build-manifest.json y en la evidencia merged-satellites.json de la carpeta técnica propia. Reconstrucción final ejecutada sin omitir restore/build: final-reconstruction.json; siete HEAD contrastados con el manifiesto.

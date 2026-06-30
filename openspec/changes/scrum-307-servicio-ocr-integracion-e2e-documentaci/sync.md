# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-307`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-307`
- Summary: `SERVICIO-OCR-INTEGRACION-E2E-DOCUMENTACION`
- Coordinator change: `openspec/changes/scrum-307-servicio-ocr-integracion-e2e-documentaci/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | API Document Processing y DI modular si se expone consumo publico; sin API OCR separada | pending | pending | pending | implementation_required |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/405 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos publicos Document Processing cuando aplique API; no DTOs de motor OCR | pending | pending | pending | implementation_required |
| MiApp.Services | yes | implementation_required | IDocumentProcessingService, orquestador, adapter OCR, mappers y reflejo de artefactos | pending | pending | pending | implementation_required |
| MiApp.Repository | yes | implementation_required | repositorios ra_docproc_* con DapperCrudEngine + QueryOptions | pending | pending | pending | implementation_required |
| MiApp.Models | yes | implementation_required | modelos persistentes ra_docproc_job, ra_docproc_artifact y ra_docproc_event | pending | pending | pending | implementation_required |

## Operating Rule

Run `opsxj:new SCRUM-307` only in rows with `Impacta? = yes`.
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

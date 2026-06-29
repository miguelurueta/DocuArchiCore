# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-305`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-305`
- Summary: `SERVICIO-OCR-ARTEFACTOS`
- Coordinator change: `openspec/changes/scrum-305-servicio-ocr-artefactos/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | DI modular de servicios OCR de artefactos | pending | pending | pending | implementation_pending |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/403 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se crean DTOs publicos en este SCRUM | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | modelos y servicios internos de artefactos OCR | pending | pending | pending | implementation_pending |
| MiApp.Repository | yes | implementation_required | consulta de artefactos por job en `ra_ocr_artifact` | pending | pending | pending | implementation_pending |
| MiApp.Models | no | no_code_change | se reutiliza modelo base `OcrArtifact` existente | n/a | n/a | n/a | n_a |

## Operating Rule

Run `opsxj:new SCRUM-305` only in rows with `Impacta? = yes`.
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

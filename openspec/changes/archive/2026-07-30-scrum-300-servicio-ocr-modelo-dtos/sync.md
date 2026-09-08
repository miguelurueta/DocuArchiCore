# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-300`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-300`
- Summary: `SERVICIO-OCR-MODELO-DTOS`
- Coordinator change: `openspec/changes/scrum-300-servicio-ocr-modelo-dtos/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registra DI modular para resolver configuracion OCR sin crear API publica | done | https://github.com/miguelurueta/DocuArchi.Api/pull/158 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/401 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | agrega DTOs internos para resolver configuracion OCR y preparar jobs | done | https://github.com/miguelurueta/MiApp.DTOs/pull/108 | pending | in_review |
| MiApp.Services | yes | implementation_required | agrega resolver OCR con snapshot auditable y fallback appsettings | done | https://github.com/miguelurueta/MiApp.Services/pull/204 | pending | in_review |
| MiApp.Repository | yes | implementation_required | agrega repositorios OCR con DapperCrudEngine y QueryOptions | done | https://github.com/miguelurueta/MiApp.Repository/pull/118 | pending | in_review |
| MiApp.Models | yes | implementation_required | agrega modelos de persistencia ra_ocr_* | done | https://github.com/miguelurueta/MiApp.Models/pull/91 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-300` only in rows with `Impacta? = yes`.
Only repos marked `implementation_required` should open branch/commit/PR.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

For `SCRUM-300`, the initial traceability-only classification was corrected after implementation review: the OCR base requires real implementation PRs in models, DTOs, repository, services and API DI.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

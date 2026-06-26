# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-299`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-299`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-EXTRACCION-OCR`
- Coordinator change: `openspec/changes/scrum-299-agente-resp-context-history-extraccion-o/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registra configuracion/DI OCR y mantiene frontera API administrativa | done | https://github.com/miguelurueta/DocuArchi.Api/pull/155 | pending | in_review |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/390 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | agrega flags administrativos includeOcr/ocrProvider y metricas OCR en respuesta | done | https://github.com/miguelurueta/MiApp.DTOs/pull/104 | pending | in_review |
| MiApp.Services | yes | implementation_required | implementa contrato OCR, motor Tesseract local e integracion con extractor documental | done | https://github.com/miguelurueta/MiApp.Services/pull/200 | pending | in_review |
| MiApp.Repository | yes | traceability_only | persistencia existente cubre estados, eventos, metadata y fragmentos sin nuevo SQL | pending | n/a | pending | tracked |
| MiApp.Models | yes | implementation_required | agrega opciones/resultados OCR al modelo interno de extraccion documental | done | https://github.com/miguelurueta/MiApp.Models/pull/89 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-299` only in rows with `Impacta? = yes`.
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

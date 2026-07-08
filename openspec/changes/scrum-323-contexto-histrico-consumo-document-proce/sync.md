# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-323`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-323`
- Summary: `CONTEXTO-HISTRICO-CONSUMO-DOCUMENT-PROCESING`
- Coordinator change: `openspec/changes/scrum-323-contexto-histrico-consumo-document-proce/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | registrar adaptador/fabrica/mapper de Contexto Historico hacia Document Processing en DI modular | pending | pending | pending | pending |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/421 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | no | no_code_change | no se agregan contratos HTTP/publicos; se reutilizan contratos internos existentes | n/a | n/a | n/a | n_a |
| MiApp.Services | yes | implementation_required | crear adaptador Contexto Historico -> IDocumentProcessingService, factory de request, mapper de resultado y trazabilidad metadata_json | pending | pending | pending | pending |
| MiApp.Repository | no | no_code_change | se reutilizan columnas existentes ra_context_history_* y repositorios DocProcessing existentes | n/a | n/a | n/a | n_a |
| MiApp.Models | yes | implementation_required | se agrega UsuarioId a opciones internas de extraccion para resolver stored-document en Document Processing sin hardcodear usuario | pending | pending | pending | pending |

## Operating Rule

Run `opsxj:new SCRUM-323` only in rows with `Impacta? = yes`.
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

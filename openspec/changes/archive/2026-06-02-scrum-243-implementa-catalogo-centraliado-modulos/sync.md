# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-243`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-243`
- Summary: `IMPLEMENTA-CATALOGO-CENTRALIADO-MODULOS`
- Coordinator change: `openspec/changes/scrum-243-implementa-catalogo-centraliado-modulos/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | normalizacion de sourceModule en DeleteDocumentoController y validacion/logging de ReemplazoPdfController | pending | n/a | pending | todo |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/311 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato ReemplazarDocumentoPdfRequest.ModuloRegistro debe documentar/soportar aliases sin texto libre efectivo | pending | n/a | pending | todo |
| MiApp.Services | yes | implementation_required | DeleteSourceModuleCatalog, reglas Delete, workflow storage builder, reemplazo PDF y radicacion deben usar AuditModuleCatalog | pending | n/a | pending | todo |
| MiApp.Repository | yes | implementation_required | LogDocuarchiRepository e inserts de delete/radicacion deben normalizar MODULO_REGISTRO | pending | n/a | pending | todo |
| MiApp.Models | yes | implementation_required | crear AuditModuleCatalog y actualizar modelos audit/workflow storage defaults | pending | n/a | pending | todo |

## Operating Rule

Run `opsxj:new SCRUM-243` only in rows with `Impacta? = yes`.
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

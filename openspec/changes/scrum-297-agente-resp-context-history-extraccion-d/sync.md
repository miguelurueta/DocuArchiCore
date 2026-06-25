# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-297`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-297`
- Summary: `AGENTE-RESP-CONTEXT-HISTORY-EXTRACCION-DOCUMENTAL`
- Coordinator change: `openspec/changes/scrum-297-agente-resp-context-history-extraccion-d/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | controller administrativo extraer-documentos, estado extendido y DI del flujo de extraccion documental | done | pending | pending | tracked |
| DocuArchiCore | yes | implementation_required | orquestador openspec central, documentacion tecnica, prompts y E2E live | done | https://github.com/miguelurueta/DocuArchiCore/pull/388 | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos administrativos de extraccion documental, estado operativo y reintento | done | pending | pending | tracked |
| MiApp.Services | yes | implementation_required | servicio administrativo de extraccion, calidad textual, deduplicacion y reporte operativo | done | pending | pending | tracked |
| MiApp.Repository | yes | implementation_required | consultas persistentes sobre indice documental, fragmentos, estados y limpieza de reintentos | done | pending | pending | tracked |
| MiApp.Models | yes | implementation_required | modelos de persistencia y estados documentales usados por el extractor historico | done | pending | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-297` only in rows with `Impacta? = yes`.
Repos marked `implementation_required` must open branch/commit/PR with the functional diff for that layer.
Repos marked `traceability_only` stay in `sync.md` without opening empty PRs.
Rows with `Impacta? = no` must stay as `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

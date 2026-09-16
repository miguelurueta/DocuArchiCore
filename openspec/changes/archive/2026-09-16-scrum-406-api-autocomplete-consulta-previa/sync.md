# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-406`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-406`
- Summary: `API-AUTOCOMPLETE-CONSULTA-PREVIA`
- Coordinator change: `openspec/changes/scrum-406-api-autocomplete-consulta-previa/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint, claims, OpenAPI y DI | done | https://github.com/miguelurueta/DocuArchi.Api/pull/222 | done | archived |
| DocuArchiCore | yes | implementation_required | orquestador OpenSpec, documentación y pruebas | done | https://github.com/miguelurueta/DocuArchiCore/pull/616 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato request/response y metadata de estructura | done | https://github.com/miguelurueta/MiApp.DTOs/pull/166 | done | archived |
| MiApp.Services | yes | implementation_required | resolvedor, providers, fachada y errores | done | https://github.com/miguelurueta/MiApp.Services/pull/283 | done | archived |
| MiApp.Repository | yes | implementation_required | metadata campo_sistema y acceso distinct_values seguro | done | https://github.com/miguelurueta/MiApp.Repository/pull/178 | done | archived |
| MiApp.Models | yes | implementation_required | metadata interna campo_sistema para resolver campo dinámico | done | https://github.com/miguelurueta/MiApp.Models/pull/123 | done | archived |

## Operating Rule

Run `opsxj:new SCRUM-406` only in rows with `Impacta? = yes`.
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
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
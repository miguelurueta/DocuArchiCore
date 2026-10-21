# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-244`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-244`
- Summary: `API-REST-CONTROLLER-EMAIL-SERVICE`
- Coordinator change: `openspec/changes/scrum-244-api-rest-controller-email-service/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | Implementación ya integrada por PR #220; PR #239 cerrado como redundante | complete | #220 merged | complete | integrated |
| DocuArchiCore | yes | implementation_required | Documentación, prueba estructural y CI | complete | #715 merged | complete | integrated |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Repository | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-244` only in rows with `Impacta? = yes`.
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

## Refinamiento documental de 2026-10-21

La publicación actual solo modifica DocuArchiCore. Los seis repositorios satélite se consumen desde main limpio fijado en build-manifest.json; no se publicaron cambios locales ni PRs vacíos. Pruebas locales: 12 xUnit y 7 Node aprobadas. El run remoto 39672084983 reconstruyó las dependencias y terminó en success.

Integración histórica verificada: API #220 y Core #601 fusionados; Services #282 fusionado. PR API #239 contiene la entrega histórica del controlador ya integrada mediante #220 y extendida en main; su resolución queda registrada en la publicación actual.

PR de esta entrega: https://github.com/miguelurueta/DocuArchiCore/pull/715, fusionado como 32bc831e8ac2a8f76fac72a664f05c57d8be0444. PR API #239 cerrado como redundante de #220. El repositorio volvió a visibilidad privada después de CI y merge. Evidencia en Docs/Email/Despacho/Core/SCRUM-244-controlador-correo/Evidencias/publicacion-pr-715.json.

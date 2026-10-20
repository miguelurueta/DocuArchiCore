# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-421`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-421`
- Summary: `TERMINAR-TAREA-UNIFICAR-RESOLUCION-RUTA-FLUJO`
- Coordinator change: `openspec/changes/scrum-421-terminar-tarea-unificar-resolucion-ruta/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | DI modular existente y controladores compatibles; pruebas de resolución y HTTP aprobadas. Sin cambios SCRUM-421 en API. | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | Implementacion SCRUM-421 conforme a PR Composition Strategy | done | https://github.com/miguelurueta/DocuArchiCore/pull/705 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | Implementacion SCRUM-421 conforme a PR Composition Strategy | done | https://github.com/miguelurueta/MiApp.Services/pull/317 | pending | in_review |
| MiApp.Repository | yes | implementation_required | Implementacion SCRUM-421 conforme a PR Composition Strategy | done | https://github.com/miguelurueta/MiApp.Repository/pull/206 | pending | merged |
| MiApp.Models | yes | implementation_required | Implementacion SCRUM-421 conforme a PR Composition Strategy | done | https://github.com/miguelurueta/MiApp.Models/pull/131 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-421` only in rows with `Impacta? = yes`.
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

## Composición acordada de SCRUM-421

Orden: MiApp.Models → MiApp.Repository → MiApp.Services → DocuArchiCore (#705). Tres satélites requieren implementación; API y DTOs conservan trazabilidad sin PR vacío y Web no cambia. Publicación y verificaciones continúan pendientes. No se altera dependencyResolution de Prompts previos ni se inventan SHA/PR publicados. El plan detallado y los gates están en design.md; orchestration-state.json refleja las dependencias internas y modos de validación.
## Bloqueo de publicación 2026-10-19

Models #131 y Core #705 publicados. CI no inició por facturación/límite de GitHub Actions; Repository/Services permanecen en commits locales verificados hasta resolver la dependencia. Evidencia: Docs/Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo/10-Estado-Publicacion.md.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |

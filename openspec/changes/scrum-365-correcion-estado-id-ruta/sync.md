# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-365`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-365`
- Summary: `CORRECION-ESTADO-ID-RUTA`
- Coordinator change: `openspec/changes/scrum-365-correcion-estado-id-ruta/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Controller y DI modular para propagar el alias Workflow y resolver la ruta efectiva | done | [#200](https://github.com/miguelurueta/DocuArchi.Api/pull/200) | pending | merged |
| DocuArchiCore | yes | implementation_required | Orquestación OpenSpec, documentación, pruebas focales, contrato, E2E y consolidación final | done | [#477](https://github.com/miguelurueta/DocuArchiCore/pull/477) | pending | in_review |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Campos opcionales `idRutaWorkflow` e `idRutaWorkflowConfigurada` en el contrato | done | [#141](https://github.com/miguelurueta/MiApp.DTOs/pull/141) | pending | merged |
| MiApp.Services | yes | implementation_required | Orquestación de la ruta efectiva, semántica sin fallback y observabilidad | done | [#256](https://github.com/miguelurueta/MiApp.Services/pull/256) | pending | merged |
| MiApp.Repository | yes | implementation_required | Consulta parametrizada de `INICIO_TAREAS_WORKFLOW` y proyección de ruta configurada | done | [#153](https://github.com/miguelurueta/MiApp.Repository/pull/153) | pending | merged |
| MiApp.Models | yes | implementation_required | Proyección nullable de la ruta configurada del tipo documental | done | [#112](https://github.com/miguelurueta/MiApp.Models/pull/112) | pending | merged |

## Operating Rule

All impacted repositories in this matrix required implementation and were merged
in dependency order: DTOs, Models, Repository, Services and API. The
coordinator PR remains the final integration gate, keeping the documentation,
tests, architecture review and cross-repository evidence together.

Rows with `Impacta? = no` remain `n/a` to make scope explicit.

## Typical API Change Pattern

- `DocuArchi.Api`: usually yes
- `MiApp.Services`: usually yes
- `MiApp.Repository`: usually yes
- `MiApp.DTOs`: usually yes
- `MiApp.Models`: optional (only if model changes)
- `DocuArchiCore` / `DocuArchiCore.Web`: only if coordinator or UI is in scope

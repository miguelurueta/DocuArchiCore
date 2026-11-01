# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-485`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-485`
- Summary: `RADICACION-COREECION-PROPIETARIO-WORKFLOW`
- Coordinator change: `openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| DocuArchiCore | yes | implementation_required | pruebas/docs y reconstrucción final; depende de Repository y Services | done | https://github.com/miguelurueta/DocuArchiCore/pull/759 | pending | in_progress |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | resolver propietario inicial desde actor; depende de Repository | pending | pending | pending | todo |
| MiApp.Repository | yes | implementation_required | lectura de grupo/actividad/ruta con causa preservada | pending | pending | pending | todo |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Operating Rule

Run `opsxj:new SCRUM-485` only in rows with `Impacta? = yes`.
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


## Legibilidad en traspasos

- Incluir AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) en cada traspaso a repos hermanos; no se heredan automaticamente. Exigir nombres descriptivos en espanol, XML util, validacion del codigo y codeReadabilityReview vigente por miembro.

- Para documentacion aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08); el coordinador valida localmente las fuentes del alcance al cierre, sin tareas nuevas en CI.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |

## Traspaso de SCRUM-485

Alcance autorizado: Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs y Errors; Repository/Repositorio/Workflow/Grupo/GruposWorkflowR.cs. Conservar INSERT de tareas y APIs públicas. Aplicar explícitamente AGENTS.md del coordinador, Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08) y BE-12 Docs/Architecture/Radicacion/Core/PROMPT-12-BE-CORRECCION-PROPIETARIO-INICIAL-TAREA-WORKFLOW.md. Evidencias: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias. Registrar commits probados finales; estos requisitos no se heredan por proximidad entre repos. Integrar Repository → Services → coordinador, con reconstrucción final completa. No tocar cambios locales previos de API ni rama DTOs ajena.

## Commits locales probados

- MiApp.Repository: 4976ad4b255550b42249c58f4b270d1a0724e281.
- MiApp.Services: 0617fb8 (corrección principal), seguido de 2577b9804b4b98140b6755c5a15ddb87eb3660d5 como implementación final probada.
- Suite final: 133 aprobadas, sin omisiones. E2E real posterior aprobado en las bases DA/WF actuales del equipo de pruebas: HTTP 200, propietario 137/actividad 91 del actor 141 y responsable destinatario 144. Evidencia: Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/Evidencias/e2e-base-local-actual.json. Alta conservada para ampliar escenarios: radicado interno 991, estado 272, tarea 1088. Publicación y validaciones remotas se registran por separado; no se declara merge.

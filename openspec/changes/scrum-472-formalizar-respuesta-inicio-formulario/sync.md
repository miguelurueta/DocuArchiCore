# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-472`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-472`
- Summary: `FORMALIZAR-RESPUESTA-INICIO-FORMULARIO`
- Coordinator change: `openspec/changes/scrum-472-formalizar-respuesta-inicio-formulario/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | preparación backend requerida por alcance original; diff funcional ya verificado | prepared | n/a | pending | todo |
| DocuArchiCore | yes | implementation_required | diseño, especificación, pruebas y documentación SCRUM-472 | prepared | https://github.com/miguelurueta/DocuArchiCore/pull/737 | pending | in_progress |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/201 | pending | in_review |
| MiApp.Services | yes | implementation_required | preparación backend requerida por alcance original; diff funcional ya verificado | prepared | n/a | pending | todo |
| MiApp.Repository | yes | implementation_required | preparación backend requerida por alcance original; diff funcional ya verificado | prepared | n/a | pending | todo |
| MiApp.Models | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Models/pull/134 | pending | in_review |

## Operating Rule

Run `opsxj:new SCRUM-472` only in rows with `Impacta? = yes`.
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

Fuente contractual disponible: sección de preparación de `Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/01-BE-contratos-estados-permisos.md` (commit `b7dd8e81`). Permite continuar el refinamiento DTO/OpenAPI; no requiere un archivo adicional del usuario ni completar todo SCRUM-473. No equivale a dependencia Git integrada ni a evidencia runtime. Ver B-01 cerrado y B-02 en design.md.

El plan de PRs de design.md expresa impacto previsto. Los cinco satélites tienen diff funcional real y ahora se clasifican implementation_required en sync y estado persistido antes de primera publicación; no se agregaron repos ni capacidades. El plan inicial se conserva en Evidencias/05-Plan-Orquestacion-Inicial.json. No mezclar el cambio local DocuArchi.Api.csproj.user. React/EMAIL-SERVICE quedan fuera de esta implementación.

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
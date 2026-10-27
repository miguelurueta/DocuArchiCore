# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-430`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-430`
- Summary: `AGENTE-REDACTOR-RESPUESTA-INTEGRACION`
- Coordinator change: `openspec/changes/scrum-430-agente-redactor-respuesta-integracion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementación validada y fusionada | done | https://github.com/miguelurueta/DocuArchi.Api/pull/253 | done | archived |
| DocuArchiCore | yes | implementation_required | implementación validada y fusionada | done | https://github.com/miguelurueta/DocuArchiCore/pull/746 | done | archived |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementación validada y fusionada | done | https://github.com/miguelurueta/MiApp.DTOs/pull/202 | done | archived |
| MiApp.Services | yes | implementation_required | implementación validada y fusionada | done | https://github.com/miguelurueta/MiApp.Services/pull/326 | done | archived |
| MiApp.Repository | yes | implementation_required | implementación validada y fusionada | done | https://github.com/miguelurueta/MiApp.Repository/pull/215 | done | archived |
| MiApp.Models | yes | implementation_required | implementación validada y fusionada | done | https://github.com/miguelurueta/MiApp.Models/pull/136 | done | archived |

## Operating Rule

Run `opsxj:new SCRUM-430` only in rows with `Impacta? = yes`.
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

## Refinamiento SCRUM-430

Impacto de implementación previsto: Models, DTOs, Repository, Services y Api. Se promueven a implementation_required tras verificar los diffs funcionales; la secuencia está en design.md. Abstractions reutiliza sesiones sin código nuevo previsto. Documentación y traspasos propios en Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/. La continuación del flujo solicita implementación y pruebas E2E reales; los commits y resultados se registran en Traspaso-Repos.md.
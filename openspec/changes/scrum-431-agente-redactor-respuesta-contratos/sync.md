# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-431`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-431`
- Summary: `AGENTE-REDACTOR-RESPUESTA-CONTRATOS`
- Coordinator change: `openspec/changes/scrum-431-agente-redactor-respuesta-contratos/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | base HTTP en commit local; E2E positivo pendiente | pending | pending | pending | implementation_in_progress |
| DocuArchiCore | yes | implementation_required | OpenSpec y refinamiento SCRUM-431 | done | https://github.com/miguelurueta/DocuArchiCore/pull/817 | pending | pr_created |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | base HTTP en commit local; E2E positivo pendiente | pending | pending | pending | implementation_in_progress |
| MiApp.Services | yes | implementation_required | base HTTP en commit local; E2E positivo pendiente | pending | pending | pending | implementation_in_progress |
| MiApp.Repository | yes | implementation_required | base HTTP en commit local; E2E positivo pendiente | pending | pending | pending | implementation_in_progress |
| MiApp.Models | yes | implementation_required | base HTTP en commit local; E2E positivo pendiente | pending | pending | pending | implementation_in_progress |

## Operating Rule

Run `opsxj:new SCRUM-431` only in rows with `Impacta? = yes`.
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

## Refinamiento en curso

La exploración y documentación propias están en `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental`. Contexto regenerado con Tools/Generate-OpenSpecMultiRepoContext.ps1; ver openspec/context/multi-repo-context.md. Repos satélite conservan seguimiento inicial; el impacto funcional definitivo depende del diseño. D-01 de identidad está pendiente del responsable; no se aplica código ni se presentan pruebas como ejecutadas. El Core PR 817 real se registra para evitar dejarlo como planificado.

## Entrega interna independiente D-07

Services `4f9b052d763df2fdf6f438bf56e3bb85626bcac5` es un commit local del adaptador, sin PR/publicación satélite. 65 pruebas .NET aprobadas (22 nuevas y 43 existentes), cero fallos/omisiones; no HTTP/E2E. D-01 y API completa siguen pendientes. Evidencia: `Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Evidencias/Adaptador/resultado.json`.

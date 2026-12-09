# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-504`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-504`
- Summary: `RBAC-01 — Base segura y consultas administrativas (8 APIs)`
- Coordinator change: `openspec/changes/scrum-504-rbac-01-base-segura-y-consultas-administ/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Diez GET de consulta RBAC, políticas y frontera HTTP Production; ampliación aditiva validada. | done | https://github.com/miguelurueta/DocuArchi.Api/pull/272 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/805 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Contratos de consultas RBAC paginadas. | done | https://github.com/miguelurueta/MiApp.DTOs/pull/211 | pending | merged |
| MiApp.Services | yes | implementation_required | Ámbito, autorización, diagnóstico, delegación y casos de consulta. | done | https://github.com/miguelurueta/MiApp.Services/pull/346 | pending | merged |
| MiApp.Repository | yes | implementation_required | Consultas vigentes, unidad transaccional y eventos compartidos. | done | https://github.com/miguelurueta/MiApp.Repository/pull/236 | pending | merged |
| MiApp.Models | yes | implementation_required | Contexto, proyecciones y contratos compartidos de comandos. | done | https://github.com/miguelurueta/MiApp.Models/pull/152 | pending | merged |

## Operating Rule

Run `opsxj:new SCRUM-504` only in rows with `Impacta? = yes`.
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

## Estado local observado

Implementación local y 51 tareas completadas. Evidencia: 65 pruebas únicas previas; doce casos de integración repetidos con éxito en MySQL 5.1.37-community mediante MySql.Data 9.5 y base aislada eliminada; matriz viva de 71 pasos con tres logins y entrada node:test sin omisiones; revocación con JWT previo/restauración verificada. Entrega local administrada y commits locales disponibles. La validación documental final y el estado arquitectónico se consultan en architecture-review.json. Sin publicación ni merge remoto de la implementación.

## Entrega de ampliación

66 tareas cerradas. Diez consultas y soporte compartido; 74/74 pruebas administrativas ejecutadas en MySQL 5.1.37, sin omitidas, 56 miembros LEG y DOC 322 símbolos/44 diagramas/10 casos vigentes. Evidencia en ampliacion-resultado-final.json y reportes enlazados. React intacto; esquema productivo ya verificado mediante SELECT. Sin provisión de permisos futuros. Pendientes: commits de ampliación, entrega local administrada, PR/CI/merge y archive del flujo.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |

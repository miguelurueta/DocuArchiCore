# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-418`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-418`
- Summary: `TERMINAR-TAREA-COMPLETAR-GESTION`
- Coordinator change: `openspec/changes/scrum-418-terminar-tarea-completar-gestion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | DI y configuración del preview gestionado | done | pending | pending | ready |
| DocuArchiCore | yes | implementation_required | tests, documentación y orquestación central | done | [#692](https://github.com/miguelurueta/DocuArchiCore/pull/692) | pending | ready |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.DTOs/pull/192 | pending | in_review |
| MiApp.Services | yes | implementation_required | resolución, token, preparación, replay y ejecución | done | pending | pending | ready |
| MiApp.Repository | yes | implementation_required | lecturas autoritativas, transición y auditoría | done | pending | pending | ready |
| MiApp.Models | yes | implementation_required | modelos internos tipados de destino y token | done | pending | pending | ready |

## Operating Rule

Run `opsxj:new SCRUM-418` only in rows with `Impacta? = yes`.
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

## Implementation Base Snapshots

Los checkouts principales permanecen intactos. La implementación usa worktrees aislados registrados en `.opsxj/orchestrator/worktrees/scrum-418/`.

| Repo | Branch | Base | Worktree |
| --- | --- | --- | --- |
| DocuArchi.Api | `scrum-418-terminar-tarea-completar-gestion` | `544572d3cf2ffea7467fe6845e61b9eedf70af06` | `DocuArchiCore/.tmp/opsxj/scrum-418/DocuArchi.Api` |
| MiApp.DTOs | `scrum-418-terminar-tarea-completar-gestion` | `4ac9701255f65d2c13b3055454a7e55bd573dc89` | `DocuArchiCore/.tmp/opsxj/scrum-418/MiApp.DTOs` |
| MiApp.Models | `scrum-418-terminar-tarea-completar-gestion` | `f6965d06f43a2a2cec6e18767d52306846c203a2` | `DocuArchiCore/.tmp/opsxj/scrum-418/MiApp.Models` |
| MiApp.Repository | `scrum-418-terminar-tarea-completar-gestion` | `e7ec0613d8e3c2c81bc372f25f5fe115a1cc42bb` | `DocuArchiCore/.tmp/opsxj/scrum-418/MiApp.Repository` |
| MiApp.Services | `scrum-418-terminar-tarea-completar-gestion` | `4f8794f2d79a1186c78b143a4fc03c5a02d1afa4` | `DocuArchiCore/.tmp/opsxj/scrum-418/MiApp.Services` |

## Verified implementation commits

| Repo | Commit |
| --- | --- |
| MiApp.Models | `59112a8` |
| MiApp.DTOs | `81c049a` |
| MiApp.Repository | `c222a45` |
| MiApp.Services | `b380505` |
| DocuArchi.Api | `029829f` |

## E2E real verificado

- Ejecución UTC: `2026-10-14T12:10:35.151Z`; reverificación post-commit: `2026-10-14T12:20:17.773Z`.
- Radicado real autorizado y resultado conservado: `2600466700071`.
- Runner reutilizable: `Tools/e2e-agent/test/scrum418ManagedDestinationCompletion.live.e2e.test.js`.
- Resultado: 2 pruebas aprobadas, 0 fallidas; preview HTTP, commit atómico, destino
  Carolina/Secretaría General, origen cerrado con marcador legacy `0`, fila operacional, auditoría
  e idempotencia aprobados; replay sin segunda transición.
- Evidencia: `Docs/Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/Evidencias/e2e-real.json`.
- Limitación: la consulta HTTP autenticada como Carolina requiere
  `E2E_SCRUM418_DESTINATION_PASSWORD`; sin esa credencial el runner valida la bandeja por persistencia
  operacional real y registra explícitamente la comprobación HTTP como no ejecutada.
- Estado al ejecutar: Repository `c222a45` contiene la normalización; los seis SHAs ejecutados están
  declarados dentro del artefacto.

## Corrección forense posterior a la E2E

- Hallazgo: sólo las tareas nuevas `994` y `1008` conservaban
  `ESTADO_ACTIVIDA_MODULO_RAD=1` después del cierre; 49 transiciones legacy equivalentes tenían `0`.
- Corrección: el cierre condicional normaliza el marcador a `0` dentro del mismo `UPDATE`
  transaccional de `FECHA_FIN` y duraciones.
- Verificación: store 6/6; integración MySQL desechable 6/6; regresión Workflow/Terminar no-SQL
  Server 331/331; contratos SQL Server 7/7; contrato runner E2E 1/1.
- Limitación: las dos pruebas que requieren contenedor SQL Server no pudieron ejecutarse porque
  Docker no está disponible.
- Evidencia posterior: el radicado `2600466700071` cerró el estado `2637` con marcador `0`, creó
  `2638` para Workflow `139`/actividad `116`/ruta `9`, dejó Radicación en `2`, auditoría `159` e
  idempotencia `22` en `COMPLETED`. El comparador legacy homogéneo `2500466700035`/tarea `933`
  presenta la misma forma, incluida la fila operacional en `1`; `2600466700067` usa otra variante
  operacional y no se toma como comparador integral.

# Repo Impact Plan Template

Use this template at the start of each Jira ticket (`SCRUM-418`) to decide exactly where to run `opsxj:new` and `opsxj:archive`.

## Ticket

- Jira key: `SCRUM-418`
- Summary: `TERMINAR-TAREA-COMPLETAR-GESTION`
- Coordinator change: `openspec/changes/scrum-418-terminar-tarea-completar-gestion/`

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | DI y configuración del preview gestionado | done | https://github.com/miguelurueta/DocuArchi.Api/pull/244 | pending | merged |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/692 | pending | validation_pending |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contrato publico de terminacion gestionada | done | https://github.com/miguelurueta/MiApp.DTOs/pull/192 | pending | merged |
| MiApp.Services | yes | implementation_required | resolución, token, preparación, replay y ejecución | done | https://github.com/miguelurueta/MiApp.Services/pull/313 | pending | merged |
| MiApp.Repository | yes | implementation_required | lecturas autoritativas, transición y auditoría | done | https://github.com/miguelurueta/MiApp.Repository/pull/201 | pending | merged |
| MiApp.Models | yes | implementation_required | modelos internos tipados de destino y token | done | https://github.com/miguelurueta/MiApp.Models/pull/130 | pending | merged |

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
| DocuArchiCore | `323409fd` |
| MiApp.Models | `a508d9d` |
| MiApp.DTOs | `81c049a` |
| MiApp.Repository | `2bbc6c1` |
| MiApp.Services | `2a348d3` |
| DocuArchi.Api | `029829f` |

## Publicación verificada

| Orden | Repo | PR | Commit implementado | Commit de merge | CI de publicación | Estado |
| ---: | --- | --- | --- | --- | --- | --- |
| 1 | MiApp.DTOs | [#192](https://github.com/miguelurueta/MiApp.DTOs/pull/192) | `81c049a` | `c196265` | `38557671088` | merged |
| 2 | MiApp.Models | [#130](https://github.com/miguelurueta/MiApp.Models/pull/130) | `a508d9d` | `fe8b3ee` | `38658336286` | merged |
| 3 | MiApp.Repository | [#201](https://github.com/miguelurueta/MiApp.Repository/pull/201) | `2bbc6c1` | `4c7bbe6` | `38660920109` | merged |
| 4 | MiApp.Services | [#313](https://github.com/miguelurueta/MiApp.Services/pull/313) | `2a348d3` | `0f32379` | `38672060409` | merged |
| 5 | DocuArchi.Api | [#244](https://github.com/miguelurueta/DocuArchi.Api/pull/244) | `029829f` | `21cf20f` | `38672617889` | merged |
| 6 | DocuArchiCore | [#692](https://github.com/miguelurueta/DocuArchiCore/pull/692) | `cfec0d4` (contenido y manifiesto revisados; seguido sólo por sello) | pendiente | pendiente de reconstrucción final | open |

Los cinco repositorios satélite fueron compilados mediante reconstrucción multi-repositorio antes de
su merge. La validación y el merge del coordinador se ejecutan después de este cierre documental; no
se declaran aprobados en este inventario hasta obtener evidencia verde del PR #692.

La corrida coordinadora `38674372045` no se contabiliza como aprobada: compiló el backend, pero el guard
SCRUM-242 intentó resolver un proyecto de pruebas ausente en el snapshot Core histórico. Se corrigió la
infraestructura para ejecutar ese guard desde HEAD con los satélites reconstruidos por `SatelliteRoot`.
Localmente pasaron SCRUM-242 1/1 y SCRUM-418 3/3; queda obligatoria la nueva reconstrucción remota.

La corrida `38675728576` tampoco se contabiliza: reveló que el manifiesto fallback `fix-scrum-391`
fijaba además un API anterior al guard. El manifiesto propio `build-manifest.json` fija Core `283a86f`,
API `21cf20f`, DTOs `c196265`, Models `fe8b3ee`, Repository `4c7bbe6`, Services `0f32379` y Abstractions
`d320815`. Reconstrucción local: manifiesto/restauración PASS, cero errores; contratos 1/1 y 3/3 PASS.

## E2E real verificada

- La ejecución histórica sobre `2600466700071` fue invalidada: el runner anterior preparó por SQL
  la asignación y una respuesta terminada, por lo que no probó el flujo natural de Radicación.
- Runner reutilizable: `Tools/e2e-agent/test/scrum418ManagedDestinationCompletion.live.e2e.test.js`.
- Estado del runner corregido: contrato no invasivo 2/2; ejecución real sobre `2600466700073`
  con 3 aprobadas, 0 fallidas y 1 omitida por credencial de bandeja de destino.
- Evidencia: `Docs/Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/Evidencias/e2e-real.json`.
- Limitación: la consulta HTTP autenticada como Carolina requiere
  `E2E_SCRUM418_DESTINATION_PASSWORD`; sin esa credencial el runner valida la bandeja por persistencia
  operacional real y registra explícitamente la comprobación HTTP como no ejecutada.
- La evidencia vigente permanece con estado `passed`, contiene los SHAs ejecutados y demuestra
  cierre, asignación a Carolina Cruz, auditoría, idempotencia y replay sin duplicados.
- Verificación adicional: `2600466700075` aprobó 4/4 escenarios ejecutados, cerró `2643`, creó
  `2644` para Workflow `139`/actividad `116`, completó respuesta `730` con ruta `9`/tarea `1012` y
  no creó duplicados en el replay. La auditoría independiente está en
  `Evidencias/e2e-real-2600466700075.json`.
- La forma legacy observada antes del cierre identifica una brecha de despliegue, no de código: el
  escritor corregido es `c52e8b4`, contenido en el SHA Repository verificado `2bbc6c1`.

## Corrección forense posterior a la E2E

- Hallazgo: sólo las tareas nuevas `994` y `1008` conservaban
  `ESTADO_ACTIVIDA_MODULO_RAD=1` después del cierre; 49 transiciones legacy equivalentes tenían `0`.
- Corrección: el cierre condicional normaliza el marcador a `0` dentro del mismo `UPDATE`
  transaccional de `FECHA_FIN` y duraciones.
- Verificación posterior a la corrección integral: 66/66 pruebas enfocadas; regresión amplia
  396 aprobadas y 9 integraciones de contenedor omitidas; contrato runner E2E 2/2.
- Compatibilidad productiva: la ejecución live corrigió dentro de la transacción únicamente los
  metadatos técnicos ausentes del registro abierto, sin migración masiva ni cambio funcional de respuesta.
- Evidencia posterior: el radicado `2600466700071` cerró el estado `2637` con marcador `0`, creó
  `2638` para Workflow `139`/actividad `116`/ruta `9`, dejó Radicación en `2`, auditoría `159` e
  idempotencia `22` en `COMPLETED`. El comparador legacy homogéneo `2500466700035`/tarea `933`
  presenta la misma forma, incluida la fila operacional en `1`; `2600466700067` usa otra variante
  operacional y no se toma como comparador integral.

# Infraestructura E2E afín a SCRUM-421

Inspección de código realizada el 2026-10-19, a petición del usuario. No se ejecutaron endpoints ni consultas de base de datos durante esta inspección. El usuario exige pruebas E2E reales para aceptar la implementación; las pruebas con dobles son complementarias.

## Rectificación del diagnóstico anterior

`e2e:inventory --scope SCRUM-421` busca coincidencias textuales en nombres/contenido (`src/e2eInventory.js`, `matchesScope` y `scanTests`). Que no encuentre un escenario específico no demuestra ausencia de infraestructura reutilizable. Hay pruebas afines de Workflow y evidencia histórica de ejecuciones reales. GitHub Actions bloqueado por facturación tampoco impide por sí mismo una ejecución local Kestrel/MySQL.

## Selección por afinidad

| Infraestructura existente | Qué reutilizar | Adaptación o límite |
|---|---|---|
| `Tools/e2e-agent/run-scrum419-real.ps1` | Build de API actual en `.tmp`, proceso Kestrel oculto, espera de Swagger, ejecución Node, correo deshabilitado y cierre en finally | Crear runner SCRUM-421 con parámetros propios y preflight explícito del ambiente/fixtures; no ejecutarlo indiscriminadamente sobre los valores existentes. |
| `test/scrum419WorkflowTokenVersion.live.e2e.test.js` | Login real, identidad Gestión–Workflow, clon técnico de tarea/estado/datos dinámicos, GET→POST, snapshots, comprobación de sucesor y limpieza con conteo de residuos | La expectativa de token obsoleto es 404 (línea 333); debe ser 409 y código funcional en SCRUM-421. Solo recorre la fuente del radicado elegido y exige un único conector: ampliar a Ruta/Flujo y múltiples opciones. |
| `test/scrum390WorkflowPreview.live.e2e.test.js` | Preview Ruta/Flujo, 401/400/403/404, descubrimiento de fixtures, snapshots y ausencia de escrituras durante GET | El setup puede insertar clones y el cleanup borrarlos; «read-only» describe el GET, no toda la ejecución. No tomar su descubrimiento desde la tabla dinámica como oráculo de la nueva regla de coincidencia con el estado. Separar E2E funcional de carga. |
| `test/scrum378EventosConfigurablesWorkflow.live.e2e.test.js` y `run-scrum378-real.ps1` | Terminación normal/Flujo, estado sucesor, idempotencia/replay y outbox; preflight y modo sin mutación | El runner tiene un TaskId por defecto y puede terminar una tarea existente. Reutilizar comprobaciones sobre clones aprobados, no ejecutar el default. |
| `test/scrum379ConectoresFinales.live.e2e.test.js` y `run-scrum379-real.ps1` | Conector final, cierre en la misma tarea, ausencia de sucesora, idempotencia/outbox y clon técnico | Regresión final adicional; no sustituye paridad normal Ruta/Flujo. |
| `test/scrum418ManagedDestinationCompletion.live.e2e.test.js` | Regresión del recorrido gestionado y comprobación de persistencia/idempotencia | Mantener separado: SCRUM-421 modifica selección manual y conserva token gestionado. |
| `src/auth.js`, `config.js`, `httpClient.js`, `mysqlQuery.ps1`, `mysqlExecute.ps1`, `masking.js`, `reporter.js` | Autenticación, HTTP, acceso MySQL y reportes sanitizados ya implementados | No crear otro cliente/login/ejecutor. Revisar extracción de helpers compartidos: varios runners actuales los definen dentro del archivo de test y no los exportan. |

Todos los paths `test/` y `src/` de la tabla son relativos a `Tools/e2e-agent/`.

Hallazgo adicional: `connectionString(alias)` de SCRUM-419 usa el mismo override `SCRUM419_WORKFLOW_CONNECTION_STRING` incluso cuando se solicita el alias de Radicación. La adaptación debe distinguir ambas conexiones, sin imprimirlas ni introducir una configuración ambigua.

## Evidencia histórica, no evidencia de SCRUM-421

`Docs/Workflow/Terminar/Core/SCRUM-390-preview-transiciones-workflow/Evidencias/e2e-live-summary.json` registra ejecución Kestrel/MySQL aprobada el 2026-10-06: Ruta, Flujo, errores, 100 lecturas concurrentes y limpieza. Su `tokenLength: 64` corresponde a un contrato anterior; no acredita el token numérico ni esta implementación. También existen ejecuciones documentadas en SCRUM-378, SCRUM-379 y SCRUM-418.

## Escenarios reales que faltan para SCRUM-421

1. API compilada con los commits de SCRUM-421, login real y fixtures de Ruta/Flujo con igualdad entre `ID_FLUJO_TRABAJO` y `FLUJO_TRABAJO_WF` y actividad de flujo válida.
2. GET sin cambios persistidos, orden nombre ordinal/ID y POST de cada opción autorizada sobre clones independientes; comprobar destino, estado sucesor, auditoría e idempotencia mediante SELECT.
3. Token obsoleto → 409 `WORKFLOW_TASK_CONCURRENCY_CONFLICT`; conector eliminado/recreado con otro ID → 409 `WORKFLOW_CONNECTOR_NOT_AVAILABLE`, con StateId estable y sin transición.
4. Pérdida de permiso/propietario y evidencia contradictoria → error exacto y snapshots sin cierre/sucesora. Cambios permitidos → selección vigente aceptada.
5. Repetición idempotente sin segunda transición; limpieza incluso ante fallo y conteos de residuos cero. No habilitar correo real.

La preparación y eliminación/recreación de conectores requiere un espacio de configuración desechable autorizado, sin afectar conectores compartidos de negocio. No hay autorización para modificar el esquema. El runner de SCRUM-419 ya demuestra una vía sin DDL para clones de tarea, pero no aísla por sí mismo la configuración de conectores.

## Condiciones para ejecutar

Antes del E2E autenticado se debe identificar ambiente, cuentas/perfiles existentes y alcance de fixtures autorizados. `D:/imagenesda/GestorDocumental/AGENTS.md` exige autorización explícita para ambiente y cuentas; no se deben pedir ni mostrar contraseñas en el chat. La selección de infraestructura y preparación de código no requieren detenerse por esa condición. La ejecución mutante sí depende de ella.

Se reabre 6.13: una justificación de omisión y pruebas locales no satisfacen la nueva exigencia del usuario. No declarar aceptación E2E ni mantener revisión final aprobada hasta ejecutar y revisar evidencia real.

# Pruebas de SCRUM-491

**Cierre autorizado sin exigir E2E HTTP del resolvedor interno.** No se ha ejecutado un recorrido navegador/API real → capacidad nueva → MySQL real. Las siguientes ejecuciones no se presentan como E2E.

| Ejecución | Resultado observado | Alcance y límite |
|---|---|---|
| Batería de resolución, ejecución vigente 2026-11-13 17:44:40 UTC | 22 aprobadas, 0 fallidas, 0 omitidas | Pruebas unitarias, integración MySQL con esquemas temporales, DI y TestServer controlado en Production. No es una API desplegada ni una prueba React. |
| Lectura de datos existentes, incluida en esa batería | Aprobada: plantilla 67, documento 1050, consecutivo 2600466700158; referencia antes/después = 1 | Repository nuevo y consulta SQL independiente concuerdan. Sólo lectura; no recorre HTTP, autenticación ni frontend. |
| Regresión existente Q01/Q04, 2026-11-13 15:19:13 UTC | 104 aprobadas, 0 fallidas, 0 omitidas | Incluye fixtures MySQL propios. La primera ejecución tuvo 5 fallos porque el fixture no incluía configuración exigida por SCRUM-496; se conserva y se adapta sólo su preparación optativa, sin relajar producto. |

Fuentes de resultados locales: `.tmp/scrum491-resultados/20261113T174440Z/scrum491-resultados.trx` y `.tmp/scrum491-regresion/20261113T151913Z/regresion.trx`. Comandos: `py .tmp/scrum491-probar.py` y `py .tmp/scrum491-regresion.py`; la configuración privada no se publica. La ejecución vigente incluye el bloqueo real de una conexión competidora: LOCK WAIT observado y avance después del rollback. Un intento anterior falló porque MySQL 5.1.37 no permite cambiar innodb_lock_wait_timeout por sesión; se preserva en pruebas-resolvedor.json y se reemplazó sólo el mecanismo del test.

## Recorrido real pendiente

Los runners existentes de Consulta Previa están identificados en [inventario-e2e.json](Evidencias/inventario-e2e.json); inventariarlos no los ejecuta. La búsqueda de consumidores muestra que SCRUM-491 registra el servicio en DI, pero los controllers y servicios actuales de Consulta Previa todavía no lo invocan. Ejecutar esos endpoints intactos podría demostrar compatibilidad del flujo anterior, pero no aceptación E2E del resolvedor nuevo.

La adopción por SCRUM-492..495 deberá conectar el consumidor real y ejecutar su runner con API real, autenticación real y datos locales existentes, conservando solicitud/respuesta sanitizadas y contraste SQL independiente. No se añade un endpoint de diagnóstico para aparentar esa cobertura. Hasta entonces no declarar E2E del resolvedor aprobada ni usar TestServer como sustituto.

La validación DOC de inventario/diagramas es estructural; no acredita esta aceptación funcional. Debe repetirse tras los cambios documentales actuales antes de publicar.

Evidencia visible: [22 resultados](Evidencias/pruebas-resolvedor.json), [104 resultados de regresión](Evidencias/regresion-q01-q04.json), [lectura existente](Evidencias/lectura-datos-existentes.json) y [E2E pendiente](Evidencias/aceptacion-e2e.json). Fuentes de ejecución conservadas en Evidencias/Fuentes-Ejecutadas; requieren rutas locales y configuración privada, nunca incorporada a Git.

## Decisión de cierre del usuario

El usuario solicita conservar el alcance original y terminar SCRUM-491 sin exigir E2E HTTP de la capacidad interna. [Decisión y alcance](Evidencias/decision-cierre-sin-e2e.json). No se implementa la adopción de Consulta Previa, que pertenece a SCRUM-492. La E2E del resolvedor no se ejecutó y no se convierte en PASS. La línea base real del endpoint anterior sí se ejecutó: [5 solicitudes y 20 comprobaciones](Evidencias/Validacion-Datos-Reales/REAL-01-baseline-detalle.md), independientes de la aceptación del código nuevo. Las menciones previas a E2E pendiente y propuesta de adopción conservan su secuencia histórica; esta decisión cierra ese requisito para el alcance interno.

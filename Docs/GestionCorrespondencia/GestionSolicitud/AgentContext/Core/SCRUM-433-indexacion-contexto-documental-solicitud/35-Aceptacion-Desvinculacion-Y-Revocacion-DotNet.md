# Aceptación de desvinculación y revocación en .NET

Estado: **ejecutado y aprobado: desvinculación y revocación reales, con restitución y SQL independiente**. Continúa 9.9 después de la corrección de alcance del usuario: sin dependencia del sistema legacy. Se reutilizan el runner E2E y la composición productiva de .NET con DocuArchi local y documentos reales.

## Entrada y cambios acotados

Baseline existente del caso 30: contexto 43, radicado `1800466703200`, Workflow 9/555, actor de Gestión 136 / usuario DA 8, documentos CORRESPO 8258/8259. El runner debe contrastar estos datos, las referencias OCR previas y los hashes de archivos antes de cualquier cambio.

Las modificaciones de precondición se ejecutan explícitamente desde el driver de prueba sobre la base real, mediante conexión existente y SQL parametrizado. No son peticiones a una API productora: se prueba la reacción completa del consumidor .NET frente a cambios persistidos reales. No se crean endpoints, cuentas, permisos nuevos, documentos, OCR ni esquemas.

1. **Desvinculación:** cambiar solo `CORRESPO.ENLASE` de la fila `ID=8259`, de `1800466703200` a `NULL`, con comparación del valor anterior y comprobación de una sola fila afectada. Consultar por HTTP el contexto: debe conservar únicamente 8258. Ejecutar `ReconciliacionIndexacionSolicitudService.ReconciliarPendientesAsync`, usando su reserva durable y reloj reales. Exigir retirada de vínculo/referencias de 8259 y conservación de las referencias de 8258. Restituir el enlace mediante comparación del valor temporal; reindexar con evento nuevo y comprobar recuperación de ambas referencias previas.
2. **Revocación:** cambiar solo `permisos_usuarios_gabinetes.CONSULTA_IMAGEN` para `USUARIOS_DA_Clave_Usuario=8` y `NOMBRE_GABINETE='CORRESPO'`, de `1` a `0`. Antes, exigir que la relación/permisos de grupo no sustituyan esa concesión. La consulta HTTP debe denegar el contexto; el worker debe reconstruir el actor y revalidar el permiso actual, dejar `stale` con inventario no completo, retirar referencias y registrar rechazo durable. Restituir exactamente `0→1`; comprobar consulta autorizada y recuperación de los documentos/referencias mediante el indexador productivo.

La revocación temporal afecta la lectura de CORRESPO del usuario DA 8 durante la ventana de prueba, no solo el contexto 43. La ventana se acota al procesamiento de una reserva, con espera máxima de tres minutos. No se cambian grupos ni se desactiva la cuenta. Un bloqueo nominal de la prueba evita otra ejecución simultánea del mismo fixture; no se presenta como bloqueo del uso normal del sistema.

## Seguridad, reversión y evidencia

- Login normal y JWT validado; preparación/OCR/Office/dispatch deshabilitados durante estas verificaciones. El índice reutiliza las extracciones persistidas acreditadas.
- Bloqueo nominal y comparaciones de valores anteriores antes de modificar. Restitución en `finally`, sin sobrescribir un cambio concurrente distinto del valor temporal introducido por el test.
- Ninguna actualización directa de índice, fragmentos, eventos, relojes o leases para forzar resultados. Esas escrituras se realizan únicamente por los servicios/repositorios productivos invocados por el runner.
- Capturar entrada SQL con parámetros, filas afectadas, respuestas HTTP serializadas, tablas antes/durante/después, revisiones/checkpoints y referencias reales; omitir contraseñas/JWT/rutas privadas.
- Comprobar que los bytes originales y los demás campos documentales/permisos conservan sus valores. Conservar el primer fallo si ocurre y verificar restitución antes de repetir cualquier operación.

La aceptación cubre detección/reconciliación por .NET de esas dos modificaciones reales. No certifica las pantallas o APIs de otros módulos que pudieran producirlas ni la notificación transversal de SCRUM-454. Solo se completará 9.9 cuando ambos casos y sus restituciones estén acreditados.

## Resultado ejecutado

Ejecución `scrum433-iv-414d333cfc6f4bbe868cbce2c769a758`: seis intercambios HTTP (login normal y cinco consultas), cuatro modificaciones SQL parametrizadas de una fila cada una y dos ciclos del reconciliador productivo. No se cambió producción, se invocó legacy, se ejecutó DDL ni se generó OCR nuevo.

| Paso | HTTP | Estado del contexto 43 | Revisión | Documentos vigentes | Referencias |
|---|---|---|---|---|---|
| Antes | 200 | partial | 5 | 2 | 4 |
| Desvinculado 8259 | 200 | partial, inventario completo | 6 | 1: 8258 | 2 |
| Enlace restituido | 200 | partial | 7 | 2 | 4 |
| Consulta revocada | 403 | stale, inventario no completo | 8 | 0 | 0 |
| Permiso restituido | 200 | partial | 9 | 2 | 4 |

Los checkpoints confirmaron cursores 6 y 8 en los dos ciclos; el cursor final es 9. El evento durable 358 quedó failed con SOLICITUD_INDEXACION_ACTOR_REVOCADO durante la revocación y fue reactivado por la admisión autorizada posterior, quedando pending sin error. No se forzó reloj, lease ni NextAttemptAt. Cada ciclo procesó una reserva real y una repetición inmediata conservó la revisión.

La ventana del permiso temporal fue aproximadamente 60 segundos, respetando la programación durable real. El enlace se restituyó antes de empezar la revocación. Los cuatro FragmentId originales volvieron a quedar vigentes y los trabajos OCR 152/153/154/155 son los mismos del baseline. El estado final partial conserva la cobertura real de la extracción anterior; no se rebajó calidad ni se inventó ready.

## Tablas y restitución

- Precondiciones modificadas y restituidas: CORRESPO.ENLASE de ID 8259 y permisos_usuarios_gabinetes.CONSULTA_IMAGEN de DA 8/CORRESPO. Las filas documentales, sus registros de producción 1580/1581 y la fila completa de permiso conservaron su hash conjunto inicial al finalizar.
- Proyección modificada por código productivo: ra_contex_solic_context_index (43), ra_contex_solic_document_index, ra_contex_solic_document_fragment, ra_contex_solic_document_event (seguimiento 358 y eventos del índice) y ra_contex_solic_checkpoint. Se registró vínculo histórico false al retirar y true al recuperar; el lector vigente omitió los retirados.
- SQL independiente: dos documentos, cuatro referencias originales, contexto partial/revisión9, permiso1, enlace original y seguimiento pending. Archivos originales: seis hashes idénticos. Host propio detenido; ninguna mutación de precondición pendiente.

Compilación sin errores (126 advertencias),132 regresiones focales aprobadas/0fallos y tres guardas del runner aprobadas. No se suman estas baterías a las 611 anteriores por su solapamiento.

## Evidencia real

- [Comando y plan](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/commands.json), [plan ejecutado](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/plan-ejecutado.md), [entrada del driver](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/entrada-indexador.json), [comando dotnet](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/comando-driver.json).
- [Entradas HTTP](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/entradas-http.json), [salidas HTTP](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/salidas-http.json), [intercambios del contexto](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/Indexador/intercambios-http.json), [SQL de precondición con parámetros/filas](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/Indexador/mutaciones-precondicion.json).
- [Tablas antes](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/tablas-antes.json), [cinco instantáneas del recorrido](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/Indexador/pasos-tablas.json), [tablas después](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/tablas-despues.json), [verificación SQL independiente](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/verificacion-sql-independiente.json), [consultas de solo lectura](Sql/consulta-invalidaciones-reversibles.sql).
- [Worker de desvinculación](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/Indexador/worker-desvinculacion.json), [worker de revocación](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/Indexador/worker-revocacion.json), [resultado de los casos](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/Indexador/resultado-invalidaciones.json), [cleanup](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/Indexador/cleanup.json), [aceptación consolidada](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/resultado-aceptacion.json), [TRX focal](Evidencias/Invalidaciones-Reversibles/scrum433-iv-414d333cfc6f4bbe868cbce2c769a758/regresion-focal.trx).

**9.9 completada** junto con los casos 30 y 33.58/65 tareas. Permanecen revisión documental/arquitectónica ligada a commits finales, CI por repositorio y reconstrucción inmutable antes de merge/cierre. Esta aceptación no certifica una API productora ni notificaciones de SCRUM-454.

## Validación local final y preparación de CI

DOC local PASS y LEG117 Verify PASS; tres funciones locales corregidas como notas de su método contenedor y exportaciones inspeccionadas.60/65tareas. Se corrigió el plan de composición: Models contiene cuatro fuentes productivas y requiere PR/CI; política válida final_pr_only para reconstrucción completa en Core yrepo_build para cada satélite. Primer PR:[MiApp.Models#158](https://github.com/miguelurueta/MiApp.Models/pull/158),commit63a190dbea0ac5af928f06aa7740c3f864b17c58;CI188/run51064610346aprobada para ese SHA: reconstrucción/compilación; tests de solución omitidos por la configuración de esa ejecución. Merge autorizado por el usuario ycompletado como80ef130b6d8269de13663deed2429275430db209. Repository #242: CI 51089395474 aprobada para 52e6c392c660fa554da904ab259c8e0c08c3ecb2; reconstrucción, restauración y compilación correctas. Su paso de pruebas de solución fue omitido por configuración. Integración a main pendiente de autorización. No sustituye CI de los demás repos ni la reconstrucción final de Core.

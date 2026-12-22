# Aceptación de desvinculación y revocación en .NET

Estado: preparación de la ejecución, sin resultados nuevos declarados. Continúa 9.9 después de la corrección de alcance del usuario: sin dependencia del sistema legacy. Se reutilizan el runner E2E y la composición productiva de .NET con DocuArchi local y documentos reales.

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

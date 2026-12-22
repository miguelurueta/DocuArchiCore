# Tarea9.9 — aceptación de invalidaciones reales

Estado actual: duplicados/tardíos y CAS acreditados en30; reemplazo y borrado efectivos de CORRESPO10077 acreditados en33, con autorización exclusiva y SQL independiente. Desvinculación y revocación reales aprobadas después en35mediante .NET y precondiciones SQL explícitas/reversibles;9.9completada. Las pruebas controladas de rollback/agotamiento no sustituyen esos casos.

Resultado posterior de la búsqueda solicitada: [29-Seleccion-Datos-Invalidaciones.md](29-Seleccion-Datos-Invalidaciones.md). Se localizó CONTABIL16166, con origen E2E acreditado y PDF/XML presentes. Las cuentas194/196 tienen registros asociados y no quedaron acreditadas como exclusivas. Esa búsqueda fue de solo lectura. El caso16166 se ejecutó después con resultado parcial en31; el caso10077 completó reemplazo/borrado en33.9.9 permanece abierta por los otros dos casos.

## Límite de la autorización utilizada

`Tools/e2e-agent/run-scrum509-existing-data.cjs`, líneas22–23, declara `originals: 'read only'`, `rbacChanges: false`, `schemaChanges: false`. El plan27 mantiene originales, permisos y asignaciones intactos. La continuación actual acredita extracción y reconciliación automática sin ampliar esas mutaciones. No se borraron ni reemplazaron8258/8259/8019/9701/9702 ni se revocó acceso de136.

Para la aceptación restante hacen falta un documento real descartable, su contexto autorizado y una cuenta dedicada que pueda perder temporalmente acceso. No se elige como descartable un documento por su antigüedad, tamaño o nombre. Se necesita identificar gabinete/idDocumento, radicado/contexto y usuario de prueba; puede usarse más de un documento si las restricciones del negocio lo requieren.

## Matriz ejecutable tras identificar esos datos

| Caso | Operación real y precondición | Comprobación del indexador | Evidencia obligatoria |
|---|---|---|---|
| Reemplazo | PDF descartable autorizado. Upload temporal existente y `POST /api/gestor-documental/documentos/reemplazopdf`; request real con NombreGabinete,IdDocumento,RutaTemporalId,ArchivoTemporalId y contexto cuando corresponda. | Revalidar versión disponible/listado; no reutilizar referencias obsoletas ni afirmar ready del contenido anterior. Si el núcleo todavía no registra una nueva versión, registrar ese límite y no inventar invalidación por hash. | Request/HTTP, hashes/versiones antes/después, artefactos/referencias y proyección/evento/checkpoint. |
| Borrado | Documento descartable y permiso/feature existentes. `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete=...&sourceModule=...`, con módulo admitido y contexto actual. | Revalidar listado autorizado; dejar de presentar asociaciones/referencias eliminadas como disponibles según la implementación. | Respuesta serializada, filas/archivos antes/después y proyección coherente. Un rechazo por restricción no acredita borrado exitoso. |
| Desvinculación | Relación de prueba identificada y canal de negocio existente confirmado antes de modificarla. No se inventa endpoint ni se ejecuta UPDATE manual oculto. | Inventario revalidado sin relación; reconciliación sin referencias vinculadas indebidamente. | Operación real, relación/listado anterior/posterior, índice y eventos. |
| Revocación | Cuenta dedicada y relación/permiso concreto que pueda revocarse y restituirse por el mecanismo existente. Login normal; registrar identidad durable sin guardar token. | Reconstrucción del actor y autorización actuales; fallo upstream técnico no se clasifica como revocación. Ninguna referencia accesible por autorización anterior. | Autorización antes/después, resultado del worker, código/causa segura, índice/evento y restitución verificada. |
| Duplicados/tardíos | Sobre el mismo contexto de prueba, repetir evento y entregar una revisión anterior después de otra vigente, usando la entrada interna real del indexador. | Idempotencia por evento, CAS/fencing, ausencia de sobrescritura por revisión obsoleta y checkpoint atómico. | Identidad/revisión de eventos, lecturas antes/después y número de trabajos/referencias. |

No se exige que los productores de454 ya notifiquen automáticamente cambios:433 acredita revalidación/reconciliación con su disparador interno y workers actuales. Una llamada manual inicial no se describe como notificación automática del productor. No se añade una API de indexación.

## Consecuencias verificadas en código

`DeleteDocumentoController.EliminarDocumento` invoca el caso de uso existente; `StorageDeletePhysicalExecutor.DeletePhysicalFile` ejecuta `File.Delete`. Su compensación registra evidencia operativa y no promete restaurar los bytes eliminados. Por ello no puede ejecutarse sobre un original de negocio protegido solo porque la extracción anterior pasó. El reemplazo también afecta contenido persistido; los registros de auditoría válidos se conservan.

Se observó además que el eliminador histórico reconoce acompañantes de cuatro dígitos: esto pertenece a su componente y no se cambia silenciosamente para ejecutar433. Seleccionar un PDF adecuado evita convertir esa aceptación en una migración general del eliminador. Cualquier defecto que aparezca se registra con su alcance antes de declarar aceptación.

## Cierre y controles

Tras la ejecución: conservar entradas/salidas reales y SQL de solo lectura por cada caso; contrastar proyección, referencias, versión y checkpoint; restituir permisos/asignaciones de la cuenta dedicada y detener hosts propios. No afirmar restauración de archivos borrados sin comprobarla ni limpiar auditoría para esconder efectos.

Después completar DOC local sin pendientes, revisión arquitectónica ligada a commits finales, CI remota de cada repositorio con código y reconstrucción inmutable antes de merge/cierre. Las121vistas/611regresiones/LEG117 y la E2E multiarchivo del27 ya están acreditadas; no sustituyen9.9.

Actualización33: [resultado real de CORRESPO10077](33-Plan-Invalidacion-Real-CORRESPO-10077.md), reemplazo200/borrado200; contexto44empty/revisión8, asociación72Linked=false, cero referencias y OCR histórico conservado. Autorización específica sin cambios de permisos.

Resultado35: [aceptación .NET completada](35-Aceptacion-Desvinculacion-Y-Revocacion-DotNet.md), SQL independiente y restitución aprobados.58/65tareas; controles finales de commits/CI pendientes.

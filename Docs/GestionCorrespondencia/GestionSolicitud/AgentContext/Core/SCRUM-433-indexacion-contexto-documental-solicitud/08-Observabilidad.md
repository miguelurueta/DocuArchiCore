Implementación vigente: [admisión y reconciliación](21-Admision-Y-Reconciliacion.md). Seguimiento durable integrado en los workers existentes; E2E real de recuperación automática aprobada para dos documentos. Regresión249, focal53 y aceptación MySQL controlada aprobadas; Office/multiarchivo, invalidaciones de negocio E2E y CI/reconstrucción siguen pendientes. Los documentos13/15/18/19/20 conservan resultados históricos de sus propios snapshots.

# Observabilidad

IndexarContextoSolicitudAsync registra requestId, usuarioId, stage, operation, errorCode, metaStatus, durationMs, contextId/contextVersion, idTareaWf, inventoryComplete y los once contadores de la fila confirmada: documentsFound/documentsIndexed y los nueve estados documentales. El evento Information se emite después del commit. Un conflicto no anuncia una confirmación exitosa.

Después de validar cada proyección individual registra en Debug documento, sourceId, referencias opacas de versión/extracción y la decisión controlada preparation_requested/result_reused/excluded/paused/observed. Esta observación puede preceder a un fallo posterior del lote y no certifica commit. La configuración existente debe habilitar Debug para esta categoría si se requiere ese detalle. Los fallos individuales permitidos registran código, documento y sourceId en Warning sin excepción cruda.

No registra alias, gabinete, radicado crudo, contenido, SQL, tokens o paths físicos. Radicado/versión/extracción se correlacionan por digests; valores desconocidos permanecen null. No inventa identificadores de trabajos.

Las proyecciones conservan eventos de asociación/desvinculación/proyección y checkpoint en una transacción. ConsultarEventoOrigenAsync usa clave exacta e identidad canónica para deduplicar sin cargar toda la auditoría. Un conflicto o cancelación no adelanta el checkpoint del contexto.

La preparación es una operación durable del módulo común. Su ID/rango/estado están en ra_docproc_storage_backfill; la lectura de demanda distingue activo, pausa y finalización sin intención. Finalizado sin resultado se informa failed, sin crear un pending indefinido. El indexador relee después de admitir y antes de guardar.

Hallazgo 433-LOG resuelto localmente: [implementación y pruebas](20-Observabilidad-Indexador.md), 33 focales y 235 regresiones aprobadas. La revisión integral sigue pendiente por admisión/host, invalidaciones, Office y CI/reconstrucción. El E2E multipágina anterior conserva sus fuentes históricas; este incremento se verificó con compilación y pruebas locales, sin nueva ejecución E2E ni cambios a la base.

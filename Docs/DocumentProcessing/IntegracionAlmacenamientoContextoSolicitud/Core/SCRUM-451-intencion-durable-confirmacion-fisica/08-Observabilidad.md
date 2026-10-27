# Observabilidad

La integración emite decisión de admisión (`integration_disabled`, `policy_disabled`, `admission_required`), requestId y usuarioId cuando resueltos. Confirmación y recuperación añaden intentId/etapa/operación/código controlado. La frontera HTTP conserva requestId; error del use case registra operation=StoreDocument, stage, errorCode, metaStatus y durationMs.

Las excepciones originales se conservan en memoria para la proyección controlada, sin enviarlas a los logs de los catches/timer modificados. No registrar snapshot, contenido, configuración, SQL, rutas, tokens ni mensajes crudos del proveedor. HTTP Production se prueba contra captura de logs para descubrir exposición accidental.

Si falla confirmación, warning STORAGE_PROCESSING_CONFIRMATION_PENDING conserva éxito documental. Fallo de recuperación por fila usa STORAGE_PROCESSING_RECOVERY_PENDING y no aborta el lote; el token de cancelación sí se propaga. Si no se puede confirmar cancelación durable antes de compensar, conservar registro/bytes y reportar compensación pendiente, sin reemplazar la causa principal.

No hay métrica implementada que demuestre cero impacto en latencia. Hashes se calculan fuera de la transacción y vuelven a verificarse tras copiar; eso añade IO cuando está habilitado. Medir con documentos representativos antes de activación.

# Resumen

Antes, preparación Normal/Final descartaba el rechazo documental y devolvía PreparationUnavailable/503. Ahora conserva violaciones y razones tipadas: incumplimiento 422, lector ausente/duplicado/indeterminado 409. Las causas de consultas/escrituras se conservan desde QueryResult.Cause, sin publicar excepciones.

Metadata presenta operación, etapa, código y descripción técnica segura. El primer error/message conserva significado; detalles funcionales permitidos van después. Correlación HTTP reutiliza RequestCorrelationContext y no modifica intención/hash de idempotencia.

El fallo secundario de rollback/disposición no sustituye la causa principal. La alarma de notificación posterior al commit mantiene el éxito y recibe diagnóstico descrito. No modifica preview, UI, reglas documentales ni cierre directo SCRUM-422.

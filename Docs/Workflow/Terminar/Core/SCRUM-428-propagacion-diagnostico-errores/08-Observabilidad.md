# Observabilidad

RequestId se resuelve una vez en IRequestCorrelationContext. Header X-Correlation-ID validado, TraceIdentifier, meta.RequestId y logs usan el mismo identificador. El comando lo transporta separado de WorkflowIdempotencyKey y del hash canónico.

Logs controlados: RequestId, WorkflowUserId resuelto, Stage, Operation, TechnicalCode, TechnicalDetail, DurationMs, ErrorCode y MetaStatus del rechazo. No asumir que WorkflowUserId es usuario de gestión. Fallos secundarios: RollbackFailed, CleanupFailed y sus descripciones controladas en Metadata cuando disponibles.

No se registra la clave completa de idempotencia, request entero, SQL, conexión, token ni ex.Message/ex.ToString. Códigos de alarma en logs se limitan a valores permitidos; la causa original permanece en la cadena interna hasta su proyección segura. No se serializan excepciones.

Diagnosis funciona en Production, visible en Network. Preparación, topología, validación, transacción y notificación mantienen operaciones concretas. Desconocido significa sin causa tipada más precisa disponible, no permiso para descartar Cause existente. El error principal conserva prioridad ante fallo de rollback/disposición.

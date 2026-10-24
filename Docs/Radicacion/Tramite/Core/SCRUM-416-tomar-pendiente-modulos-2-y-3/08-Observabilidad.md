# Observabilidad

El requestId HTTP se resuelve una vez y llega a servicio, response y log. Metadata publica Stage/Operation/TechnicalCode/TechnicalDetail controlados en Production. El logger de servicio registra RequestId, Stage, Operation, ErrorCode, TechnicalCode, TechnicalDetail, MetaStatus, DurationMs, UsuarioId cuando válido, IdEstadoRadicado y presencia/creación de tarea. Un evento separado registra módulo canónico; los rechazos tempranos del controller tienen correlación y código seguro.

No se pasa Exception al logger ni se serializan contextos internos. No registrar request, token, passwords, connection strings, SQL, rutas absolutas ni contenido documental. La cadena de causa queda interna y se clasifica por tipo/código del proveedor cuando disponible; los mensajes de terceros no se truncan para volverlos públicos: se sustituyen por proyección permitida.

En modo diagnóstico Workflow se conserva primaria y secundarios de rollback/cierre realmente observados, además del estado de commit. No hay bandera ficticia de compensación DA/WF. El runner verifica correlación en logs y ausencia de sentinelas sensibles; el frontend puede inspeccionar Metadata en Network sin cambio de contrato de notificación.

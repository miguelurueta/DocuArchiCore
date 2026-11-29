# Observabilidad y errores

ERR-01..08 aplican a las APIs nuevas y a los productores modificados. Se reutilizan DocumentProcessingErrorResponseFactory, StorageErrorResponseFactory.KnownCause/Sanitize y DatabaseOperationDiagnostics. El catálogo histórico de jobs mantiene mensajes, códigos y status; la extensión recibe un descriptor controlado para esta superficie.

El filtro local registra requestId/stage/operation/errorCode/metaStatus/durationMs y usuarioId cuando está resuelto. No adjunta la excepción al logger ni registra cuerpos, SQL, conexiones, tokens, rutas, mensajes crudos o contenido de documentos. Una falla secundaria de observabilidad no sustituye el resultado HTTP principal. La correlación se limita a120 caracteres para el registro durable y se devuelve como X-Correlation-ID.

Los fallos de datos conservan `result.Cause` aun si Dapper devuelve un resultado fallido sin lanzar. El diagnóstico transaccional conserva causa principal y fallos secundarios de rollback; estos últimos se identifican mediante SecondaryFailure sin reemplazar la causa original. Las causas del proveedor no reconocidas conservan TechnicalCode/TechnicalDetail null.

En extracción asíncrona, FileResult conserva el ErrorCode histórico y añade ProcessorErrorCode interno. Solo causas reconocidas se proyectan a diagnostics; no se serializa ErrorMessage del job. Los errores de consulta y los fallos de extracción se distinguen mediante HTTP/envelope/disponibilidad, manteniendo el significado de message.

Pruebas focales: StorageProcessingAdministrationHttpTests (Kestrel, JWT y serialización reales en Production, casos de uso dobles), StorageProcessingTextQueryServiceTests, StorageProcessingDispatchServiceTests y regresión StorageProcessingDispatchHttpTests. La revisión final por requisito con hashes y comandos se registra en architecture-review.json al cerrar fuentes/evidencias; esta página no certifica por sí sola cumplimiento.

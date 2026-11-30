# Observabilidad y errores

ERR-01..08 aplican a las APIs nuevas y a los productores modificados. Se reutilizan DocumentProcessingErrorResponseFactory, StorageErrorResponseFactory.KnownCause/Sanitize y DatabaseOperationDiagnostics. El catálogo histórico de jobs mantiene mensajes, códigos y status; la extensión recibe un descriptor controlado para esta superficie.

El filtro local registra requestId/stage/operation/errorCode/metaStatus/durationMs y usuarioId cuando está resuelto. No adjunta la excepción al logger ni registra cuerpos, SQL, conexiones, tokens, rutas, mensajes crudos o contenido de documentos. Una falla secundaria de observabilidad no sustituye el resultado HTTP principal. La correlación se limita a120 caracteres para el registro durable y se devuelve como X-Correlation-ID.

Los fallos de datos conservan `result.Cause` aun si Dapper devuelve un resultado fallido sin lanzar. El diagnóstico transaccional conserva causa principal y fallos secundarios de rollback; estos últimos se identifican mediante SecondaryFailure sin reemplazar la causa original. Las causas del proveedor no reconocidas conservan TechnicalCode/TechnicalDetail null.

En extracción asíncrona, FileResult conserva el ErrorCode histórico y añade ProcessorErrorCode interno. Solo causas reconocidas se proyectan a diagnostics; no se serializa ErrorMessage del job. Los errores de consulta y los fallos de extracción se distinguen mediante HTTP/envelope/disponibilidad, manteniendo el significado de message.

Pruebas focales: StorageProcessingAdministrationHttpTests (Kestrel, JWT y serialización reales en Production, casos de uso dobles), StorageProcessingTextQueryServiceTests, StorageProcessingDispatchServiceTests y regresión StorageProcessingDispatchHttpTests. La revisión final por requisito con hashes y comandos se registra en architecture-review.json al cerrar fuentes/evidencias; esta página no certifica por sí sola cumplimiento.

## Diagnóstico operativo

1. Obtener X-Correlation-ID o meta.RequestId de la respuesta. Si el rechazo es401 anterior al filtro, usar el procedimiento de autenticación existente; no prometer ese envelope local.
2. Distinguir rechazo HTTP (success=false, errors[].Code/UserMessage) de extracción no disponible en una consulta válida200 (data.availability/data.diagnostics). No interpretar total0 como prueba de extracción correcta.
3. Buscar el mismo requestId en el log storage_processing y comprobar stage=lookup/command, operation del action, errorCode, metaStatus y durationMs. Usuario administrativo puede ser null; no sustituirlo por IdUsuarioDa sin evidencia.
4. Consultar intención/operación con el permiso correspondiente; no revelar canonical_request, lease, selected_config_json, alias, ruta física o texto documental al consumidor.
5. Para causa conocida, usar TechnicalCode/TechnicalDetail controlados. Si son null, informar desconocido y conservar correlación; no completar con Exception.Message. SecondaryFailure identifica fallo adicional sin sustituir el principal.

| Canal | Datos permitidos | Uso |
|---|---|---|
| Error de solicitud HTTP | Código/mensaje público, etapa/operación/correlación y causa controlada | UI decide acción por Code y muestra UserMessage |
| Diagnóstico de extracción en200 | documentId/logicalFileId ya autorizados, code/userMessage, causa conocida opcional | Advertir disponibilidad y solicitar recuperación administrativa si procede |
| Log de frontera | requestId, stage, operation, errorCode, metaStatus, durationMs, usuarioId resuelto | Soporte correlaciona sin cuerpo ni excepción cruda |
| Registro durable | Actor/requestId originales y estado/comando interno | Auditoría y replay; canonical_request nunca se publica |

## Trazabilidad ERR de la implementación

Revisión histórica exacta en [architecture-review.json.apiErrorReview](../../../../../openspec/changes/archive/2026-11-29-scrum-453-04-ocr-almacenamiento-politicas-y-consul/architecture-review.json). Conserva ocho requisitos, commits, hashes de código/prueba/resultado y comandos realmente ejecutados. Esta página facilita navegación; no vuelve a otorgar aprobación runtime.

| Requisito | Comportamiento observado y evidencia |
|---|---|
| ERR-01 | Envelope/código/mensaje/HTTP/correlación: http-final-34.json y contrato por endpoint de05 |
| ERR-02 | Causa conocida o null desconocido; Stage/Operation/TechnicalCode/Detail en Production: pruebas HTTP serializadas |
| ERR-03 | result.Cause y rollback secundario preservados: pruebas SQL/HTTP y revisión de Store/factory |
| ERR-04 | Datos sensibles no expuestos; sanitización antes de truncado y mensajes controlados: pruebas HTTP/factory |
| ERR-05 | Mismo requestId en respuesta/log seguro y campos de frontera: pruebas HTTP con logger observado |
| ERR-06 | Host Kestrel/JWT/serialización Production y E2E Production; diagnóstico disponible en Network |
| ERR-07 | Build/catálogo de jobs y constructor/consumidor histórico conservados: nueve regresiones HTTP y cinco AgentContext |
| ERR-08 | Contratos, causas, sanitización, correlación, compatibilidad y proveedores reales:07 distingue los niveles y resultados |

La corrección documental actual no cambia errores runtime; su declaración de aplicabilidad y validaciones propias están en [Correccion-Documental](Evidencias/Correccion-Documental.md).

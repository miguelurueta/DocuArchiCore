# Contrato API contrastado con código

| Verbo | Ruta completa | Autorización | Entrada | Salida declarada |
|---|---|---|---|---|
| POST | /api/correo/enviar | [Authorize]; claims defaulalias y emp | [FromBody] SolicitudEnvioCorreoDto? request; CancellationToken ct | Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>> |

Fuente: DocuArchi.Api, `Controllers/Email/Despacho/ControladorCorreo.cs`. No existen otros endpoints en este controlador. `ConsultarEstadosAsync` es método del servicio, no endpoint de SCRUM-244.

Límite `[RequestSizeLimit(512000)]` en bytes. No es límite de caracteres del body. Los límites de contenido del servicio son independientes. Header opcional x-request-id se recorta, y si no existe usa requestId; si está presente vacío permanece vacío. No se añade como header HTTP de respuesta: se guarda en meta.Metadata.xRequestId en respuestas retornadas por el servicio. No se propaga como argumento del servicio. requestId procede de Activity.Current.TraceId o Guid; meta.RequestId existente del servicio se conserva.

## Orden de validación del controlador

Null -> CRLF -> defaulalias -> emp -> cancelación -> servicio. ContainsHeaderInjection revisa CodigoProceso, EntidadNegocio, IdEntidadNegocio, CorrelationId, IdempotencyKey, FromEmail, Subject, NumeroRadicado y ReferenciaFuncional. No inspecciona HtmlBody/TextBody ni destinatarios; estos últimos son validados por el servicio. `emp` debe parsear a int positivo. Alias y empresa no son campos del DTO.

## Estados HTTP reales

| Condición / primer AppError.Code | HTTP | Capa |
|---|---|---|
| result.success=true (nuevo o replay) | 200 | Controlador |
| request null; CRLF | 400 | Controlador |
| defaulalias inválido; emp ausente/no entero/no positivo | 401 | Controlador |
| EMAIL_SENDER_NOT_CONFIGURED; EMAIL_SENDER_CONFIGURATION_INVALID | 409 | MapStatus |
| código contiene IDEMPOTENCY_CONFLICT (sin distinguir mayúsculas) | 409 | MapStatus |
| código contiene QUEUE o REPOSITORY | 503 | MapStatus |
| EMAIL_RECIPIENT_VALIDATION_UNAVAILABLE | 503 | MapStatus |
| código contiene INVALID o REQUIRED; EMAIL_RECIPIENT_NOT_FOUND | 400 | MapStatus |
| Cualquier otro código o sin código | 500 | MapStatus |
| Excepción inesperada en controlador | 500 EMAIL_CONTROLLER_ERROR | catch |
| OperationCanceledException | No aplica: se propaga | Controlador y dependencias |
| RequestSizeLimit excedido | 413 posible del host; no generado por EnviarAsync | Framework |

La precedencia de la tabla reproduce MapStatus. Por ejemplo EMAIL_PROCESS_NOT_FOUND y EMAIL_SENDER_SELECTION_REQUIRED devuelven 500 en la implementación actual. EMAIL_OPTIONS_INVALID devuelve 400. No se corrige la lógica en esta tarea.

## DTOs y validaciones

Propiedades, tipos, required, nulabilidad y DataAnnotations completas en [07-Inventario-Tecnico.md](07-Inventario-Tecnico.md). SolicitudEnvioCorreoDto no contiene adjuntos. FromEmail selecciona configuración activa de emp; FromName es entrada legacy y no se usa como remitente persistido. To/Cc/Bcc se normalizan y deduplican; cualquier dirección inválida rechaza la solicitud completa (EnablePartialSuccess no habilita éxito parcial efectivo en esta implementación).

Hay diferencias de capa: IdempotencyKey tiene Required/MaxLength y CorrelationId es C# required, mientras el servicio dispone de generación si llega un valor vacío admisible en su ruta directa. No se promete que un campo ausente por HTTP alcance el servicio; depende del binding y validación del host.

AppResponses expone success, message, data, meta y errors. AppError contiene Type, Code, Message, UserMessage y Field. El controlador crea sus errores mediante su helper privado Error; no invoca ErrorCatalog, ErrorDescriptor, ErrorResponseFactory ni una clase Sanitizacion. Los mensajes que construye son constantes; no devuelve ex.Message. Los errores del servicio se devuelven sin una sanitización adicional del controlador.

No se garantiza AppResponses para rechazos de autenticación/model binding/tamaño producidos antes de EnviarAsync. Los nombres y casing JSON dependen de las opciones del host; las tablas documentan los nombres C#.

## Persistencia y resultado de publicación

El registro atómico crea outbox, reserva idempotente y estado EN_COLA. Tras publicar se intenta actualizar outbox a ENVIANDO. Un 200 no demuestra entrega. Un error de publicación incluye data y metadata persisted/recoveryRequired/publicationOutcome. No se envían HtmlBody, TextBody, listas de destinatarios ni defaultDbAlias en EmailQueueMessageV1; el envelope referencia IdEmailOutbox para el consumidor.

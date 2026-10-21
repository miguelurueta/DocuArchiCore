# Contrato API verificado contra main

| Verbo | Ruta | Autorización | Entrada | Salida |
|---|---|---|---|---|
| POST | /api/correo/enviar | [Authorize], claims defaulalias y emp | [FromBody] SolicitudEnvioCorreoDto? request; CancellationToken ct | Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>> |

Fuente: DocuArchi.Api/Controllers/Email/Despacho/ControladorCorreo.cs. Único endpoint del controlador; no incluye consulta de estados ni adjuntos. Límite RequestSizeLimit: 512000 bytes.

Orden: request null -> CRLF -> defaulalias no blanco -> emp entero positivo -> cancelación -> servicio. Errores tempranos: EMAIL_REQUEST_INVALID/400, EMAIL_CRLF_INVALID/400, EMAIL_ALIAS_REQUIRED/401 y EMAIL_COMPANY_REQUIRED/401.

ContainsHeaderInjection revisa CodigoProceso, EntidadNegocio, IdEntidadNegocio, CorrelationId, IdempotencyKey, FromEmail, Subject, NumeroRadicado y ReferenciaFuncional. El servicio valida contenido y destinatarios; no hay validador de existencia remota de buzón en esta versión.

## MapStatus: primer AppError con Code no blanco

| Regla, en orden | HTTP |
|---|---|
| Contiene IDEMPOTENCY_CONFLICT, sin distinguir mayúsculas | 409 |
| Contiene QUEUE o REPOSITORY | 503 |
| Contiene INVALID o REQUIRED | 400 |
| Restante o sin código | 500 |

EMAIL_SENDER_INVALID resulta 400. EMAIL_SENDER_NOT_FOUND, EMAIL_SENDER_AMBIGUOUS y EMAIL_PROCESS_NOT_FOUND resultan 500. No se usan los códigos de remitente ni reglas adicionales del borrador local de SCRUM-245.

## Correlación y respuesta

requestId usa Activity.Current.TraceId o Guid. x-request-id se recorta; solo si el header está ausente usa requestId. Un header presente vacío queda vacío. En resultados del servicio, meta.RequestId existente se conserva y meta.Metadata.xRequestId se asigna. No es argumento del servicio ni header de respuesta garantizado. Los rechazos tempranos no añaden xRequestId a metadata.

AppResponses contiene success, message, data, meta y errors. Errores propios usan el helper privado Error y mensajes seguros constantes; no devuelven ex.Message. No usan ErrorCatalog/ErrorDescriptor/ErrorResponseFactory/Sanitizacion. LogError recibe el objeto Exception; no se certifica sanitización de sinks.

Los errores automáticos del host por autenticación, binding/validación o tamaño no tienen garantizado el envelope por este método. HTTP 413 es posible en el host. OperationCanceledException se propaga sin un HTTP fijo.

## DTOs y negocio

Propiedades, tipos, required y DataAnnotations en [07-Inventario-Tecnico](07-Inventario-Tecnico.md). IdempotencyKey Required/MaxLength y CorrelationId required del DTO se distinguen de generación en el servicio. No se garantiza que una omisión HTTP llegue al servicio.

FromEmail selecciona remitente activo de emp; FromName de entrada no define el nombre persistido (proviene del FromName configurado). To/Cc/Bcc se normalizan y deduplican globalmente. EnablePartialSuccess controla si se descartan direcciones inválidas; controles se rechazan y siempre debe quedar To válido.

Se persisten outbox, reserva y estado EN_COLA antes de publicar. Esta implementación no actualiza ENVIANDO después de publicar. Un 200 indica aceptación/publicación o replay, no entrega. Error de publicación conserva commit e identificadores y metadata de recuperación. EmailQueueMessageV1 no transporta cuerpos, listas de destinatarios ni alias; referencia IdEmailOutbox.

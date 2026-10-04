# Contrato API

## Terminar tarea

- Verbo/ruta: `POST /api/workflow/tareas/{idTarea:long}/terminaciones`.
- Autorización: `[Authorize]`; claims obligatorios `IdUsuarioWorkflow` y `emp`, enteros positivos.
- Header obligatorio: `Idempotency-Key`.
- Entrada: `CompleteWorkflowTaskRequestDto` con `tokenVersion` y una selección válida (`idConector` o par administrado). No admite `idEmpresa`, destinatarios ni correo.
- Salida: `AppResponses<CompleteWorkflowTaskResponseDto>`.
- Estados declarados: 200, 400, 401, 403, 404, 409, 422, 500 y 503.

## Autenticación y autorización

Bearer requerido por `[Authorize]`. `IdUsuarioWorkflow` autoriza el usuario efectivo y `emp` aporta la empresa; ambos deben existir y ser enteros positivos. El body no puede reemplazarlos.

## Codigos HTTP

`200` para terminación confirmada, incluso con alarma de correo. `400` request/header inválido; `401/403` autenticación/claims; `404` tarea; `409` conflicto; `422` reglas/final; `500` inesperado; `503` preparación/atomicidad.

## Codigos Funcionales

La notificación usa códigos seguros como `EMAIL_NOTIFICATION_NO_RECIPIENT`, `EMAIL_NOTIFICATION_CONTEXT_UNAVAILABLE`, `EMAIL_PARTIAL_SUCCESS`, `EMAIL_SENDER_NOT_FOUND`, `EMAIL_NOTIFICATION_NOT_CONFIGURED` y `EMAIL_NOTIFICATION_ERROR`.

## Compatibilidad

Ruta, request y campos previos de response se conservan. `notificacion` es aditivo y nullable; `idTareaSucesora` ya nullable representa correctamente Final.

## Sanitizacion

La API no devuelve mensajes internos del proveedor, excepciones, cuerpos, direcciones, SQL ni secretos. Un código que no cumple la allowlist se reemplaza por `EMAIL_NOTIFICATION_WARNING`.

La notificación es un campo aditivo. `estado` puede ser `NoSolicitada`, `Aceptada` o `Alarma`. Una alarma conserva `success=true` cuando la transición ya fue confirmada.

## Contrato interno de correo

`IServiceDespachoCorreo.SolicitarEnvioAsync(SolicitudEnvioCorreoDto solicitud, string defaultDbAlias, int idEmpresa, CancellationToken cancellationToken)`.

Existe temporalmente la sobrecarga obsoleta `SolicitarEnvioAsync(SolicitudEnvioCorreoDto solicitud, string defaultDbAlias, CancellationToken cancellationToken)` para permitir la publicación secuencial de consumidores anteriores. No resuelve ni infiere empresa: delega con `idEmpresa=0`, devuelve `EMAIL_COMPANY_REQUIRED` y no accede al repositorio ni a la cola. El flujo SCRUM-380 usa exclusivamente la firma con `idEmpresa` obtenida del claim `emp`.

Workflow envía `FromEmail`, `FromName`, `ProveedorEnvio` y `TipoEnvio` nulos. El servicio resuelve el remitente activo por empresa y los valores de catálogo. El resultado disponible incluye `IdEmailOutbox`, `MessageId`, `CorrelationId`, proveedor, tipo, estado e indicador idempotente.

No existe un endpoint nuevo de correo para SCRUM-380: la integración es servicio-a-servicio dentro de la aplicación.

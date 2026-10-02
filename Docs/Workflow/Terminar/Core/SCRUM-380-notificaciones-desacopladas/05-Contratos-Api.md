# Contrato API

## Terminar tarea

- Verbo/ruta: `POST /api/workflow/tareas/{idTarea:long}/terminaciones`.
- Autorización: `[Authorize]`; claims obligatorios `IdUsuarioWorkflow` y `emp`, enteros positivos.
- Header obligatorio: `Idempotency-Key`.
- Entrada: `CompleteWorkflowTaskRequestDto` con `tokenVersion` y una selección válida (`idConector` o par administrado). No admite `idEmpresa`, destinatarios ni correo.
- Salida: `AppResponses<CompleteWorkflowTaskResponseDto>`.
- Estados declarados: 200, 400, 401, 403, 404, 409, 422, 500 y 503.

La notificación es un campo aditivo. `estado` puede ser `NoSolicitada`, `Aceptada` o `Alarma`. Una alarma conserva `success=true` cuando la transición ya fue confirmada.

## Contrato interno de correo

`IServiceDespachoCorreo.SolicitarEnvioAsync(SolicitudEnvioCorreoDto solicitud, string defaultDbAlias, int idEmpresa, CancellationToken cancellationToken)`.

Workflow envía `FromEmail`, `FromName`, `ProveedorEnvio` y `TipoEnvio` nulos. El servicio resuelve el remitente activo por empresa y los valores de catálogo. El resultado disponible incluye `IdEmailOutbox`, `MessageId`, `CorrelationId`, proveedor, tipo, estado e indicador idempotente.

No existe un endpoint nuevo de correo para SCRUM-380: la integración es servicio-a-servicio dentro de la aplicación.

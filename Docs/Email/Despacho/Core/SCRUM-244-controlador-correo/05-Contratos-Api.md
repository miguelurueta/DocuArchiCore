# Contrato API

- Autenticacion: Bearer mediante `[Authorize]`.
- Claim: `defaulalias`, usado como `defaultDbAlias`; nunca se acepta desde Request.
- Request: `SolicitudEnvioCorreoDto` en `POST /api/correo/enviar`.
- Response: `AppResponses<RespuestaEnvioCorreoDto>`.
- Codigos HTTP: 200, 400, 401, 409, 500 y 503.
- Codigos Funcionales: `EMAIL_REQUEST_INVALID`, `EMAIL_CRLF_INVALID`, `EMAIL_ALIAS_REQUIRED`, `EMAIL_CONTROLLER_ERROR` y los retornados por el Service.
- Compatibilidad: reutiliza DTOs y contrato existentes; no agrega endpoint ni cambia EMAIL-03.
- Sanitizacion: Code, UserMessage y requestId; no se expone ex.Message, SQL, rutas ni secretos.

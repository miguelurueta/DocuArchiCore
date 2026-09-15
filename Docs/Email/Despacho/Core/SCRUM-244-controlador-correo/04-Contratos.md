# Contrato HTTP

`POST /api/correo/enviar` requiere `[Authorize]` y `[ApiController]`. Body: `SolicitudEnvioCorreoDto`. Header opcional: `x-request-id`. CancellationToken es proporcionado por ASP.NET Core.

Respuesta exitosa: `AppResponses<RespuestaEnvioCorreoDto>`. Error: mismo envoltorio con `success=false`, `meta.RequestId`, `errors[].Code`, `errors[].UserMessage` y mensaje sanitizado. El alias se obtiene del claim `defaulalias`.

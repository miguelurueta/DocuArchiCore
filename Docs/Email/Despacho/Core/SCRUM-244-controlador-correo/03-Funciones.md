# Funciones

`ControladorCorreo.EnviarAsync(SolicitudEnvioCorreoDto?, CancellationToken)` retorna `ActionResult<AppResponses<RespuestaEnvioCorreoDto>>`, valida request y CRLF, obtiene `defaulalias`, delega al servicio y asigna HTTP 400/401/409/503/500 segun el resultado. Propaga cancelacion y sanitiza excepciones tecnicas.

Dependencias: `IServiceDespachoCorreo`, `IClaimValidationService`, `ILogger<ControladorCorreo>` y `ActivitySource`. No recibe alias desde el body.

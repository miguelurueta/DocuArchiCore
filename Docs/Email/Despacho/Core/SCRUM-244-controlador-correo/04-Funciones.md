# Funciones

## ControladorCorreo.EnviarAsync

- Ruta: `DocuArchi.Api/Controllers/Email/Despacho/ControladorCorreo.cs`
- Repo: `DocuArchi.Api`
- Namespace: `DocuArchi.Api.Controllers.Email.Despacho`
- Clase: `ControladorCorreo`
- Firma: `Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>> EnviarAsync(SolicitudEnvioCorreoDto? request, CancellationToken ct)`
- Responsabilidad: validar frontera HTTP y delegar el caso de uso.
- Parametros: request JSON y CancellationToken.
- Retorno: AppResponses con respuesta del servicio.
- Errores: 400 request/CRLF, 401 claim, 409 idempotencia, 503 dependencia, 500 tecnico; cancelacion se propaga.
- Dependencias: IServiceDespachoCorreo, IClaimValidationService, ILogger y ActivitySource.
- Observabilidad: requestId, xRequestId, correlation_id y metaStatus.
- Pruebas: ControladorCorreoTests.EnviarAsync_*.

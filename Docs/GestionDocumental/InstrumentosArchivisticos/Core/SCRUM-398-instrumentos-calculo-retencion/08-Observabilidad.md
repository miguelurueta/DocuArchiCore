# Observabilidad

`RequestCorrelationContext.RequestId` acepta `X-Correlation-ID` solo con `[A-Za-z0-9._-]{1,128}`; si no es válido usa `Activity.TraceId` o GUID. Sincroniza `HttpContext.TraceIdentifier` y el header de respuesta.

El servicio registra `RequestId`, `UsuarioId`, `Stage`, `DurationMs`, `ErrorCode` y `MetaStatus`. No registra JWT, password, conexión ni SQL. La E2E confirmó igualdad entre header y `meta.RequestId` para respuestas positivas. No existe `ILogger.BeginScope` ni middleware específico implementado; la correlación se propaga por el contexto scoped y argumentos explícitos.

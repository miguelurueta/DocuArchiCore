# Observabilidad

El log estructurado de finalización contiene `requestId`, `UsuarioId`, `fase` (`Stage=completed`), duración, código de `error` y HTTP status. Se emite mediante `ILogger<InstrumentosArchivisticosController>`.

| Campo estructurado | Fuente | Sensibilidad |
|---|---|---|
| `RequestId` | `HttpContext.TraceIdentifier` | técnica, no secreta |
| `UsuarioId` | `ICurrentUserService.ResolveUsuarioIdOrThrow()` | identificador interno; acceso restringido a logs |
| `Stage` | literal `completed` | no sensible |
| `DurationMs` | `Stopwatch.Elapsed.TotalMilliseconds` | no sensible |
| `ErrorCode` | primer `AppError.Code` o `NONE` | no sensible |
| `HttpStatus` | resolución del contrato | no sensible |

No registra token, contraseña, alias de base, SQL, connection string, payload ni excepción cruda. La prueba focal inspecciona el estado formateado del log y rechaza marcadores sensibles.

Limitación verificada: existe un evento final por invocación de la acción; no se implementaron métricas, trazas distribuidas ni logs por consulta de repositorio dentro de este alcance.

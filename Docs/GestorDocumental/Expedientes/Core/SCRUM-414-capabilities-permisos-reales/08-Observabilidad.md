# Observabilidad

`ExpedienteService.CapabilitiesAsync` emite logs estructurados sin incluir JWT, claims completos, alias de conexión ni secretos.

La fase se registra en `Stage`: inicia en `claims`, cambia a `scope` y finaliza como `completed` cuando hay éxito.

| Campo | Propósito |
|---|---|
| `RequestId` | Correlación con la respuesta |
| `UsuarioId` | Usuario autenticado |
| `Stage` | Etapa del procesamiento |
| `DurationMs` | Duración acumulada |
| `ErrorCode` | Código funcional, cuando aplica |
| `MetaStatus` | Estado normalizado de la envoltura |
| `HttpStatus` | Código HTTP esperado |

Los errores inesperados se sanitizan antes de incorporarse a `AppError`. El detalle no debe exponer SQL, connection strings, tokens, contraseñas, stack traces ni rutas físicas. La cancelación se propaga y no se registra como fallo funcional.

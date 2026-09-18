# Observabilidad

## Eventos y log

`CrearExpedienteUseCase.ExecuteAsync` registra éxito con nivel Information y fallo con Error; una denegación por excepción de autorización usa Warning. El log funcional persistido usa `desc_op = CREA EXPEDIENTE`.

## Campos

| Campo | Fuente | Uso |
|---|---|---|
| `requestId` | `HttpContext.TraceIdentifier` | correlación HTTP/aplicación |
| `UsuarioId` | claim autenticado | actor, nunca cuerpo |
| `fase` / `Stage` | caso de uso | `authorize`, `scope`, `retention`, `lookup`, `transaction`, `completed` |
| `DurationMs` | `Stopwatch` | duración total observada |
| `ErrorCode` | catálogo | clasificación segura |
| `MetaStatus` | catálogo | estado estable del contrato |

## Sanitización de error

El contrato no expone excepción, SQL, rutas, stack trace, tokens ni connection strings. El detalle técnico permanece en el logger del servidor; `AppResponses` entrega código, `UserMessage` y `requestId`.

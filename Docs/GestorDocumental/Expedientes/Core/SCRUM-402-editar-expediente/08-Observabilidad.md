# Observabilidad

Campos registrados por el caso de uso:
- `RequestId`
- `UsuarioId`
- `Stage`
- `DurationMs`
- `ErrorCode`
- `MetaStatus`
- `HttpStatus`

Stages:
- `authorize`
- `load`
- `scope`
- `retention`
- `lookup`
- `transaction`

Cada `stage` representa una fase medible. El log estructurado incluye `requestId`, usuario disponible, fase/stage, `durationMs`, `errorCode`, `metaStatus` y `httpStatus` tanto para éxito como para rechazo funcional, acceso denegado, concurrencia y fallo técnico.

Datos que no se registran:
- tokens
- passwords
- connection strings
- SQL sensible
- contenido documental
- XML de expediente

SCRUM-423 aplica estos campos a éxito, error funcional, acceso denegado, concurrencia y fallo técnico tanto en precarga como en actualización. Las excepciones se registran por tipo sanitizado; no se adjuntan `ex.Message`, stack trace, alias físico, claims completos ni `rowVersion`. El contrato público nunca recibe la excepción interna.

Respuesta publica:
- `AppResponses<T>`
- `meta.RequestId`
- `errors[].Code`
- `errors[].UserMessage`

El log funcional `ra_log_expediente` pertenece a la misma transacción del UPDATE; el log de observabilidad no sustituye esa evidencia ni registra el contenido documental.

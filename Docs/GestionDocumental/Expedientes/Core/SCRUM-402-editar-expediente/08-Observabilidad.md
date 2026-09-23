# Observabilidad

Campos registrados por el caso de uso:
- `RequestId`
- `UsuarioId`
- `Stage`
- `DurationMs`
- `ErrorCode`
- `MetaStatus`

Stages:
- `authorize`
- `load`
- `scope`
- `retention`
- `lookup`
- `transaction`

Datos que no se registran:
- tokens
- passwords
- connection strings
- SQL sensible
- contenido documental
- XML de expediente

Respuesta publica:
- `AppResponses<T>`
- `meta.RequestId`
- `errors[].Code`
- `errors[].UserMessage`

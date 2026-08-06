# Observabilidad

El incremento no añade una API ni logging de valores sensibles. Cuando se integre a un caso de uso, el registro estructurado debe incluir `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.

No se registran tokens, contrasenas, cadenas de conexion, SQL ni el conjunto completo de permisos. La ausencia o incompatibilidad del esquema debe denegar permisos y generar un error tecnico sanitizado.

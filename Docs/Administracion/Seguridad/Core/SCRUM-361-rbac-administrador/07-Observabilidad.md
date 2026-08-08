# Observabilidad

El incremento no añade una API ni logging de valores sensibles. SCRUM-362
integra el proveedor de claims y registra de forma estructurada `requestId`,
`usuarioId`, `durationMs`, `errorCode`, `metaStatus` y el conteo de permisos.

No se registran tokens, contrasenas, cadenas de conexion, SQL ni el conjunto
completo de permisos. La ausencia o incompatibilidad del esquema deniega solo
los permisos administrativos y conserva la autenticacion legacy.

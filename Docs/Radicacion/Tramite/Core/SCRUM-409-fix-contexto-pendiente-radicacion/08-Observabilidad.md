# Observabilidad

No se agregan logs nuevos. El service conserva el log informativo existente:

`radicacion_estado_activo requestId={RequestId} usuarioId={UsuarioId} durationMs={DurationMs} errorCode={ErrorCode} metaStatus={MetaStatus}`

Restricciones:

- No registrar JWT.
- No registrar connection strings.
- No registrar SQL sensible.
- No registrar contenido documental.

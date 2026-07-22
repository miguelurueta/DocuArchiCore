# Observabilidad

El controller y service conservan `requestId` desde `HttpContext.TraceIdentifier`.

Logs esperados:
- `terceros_editar_success`
- `terceros_editar_unexpected`
- `terceros_editar_controller_unexpected`

Campos de log:
- `requestId`
- `usuarioId`
- `idScript`
- `idRegistro`
- `durationMs`

Restricciones:
- No registrar tokens, passwords, connection strings, SQL sensible ni contenido documental.
- Errores tecnicos pasan por `TercerosPlantillaValidacionErrorResponseFactory.Sanitize`.

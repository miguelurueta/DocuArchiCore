# Observabilidad

El controller y service conservan `requestId` desde `HttpContext.TraceIdentifier`.

Logs esperados:
- `terceros_editar_success`
- `terceros_editar_unexpected`
- `terceros_editar_controller_unexpected`
- `terceros_homonimia_detected`
- `terceros_homonimia_confirmed`
- `terceros_homonimia_confirmation_invalid`
- `terceros_duplicidad_service_missing`

Campos de log:
- `requestId`
- `usuarioId`
- `idScript`
- `idRegistro`
- `durationMs`

fase:
- `controller`: autenticacion, `defaulalias` y permiso.
- `metadata`: resolucion de script, tabla, campos y primary key.
- `registro_actual`: consulta de fila actual por primary key.
- `validacion_campos`: whitelist, tipos, correo y primary key bloqueada.
- `valores_efectivos`: union de fila actual con payload.
- `diff`: deteccion de campos modificados.
- `duplicidad`: evaluacion de reglas aplicables.
- `homonimia`: revision/confirmacion de candidatos.
- `persistencia`: update dinamico y recarga de `rowTom`.

Restricciones:
- No registrar tokens, passwords, connection strings, SQL sensible ni contenido documental.
- Errores tecnicos pasan por `TercerosPlantillaValidacionErrorResponseFactory.Sanitize`.

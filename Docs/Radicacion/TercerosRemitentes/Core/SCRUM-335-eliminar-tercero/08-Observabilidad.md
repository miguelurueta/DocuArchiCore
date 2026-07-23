# Observabilidad

## Campos Registrados

- `requestId`
- `usuarioId`
- `idScript`
- `idRegistro`
- `durationMs`
- fase por mensaje de log: `terceros_eliminar_success`, `terceros_eliminar_unexpected`

## Seguridad De Logs

No se registra:

- SQL ni parametros sensibles.
- Tokens o headers de autorizacion.
- Connection strings.
- Contenido documental.

Los errores enviados a frontend pasan por `TercerosPlantillaValidacionErrorResponseFactory`, que sanitiza SQL, rutas, stack traces y secretos.

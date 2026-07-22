# Observabilidad

Eventos registrados:
- `terceros_crear_success`
- `terceros_crear_unexpected`
- `terceros_crear_controller_unexpected`

Campos:
- `requestId`
- `usuarioId`
- `idScript`
- `idRegistro`
- `durationMs`

Datos prohibidos en logs:
- tokens
- passwords
- connection strings
- SQL con parametros de usuario
- contenido documental sensible

Errores:
- El factory sanitiza SQL, rutas fisicas, stack traces y secretos.
- `meta.Status` contiene codigo funcional.
- `meta.RequestId` conserva trazabilidad.


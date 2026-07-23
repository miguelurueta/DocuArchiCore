# Observabilidad

## Logs Existentes

El controller conserva logs de errores inesperados por endpoint:

- `terceros_formulario_controller_unexpected`
- `terceros_autocomplete_controller_unexpected`
- `terceros_crear_controller_unexpected`
- `terceros_editar_controller_unexpected`
- `terceros_eliminar_controller_unexpected`

El service conserva logs de success/error con `requestId`, `usuarioId`, `idScript`, `idRegistro` y duracion.

## RequestId

Todas las respuestas de error generadas por el factory incluyen `meta.RequestId`.

## Datos Sensibles

El factory de errores sanitiza SQL, rutas fisicas, stack traces y secretos antes de exponer `message`.

## Mejora Futura

Si el flujo se vuelve critico operacionalmente, agregar medicion por etapa `api.claims`, `api.permissions`, `api.useCase` con duracion por endpoint.

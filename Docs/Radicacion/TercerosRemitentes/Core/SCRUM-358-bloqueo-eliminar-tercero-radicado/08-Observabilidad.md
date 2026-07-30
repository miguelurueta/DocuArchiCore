# Observabilidad

No se agregan nuevos logs.

El flujo existente de `TercerosPlantillaValidacionService.EliminarAsync` mantiene:

- `requestId`;
- `usuarioId`;
- `idScript`;
- `idRegistro`;
- `durationMs`;
- `meta.Status` con codigo funcional.
- fase funcional (`stage`) a traves del punto de error reportado por el service/factory.

## Error Funcional

Cuando hay plantillas relacionadas, el service retorna `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES` y metadata `plantillasRelacionadas` cuando es seguro exponerla.

## Sanitizacion

Los errores tecnicos siguen pasando por `TercerosPlantillaValidacionErrorResponseFactory`. No se debe registrar ni devolver SQL sensible, tokens, passwords, contenido documental, rutas fisicas o stack traces.

# Decision De Implementacion

## Tipo De Cambio

Actualizacion de API existente.

## Decision

Reutilizar los componentes existentes y aplicar cambios compatibles:

- Extender `RespuestaHistoricalContextResponseDto` con `Fuentes`.
- Completar `sourceCoverage`.
- Validar `usuarioId` en service.
- Respetar flags de resumen y fragmentos.
- Mapear `failed` interno a `partial` en respuestas exitosas.
- Reemplazar `RawConditions` con `MultiValueFilters` para el `IN` de documentos.

## Justificacion

El ticket indica que ya existen componentes implementados y que no se deben crear rutas ni nombres paralelos. La implementacion mantiene compatibilidad hacia atras y agrega datos de trazabilidad sin remover campos existentes.


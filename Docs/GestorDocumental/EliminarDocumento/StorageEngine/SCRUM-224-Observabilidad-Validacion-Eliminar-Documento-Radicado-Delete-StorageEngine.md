# SCRUM-224 - Observabilidad Validación Eliminar Documento Radicado (StorageEngine)

## Objetivo de observabilidad

Trazar la evaluación de la relación producción/radicado sin alterar el comportamiento de reglas existentes.

## Puntos de log recomendados

### Information

- inicio de `DeleteProductionRadicadoRule`
- estado resuelto:
  - `hasProduccionRecord`
  - `produccionRecordId`
  - `hasRadicadoRelacion`
- decisión final de regla (`allow` en flujo normal)

### Warning

- respuesta inconsistente de datos (ej. id producción inválido o radicado vacío inesperado)

### Error

- error técnico de provider/repository durante resolución de producción/radicado

## Campos mínimos de trazabilidad

- `requestId`
- `sourceModule`
- `nombreGabinete`
- `idAlmacen`
- `produccionRecordId`
- `hasProduccionRecord`
- `hasRadicadoRelacion`
- `ruleCode=DELETE_PRODUCCION_RADICADO_RELATED`
- `ruleOrder=27`
- `durationMs`

## Resultado observable esperado

- Sin error técnico: regla registra evaluación y permite.
- Con error técnico: regla retorna bloqueo controlado `DELETE_PRODUCCION_RADICADO_RELATED`.

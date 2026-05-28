# Observabilidad y Trazabilidad Delete

## Correlación obligatoria
1. `requestId` en respuesta (`meta.requestId`).
2. `requestId` en logs de controller, usecase, pipeline, DB, FS y compensación.

## Campos de log recomendados
1. `requestId`
2. `idAlmacen`
3. `nombreGabinete`
4. `sourceModule`
5. `ruleCode`
6. `errorCode`
7. `metaStatus`
8. `durationMs`

## Eventos mínimos
1. `Delete API request received`
2. `Delete restriction pipeline start/end`
3. `Delete DB transaction started/committed/failed`
4. `Delete physical phase start/end`
5. `Delete compensation recorded`
6. `Delete XML index policy applied`

## Sanitización
1. No exponer paths físicos absolutos.
2. No exponer stacktrace al cliente.
3. Mensaje técnico debe poder correlacionarse por `requestId`.

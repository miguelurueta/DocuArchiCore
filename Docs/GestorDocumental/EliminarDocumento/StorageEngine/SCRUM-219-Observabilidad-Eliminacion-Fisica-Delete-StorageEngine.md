# SCRUM-219 — Observabilidad Eliminación Física Delete StorageEngine

## Eventos instrumentados

1. Orquestador
- Inicio y fin de fase DB.
- Inicio y fin de fase física.
- Código final de operación.

2. Fase física
- Fallos de path/ruta.
- Conteos de eliminados/faltantes/fallidos.
- Resultado de compensación operativa.

3. Auditoría
- Registro técnico por ejecución física (`success` / `fail`).

## Campos relevantes

- `requestId`
- `idAlmacen`
- `gabinete`
- `code`
- `deletedCount`
- `missingCount`
- `failedCount`
- `compensationExecuted`

## Notas

- Las respuestas públicas usan identificadores seguros de archivo (no rutas físicas absolutas).
- Los detalles técnicos de fallo se mantienen en logs internos.

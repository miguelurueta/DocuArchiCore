# SCRUM-213 - Observabilidad

## Objetivo

Registrar trazabilidad del fallback tecnico que sincroniza `ID_TAREA_WF` por `RADICADO` cuando la consulta primaria viene vacia.

## Eventos de logging

1. `primary_empty`:
   - Se activa cuando no hay filas por `ID_TAREA_WF`.
2. `no_radicado`:
   - Workflow no resolvio radicado valido para fallback.
3. `sync_error`:
   - Error en sincronizacion tecnica.
4. `sync_rows_0`:
   - Update ejecutado sin filas afectadas.
5. `requery`:
   - Update con filas afectadas y reconsulta ejecutada.

## Campos minimos sugeridos

- `idTareaWf`
- `alias`
- `radicado`
- `rowsAffected`
- `fallbackApplied`
- `requeryExecuted`

## Severidad

- `Information`: `primary_empty`, `requery`
- `Warning`: `no_radicado`, `sync_rows_0`
- `Error`: `sync_error`

## KPI operativos

1. Tasa de fallback:
   - `% requests con primary_empty`
2. Tasa de recuperacion:
   - `% fallbacks que terminan en requery con datos`
3. Tasa de inconsistencias persistentes:
   - `% fallbacks con rowsAffected = 0`
4. Errores tecnicos de sync:
   - conteo por dia y por alias

## Alertas sugeridas

1. Aumento sostenido de `primary_empty` por encima de baseline.
2. Pico de `sync_error`.
3. `sync_rows_0` alto para mismo `alias` o conjunto de radicados.

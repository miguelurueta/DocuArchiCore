# ADR Delete StorageEngine

## ADR-01: Regla dueña por causal
- Decisión: cada causal bloqueante tiene una regla dueña y un code estable.
- Motivo: evitar ambigüedad en auditoría y soporte.

## ADR-02: Error contract aditivo
- Decisión: mantener shape legado y agregar solo campos opcionales (`errors[].code`, `errors[].userMessage`, `meta.requestId`).
- Motivo: no romper integración frontend vigente.

## ADR-03: Compensación persistente post-commit
- Decisión: persistir evidencia técnica en `ra_log_sotorage_compensacion`.
- Motivo: DB y FS no comparten ACID; se requiere trazabilidad de inconsistencias.

## ADR-04: Política XML índice expediente
- Decisión: `mark_for_reconciliation`.
- Motivo: desacoplar delete físico de regeneración de índice y dejar evidencia operativa.

## ADR-05: Relacion workflow como restriccion superior al modulo
- Decisión: cuando existe fila funcional en `dat_adic_tar{nombreRuta}`, el documento se considera parte del estado de una tarea workflow.
- Consecuencia: `GD_PRODUCCION` y `DA_CONSULTA_LIBRE` no pueden eliminarlo salvo `MASTER_ELIMINAR_REGISTRO`.
- Motivo: evitar que un modulo externo elimine el archivo y deje `WORKFLOW` apuntando a un `ID_IMAGEN` inexistente o sin reemplazo transaccional.

## ADR-06: `logdocuarchi` es pista, no fuente funcional workflow
- Decisión: `logdocuarchi.ID_TAREA_WF` solo ayuda a ubicar tarea/ruta; el bloqueo se confirma en `dat_adic_tar{nombreRuta}`.
- Motivo: logs historicos pueden contener tareas workflow por operaciones pasadas y causar falsos bloqueos.

## ADR-07: Reemplazo workflow dentro de transaccion delete
- Decisión: si `sourceModule=WORKFLOW`, el documento principal tiene sustituto valido y pasa restricciones, `ID_IMAGEN` se actualiza dentro de la misma transaccion del delete.
- Motivo: no aceptar commits parciales donde el documento se elimina pero la tarea sigue apuntando al ID anterior.

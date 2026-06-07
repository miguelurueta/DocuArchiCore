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
- Consecuencia: `GD_PRODUCCION` y `DA_CONSULTA_LIBRE` no pueden eliminarlo; desde SCRUM-239 `DELETE_WORKFLOW_BLOCKED` queda `NeverOverride`.
- Motivo: evitar que un modulo externo elimine el archivo y deje `WORKFLOW` apuntando a un `ID_IMAGEN` inexistente o sin reemplazo transaccional.

## ADR-06: `logdocuarchi` es pista, no fuente funcional workflow
- Decisión: `logdocuarchi.ID_TAREA_WF` solo ayuda a ubicar tarea/ruta; el bloqueo se confirma en `dat_adic_tar{nombreRuta}`.
- Motivo: logs historicos pueden contener tareas workflow por operaciones pasadas y causar falsos bloqueos.

## ADR-07: Reemplazo workflow dentro de transaccion delete
- Decisión: si `sourceModule=WORKFLOW`, el documento principal tiene sustituto valido y pasa restricciones, `ID_IMAGEN` se actualiza dentro de la misma transaccion del delete.
- Motivo: no aceptar commits parciales donde el documento se elimina pero la tarea sigue apuntando al ID anterior.

## ADR-08: Limpieza transaccional de `ra_anexos_respuesta`
- Decisión: Delete StorageEngineV2 limpia toda fila de `ra_anexos_respuesta` que coincida por `id_imagen_gabinete = idAlmacen` y `nombre_gabinete = nombreGabinete`.
- Motivo: evitar huerfanos funcionales cuando un documento eliminado era anexo de respuesta de radicado.
- Consecuencia: la limpieza ocurre dentro de la misma transaccion DB y participa del rollback.

## ADR-09: Multiples relaciones de anexo respuesta se limpian, no bloquean
- Decisión: si existen multiples filas coincidentes en `ra_anexos_respuesta`, se eliminan todas y se registra warning.
- Motivo: el documento va a desaparecer; preservar filas duplicadas dejaria referencias huerfanas.
- Condicion: si alguna fila es inconsistente o el conteo eliminado no coincide con lo resuelto, se hace rollback total.

## ADR-10: Overrides centralizados por politica explicita
- Decisión: desde SCRUM-239 los overrides reales de delete se resuelven en `IDeleteOverridePolicy`.
- Alcance: solo `DeleteRadicadoInventarioRule`, `DeleteSignedDocumentRule` y `DeleteSignedVersionsRule` consultan la politica.
- Exclusion: `DeleteOwnershipRule`, `DeleteDocuarchiGabinetePermissionRule` y `DeleteWorkflowStateRule` conservan su semantica propia y no se convierten a override policy.
- NeverOverride: `DELETE_WORKFLOW_BLOCKED`, `DELETE_NOT_FOUND`, `DELETE_ALREADY_REMOVED`, `DEL-BIZ-SHARED-ACTIVE`, `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`, `DELETE_EXPEDIENTE_BLOCKED`, `DELETE_SNAPSHOT_INCONSISTENT` y `DELETE_DB_INCONSISTENT_STATE`.
- Motivo: evitar que permisos maestros se comporten como autorizacion global y preservar integridad de workflow, expediente, compartidos e inexistencia.

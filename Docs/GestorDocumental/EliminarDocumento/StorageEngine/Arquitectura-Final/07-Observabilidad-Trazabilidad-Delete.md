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
9. `idTareaWorkflow`
10. `idRutaWorkflow`
11. `nombreRuta`
12. `workflowRelationResolved`
13. `replacementDocumentId`
14. `replacementUpdateExecuted`

## Eventos mínimos
1. `Delete API request received`
2. `Delete restriction pipeline start/end`
3. `Delete DB transaction started/committed/failed`
4. `Delete physical phase start/end`
5. `Delete compensation recorded`
6. `Delete XML index policy applied`

## Señales workflow SCRUM-238
1. Resolucion de relacion:
   - `WorkflowDeleteRelationResolver.ResolveAsync`
   - debe registrar `requestId`, `idAlmacen`, `nombreGabinete`, `sourceModule`, `idTareaWorkflow`, `idRutaWorkflow`, `nombreRuta`.
2. Bloqueo cross-module:
   - regla `DeleteWorkflowStateRule`
   - `ruleCode=DELETE_WORKFLOW_BLOCKED`, `canDelete=false`, `field=sourceModule`.
3. Reemplazo workflow:
   - `StorageDeleteTransactionCoordinator`
   - log esperado: `Delete workflow replacement updated`
   - campos: `idAlmacen`, `replacementId`, `idTareaWorkflow`.
4. Falla de reemplazo:
   - debe verse como error transaccional, con rollback completo del delete.

## Sanitización
1. No exponer paths físicos absolutos.
2. No exponer stacktrace al cliente.
3. Mensaje técnico debe poder correlacionarse por `requestId`.

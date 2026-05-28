# Matriz Reglas, Prioridad y No Ambigüedad

## Orden de ejecución
1. `10` `DeleteDocumentExistsRule` -> `DELETE_NOT_FOUND`
2. `20` `DeleteAlreadyRemovedRule` -> `DELETE_ALREADY_REMOVED`
3. `25` `DeleteSharedDocumentRule` -> `DEL-BIZ-SHARED-ACTIVE`
4. `27` `DeleteProductionRadicadoRule` -> `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
5. `30` `DeleteOwnershipRule` -> `DELETE_FORBIDDEN_OWNER`
6. `35` `DeleteDocuarchiGabinetePermissionRule` -> `DELETE_FORBIDDEN_OWNER` (`DA_CONSULTA_LIBRE`)
7. `40` `DeleteWorkflowStateRule` -> `DELETE_WORKFLOW_BLOCKED`
8. `45` `DeleteRadicadoInventarioRule` -> `DELETE_RADICADO_INVENTORY_BLOCKED`
9. `50` `DeleteExpedienteStateRule` -> `DELETE_EXPEDIENTE_BLOCKED`
10. `55` `DeleteSignedDocumentRule` -> `DELETE_SIGNED_DOCUMENT_BLOCKED`
11. `56` `DeleteSignedVersionsRule` -> `DELETE_SIGNED_VERSIONS_BLOCKED`
12. `60` `DeleteSnapshotConsistencyRule` -> `DELETE_SNAPSHOT_INCONSISTENT`

## Dueño único por causal
1. Documento compartido activo -> `DeleteSharedDocumentRule`.
2. Producción + radicado activo -> `DeleteProductionRadicadoRule`.
3. Workflow activo -> `DeleteWorkflowStateRule`.
4. Ownership por módulo -> `DeleteOwnershipRule`.

## Regla de no ambigüedad
1. La causal no debe tener dos códigos distintos.
2. La causal no debe bloquear en dos reglas dueñas simultáneamente.
3. Cualquier nueva regla debe declarar su causal y su code estable.

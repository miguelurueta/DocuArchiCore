# Arquitectura Final Delete StorageEngine

## Objetivo
Definir arquitectura final del componente `EliminarDocumento` con cierre funcional, normalización de errores y trazabilidad operativa.

## Flujo macro
1. API recibe request y valida borde.
2. UseCase ejecuta pipeline de restricciones.
3. Si pasa restricciones, ejecuta orquestador DB+FS.
4. Si falla fase física post-commit, ejecuta compensación persistente.
5. Responde contrato `AppResponses` compatible hacia frontend.

## Componentes y rutas
1. `DeleteDocumentoController`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`
   - Entrada: route/query/claims.
   - Salida: `ActionResult<AppResponses<StorageDeleteResult?>>`.
2. `EliminarDocumentoUseCase`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`
   - Entrada: `StorageDeleteRequest`.
   - Salida: `AppResponses<StorageDeleteResult?>`.
3. `StorageDeleteRestrictionPipeline`
   - Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/StorageDeleteRestrictionPipeline.cs`
   - Entrada: `StorageDeleteRestrictionContext`.
   - Salida: `StorageDeleteRestrictionResult`.
4. `DeleteDocumentExistsRule`
   - Ruta: `.../Restriction/Rules/DeleteDocumentExistsRule.cs`
   - Dueña causal: `DELETE_NOT_FOUND`.
5. `DeleteAlreadyRemovedRule`
   - Ruta: `.../Restriction/Rules/DeleteAlreadyRemovedRule.cs`
   - Dueña causal: `DELETE_ALREADY_REMOVED`.
6. `DeleteSharedDocumentRule`
   - Ruta: `.../Restriction/Rules/DeleteSharedDocumentRule.cs`
   - Dueña causal: `DEL-BIZ-SHARED-ACTIVE`.
7. `DeleteProductionRadicadoRule`
   - Ruta: `.../Restriction/Rules/DeleteProductionRadicadoRule.cs`
   - Dueña causal: `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`.
8. `DeleteOwnershipRule`
   - Ruta: `.../Restriction/Rules/DeleteOwnershipRule.cs`
   - Dueña causal: `DELETE_FORBIDDEN_OWNER`.
9. `DeleteDocuarchiGabinetePermissionRule`
   - Ruta: `.../Restriction/Rules/DeleteDocuarchiGabinetePermissionRule.cs`
   - Dueña causal: permisos `DA_CONSULTA_LIBRE`.
10. `DeleteWorkflowStateRule`
   - Ruta: `.../Restriction/Rules/DeleteWorkflowStateRule.cs`
   - Dueña causal: `DELETE_WORKFLOW_BLOCKED`.
11. `DeleteExpedienteStateRule`
   - Ruta: `.../Restriction/Rules/DeleteExpedienteStateRule.cs`
   - Dueña causal: `DELETE_EXPEDIENTE_BLOCKED`.
12. `DeleteSignedDocumentRule`
   - Ruta: `.../Restriction/Rules/DeleteSignedDocumentRule.cs`
   - Dueña causal: `DELETE_SIGNED_DOCUMENT_BLOCKED`.
13. `DeleteSignedVersionsRule`
   - Ruta: `.../Restriction/Rules/DeleteSignedVersionsRule.cs`
   - Dueña causal: `DELETE_SIGNED_VERSIONS_BLOCKED`.
14. `StorageDeleteTransactionCoordinator`
   - Ruta: `.../Transaction/StorageDeleteTransactionCoordinator.cs`
   - Ejecuta fase transaccional DB.
15. `StorageDeletePhysicalExecutor`
   - Ruta: `.../Physical/IStorageDeletePhysicalExecutor.cs`
   - Ejecuta fase física y aplica política XML índice expediente `mark_for_reconciliation`.

## Reglas de compatibilidad
1. No cambia forma base: `success`, `message`, `data`, `meta`, `errors`.
2. Campos nuevos son aditivos: `meta.requestId`, `errors[].code`, `errors[].userMessage`.
3. Se conserva mapping HTTP por `meta.status`.

## Política XML índice expediente
1. Estrategia final: `mark_for_reconciliation`.
2. Cuando `mutationReport.ExpedienteId` existe, se persiste evidencia técnica con código `DEL-FS-XML-INDEX-RECONCILE`.
3. La política no rompe delete funcional: si la evidencia falla, se registra warning operativo.

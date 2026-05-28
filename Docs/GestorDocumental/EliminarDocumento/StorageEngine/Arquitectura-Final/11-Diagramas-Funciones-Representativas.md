# Diagramas por Función Representativa

Este documento define un diagrama propio por función representativa del módulo `EliminarDocumento`.

## 1) DeleteDocumentoController.EliminarDocumento
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`

```mermaid
flowchart TD
    A[HTTP DELETE] --> B{Validar id/nombreGabinete/sourceModule}
    B -- inválido --> C[BuildValidationResponse\n400 validation]
    B -- válido --> D[Construir StorageDeleteRequest]
    D --> E[useCase.ExecuteAsync]
    E --> F[Map meta.status -> HTTP]
    F --> G[ActionResult AppResponses]
```

## 2) EliminarDocumentoUseCase.ExecuteAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`

```mermaid
flowchart TD
    A[Request] --> B[Build RestrictionContext]
    B --> C[restrictionPipeline.EvaluateAsync]
    C --> D{CanDelete}
    D -- no --> E[Map error/status\nSanitize technical message]
    D -- yes --> F[orchestrator.ExecuteAsync]
    F --> G{Success}
    G -- yes --> H[AppResponses success]
    G -- no --> I[AppResponses fail + code]
```

## 3) StorageDeleteRestrictionPipeline.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/StorageDeleteRestrictionPipeline.cs`

```mermaid
flowchart TD
    A[Context] --> B{Context válido}
    B -- no --> C[DELETE_RUNTIME_INVALID]
    B -- yes --> D[Ordenar reglas por Order]
    D --> E[Ejecutar regla N]
    E --> F{CanDelete}
    F -- false --> G[Agregar errors]
    F -- true --> H[Siguiente regla]
    G --> H
    H --> I{Fin}
    I --> J[RestrictionResult]
```

## 4) StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`

```mermaid
flowchart TD
    A[idAlmacen,nombreGabinete,alias] --> B{Parámetros válidos}
    B -- no --> C[return null]
    B -- yes --> D[Lookup gabinete en system1]
    D --> E{Existe gabinete}
    E -- no --> C
    E -- yes --> F[Lookup documento en tabla gabinete]
    F --> G{Existe documento}
    G -- no --> C
    G -- yes --> H[Enriquecer metadata opcional\nlogdocuarchi/expediente/workflow]
    H --> I[Build StorageDeleteSnapshot]
```

## 5) DeleteDocumentExistsRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocumentExistsRule.cs`

```mermaid
flowchart TD
    A[Context] --> B{Snapshot existe}
    B -- no --> C[dataProvider.ResolveSnapshotAsync]
    C --> D{Snapshot resuelto}
    D -- no --> E[Block DELETE_NOT_FOUND]
    D -- yes --> F[Allow]
    B -- yes --> F
```

## 6) DeleteOwnershipRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteOwnershipRule.cs`

```mermaid
flowchart TD
    A[SourceModule] --> B{GD_PRODUCCION}
    B -- yes --> C[Validar claim/permiso actual]
    B -- no --> D{WORKFLOW}
    D -- yes --> E[Resolver owner gabinete + login]
    D -- no --> Z[Allow]
    C --> F{Permite}
    E --> G{Owner == Login o master}
    F -- no --> H[Block DELETE_FORBIDDEN_OWNER]
    G -- no --> H
    F -- yes --> I[Allow]
    G -- yes --> I
```

## 7) DeleteDocuarchiGabinetePermissionRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocuarchiGabinetePermissionRule.cs`

```mermaid
flowchart TD
    A[Context DA_CONSULTA_LIBRE] --> B[Resolver usuario DA]
    B --> C[Resolver grupo/permiso gabinete]
    C --> D{Permiso eliminar presente}
    D -- no --> E[Block DELETE_DA_GABINETE_PERMISSION_DENIED]
    D -- yes --> F[Allow]
```

## 8) DeleteSharedDocumentRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSharedDocumentRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B[dataProvider.ResolveSharedDocumentStateAsync]
    B --> C[Actualizar flags snapshot]
    C --> D{HasRelation && IsActive}
    D -- yes --> E[Block DEL-BIZ-SHARED-ACTIVE]
    D -- no --> F[Allow]
```

## 9) DeleteProductionRadicadoRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteProductionRadicadoRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B[dataProvider.ResolveProductionRadicadoStateAsync]
    B --> C[Actualizar flags snapshot]
    C --> D{HasProduccion && HasRadicado}
    D -- yes --> E[Block DEL-BIZ-PRODUCTION-RADICADO-ACTIVE]
    D -- no --> F[Allow]
```

## 10) DeleteWorkflowStateRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteWorkflowStateRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B{IdTareaWorkflow > 0}
    B -- yes --> C[Block DELETE_WORKFLOW_BLOCKED]
    B -- no --> D[Allow]
```

## 11) DeleteExpedienteStateRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteExpedienteStateRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B{Expediente aplica}
    B -- no --> C[Allow]
    B -- yes --> D[Resolver estado expediente]
    D --> E{Estado permite eliminación}
    E -- no --> F[Block DELETE_EXPEDIENTE_BLOCKED]
    E -- yes --> C
```

## 12) DeleteSignedDocumentRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSignedDocumentRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B{IsSignedDocument}
    B -- no --> C[Allow]
    B -- yes --> D{Master firma elimina documento}
    D -- yes --> C
    D -- no --> E[Block DELETE_SIGNED_DOCUMENT_BLOCKED]
```

## 13) DeleteSignedVersionsRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSignedVersionsRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B{HasSignedVersions}
    B -- no --> C[Allow]
    B -- yes --> D{Bypass master permitido}
    D -- yes --> C
    D -- no --> E[Block DELETE_SIGNED_VERSIONS_BLOCKED]
```

## 14) StorageDeleteTransactionCoordinator.ExecuteAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`

```mermaid
flowchart TD
    A[Context validado] --> B[Begin TX]
    B --> C[Delete/Update DB por repos]
    C --> D{Mutaciones completas}
    D -- no --> E[Rollback + DELETE_DB_*]
    D -- yes --> F[Commit]
    F --> G[Build StorageDeleteMutationReport]
```

## 15) StorageDeletePhysicalExecutor.ExecuteAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Physical/IStorageDeletePhysicalExecutor.cs`

```mermaid
flowchart TD
    A[MutationReport] --> B{dbCommitSuccess && readyForPhysicalPhase}
    B -- no --> C[Fail controlado]
    B -- yes --> D[Resolver rutas físicas]
    D --> E[Eliminar DIG/XML/FXL]
    E --> F{Fallos físicos}
    F -- no --> G[Success]
    F -- yes --> H[CompensationService.ExecuteAsync]
    H --> I{Persisted}
    I -- yes --> J[DEL-FS-COMPENSATION-PERSISTED]
    I -- no --> K[DEL-FS-COMPENSATION-FAILED]
```

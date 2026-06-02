# StorageDeleteTransactionCoordinator.ExecuteAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`

```mermaid
flowchart TD
    A[Context validado] --> B[Begin TX]
    B --> C{WorkflowRequiresReplacementUpdate}
    C -- yes --> C1[Update dat_adic_tar nombreRuta\nID_IMAGEN = replacementId]
    C1 --> C2{Update afecta 1 fila}
    C2 -- no --> E[Rollback + DELETE_DB_*]
    C2 -- yes --> D[Delete/Update DB por repos]
    C -- no --> D
    D --> X{Mutaciones completas}
    X -- no --> E
    X -- yes --> F[Commit]
    F --> G[Build StorageDeleteMutationReport]
```

## Garantia transaccional SCRUM-238
1. El reemplazo `WORKFLOW` se ejecuta antes del commit del delete.
2. Si falla el update de `dat_adic_tar{nombreRuta}.ID_IMAGEN`, se revierte todo.
3. Si fallan las mutaciones de delete, se revierte tambien el reemplazo.
4. No se acepta documento eliminado con tarea workflow apuntando al ID anterior.

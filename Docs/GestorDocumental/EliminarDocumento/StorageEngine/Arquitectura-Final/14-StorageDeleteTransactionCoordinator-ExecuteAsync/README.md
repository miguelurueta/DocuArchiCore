# StorageDeleteTransactionCoordinator.ExecuteAsync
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

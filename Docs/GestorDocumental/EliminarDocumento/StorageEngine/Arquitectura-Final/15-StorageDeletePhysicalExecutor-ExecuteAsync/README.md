# StorageDeletePhysicalExecutor.ExecuteAsync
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

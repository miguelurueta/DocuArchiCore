# EliminarDocumentoUseCase.ExecuteAsync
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

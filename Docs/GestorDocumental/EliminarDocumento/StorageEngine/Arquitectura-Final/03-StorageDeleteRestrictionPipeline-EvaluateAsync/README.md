# StorageDeleteRestrictionPipeline.EvaluateAsync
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

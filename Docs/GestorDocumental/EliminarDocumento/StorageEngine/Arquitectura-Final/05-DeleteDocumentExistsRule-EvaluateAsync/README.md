# DeleteDocumentExistsRule.EvaluateAsync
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

# DeleteSharedDocumentRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSharedDocumentRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B[dataProvider.ResolveSharedDocumentStateAsync]
    B --> C[Actualizar flags snapshot]
    C --> D{HasRelation && IsActive}
    D -- yes --> E[Block DEL-BIZ-SHARED-ACTIVE]
    D -- no --> F[Allow]
```

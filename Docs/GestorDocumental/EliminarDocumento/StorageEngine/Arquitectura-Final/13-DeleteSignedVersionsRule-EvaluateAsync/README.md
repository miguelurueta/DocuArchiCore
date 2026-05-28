# DeleteSignedVersionsRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSignedVersionsRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B{HasSignedVersions}
    B -- no --> C[Allow]
    B -- yes --> D{Bypass master permitido}
    D -- yes --> C
    D -- no --> E[Block DELETE_SIGNED_VERSIONS_BLOCKED]
```

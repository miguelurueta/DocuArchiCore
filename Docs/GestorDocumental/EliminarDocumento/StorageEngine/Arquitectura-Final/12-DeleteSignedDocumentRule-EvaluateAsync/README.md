# DeleteSignedDocumentRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSignedDocumentRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B{IsSignedDocument}
    B -- no --> C[Allow]
    B -- yes --> D{Master firma elimina documento}
    D -- yes --> C
    D -- no --> E[Block DELETE_SIGNED_DOCUMENT_BLOCKED]
```

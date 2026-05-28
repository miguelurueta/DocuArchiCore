# DeleteDocumentoController.EliminarDocumento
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

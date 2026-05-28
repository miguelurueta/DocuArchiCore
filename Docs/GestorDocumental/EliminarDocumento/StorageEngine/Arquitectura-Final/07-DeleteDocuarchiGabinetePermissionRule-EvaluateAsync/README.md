# DeleteDocuarchiGabinetePermissionRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocuarchiGabinetePermissionRule.cs`

```mermaid
flowchart TD
    A[Context DA_CONSULTA_LIBRE] --> B[Resolver usuario DA]
    B --> C[Resolver grupo/permiso gabinete]
    C --> D{Permiso eliminar presente}
    D -- no --> E[Block DELETE_DA_GABINETE_PERMISSION_DENIED]
    D -- yes --> F[Allow]
```

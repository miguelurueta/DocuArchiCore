# StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`

```mermaid
flowchart TD
    A[idAlmacen,nombreGabinete,alias] --> B{Parámetros válidos}
    B -- no --> C[return null]
    B -- yes --> D[Lookup gabinete en system1]
    D --> E{Existe gabinete}
    E -- no --> C
    E -- yes --> F[Lookup documento en tabla gabinete]
    F --> G{Existe documento}
    G -- no --> C
    G -- yes --> H[Enriquecer metadata opcional\nlogdocuarchi/expediente/workflow]
    H --> I[Build StorageDeleteSnapshot]
```

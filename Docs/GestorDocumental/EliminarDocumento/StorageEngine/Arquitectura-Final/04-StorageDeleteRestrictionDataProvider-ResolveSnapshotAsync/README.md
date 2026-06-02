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
    G -- yes --> H[Enriquecer metadata opcional\nlogdocuarchi/expediente/firma/radicado]
    H --> W[Resolver ultimo log workflow relevante\nID_TAREA_WF > 0]
    W --> X[WorkflowDeleteRelationResolver]
    X --> Y[dat_adic_tar nombreRuta\nfuente funcional]
    Y --> I[Build StorageDeleteSnapshot\nWorkflowRelationState]
```

## Responsabilidad SCRUM-238
1. Mantiene `logdocuarchi` como fuente historica/auditoria.
2. Usa el ultimo log workflow relevante solo como pista de tarea/ruta.
3. Delega en `WorkflowDeleteRelationResolver` la confirmacion funcional contra `dat_adic_tar{nombreRuta}`.
4. No escanea tablas workflow grandes cuando no existe pista `ID_TAREA_WF > 0`.

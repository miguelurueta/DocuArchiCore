# DeleteExpedienteStateRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteExpedienteStateRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B{Expediente aplica}
    B -- no --> C[Allow]
    B -- yes --> D[Resolver estado expediente]
    D --> E{Estado permite eliminación}
    E -- no --> F[Block DELETE_EXPEDIENTE_BLOCKED]
    E -- yes --> C
```

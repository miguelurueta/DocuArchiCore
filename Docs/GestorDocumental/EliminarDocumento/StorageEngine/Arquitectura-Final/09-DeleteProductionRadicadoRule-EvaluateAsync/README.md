# DeleteProductionRadicadoRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteProductionRadicadoRule.cs`

```mermaid
flowchart TD
    A[Snapshot] --> B[dataProvider.ResolveProductionRadicadoStateAsync]
    B --> C[Actualizar flags snapshot]
    C --> D{HasProduccion && HasRadicado}
    D -- yes --> E[Block DEL-BIZ-PRODUCTION-RADICADO-ACTIVE]
    D -- no --> F[Allow]
```

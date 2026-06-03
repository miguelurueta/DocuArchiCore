# DeleteOwnershipRule.EvaluateAsync
Ruta: `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteOwnershipRule.cs`

```mermaid
flowchart TD
    A[SourceModule normalizado] --> B{PRODUCCION}
    B -- yes --> C[Validar claim/permiso actual]
    B -- no --> D{WORKFLOW}
    D -- yes --> E[Resolver owner gabinete + login]
    D -- no --> Z[Allow]
    C --> F{Permite}
    E --> G{Owner == Login o master}
    F -- no --> H[Block DELETE_FORBIDDEN_OWNER]
    G -- no --> H
    F -- yes --> I[Allow]
    G -- yes --> I
```

Nota SCRUM-243: `GD_PRODUCCION` queda solo como alias legacy de entrada. La regla debe comparar contra el valor oficial `PRODUCCION`.

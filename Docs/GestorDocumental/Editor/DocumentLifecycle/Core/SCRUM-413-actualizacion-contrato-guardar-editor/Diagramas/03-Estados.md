# Estados del documento

Convención: `[CODE]` identifica resultados/modelos reales; `[EXTERNAL]` infraestructura; `[CONCEPT]` estados de negocio.

```mermaid
stateDiagram-v2
    [*] --> Initial: [CONCEPT] SinDocumento
    Initial --> Validated: plantilla nula coherente o pareja positiva
    Validated --> Persisted: [CODE] FullSaveAsync create
    Persisted --> Existing: [CODE] ResolveAsync existing
    Existing --> Validated: [CODE] FullSaveAsync update
    Validated --> Rejected: pareja parcial o contexto ajeno
    Persisted --> RolledBack: falla de contexto o imagen
    RolledBack --> [*]
    Rejected --> [*]
    Existing --> [*]
```

<!-- CODE-TYPE: MiApp.Models.Models.GestorDocumental.Editor.RaEditorDocument -->
<!-- CODE-TYPE: MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorResolveDocumentResponseDto -->


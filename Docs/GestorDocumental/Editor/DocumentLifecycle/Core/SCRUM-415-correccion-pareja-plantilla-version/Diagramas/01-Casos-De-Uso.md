# Casos de uso

Convención: `[CODE]` símbolo resoluble en código; `[EXTERNAL]` actor externo; `[CONCEPT]` estado o regla conceptual.

```mermaid
flowchart LR
    FE["[EXTERNAL] FrontendEditor"] --> RES["[CODE] ResolveEditorDocumentController"]
    RES --> SRV["[CODE] IServiceResolveEditorDocument"]
    SRV --> INIT["[CODE] IServiceInitialContentEditor"]
    INIT --> REP["[CODE] ITemplateDefinitionsRepository"]
    REP --> DB["[EXTERNAL] BaseEmpresa"]
    INIT --> PAIR{"[CONCEPT] ParejaPlantillaValida"}
    PAIR -->|Sí| DTO["[CODE] EditorResolveDocumentResponseDto"]
    PAIR -->|No| ERR["[CONCEPT] Conflicto409"]
```

Trazabilidad: controllers en `DocuArchi.Api/Controllers/GestorDocumental/Editor`; servicios en `MiApp.Services/Service/GestorDocumental/Editor`; repositorio en `MiApp.Repository/Repositorio/GestorDocumental/Editor`.

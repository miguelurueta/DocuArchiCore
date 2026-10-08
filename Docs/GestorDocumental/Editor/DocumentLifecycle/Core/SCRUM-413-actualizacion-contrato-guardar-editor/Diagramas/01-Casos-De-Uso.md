# Casos de uso

Convención: `[CODE]` identifica símbolos compilados; `[EXTERNAL]` actores o sistemas externos; `[CONCEPT]` decisiones o límites conceptuales.

```mermaid
flowchart LR
    FE["[EXTERNAL] FrontendEditor"] --> RC["[CODE] ResolveEditorDocumentController"]
    RC --> RS["[CODE] ServiceResolveEditorDocument"]
    RS --> DB["[EXTERNAL] BaseEmpresa"]
    FE --> FC["[CODE] FullSaveEditorDocumentController"]
    FC --> FS["[CODE] ServiceFullSaveEditorDocument"]
    FS --> TX["[CONCEPT] TransaccionAtomica"]
    TX --> DB
```

<!-- CODE-TYPE: DocuArchi.Api.Controllers.GestorDocumental.Editor.ResolveEditorDocumentController -->
<!-- CODE-TYPE: DocuArchi.Api.Controllers.GestorDocumental.Editor.FullSaveEditorDocumentController -->
<!-- CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.ServiceResolveEditorDocument -->
<!-- CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.ServiceFullSaveEditorDocument -->


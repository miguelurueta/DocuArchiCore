# Clases y dependencias

Convención: `[CODE]` identifica tipos compilados; `[EXTERNAL]` actores o infraestructura; `[CONCEPT]` conceptos no resolubles contra código.

```mermaid
classDiagram
    class ResolveController["[CODE] ResolveEditorDocumentController"]
    class ResolveService["[CODE] IServiceResolveEditorDocument"]
    class FullSaveController["[CODE] FullSaveEditorDocumentController"]
    class FullSaveService["[CODE] IServiceFullSaveEditorDocument"]
    class ResolveDto["[CODE] EditorResolveDocumentResponseDto"]
    class FullSaveDto["[CODE] FullSaveEditorDocumentRequestDto"]
    class ErrorFactory["[CODE] EditorDocumentErrorResponseFactory"]
    class DocumentRepo["[CODE] IGuardaEditorDocumentRepository"]
    class DocumentByIdRepo["[CODE] ISolicitaEditorDocumentByIdRepository"]

    ResolveController --> ResolveService
    ResolveService --> ResolveDto
    ResolveService --> ErrorFactory
    FullSaveController --> FullSaveService
    FullSaveService --> FullSaveDto
    FullSaveService --> DocumentRepo
    FullSaveService --> DocumentByIdRepo
    FullSaveService --> ErrorFactory
```

<!-- CODE-TYPE: MiApp.DTOs.DTOs.GestorDocumental.Editor.EditorResolveDocumentResponseDto -->
<!-- CODE-TYPE: MiApp.DTOs.DTOs.GestorDocumental.Editor.FullSaveEditorDocumentRequestDto -->
<!-- CODE-TYPE: MiApp.Services.Service.GestorDocumental.Editor.EditorDocumentErrorResponseFactory -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.GestorDocumental.Editor.IGuardaEditorDocumentRepository -->
<!-- CODE-TYPE: MiApp.Repository.Repositorio.GestorDocumental.Editor.ISolicitaEditorDocumentByIdRepository -->


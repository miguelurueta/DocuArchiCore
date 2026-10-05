# Clases

```mermaid
classDiagram
    class SolicitaEditorImageContentController
    class IServiceSolicitaEditorImageContent
    class ServiceSolicitaEditorImageContent
    class ISolicitaEditorImageContentRepository
    class SolicitaEditorImageContentRepository
    class IDapperCrudEngine
    class RaEditorDocumentImage
    SolicitaEditorImageContentController --> IServiceSolicitaEditorImageContent
    IServiceSolicitaEditorImageContent <|.. ServiceSolicitaEditorImageContent
    ServiceSolicitaEditorImageContent --> ISolicitaEditorImageContentRepository
    ISolicitaEditorImageContentRepository <|.. SolicitaEditorImageContentRepository
    SolicitaEditorImageContentRepository --> IDapperCrudEngine
    SolicitaEditorImageContentRepository --> RaEditorDocumentImage
```

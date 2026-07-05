# Casos De Uso

```mermaid
flowchart LR
    UI[Frontend React] --> Query[Consultar ListaDocumentosRadicados]
    Query --> Principal[documentsOnly]
    Query --> Todos[includeResponseAttachments]
    Query --> Anexos[responseAttachmentsOnly]
    Principal --> Docs[Documentos del gabinete sin anexos respuesta]
    Todos --> DocsAnexos[Documentos y anexos respuesta]
    Anexos --> SoloAnexos[Solo anexos respuesta]
```

# Secuencia

```mermaid
sequenceDiagram
    participant E2E as E2E SCRUM-325
    participant API as Indexacion API
    participant CH as Contexto Historico
    participant DP as IDocumentProcessingService
    participant DB as MySQL

    E2E->>API: POST extraer-documentos
    API->>CH: extraer documentos historicos
    CH->>DP: procesar documento
    DP->>DB: insertar ra_docproc_job/event/artifact
    CH->>DB: actualizar ra_context_history_document_index
    CH->>DB: persistir fragmentos ready
    API-->>E2E: operationId y resumen
    E2E->>DB: validar correlacion SQL
```

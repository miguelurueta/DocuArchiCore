# Casos De Uso

```mermaid
flowchart LR
    A[Contexto Historico] --> B[Persistir resultado DocProc]
    C[Document Processing] --> B
    B --> D[Mapear estado]
    B --> E[Validar calidad textual]
    B --> F[Persistir fragmentos validos]
    B --> G[Registrar eventos]
    H[Operador tecnico] --> I[Consultar evidencia SQL]
    I --> J[ra_context_history_document_index]
    I --> K[ra_context_history_document_fragment]
    I --> L[ra_context_history_context_events]
    I --> M[ra_docproc_job]
```

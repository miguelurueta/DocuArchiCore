# Casos de uso

```mermaid
flowchart LR
    U[Usuario workflow] --> FE[Frontend]
    FE --> M[Solicitar metadata firma temporal]
    FE --> D[Descargar firma temporal]
    API[API Workflow] --> M
    API --> D
    CL[Cleanup temporal] --> E[Eliminar firmas vencidas]
    MC[MemoryCache] --> EV[Eviction token]
    EV --> E
```

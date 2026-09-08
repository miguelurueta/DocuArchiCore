# Diagrama de secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant C as Controller
    participant S as Service
    participant R as Repository
    participant DB as ra_anexos_respuesta

    FE->>C: GET ?idRespuestaRadicado=552
    C->>C: Valida defaulalias e id
    C->>S: SolicitaDocumentosAdjuntosRespuestaRadicadoAsync
    S->>R: SolicitaDocumentosAdjuntosRespuestaRadicadoAsync
    R->>DB: SELECT nombre_archivo AS NombreArchivo
    DB-->>R: Filas
    R-->>S: DTOs con NombreArchivo
    S-->>C: AppResponses<List<DTO>>
    C-->>FE: 200 data[].NombreArchivo
```


# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as DocuArchi.Api
    participant S as MiApp.Services
    participant R as MiApp.Repository
    participant DB as Base de datos
    FE->>API: GET /respuestas/{id}/documentos-adjuntos
    API->>API: validar defaulalias/usuarioid
    API->>S: SolicitaDocumentosAdjuntosRespuestaRadicadoAsync
    S->>R: UsuarioTieneAccesoRespuestaRadicadoAsync
    R->>DB: ra_respuesta_radicado
    S->>R: SolicitaDocumentosAdjuntosRespuestaRadicadoAsync
    R->>DB: ra_anexos_respuesta
    R-->>S: ListDto
    S-->>API: AppResponses<ListDto>
    API-->>FE: 200/400/403
```

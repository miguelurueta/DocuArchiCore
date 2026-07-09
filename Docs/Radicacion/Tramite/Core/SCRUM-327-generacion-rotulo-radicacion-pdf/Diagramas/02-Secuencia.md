# Secuencia

```mermaid
sequenceDiagram
    participant FE as Frontend
    participant API as RotuloRadicacionController
    participant S as RotuloRadicacionService
    participant R as RotuloRadicacionRepository
    participant DB as MySQL
    participant PDF as RotuloRadicacionPdfGenerator

    FE->>API: GET /api/radicacion/rotulos/{id}/pdf o /por-radicado/{consecutivo}/pdf
    API->>API: Validar defaulalias y usuarioid
    API->>S: ObtenerPdf(id, usuarioid, alias)
    S->>R: SolicitaDatosRotulo(id, usuarioRadicador, alias)
    R->>DB: Consultar estado, plantilla, tabla dinamica
    DB-->>R: Datos reales del rotulo
    R-->>S: RotuloRadicacionData
    S->>PDF: Generar(data)
    PDF-->>S: bytes PDF
    S-->>API: RotuloRadicacionPdfResultDto
    API-->>FE: application/pdf
```

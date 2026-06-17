# Fuentes Legacy

```mermaid
flowchart LR
    A[Inventario.Radicado] --> B[ra_registro_general_radicacion]
    B --> C[system_plantilla_radicado]
    C --> D[ra_relacion_plantilla_gabinete]
    D --> E[ra_campos_relacionados_plantilla_gabinete]
    E --> F[Tabla dinamica plantilla]
    F --> G[ID_EXPEDIENTE]
    G --> H[(expediente_archivo)]

    I[Payload.ProveedorExterno=SII] --> J{MatriculaSII?}
    J -->|Si| K[(ra_sii_cache_exepediente)]
    J -->|No| L[(ra_relacion_radicado_externo_expediente)]
    K --> H
    L --> H

    M[Documento origen] --> N[Tabla gabinete origen]
    N --> G

    H --> O[ID_EXPEDIENTE / CODIGO_UNICO]
    H --> P[Tipo expediente]
    H --> Q[Unidad documental]
    H --> R[Area / serie / subserie]
```

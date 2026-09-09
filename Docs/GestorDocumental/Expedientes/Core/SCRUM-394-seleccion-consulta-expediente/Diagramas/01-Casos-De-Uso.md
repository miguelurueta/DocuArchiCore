# Casos de uso detallados

```mermaid
flowchart TB
    U[Usuario autenticado]
    FE[Módulo frontend consumidor]
    AUTH[Sistema JWT / claims]
    API[Componente Gestión Expedientes]
    LEG[Autocomplete legacy PlantillaRadicado]

    U --> FE
    FE --> UC1[UC1 Consultar capacidades]
    FE --> UC2[UC2 Buscar expedientes]
    FE --> UC3[UC3 Seleccionar opción real]
    FE --> UC4[UC4 Consultar detalle]
    FE --> UC5[UC5 Validar selección]
    UC5 --> UC6[UC6 Persistir relación en módulo consumidor]

    AUTH -->|JWT válido + defaulalias| API
    UC1 --> API
    UC2 --> API
    UC4 --> API
    UC5 --> API

    UC2 --> R1{Texto no vacío?}
    R1 -->|No| E1[400 SEARCH_TEXT_REQUIRED]
    R1 -->|Sí| R2[Normalizar limit 1..50 y offset >= 0]
    R2 --> R3[LIKE OR en seis campos]
    R3 --> UC3
    UC3 --> R4{Opción existe y no disabled?}
    R4 -->|No| E2[No seleccionar]
    R4 -->|Sí| UC4
    UC5 --> R5{Módulo permitido?}
    R5 -->|No| E3[400 MODULE_INVALID]
    R5 -->|Sí| R6{Expediente existe y estado = 1?}
    R6 -->|No existe| E4[NOT_FOUND]
    R6 -->|Inactivo| E5[seleccionable=false + warning]
    R6 -->|Activo| UC6

    LEG -. compatibilidad preservada .-> FE
```

No forman parte del caso de uso: crear, editar o eliminar expedientes.

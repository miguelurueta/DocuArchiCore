# SCRUM-249 Diagrama de Estados

```mermaid
stateDiagram-v2
    [*] --> UploadInicializado
    UploadInicializado --> ChunksEnProgreso: PUT chunk
    ChunksEnProgreso --> ChunksEnProgreso: siguiente chunk
    ChunksEnProgreso --> TemporalCompletado: POST complete
    UploadInicializado --> TemporalCancelado: DELETE temporal
    ChunksEnProgreso --> TemporalCancelado: DELETE temporal

    TemporalCompletado --> SolicitudReemplazo: POST paginas-anotadas con rutas por pagina
    SolicitudReemplazo --> ValidandoNegocio
    ValidandoNegocio --> Rechazado: alias/usuario/documento/firma/pagina invalida
    ValidandoNegocio --> ValidandoTemporales
    ValidandoTemporales --> Rechazado: temporal por pagina no completed/no pdf/hash invalido
    ValidandoTemporales --> PreparandoPdf
    PreparandoPdf --> Rechazado: PDF corrupto/multipagina/fuera de rango/password invalido
    PreparandoPdf --> PreparandoPdf: encajar anotacion en caja original
    PreparandoPdf --> PreparandoPdf: re-cifrar si OriginalPdfPassword valido
    PreparandoPdf --> RespaldandoOriginal
    RespaldandoOriginal --> ReemplazandoFisico
    ReemplazandoFisico --> VerificandoHash
    VerificandoHash --> Auditando
    Auditando --> Completado
    Auditando --> FallaHibrida: archivo reemplazado/auditoria falla

    Rechazado --> [*]
    Completado --> [*]
    TemporalCancelado --> [*]
    FallaHibrida --> [*]
```

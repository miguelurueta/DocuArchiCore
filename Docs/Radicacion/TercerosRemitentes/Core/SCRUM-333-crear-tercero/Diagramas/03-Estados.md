# Estados

```mermaid
stateDiagram-v2
    [*] --> SolicitudRecibida
    SolicitudRecibida --> RechazadaClaim: falta defaulalias
    SolicitudRecibida --> RechazadaPermiso: falta permiso adicionar
    SolicitudRecibida --> ValidandoMetadata
    ValidandoMetadata --> RechazadaValidacion: idScript/campo invalido
    ValidandoMetadata --> Persistiendo
    Persistiendo --> RechazadaDuplicado: campo unico duplicado
    Persistiendo --> ErrorTecnico: fallo repository
    Persistiendo --> ConstruyendoRowTom
    ConstruyendoRowTom --> Creado
    Creado --> [*]
```


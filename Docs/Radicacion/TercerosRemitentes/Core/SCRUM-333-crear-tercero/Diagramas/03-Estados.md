# Estados

```mermaid
stateDiagram-v2
    [*] --> SolicitudRecibida
    SolicitudRecibida --> RechazadaClaim: falta defaulalias
    SolicitudRecibida --> RechazadaPermiso: falta permiso adicionar
    SolicitudRecibida --> ValidandoMetadata
    ValidandoMetadata --> RechazadaValidacion: idScript/campo invalido
    ValidandoMetadata --> ValidandoCampos
    ValidandoCampos --> RechazadaValidacion: campo no permitido obligatorio tipo correo
    ValidandoCampos --> EvaluandoReglas
    EvaluandoReglas --> RechazadaDuplicado: duplicidad bloqueante
    EvaluandoReglas --> RevisionHomonimia: homonimia confirmable
    RevisionHomonimia --> RechazadaValidacion: confirmacion invalida
    RevisionHomonimia --> Persistiendo: confirmacion valida
    EvaluandoReglas --> Persistiendo: sin candidatos bloqueantes
    Persistiendo --> RechazadaDuplicado: unicidad repository
    Persistiendo --> ErrorTecnico: fallo repository
    Persistiendo --> ConstruyendoRowTom
    ConstruyendoRowTom --> Creado
    Creado --> [*]
```


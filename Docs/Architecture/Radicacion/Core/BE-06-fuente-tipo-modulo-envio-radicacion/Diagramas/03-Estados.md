# Estados

```mermaid
stateDiagram-v2
    [*] --> TipoDocResuelto
    TipoDocResuelto --> BackendManda: util_tipo_modulo_envio > 0
    TipoDocResuelto --> FallbackFront: util_tipo_modulo_envio 0/null
    BackendManda --> Q08: valor 2 o 3
    BackendManda --> SinQ08: valor 1
    FallbackFront --> Q08: tipoModuloRadicacion 2 o 3
    FallbackFront --> SinQ08: tipoModuloRadicacion 1/null
    Q08 --> [*]
    SinQ08 --> [*]
```

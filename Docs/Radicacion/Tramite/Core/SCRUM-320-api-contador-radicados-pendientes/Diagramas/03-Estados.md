# Estados

```mermaid
stateDiagram-v2
    [*] --> Solicitud
    Solicitud --> ClaimsInvalidos: falta defaulalias/usuarioid
    Solicitud --> ResolverContexto: claims validos
    ResolverContexto --> ErrorFuncional: sin usuario radicador o plantilla
    ResolverContexto --> ContarPendientes
    ContarPendientes --> ConPendientes: TotalPendientes > 0
    ContarPendientes --> SinPendientes: TotalPendientes = 0
    ContarPendientes --> ErrorSanitizado: error repository
    ConPendientes --> [*]
    SinPendientes --> [*]
    ClaimsInvalidos --> [*]
    ErrorFuncional --> [*]
    ErrorSanitizado --> [*]
```

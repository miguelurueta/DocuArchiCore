# Estados de resolución

```mermaid
stateDiagram-v2
    [*] --> SinEstado
    SinEstado --> RespuestaSinContexto: no hay fila activa
    SinEstado --> ValidarTarea: hay fila activa
    ValidarTarea --> SoloConfigurada: tarea null o 0
    ValidarTarea --> AliasNoDisponible: falta defaulaliaswf
    ValidarTarea --> ResolverRuta: tarea positiva
    ResolverRuta --> RutaEfectiva: valor positivo
    ResolverRuta --> RutaNoResuelta: null, cero, negativa o fallo controlado
    SoloConfigurada --> [*]
    AliasNoDisponible --> [*]
    RutaEfectiva --> [*]
    RutaNoResuelta --> [*]
```

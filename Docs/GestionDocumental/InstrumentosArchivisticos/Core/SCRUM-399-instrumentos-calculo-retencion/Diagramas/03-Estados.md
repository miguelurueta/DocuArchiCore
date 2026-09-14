# Estados

Los estados son conceptuales y se derivan de las ramas implementadas.

```mermaid
stateDiagram-v2
    [*] --> Received
    Received --> Unauthorized: JWT rechazado
    Received --> Invalid: entrada inválida
    Received --> Reading: entrada válida
    Reading --> NotFound: recurso ausente
    Reading --> Unsupported: tipo no soportado
    Reading --> Failed: excepción
    Reading --> Calculating: configuración encontrada
    Calculating --> Warning: tiempo obligatorio ausente
    Calculating --> Success: cálculo válido
    Unauthorized --> [*]
    Invalid --> [*]
    NotFound --> [*]
    Unsupported --> [*]
    Failed --> [*]
    Warning --> [*]
    Success --> [*]
```

# Estados

Convención: estados `CONCEPT:`; no son símbolos compilados.

```mermaid
stateDiagram-v2
    [*] --> Received
    Received --> Unauthorized: JWT inválido
    Received --> Invalid: entrada o contexto inválido
    Received --> Reading: entrada válida
    Reading --> NotFound: recurso ausente
    Reading --> Unsupported: tipo no soportado
    Reading --> Failed: excepción de datos
    Reading --> Calculating: configuración localizada
    Calculating --> Warning: tiempo obligatorio cero
    Calculating --> Success: cálculo terminado
    Unauthorized --> [*]
    Invalid --> [*]
    NotFound --> [*]
    Unsupported --> [*]
    Failed --> [*]
    Warning --> [*]
    Success --> [*]
```

# Decisiones

```mermaid
flowchart TD
    A[Inicio policy] --> B{util_tipo_modulo_envio > 0?}
    B -->|Si| C[Usar util_tipo_modulo_envio backend]
    B -->|No| D[Usar tipoModuloRadicacion fallback]
    C --> E{valor 2 o 3?}
    D --> E
    E -->|Si| F[EjecutaQ08 = true]
    E -->|No| G[EjecutaQ08 = false]
```

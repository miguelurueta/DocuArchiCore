# Casos De Uso

```mermaid
flowchart LR
  U[Usuario] --> C[Crear o editar tercero]
  C --> R[Revisar candidatos homonimos]
  R --> E[Usar existente]
  R --> N[Crear como nuevo confirmado]
  C --> B[Duplicidad fuerte bloqueada]
```

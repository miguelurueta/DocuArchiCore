# Casos de uso

```mermaid
flowchart LR
  U[Usuario autenticado] --> P[Preparar copia de datos]
  P --> V[Validar preview base]
  V --> R[Resolver referencia especial]
  R --> E[Validar tercero externo]
  R --> I[Validar usuario interno activo]
  E --> O[Respuesta de preview]
  I --> O
  V --> O
```

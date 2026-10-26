# Casos de uso

```mermaid
flowchart LR
  U[Gestor autorizado] --> P[Consultar preparación]
  P --> C[Ver contexto y principal solo lectura]
  P --> A[Ver aprobación y bloqueos]
  P --> F[Elegir entre firmantes autorizados]
  P --> R[Ver reglas de correo firma y centro]
  U --> L[Recargar tras corrección externa autorizada]
  L --> P
```

# Casos de uso

```mermaid
flowchart LR
  U[Usuario propietario] --> P[Consultar política]
  P --> C[Confirmar cierre módulo 3]
  C --> A[Autorizar y validar topología]
  A --> R[Recuperar replay autorizado]
  A --> N[Cerrar 0 a 2 con auditoría]
  S[Soporte] --> E[Correlacionar RequestId y auditoría]
```

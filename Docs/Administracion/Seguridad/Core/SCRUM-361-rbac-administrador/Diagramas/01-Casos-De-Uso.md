# Casos de uso

```mermaid
flowchart LR
  U[Usuario autenticado] --> S[Servicio RBAC]
  S --> R[Repositorio RBAC]
  R --> P[Permisos efectivos]
  R --> M[Requisitos por menu]
```

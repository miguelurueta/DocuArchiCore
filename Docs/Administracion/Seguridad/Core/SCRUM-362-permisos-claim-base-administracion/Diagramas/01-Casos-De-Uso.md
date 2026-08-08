# Casos de uso

```mermaid
flowchart LR
  U[Usuario Gestion Documental] --> L[Login]
  L --> O[PermissionClaimsOrchestrator]
  O --> LG[Builders legacy]
  O --> A[Proveedor claims Administracion]
  A --> R[RBAC efectivo]
  R --> J[JWT con perm]
  J --> M[Menu y rutas administrativas futuras]
  DBA[DBA/operador] --> R
```

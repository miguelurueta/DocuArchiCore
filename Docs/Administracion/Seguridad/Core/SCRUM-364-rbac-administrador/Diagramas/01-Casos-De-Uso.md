# Casos de uso

```mermaid
flowchart LR
  U[Usuario autenticado] --> L[Login]
  L --> C[Claims perm]
  C --> M[Menú declarativo]
  C --> A[API administrativa]
  DBA[DBA] --> S[SQL RBAC manual]
  S --> L
  QA[QA] --> M
  QA --> A
```

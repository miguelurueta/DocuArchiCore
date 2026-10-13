# Casos de uso

```mermaid
flowchart LR
    U[Usuario Gestión] --> P[Consultar política de terminación]
    P --> A[Revalidar identidad y propietario]
    P --> R[Revalidar relación Radicación-Workflow]
    P --> V[Obtener URI de preview]
    V --> T[Consultar transiciones Workflow]
```

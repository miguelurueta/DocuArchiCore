# Casos De Uso

```mermaid
flowchart LR
    U[Usuario autenticado] --> F[Frontend Radicacion]
    F --> B[Consultar badge pendientes]
    B --> A[GET /api/radicacion/pendientes/contador]
    A --> C[Resolver claims]
    C --> S[Resolver usuario radicador y plantilla]
    S --> R[Contar estado 1]
    R --> F
```

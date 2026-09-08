# Casos de uso

```mermaid
flowchart LR
    U[Usuario autenticado] --> C[Consultar anexos respuesta]
    C --> L[Validar claims]
    L --> A[Validar acceso respuesta]
    A --> Q[Listar ra_anexos_respuesta]
    Q --> R[Retornar contrato paginado]
```

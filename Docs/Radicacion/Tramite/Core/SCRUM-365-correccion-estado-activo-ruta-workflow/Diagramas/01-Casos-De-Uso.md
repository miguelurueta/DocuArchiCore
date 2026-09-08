# Casos de uso

```mermaid
flowchart LR
    U[Usuario autenticado] --> A[GET estado-activo]
    A --> R[Consultar estado de Radicación]
    R -->|Hay tarea| W[Resolver ruta en Workflow]
    R -->|Sin tarea| C[Retornar solo ruta configurada]
    W --> O[Respuesta con rutas separadas]
    C --> O
```

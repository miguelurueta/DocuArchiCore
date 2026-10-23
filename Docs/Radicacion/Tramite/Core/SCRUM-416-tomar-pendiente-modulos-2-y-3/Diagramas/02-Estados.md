# Activación y rechazo

```mermaid
flowchart TD
    A[Pendiente estado 1] --> B{Permisos, plantilla y activo válidos}
    B -->|No| R[Rechazo descrito sin escritura]
    B -->|Sí| M{Módulo servidor}
    M -->|2| T{Tarea persistida positiva}
    T -->|Sí| U[Update estado y tarea]
    T -->|No| W[Recuperación Workflow]
    W -->|Fallo| R
    W -->|ID positivo| U
    M -->|3| V[Update sólo estado, preservar tarea DB]
    M -->|Otro| R
    U --> C{Filas afectadas}
    V --> C
    C -->|1| S[Activo estado 0, contexto documentos]
    C -->|0| E[Concurrencia]
    C -->|Mayor a 1| I[Error de integridad]
```

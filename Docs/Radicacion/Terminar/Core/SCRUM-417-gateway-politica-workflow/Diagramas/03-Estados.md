# Estados

```mermaid
stateDiagram-v2
    [*] --> Solicitud
    Solicitud --> Denegada: identidad/propietario inválido
    Solicitud --> NoDisponible: tarea o relación inválida
    Solicitud --> PreviewConector: autorizado y modo conector
    Solicitud --> PreviewGestionado: resolvedor ejecutable
    Solicitud --> GestionadoNoDisponible: fallback cerrado
    PreviewConector --> [*]
    PreviewGestionado --> [*]
    Denegada --> [*]
    NoDisponible --> [*]
    GestionadoNoDisponible --> [*]
```

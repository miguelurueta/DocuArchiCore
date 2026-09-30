# Estados Normal y Final

```mermaid
flowchart LR
    T[Inicio tarea id=K] --> A[Estado activo]
    A -->|Normal| N[Estado destino idEstado=N<br/>misma tarea K<br/>usuario o grupo resuelto]
    A -->|Final| F[Estado final idEstado=F<br/>misma tarea K<br/>usuario nulo<br/>flujo 0]
    N -. respuesta .-> RN[idTareaSucesora=N<br/>idEstadoCreado=N<br/>tipo Normal]
    F -. respuesta .-> RF[idTareaSucesora=null<br/>idEstadoCreado=F<br/>tipo Final]
```

En ninguno de los dos caminos se crea otra cabecera de tarea; el nombre histórico “sucesora” identifica un estado en Normal.


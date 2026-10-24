# Secuencia por módulo

```mermaid
sequenceDiagram
    actor Usuario
    participant API
    participant Servicio
    participant DA
    participant WF
    Usuario->>API: POST tomar
    API->>Servicio: identidad y RequestId
    Servicio->>DA: usuario, plantilla, registro con módulo, activo
    alt módulo 2 con tarea
        Servicio->>Servicio: reutilizar tarea persistida
    else módulo 2 sin tarea
        Servicio->>WF: recuperar con datos de servidor
        WF-->>Servicio: tarea positiva o diagnóstico
    else módulo 3
        Servicio->>Servicio: tarea de respuesta null, sin WF
    else módulo no soportado
        Servicio-->>API: rechazo descrito sin update
    end
    Servicio->>DA: update condicional con tarea positiva o null
    DA-->>Servicio: una fila o causa conservada
    Servicio-->>API: AppResponses y log correlacionados
    API-->>Usuario: JSON compatible y Metadata seguro
```

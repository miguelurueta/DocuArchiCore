# Estados

```mermaid
stateDiagram-v2
    [*] --> SolicitudRecibida
    SolicitudRecibida --> Rechazada: claim/permiso/request invalido
    SolicitudRecibida --> RegistroConsultado: validaciones ok
    RegistroConsultado --> Rechazada: no existe
    RegistroConsultado --> Rechazada: primary key duplicada
    RegistroConsultado --> ValidandoIntegridadLegacy: existe exactamente una fila
    ValidandoIntegridadLegacy --> Bloqueada: tiene guias de envio
    ValidandoIntegridadLegacy --> Bloqueada: tiene referencias en plantillas
    ValidandoIntegridadLegacy --> Bloqueada: tiene relacion validacion-radicacion
    ValidandoIntegridadLegacy --> Eliminado: sin restricciones y delete ok
    Eliminado --> [*]
    Bloqueada --> [*]
    Rechazada --> [*]
```

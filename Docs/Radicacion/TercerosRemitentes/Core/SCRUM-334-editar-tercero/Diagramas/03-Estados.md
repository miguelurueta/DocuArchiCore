# Estados

```mermaid
stateDiagram-v2
    [*] --> SolicitudRecibida
    SolicitudRecibida --> Rechazada: claim/permiso/id invalido
    SolicitudRecibida --> RegistroValidado: registro existe una vez
    RegistroValidado --> Rechazada: campo no permitido o primary key
    RegistroValidado --> Actualizado: update exitoso
    Actualizado --> RowTomReconstruido
    RowTomReconstruido --> [*]
    Rechazada --> [*]
```

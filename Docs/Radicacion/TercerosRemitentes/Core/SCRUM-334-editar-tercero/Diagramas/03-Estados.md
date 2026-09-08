# Estados

```mermaid
stateDiagram-v2
    [*] --> SolicitudRecibida
    SolicitudRecibida --> Rechazada: claim/permiso/id invalido
    SolicitudRecibida --> RegistroValidado: registro existe una vez
    RegistroValidado --> Rechazada: campo no permitido o primary key
    RegistroValidado --> ValoresEfectivos: payload valido
    ValoresEfectivos --> Rechazada: obligatorio efectivo faltante
    ValoresEfectivos --> CambiosDetectados
    CambiosDetectados --> Rechazada: duplicidad bloqueante
    CambiosDetectados --> RevisionHomonimia: homonimia confirmable
    RevisionHomonimia --> Rechazada: confirmacion invalida
    RevisionHomonimia --> Actualizado: confirmacion valida
    CambiosDetectados --> Actualizado: update exitoso
    CambiosDetectados --> SinCambios: payload idempotente
    SinCambios --> RowTomReconstruido
    Actualizado --> RowTomReconstruido
    RowTomReconstruido --> [*]
    Rechazada --> [*]
```

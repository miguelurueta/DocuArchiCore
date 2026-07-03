# Estados

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido
    RequestRecibido --> Validacion: validar defaulalias/nameProceso
    Validacion --> Error400: claim o nameProceso invalido
    Validacion --> ConsultaBD: parametros validos
    ConsultaBD --> SinResultados: data vacia
    ConsultaBD --> Success: filas pobladas
    ConsultaBD --> Error400: repository success=false
    Error400 --> [*]
    SinResultados --> [*]
    Success --> [*]
```

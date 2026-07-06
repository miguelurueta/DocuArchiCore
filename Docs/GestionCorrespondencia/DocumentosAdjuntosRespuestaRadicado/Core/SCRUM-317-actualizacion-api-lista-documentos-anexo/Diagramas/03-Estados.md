# Estados

```mermaid
stateDiagram-v2
    [*] --> SolicitudRecibida
    SolicitudRecibida --> ValidacionFallida: claims/id invalidos
    SolicitudRecibida --> AccesoValidado
    AccesoValidado --> AccesoDenegado: no disponible
    AccesoValidado --> ConsultaAnexos
    ConsultaAnexos --> SinResultados
    ConsultaAnexos --> ConResultados
    ValidacionFallida --> [*]
    AccesoDenegado --> [*]
    SinResultados --> [*]
    ConResultados --> [*]
```

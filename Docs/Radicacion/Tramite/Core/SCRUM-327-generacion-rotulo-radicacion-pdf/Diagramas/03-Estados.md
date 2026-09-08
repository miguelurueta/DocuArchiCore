# Estados

```mermaid
stateDiagram-v2
    [*] --> SolicitudRecibida
    SolicitudRecibida --> Rechazada: id invalido o claims invalidos
    SolicitudRecibida --> RadicadoResuelto
    RadicadoResuelto --> NoEncontrado: no existe o no pertenece al usuario
    RadicadoResuelto --> PlantillaResuelta
    PlantillaResuelta --> SinPlantilla: no hay configuracion activa
    PlantillaResuelta --> DatosDinamicosResueltos
    DatosDinamicosResueltos --> Conflicto: datos insuficientes
    DatosDinamicosResueltos --> PdfGenerado
    PdfGenerado --> Entregado
    Rechazada --> [*]
    NoEncontrado --> [*]
    SinPlantilla --> [*]
    Conflicto --> [*]
    Entregado --> [*]
```


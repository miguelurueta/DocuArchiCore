# Estados

```mermaid
stateDiagram-v2
  [*] --> InicioModulo
  InicioModulo --> ConsultandoEstadoActivo
  ConsultandoEstadoActivo --> SinActivo: TieneActivoEstado0=false
  ConsultandoEstadoActivo --> ActivoDocumental: TieneActivoEstado0=true
  ConsultandoEstadoActivo --> ErrorControlado: claims/error repository
  ActivoDocumental --> Documentos: DestinoPostRegistro=documentos
  SinActivo --> Resumen: DestinoPostRegistro=resumen
  ErrorControlado --> MostrarMensaje
```

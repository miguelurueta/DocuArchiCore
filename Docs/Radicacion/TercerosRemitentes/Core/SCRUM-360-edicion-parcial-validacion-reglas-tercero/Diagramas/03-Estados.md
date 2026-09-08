# Estados

```mermaid
stateDiagram-v2
  [*] --> SolicitudEdicion
  SolicitudEdicion --> CargarActual
  CargarActual --> DetectarCambios
  DetectarCambios --> SinCambios: camposModificados = 0
  DetectarCambios --> FiltrarReglas: camposModificados > 0
  FiltrarReglas --> Persistir: sin reglas aplicables
  FiltrarReglas --> EvaluarReglas: reglas aplicables
  EvaluarReglas --> Bloqueado: duplicidad fuerte
  EvaluarReglas --> RequiereRevision: homonimia
  EvaluarReglas --> Persistir: ok
  RequiereRevision --> Persistir: confirmacion valida
  Persistir --> [*]
  Bloqueado --> [*]
  SinCambios --> [*]
```


# Estados

```mermaid
stateDiagram-v2
  [*] --> SobreValidado
  SobreValidado --> Rechazado: contexto/campo invalido
  SobreValidado --> EstrategiaSeleccionada
  EstrategiaSeleccionada --> Rechazado: resolucion inconsistente
  EstrategiaSeleccionada --> Consultado
  Consultado --> Vacio: cero filas
  Consultado --> Exitoso: filas
  Rechazado --> [*]
  Vacio --> [*]
  Exitoso --> [*]
```

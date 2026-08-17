# Estados de la política

```mermaid
stateDiagram-v2
  [*] --> Evaluando
  Evaluando --> Deshabilitada: feature=false
  Evaluando --> Denegada: sin pertenencia/datos
  Evaluando --> Disponible: configuración válida
  Disponible --> PreviewWorkflow: modo Workflow
  PreviewWorkflow --> Disponible: preview autorizado
  PreviewWorkflow --> NoDisponible: capacidad ausente
  Disponible --> [*]
  Deshabilitada --> [*]
  Denegada --> [*]
  NoDisponible --> [*]
```

# Estados

```mermaid
stateDiagram-v2
  [*] --> Plan
  Plan --> ValidacionNueva: cambio funcional
  Plan --> Reutilizacion: evidencia permitida
  ValidacionNueva --> Gate
  Reutilizacion --> Gate
  Gate --> Aprobado: evidencia compatible
  Gate --> Bloqueado: falta o incompatibilidad
```

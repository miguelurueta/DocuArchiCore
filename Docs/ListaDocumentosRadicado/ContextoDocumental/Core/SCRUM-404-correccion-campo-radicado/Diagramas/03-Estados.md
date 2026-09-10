# Estados

```mermaid
stateDiagram-v2
  [*] --> Validando
  Validando --> Resuelto: contexto único y ENLASE
  Validando --> NoEncontrado: sin contexto
  Validando --> Ambiguo: múltiples contextos
  Validando --> ConfiguracionInvalida: sin ENLASE
```

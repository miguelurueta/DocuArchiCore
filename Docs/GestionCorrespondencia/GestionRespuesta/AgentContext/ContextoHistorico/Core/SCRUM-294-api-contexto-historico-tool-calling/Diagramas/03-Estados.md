# Estados

```mermaid
stateDiagram-v2
  [*] --> empty: sin resultados
  [*] --> ready: contexto listo
  [*] --> partial: pendientes, unsupported o failed interno
  [*] --> stale: read model desactualizado
  ready --> partial: documentos pendientes
  stale --> partial: cobertura insuficiente
```

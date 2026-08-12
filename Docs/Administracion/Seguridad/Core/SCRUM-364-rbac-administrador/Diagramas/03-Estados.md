# Estados

```mermaid
stateDiagram-v2
  [*] --> EsquemaPendiente
  EsquemaPendiente --> ListoParaQA: SQL manual verificado
  ListoParaQA --> Autorizado: claim activo y recurso permitido
  ListoParaQA --> Denegado: sin claim o permiso revocado
  ListoParaQA --> FailClosed: fuente RBAC ausente o incompatible
  Denegado --> ListoParaQA: nuevo login con perfil válido
  FailClosed --> ListoParaQA: dependencia restaurada y login nuevo
```

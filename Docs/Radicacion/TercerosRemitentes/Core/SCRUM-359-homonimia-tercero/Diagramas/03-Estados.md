# Estados

```mermaid
stateDiagram-v2
  [*] --> Validando
  Validando --> DuplicidadFuerte: regla BLOQUEAR
  Validando --> RequiereRevision: HOMONIMIA sin confirmar
  RequiereRevision --> ConfirmacionInvalida: codigo no coincide
  RequiereRevision --> Persistido: confirmacion valida
  Validando --> Persistido: sin candidatos
  DuplicidadFuerte --> [*]
  ConfirmacionInvalida --> [*]
  Persistido --> [*]
```

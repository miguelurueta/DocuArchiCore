# Estados
```mermaid
stateDiagram-v2
  [*] --> Validando
  Validando --> Error400: claim/contexto/parametro invalido
  Validando --> Resolviendo
  Resolviendo --> Error400: no resuelto
  Resolviendo --> Consultando
  Consultando --> Error500: infraestructura
  Consultando --> Vacio: cero tipologias
  Consultando --> ConDatos: una o mas
  Vacio --> [*]
  ConDatos --> [*]
  Error400 --> [*]
  Error500 --> [*]
```

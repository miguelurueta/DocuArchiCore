# Estados

```mermaid
stateDiagram-v2
  [*] --> RequestRecibido
  RequestRecibido --> ClaimInvalido: sin defaulalias
  RequestRecibido --> RequestInvalido: idScript/modo/idRegistro invalido
  RequestRecibido --> Metadata
  Metadata --> NoEncontrado: sin script/campos/pk
  Metadata --> CrearOk: modo crear
  Metadata --> BuscarRegistro: modo editar
  BuscarRegistro --> NoEncontrado: 0 filas
  BuscarRegistro --> Duplicado: mas de 1 fila
  BuscarRegistro --> EditarOk: 1 fila
  CrearOk --> [*]
  EditarOk --> [*]
  ClaimInvalido --> [*]
  RequestInvalido --> [*]
  NoEncontrado --> [*]
  Duplicado --> [*]
```

# Estados

```mermaid
stateDiagram-v2
  [*] --> Autenticado
  Autenticado --> Global: permiso manager
  Autenticado --> Organigrama: no manager + organigrama activo
  Autenticado --> Prohibido: organigrama no resuelto
  Global --> Exito: consulta válida
  Organigrama --> Exito: consulta dentro del scope
  Organigrama --> NoEncontrado: detalle fuera del scope
  Exito --> [*]
  Prohibido --> [*]
  NoEncontrado --> [*]
```


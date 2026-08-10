# Estados de eliminación

```mermaid
stateDiagram-v2
  [*] --> Consultado
  Consultado --> Habilitado: SourceModule válido + ID + gabinete
  Consultado --> Bloqueado: SourceModule ausente o inválido
  Habilitado --> Eliminado: DELETE autorizado
  Habilitado --> Habilitado: DELETE rechazado
```

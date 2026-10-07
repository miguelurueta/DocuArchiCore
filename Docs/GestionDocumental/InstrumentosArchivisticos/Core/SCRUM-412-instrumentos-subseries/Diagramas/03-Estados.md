# Estados

```mermaid
stateDiagram-v2
  [*] --> Validacion
  Validacion --> Error400: IDs inválidos
  Validacion --> Alcance
  Alcance --> Error403: scope no resuelto
  Alcance --> Error404: instrumento/serie no visible
  Alcance --> Exito: relación válida
  Exito --> [*]
```

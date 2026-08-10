# Secuencia

```mermaid
sequenceDiagram
  participant F as Frontend
  participant Q as Query
  participant D as Delete
  F->>Q: POST query(SourceModule)
  Q->>Q: Normaliza SourceModule
  Q-->>F: IdAlmacen, NombreGabinete, SourceModule, CanDelete
  alt CanDelete
    F->>D: DELETE con los tres parámetros
    D-->>F: Resultado autorizado o rechazado
  end
```

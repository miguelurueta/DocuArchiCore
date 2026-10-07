# Secuencia

```mermaid
sequenceDiagram
  participant F as Frontend
  participant A as API
  participant S as Servicio
  participant R as Repositorio
  F->>A: GET subseries
  A->>S: ListSubSeriesAsync
  S->>R: validar instrumento y serie dentro del scope
  S->>R: listar subseries
  R-->>S: filas ordenadas
  S-->>F: contrato sanitizado
```

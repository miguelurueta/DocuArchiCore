# Clasificacion de cobertura, no estados nuevos del worker
```mermaid
flowchart TD
  Lectura[Consulta autorizada] --> Error{Fallo tecnico}
  Error -->|si| Failed[failed]
  Error -->|no| Viejo{Version desactualizada}
  Viejo -->|si| Stale[stale]
  Viejo -->|no| Parcial{Cobertura incompleta o truncada}
  Parcial -->|si| Partial[partial]
  Parcial -->|no| Vacio{Listado completo sin evidencia}
  Vacio -->|si| Empty[empty]
  Vacio -->|no| Ready[ready]
```

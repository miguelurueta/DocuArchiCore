# Secuencia

```mermaid
sequenceDiagram
  participant C as Cliente
  participant A as API existente
  participant S as Servicio
  participant R as Repositorio
  participant U as Usuarios
  C->>A: POST copiar-datos
  A->>S: preview autorizado
  S->>R: IDs técnicos del origen
  S->>U: estado del usuario interno
  S-->>A: campos + referencia opcional
  A-->>C: 200 preview sin persistir
```

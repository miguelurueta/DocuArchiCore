# Secuencia propuesta
```mermaid
sequenceDiagram
  actor U as Cliente autenticado
  participant A as API historica
  participant S as Servicio
  participant R as Repositorio
  participant E as Evidencia
  U->>A: Consulta con correlacion
  A->>S: Claims validados y request
  S->>R: Leer ambito autorizado
  R-->>S: Datos y procedencia disponible
  S->>E: Guardar referencias y hashes
  E-->>S: Identidad de consulta
  S-->>A: DTO previo mas bloque comun
  A-->>U: HTTP compatible
```

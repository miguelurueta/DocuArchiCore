# Secuencia

```mermaid
sequenceDiagram
  participant S as Servicio
  participant R as Repositorio
  participant D as MySQL por DefaultAlias
  S->>R: usuario/menu y alias
  R->>D: consultas parametrizadas
  D-->>R: relaciones activas
  R-->>S: permisos distintos
```

# Secuencia

```mermaid
sequenceDiagram
  participant C as Consumidor
  participant S as Servicio
  participant K as Coordinador
  participant E as Estrategia
  participant R as Repository
  C->>S: request con contexto explicito
  S->>K: Obtener(contexto)
  K-->>S: estrategia unica
  S->>E: Validar + ResolverAsync
  S->>E: ConsultarAsync
  E->>R: operacion existente
  R-->>E: filas/politica
  E-->>S: resultado
  S-->>C: contrato V1 o V2
```

# Secuencia

```mermaid
sequenceDiagram
  actor U as Usuario
  participant C as Controller
  participant S as ExpedienteService
  participant R as ExpedienteRepository
  participant D as Dapper/MySQL
  U->>C: GET ID + JWT
  C->>S: GetByIdAsync(ID, alias, RequestId)
  S->>R: GetByIdAsync(ID, alias)
  R->>D: SELECT proyección WHERE ID (Limit1)
  D-->>R: fila persistida
  opt Área positiva
    R->>D: SELECT DISTINCT organigrama positivo (Limit2)
    D-->>R: candidatos
  end
  R->>R: Resolve + mapping + codec fecha persistida
  R-->>S: DTO completo o null
  alt DTO existente
    S-->>C: OK + DTO
    C-->>U: 200
  else fila ausente
    S-->>C: NOT_FOUND
    C-->>U: 404
  end
  Note over R,S: Si falla consulta/relación/mapping: causa y contexto internos
  Note over S,C: READ_FAILED + Metadata segura + log mismo RequestId → HTTP400
```

La consulta no produce transición de estado de negocio ni modifica versión/auditoría/XML. Firmas y responsabilidades: [Funciones](../04-Funciones.md). Las clases privadas son internas a Repository; no hay referencia Repository → Services. Los casos de uso existentes permanecen iguales.

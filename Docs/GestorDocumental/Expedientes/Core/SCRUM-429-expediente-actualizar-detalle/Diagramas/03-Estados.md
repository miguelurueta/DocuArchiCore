# Estados

```mermaid
stateDiagram-v2
  [*] --> Autenticacion
  Autenticacion --> Rechazada401: JWT ausente/inválido
  Autenticacion --> ValidarID: JWT aceptado
  ValidarID --> Invalida400: ID no positivo
  ValidarID --> Consulta: ID positivo
  Consulta --> Inexistente404: sin fila
  Consulta --> Satisfactoria200: DTO completo
  Consulta --> Fallida400: error técnico
  Rechazada401 --> [*]
  Invalida400 --> [*]
  Inexistente404 --> [*]
  Satisfactoria200 --> [*]
  Fallida400 --> [*]
```

La consulta no produce transición de estado de negocio ni modifica versión/auditoría/XML. Firmas y responsabilidades: [Funciones](../04-Funciones.md). Las clases privadas son internas a Repository; no hay referencia Repository → Services. Los casos de uso existentes permanecen iguales.

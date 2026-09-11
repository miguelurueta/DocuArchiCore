# Estados contractuales

Convención: todos los nodos son `CONCEPT:` porque representan resultados HTTP, no clases. Quedan excluidos de resolución contra assemblies.

```mermaid
stateDiagram-v2
  [*] --> Autenticado: CONCEPT token aceptado por Authorize
  Autenticado --> Global: CONCEPT permiso manager
  Autenticado --> Organigrama: CONCEPT no manager con organigrama activo
  Autenticado --> Prohibido: CONCEPT organigrama no resuelto
  Global --> Exito: CONCEPT consulta válida
  Organigrama --> Exito: CONCEPT consulta dentro del scope
  Organigrama --> NoEncontrado: CONCEPT detalle inexistente o fuera del scope
  Autenticado --> SolicitudInvalida: CONCEPT idInstrumento menor o igual a cero
  Global --> ErrorInfraestructura: CONCEPT repository falla
  Organigrama --> ErrorInfraestructura: CONCEPT repository falla
  Exito --> [*]
  Prohibido --> [*]
  NoEncontrado --> [*]
  SolicitudInvalida --> [*]
  ErrorInfraestructura --> [*]
```

Trazabilidad: `InstrumentoArchivisticoQueryService.cs`, `InstrumentoArchivisticoErrors.cs` e `InstrumentosArchivisticosController.cs`.

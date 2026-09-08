# Secuencia

```mermaid
sequenceDiagram
  participant FE as Frontend
  participant API as RadicacionPendientesController
  participant S as TomarRadicadoPendienteService
  participant W as WorkflowProvisioner
  participant R as TomarRadicadoPendienteRepository
  participant DB as Base de datos

  FE->>API: POST /pendientes/{id}/tomar
  API->>S: TomaPendiente(id, usuario, aliases, request)
  S->>R: SolicitaRegistro(id)
  R->>DB: SELECT parametrizado
  S->>R: SolicitaActivoExistente(usuario, plantilla)
  R->>DB: SELECT estado=0
  S->>W: ObtieneOTomaTareaWorkflow()
  W-->>S: idTareaWorkflow
  S->>R: TomaPendiente(id, tarea)
  R->>DB: UPDATE estado=0 WHERE estado=1
  S-->>API: AppResponses success
  API-->>FE: 200 contexto documental
```

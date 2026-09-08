# Clases

```mermaid
classDiagram
  class RadicacionPendientesController {
    +EstadoActivo()
  }
  class IRadicacionPendienteEstadoActivoService {
    +SolicitaEstadoActivo(idUsuarioGestion, defaultDbAlias, requestId, workflowDbAlias)
  }
  class RadicacionPendienteEstadoActivoService
  class IRadicacionPendienteEstadoActivoRepository {
    +SolicitaEstadoActivo(idPlantilla, idUsuarioRadicacion, defaultDbAlias)
  }
  class RadicacionPendienteEstadoActivoRepository
  class RadicacionPendienteEstadoActivoDto {
    +long? IdTareaWorkflow
    +int? IdRutaWorkflow
  }
  class RadicacionPendienteContextoDocumentalDto {
    +int? IdRutaWorkflow
    +int? IdRutaWorkflowConfigurada
  }
  class RadicacionPendienteEstadoActivoRow
  class IWorkflowRouteLookupService {
    +ResolveByTaskAsync(idTareaWorkflow, workflowAlias, requestId)
  }

  RadicacionPendientesController --> IRadicacionPendienteEstadoActivoService
  IRadicacionPendienteEstadoActivoService <|.. RadicacionPendienteEstadoActivoService
  RadicacionPendienteEstadoActivoService --> IRadicacionPendienteEstadoActivoRepository
  RadicacionPendienteEstadoActivoService --> IWorkflowRouteLookupService
  IRadicacionPendienteEstadoActivoRepository <|.. RadicacionPendienteEstadoActivoRepository
  RadicacionPendienteEstadoActivoService --> RadicacionPendienteEstadoActivoDto
  RadicacionPendienteEstadoActivoRepository --> RadicacionPendienteEstadoActivoRow
  RadicacionPendienteEstadoActivoDto --> RadicacionPendienteContextoDocumentalDto
```

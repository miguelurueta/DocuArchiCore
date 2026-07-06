# Clases

```mermaid
classDiagram
  class RadicacionPendientesController {
    +EstadoActivo()
  }
  class IRadicacionPendienteEstadoActivoService {
    +SolicitaEstadoActivo(idUsuarioGestion, defaultDbAlias, requestId)
  }
  class RadicacionPendienteEstadoActivoService
  class IRadicacionPendienteEstadoActivoRepository {
    +SolicitaEstadoActivo(idPlantilla, idUsuarioRadicacion, defaultDbAlias)
  }
  class RadicacionPendienteEstadoActivoRepository
  class RadicacionPendienteEstadoActivoDto
  class RadicacionPendienteContextoDocumentalDto
  class RadicacionPendienteEstadoActivoRow

  RadicacionPendientesController --> IRadicacionPendienteEstadoActivoService
  IRadicacionPendienteEstadoActivoService <|.. RadicacionPendienteEstadoActivoService
  RadicacionPendienteEstadoActivoService --> IRadicacionPendienteEstadoActivoRepository
  IRadicacionPendienteEstadoActivoRepository <|.. RadicacionPendienteEstadoActivoRepository
  RadicacionPendienteEstadoActivoService --> RadicacionPendienteEstadoActivoDto
  RadicacionPendienteEstadoActivoRepository --> RadicacionPendienteEstadoActivoRow
  RadicacionPendienteEstadoActivoDto --> RadicacionPendienteContextoDocumentalDto
```

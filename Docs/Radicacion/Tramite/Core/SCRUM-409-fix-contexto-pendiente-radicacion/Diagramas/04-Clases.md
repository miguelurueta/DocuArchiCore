# Clases

```mermaid
classDiagram
  class RadicacionPendientesController {
    +EstadoActivo() Task~ActionResult~AppResponses~RadicacionPendienteEstadoActivoDto~~~
  }
  class IRadicacionPendienteEstadoActivoService {
    +SolicitaEstadoActivo(int,string,string?,string?) Task~AppResponses~RadicacionPendienteEstadoActivoDto~~
  }
  class RadicacionPendienteEstadoActivoService {
    -Map(RadicacionPendienteEstadoActivoRow,int?) RadicacionPendienteEstadoActivoDto
    -MapTipoPlantillaTramite(int?) string?
  }
  class IRadicacionPendienteEstadoActivoRepository {
    +SolicitaEstadoActivo(int,int,string) Task~AppResponses~List~RadicacionPendienteEstadoActivoRow~~~
  }
  class RadicacionPendienteContextoDocumentalDto {
    +long? IdTipoTramite
    +string? TipoPlantillaTramite
  }
  class RadicacionPendienteEstadoActivoRow {
    +int? tipo_plantilla_radicado
    +long? id_tipo_tramite
  }

  RadicacionPendientesController --> IRadicacionPendienteEstadoActivoService
  IRadicacionPendienteEstadoActivoService <|.. RadicacionPendienteEstadoActivoService
  RadicacionPendienteEstadoActivoService --> IRadicacionPendienteEstadoActivoRepository
  RadicacionPendienteEstadoActivoService --> RadicacionPendienteContextoDocumentalDto
  RadicacionPendienteEstadoActivoService --> RadicacionPendienteEstadoActivoRow
```

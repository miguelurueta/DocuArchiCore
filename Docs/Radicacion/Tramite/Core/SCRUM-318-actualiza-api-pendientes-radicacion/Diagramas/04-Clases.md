# Clases

```mermaid
classDiagram
  class TramiteController {
    +ApListaRadicadosPendientes()
    +ApListaRadicadosPendientes(DynamicUiTableQueryRequestDto request)
  }

  class IListaRadicadosPendientesService {
    +SolicitaListaRadicadosPendientes(int,string)
    +SolicitaListaRadicadosPendientes(int,string,DynamicUiTableQueryRequestDto)
  }

  class ListaRadicadosPendientesService {
    -NormalizeRequest()
    -BuildColumns()
    -BuildCellActions()
  }

  class IListaRadicadosPendientesRepository {
    +SolicitaListaRadicadosPendientes(...)
    +CuentaListaRadicadosPendientes(...)
  }

  class ListaRadicadosPendientesRepository {
    -BuildQueryOptions()
    -NormalizeSortField()
    -NormalizeSortDirection()
  }

  class ListaRadicadosPendientesRow {
    +long id_estado_radicado
    +string consecutivo_radicado
    +string remitente
    +string tramite
    +DateTime fecha_registro
    +long id_tarea_workflow
  }

  class ListaRadicadosPendientesDto {
    +long id_estado_radicado
    +string consecutivo_radicado
    +string remitente
    +string tramite
    +string fecha_registro
    +long id_tarea_workflow
  }

  TramiteController --> IListaRadicadosPendientesService
  IListaRadicadosPendientesService <|.. ListaRadicadosPendientesService
  ListaRadicadosPendientesService --> IListaRadicadosPendientesRepository
  IListaRadicadosPendientesRepository <|.. ListaRadicadosPendientesRepository
  ListaRadicadosPendientesRepository --> ListaRadicadosPendientesRow
  ListaRadicadosPendientesService --> ListaRadicadosPendientesDto
```


# Clases

```mermaid
classDiagram
  class ConsultaPreviaRadicadoController {
    +GetEstructuraAsync(long idPlantilla, string tipo, CancellationToken cancellationToken)
    +QueryAsync(ConsultaPreviaRadicadoQueryRequestDto request, CancellationToken cancellationToken)
  }

  class IConsultaPreviaRadicadoService {
    +GetEstructuraAsync(...)
    +QueryAsync(...)
  }

  class ConsultaPreviaRadicadoService {
    -IConsultaPreviaRadicadoEstructuraService estructuraService
    -IConsultaPreviaRadicadoQueryService queryService
    +GetEstructuraAsync(...)
    +QueryAsync(...)
  }

  class IConsultaPreviaRadicadoQueryService {
    +QueryAsync(...)
  }

  class ConsultaPreviaRadicadoQueryService {
    -IConsultaPreviaRadicadoEstructuraService estructuraService
    -IConsultaPreviaRadicadoRepository repository
    -ConsultaPreviaRadicadoErrorResponseFactory errorFactory
    +QueryAsync(...)
    -ValidateQueryRequest(...)
    -NormalizeFiltros(...)
    -NormalizeSort(...)
    -BuildAllowedFields(...)
    -BuildDynamicTable(...)
    -BuildUiColumns(...)
    -BuildCellActions()
    -BuildMenuActions()
  }

  class IConsultaPreviaRadicadoRepository {
    +QueryRadicadosAsync(ConsultaPreviaRadicadoQuery query, string alias, string requestId, CancellationToken cancellationToken)
  }

  class ConsultaPreviaRadicadoRepository {
    -IDapperCrudEngine dapperCrudEngine
    +QueryRadicadosAsync(...)
    -BuildProjection(...)
    -BuildWhere(...)
    -NormalizeRows(...)
  }

  class ConsultaPreviaRadicadoQueryRequestDto {
    +long IdPlantilla
    +string Tipo
    +IReadOnlyList~ConsultaPreviaRadicadoFiltroDto~ Filtros
    +int Page
    +int PageSize
    +string SortField
    +string SortDir
  }

  class ConsultaPreviaRadicadoQuery {
    +long IdPlantilla
    +string Tipo
    +int Page
    +int PageSize
    +ConsultaPreviaRadicadoSortNormalizado Sort
    +IReadOnlyList~ConsultaPreviaRadicadoFiltroNormalizado~ Filtros
    +IReadOnlyList~ConsultaPreviaRadicadoCampoPermitido~ CamposPermitidos
  }

  class ConsultaPreviaRadicadoQueryResult {
    +IReadOnlyList~ConsultaPreviaRadicadoRowModel~ Rows
    +int Total
  }

  class DynamicUiTableDto {
    +List~UiColumnDto~ Columns
    +List~UiRowDto~ Rows
    +List~UiCellActionDto~ CellActions
    +List~UiActionDto~ MenuActions
    +PaginationDto Pagination
    +SortingDto Sorting
  }

  ConsultaPreviaRadicadoController --> IConsultaPreviaRadicadoService
  IConsultaPreviaRadicadoService <|.. ConsultaPreviaRadicadoService
  ConsultaPreviaRadicadoService --> IConsultaPreviaRadicadoQueryService
  IConsultaPreviaRadicadoQueryService <|.. ConsultaPreviaRadicadoQueryService
  ConsultaPreviaRadicadoQueryService --> IConsultaPreviaRadicadoRepository
  ConsultaPreviaRadicadoQueryService --> ConsultaPreviaRadicadoQueryRequestDto
  ConsultaPreviaRadicadoQueryService --> ConsultaPreviaRadicadoQuery
  ConsultaPreviaRadicadoQueryService --> DynamicUiTableDto
  IConsultaPreviaRadicadoRepository <|.. ConsultaPreviaRadicadoRepository
  ConsultaPreviaRadicadoRepository --> ConsultaPreviaRadicadoQueryResult
```


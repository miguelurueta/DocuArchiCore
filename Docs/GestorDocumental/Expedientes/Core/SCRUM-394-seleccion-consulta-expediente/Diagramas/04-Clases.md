# Clases, contratos y dependencias

```mermaid
classDiagram
    class BusquedaExpedientesController {
      +Search(ExpedienteSearchRequestDto) Task~ActionResult~
      -Alias() string
    }
    class DetalleExpedientesController {
      +Get(int idExpediente) Task~ActionResult~
    }
    class SeleccionExpedientesController {
      +Validate(int idExpediente, ValidarSeleccionExpedienteRequestDto) Task~ActionResult~
    }
    class CapacidadesExpedientesController {
      +Get() ActionResult
    }
    class IExpedienteService {
      <<interface>>
      +SearchAsync(request, alias, requestId)
      +GetByIdAsync(id, alias, requestId)
      +ValidateAsync(id, request, alias, requestId)
      +Capabilities(requestId)
    }
    class ExpedienteService {
      -IExpedienteRepository repository
      -HashSet~string~ Modules
      +SearchAsync(...)
      +GetByIdAsync(...)
      +ValidateAsync(...)
      +Capabilities(...)
      -Ok~T~(...)
      -Fail~T~(...)
    }
    class IExpedienteRepository {
      <<interface>>
      +SearchAsync(texto, limit, offset, soloActivos, incluirCerrados, alias)
      +GetByIdAsync(idExpediente, alias)
    }
    class ExpedienteRepository {
      -IDapperCrudEngine engine
      +SearchAsync(...)
      +GetByIdAsync(...)
    }
    class IDapperCrudEngine {
      <<interface>>
      +GetAllAsync~T~(QueryOptions)
    }
    class QueryOptions {
      +TableName
      +DefaultAlias
      +Columns
      +Filters
      +UseLikeOperator
      +UseOrOperator
      +Limit
      +Offset
      +OrderByFields
    }
    class ExpedienteSearchRequestDto {
      +string texto
      +int limit
      +int offset
      +bool soloActivos
      +bool incluirCerrados
    }
    class ExpedienteSearchResultDto {
      +int idExpediente
      +string codigoUnico
      +string? aliasExpediente
      +int estadoExpediente
      +string? nombreResponsable
      +string? identificacionResponsable
      +bool seleccionable
      +int id
      +string value
      +string label
      +bool disabled
    }
    class PagedResultDto~T~ {
      +IReadOnlyList~T~ items
      +int total
      +int limit
      +int offset
    }
    class ExpedienteDetalleDto
    class ValidarSeleccionExpedienteRequestDto
    class ValidarSeleccionExpedienteResponseDto
    class ExpedienteCapabilitiesDto
    class AppResponses~T~ {
      +bool success
      +string message
      +T data
      +object[] errors
      +AppMeta meta
    }
    class AppInputTags {
      +AppInputTagsOption[] options
      +bool allowCustomValue
      +onAddTag(value)
      +onSelectOption(option)
      -addSelectedOption(value)
    }

    IExpedienteService <|.. ExpedienteService
    IExpedienteRepository <|.. ExpedienteRepository
    BusquedaExpedientesController --> IExpedienteService
    DetalleExpedientesController --> IExpedienteService
    SeleccionExpedientesController --> IExpedienteService
    CapacidadesExpedientesController --> IExpedienteService
    ExpedienteService --> IExpedienteRepository
    ExpedienteRepository --> IDapperCrudEngine
    ExpedienteRepository ..> QueryOptions
    BusquedaExpedientesController ..> ExpedienteSearchRequestDto
    BusquedaExpedientesController ..> PagedResultDto
    PagedResultDto o-- ExpedienteSearchResultDto
    DetalleExpedientesController ..> ExpedienteDetalleDto
    SeleccionExpedientesController ..> ValidarSeleccionExpedienteRequestDto
    SeleccionExpedientesController ..> ValidarSeleccionExpedienteResponseDto
    CapacidadesExpedientesController ..> ExpedienteCapabilitiesDto
    AppInputTags ..> ExpedienteSearchResultDto : consume id/value/label/disabled
    AppResponses o-- PagedResultDto
```

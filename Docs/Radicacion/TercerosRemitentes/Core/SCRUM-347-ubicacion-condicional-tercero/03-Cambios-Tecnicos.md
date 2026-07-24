| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs` | DTO | Contrato `Ubicacion` y DTOs de seleccion | formulario response | DTOs publicos | implementation_required |
| MiApp.Repository | `Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaUbicacionRepository.cs` | Repository | QueryOptions para gate y catalogos | `idScript`, `idPais`, `idDepartamento`, alias | `AppResponse<List<TerceroCampoOpcionDto>>` | implementation_required |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/TercerosPlantillaUbicacionService.cs` | Service | Gate, metadata, cascadas y seleccion actual | metadata, valores, alias | `AppResponses<T>` | implementation_required |
| MiApp.Services | `TercerosPlantillaValidacionService.cs` | Service | Enriquecimiento del formulario | `TerceroFormularioRequestDto` | `TerceroFormularioResponseDto.Ubicacion` | implementation_required |
| DocuArchi.Api | `Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs` | Controller | Endpoints GET de ubicacion | query params | `AppResponses<List<TerceroCampoOpcionDto>>` | implementation_required |
| DocuArchi.Api | `Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs` | DI | Registro service/repository | `IServiceCollection` | scoped registrations | implementation_required |

## Controller

Expone endpoints protegidos por `[Authorize]`, claim `defaulalias` y validacion de permisos existente.

## Service

`TercerosPlantillaUbicacionService` valida parametros, consulta gate, resuelve canonicos y arma metadata de ubicacion.

## Repository

Usa `IDapperCrudEngine.GetAllAsync<T>()` con `QueryOptions`, columnas explicitas, filtros parametrizados y `DefaultAlias`.

## DTO

Contratos agregados: `TerceroUbicacionMetadataDto`, `TerceroCampoSeleccionDto`, `TerceroCampoOpcionDto`, `TerceroCampoDependenciaDto`.

## DI

Registro scoped de `ITercerosPlantillaUbicacionRepository` y `ITercerosPlantillaUbicacionService`.

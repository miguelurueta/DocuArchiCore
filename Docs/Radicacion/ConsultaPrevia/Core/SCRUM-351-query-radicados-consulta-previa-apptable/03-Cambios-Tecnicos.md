# Cambios Tecnicos

## Tabla General

| Repo | Capa | Archivo | Cambio | Contrato afectado | Pruebas |
|---|---|---|---|---|---|
| `MiApp.DTOs` | Contratos | `DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs` | Agrega request, filtros, sort y limits para query. | `ConsultaPreviaRadicadoQueryRequestDto` | Build, focal service. |
| `MiApp.Models` | Modelos internos | `Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs` | Agrega query normalizado, filtros, sort, campos permitidos, row y result. | Interno service/repository | Build, focal service. |
| `MiApp.Repository` | Persistencia | `Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs` | Agrega `IConsultaPreviaRadicadoRepository` y consulta paginada. | `ConsultaPreviaRadicadoQueryResult` | Build; pendiente pruebas repository dedicadas. |
| `MiApp.Services` | Use case | `Service/Radicacion/ConsultaPrevia/Query/ConsultaPreviaRadicadoQueryService.cs` | Valida request, usa BE-01, arma whitelist y `DynamicUiTableDto`. | `AppResponses<DynamicUiTableDto>` | Focal service. |
| `MiApp.Services` | Fachada | `Service/Radicacion/ConsultaPrevia/Core/*` | Extiende fachada existente con `QueryAsync`. | Interface de dominio | Build, DI. |
| `MiApp.Services` | Errores | `Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs` | Agrega codigos `CONSULTA_PREVIA_QUERY_*`. | Errores publicos | Focal error factory existente. |
| `DocuArchi.Api` | API | `Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs` | Agrega `POST /query`. | HTTP + Swagger | Build; pendiente controller tests dedicados. |
| `DocuArchi.Api` | DI | `Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs` | Registra repository y query service. | Composicion | DI test actualizado. |
| `DocuArchiCore` | Tests/E2E/Docs | `tests`, `Tools/e2e-agent`, `Docs`, `openspec` | Cobertura focal, E2E live y documentacion. | Evidencia SCRUM | Unit/focal PASS; live pendiente. |

## Decisiones De Implementacion

- Se reutiliza el controller y la fachada de BE-01 para evitar endpoints paralelos.
- La logica de busqueda vive bajo `Query/`; no se agregan `.cs` directos en la raiz de `ConsultaPrevia`.
- La estructura BE-01 es la fuente de verdad para columnas, filtros y sort.
- `RawSelect` se usa solo para aliases canonicos controlados por backend.
- `QueryOptions.RawParameters` transporta valores de usuario parametrizados.

## Dependencias

| Dependencia | Uso |
|---|---|
| `IConsultaPreviaRadicadoEstructuraService` | Resolver campos visibles/consultables por plantilla/tipo. |
| `IConsultaPreviaRadicadoRepository` | Ejecutar query paginada y count. |
| `ConsultaPreviaRadicadoErrorResponseFactory` | Errores publicos sanitizados. |
| `DapperCrudEngine` | Acceso a datos segun patron local. |


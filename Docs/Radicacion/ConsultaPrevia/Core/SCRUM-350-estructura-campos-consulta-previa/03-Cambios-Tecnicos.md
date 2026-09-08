# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/ConsultaPrevia` | Controller | Expone endpoint y valida claims/params | `idPlantilla`, `tipo`, JWT | `ActionResult<AppResponses<ConsultaPreviaRadicadoEstructuraDto>>` | Nuevo |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | DI | Registra dependencias del modulo | `IServiceCollection`, `IConfiguration` | `IServiceCollection` | Nuevo |
| MiApp.DTOs | `DTOs/Radicacion/ConsultaPrevia` | DTO | Contrato publico de estructura | n/a | DTOs publicos | Nuevo |
| MiApp.Models | `Models/Radicacion/ConsultaPrevia` | Models | Modelos internos de metadata/query | metadata DB | modelos internos | Nuevo |
| MiApp.Repository | `Repositorio/Radicador/ConsultaPrevia/Estructura` | Repository | Consulta metadata parametrizada de estructura | query, alias, requestId | lista de metadata | Nuevo |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Core` | Fachada | Coordina caso de uso | request normalizado | AppResponses | Nuevo |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Estructura` | Service | Valida, normaliza y mapea campos | metadata | DTO publico | Nuevo |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Errors` | Error catalog/factory | Crea errores funcionales sanitizados | descriptor, requestId | AppResponses error | Nuevo |
| DocuArchiCore | `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-350-*` | Documentacion | Contratos, pruebas, riesgos y diagramas | OpenSpec/Jira | docs tecnicos | Nuevo |

La implementacion debe respetar la secuencia del PR plan en `openspec/changes/scrum-350-api-campos-radicacion-consulta-previa/design.md`.

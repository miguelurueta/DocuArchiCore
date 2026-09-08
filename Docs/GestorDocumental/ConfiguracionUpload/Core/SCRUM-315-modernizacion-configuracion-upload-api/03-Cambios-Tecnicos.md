# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/GestorDocumental/ConfiguracionUpload` | Controller | Validar HTTP, claims, query y delegar a service | `nameProceso`, JWT | `AppResponses<List<ConfiguracionUploadResponseDto>>` | Actualizacion |
| MiApp.DTOs | `DTOs/GestorDocumental/ConfiguracionUpload` | DTO | Contrato publico estable | N/A | `ConfiguracionUploadResponseDto` | Nuevo |
| MiApp.Services | `Service/GestorDocumental/ConfiguracionUpload` | Service | Validar parametros, llamar repository y mapear a DTO | `nameProceso`, `defaultDbAlias`, `requestId` | `AppResponses<List<ConfiguracionUploadResponseDto>>` | Actualizacion |
| MiApp.Repository | `Repositorio/GestorDocumental/ConfiguracionUpload` | Repository | Consultar tabla con `QueryOptions` y aliases explicitos | `NAME_PROCESO`, `DefaultAlias` | `AppResponses<List<RaConfiguracionUploadModel>>` | Actualizacion |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Tests | Validar controller, service y repository | Mocks focales | Tests unit/contract | Actualizacion |
| DocuArchiCore | `Tools/e2e-agent/test` | E2E live | Probar API real con login real y evidencia | Token real, `CORRESPO` | `summary.json` | Nuevo |

## Controller

- Ruta: `api/gestor-documental/configuracion-upload`.
- Metodo: `GET`.
- Autorizacion: `[Authorize]`.
- Claim: `defaulalias`.
- Query: `nameProceso`.
- Observabilidad: logs con `requestId`, `nameProceso`, `stage`, `metaStatus`, `rows`.

## Repository

- Tabla: `ra_config_upload_gestion`.
- Filtro: `NAME_PROCESO = @NAME_PROCESO`.
- Acceso: `DapperCrudEngine.GetAllAsync<T>(QueryOptions)`.
- Proyeccion: aliases explicitos hacia PascalCase.


# Cambios tecnicos

| Repo | Ubicacion | Pieza | Responsabilidad | Entradas principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs` | Controller | Endpoints administrativos internos | Claims, permisos, requests HTTP | `AppResponses<T>` | API indexacion |
| DocuArchi.Api | `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI | Registra servicios y repositorios de contexto historico | `IServiceCollection` | Servicios scoped | Composicion |
| MiApp.DTOs | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion/RespuestaHistoricalIndexacionDtos.cs` | DTOs | Contratos HTTP de indexacion | JSON request/response | DTOs tipados | Contratos |
| MiApp.Services | `Service/.../ContextoHistorico/Indexacion/` | Service | Orquesta backfill, reindex, reconciliacion, estado y retry | DTOs + contexto admin | `AppResponses<T>` | Casos de uso |
| MiApp.Repository | `Repositorio/.../ContextoHistorico/IRespuestaHistoricalContextPersistenceRepository.cs` | Repository | Consulta operaciones, checkpoints y fallidos | Alias, requestId, limites | Registros operativos | Persistencia |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Tests | DI y validacion administrativa | xUnit/Moq | PASS focal | Verificacion |

## Controller

Nombre: `RespuestaHistoricalContextIndexacionController`

Ruta: `api/GestionCorrespondencia/respuestas/contexto-historico/indexacion`

Responsabilidad: validar autenticacion, permiso tecnico, `defaulalias`, `usuarioid`, requestId y forma basica de requests; delegar ejecucion a `IRespuestaHistoricalContextIndexacionAdminService`.

No hace: SQL, acceso directo a repositorios, extraccion documental, manipulacion directa de checkpoints ni loops batch.

## Service

Nombre: `RespuestaHistoricalContextIndexacionAdminService`

Responsabilidad: mapear requests HTTP a opciones de backfill/incremental existentes, validar limites internos, exigir `reason` cuando `force=true`, consolidar respuestas operativas y consultar estado.

Dependencias: `IRespuestaHistoricalBackfillService`, `IRespuestaHistoricalIncrementalService`, `IRespuestaHistoricalIndexOperationRepository`, `IRespuestaHistoricalContextEventRepository`, `IRespuestaHistoricalContextCheckpointRepository`.

## Repository

Se extienden interfaces existentes con:

- `IRespuestaHistoricalContextEventRepository.SearchFailedAsync`
- `IRespuestaHistoricalIndexOperationRepository.GetRecentAsync`
- `IRespuestaHistoricalContextCheckpointRepository.GetRecentAsync`

Las consultas usan `QueryOptions`, filtros estructurados y limites internos.

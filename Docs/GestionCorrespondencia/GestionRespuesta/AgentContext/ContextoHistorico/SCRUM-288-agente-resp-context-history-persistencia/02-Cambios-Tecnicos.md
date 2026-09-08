# Cambios Tecnicos

## Resumen General

| Repo | Archivo | Tipo | Descripcion |
|---|---|---|---|
| `MiApp.Models` | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalPersistenceModels.cs` | Modelos | POCOs internos alineados a columnas de tablas `ra_context_history_*`. |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextPersistenceRepository.cs` | Repositorios | Repositorios de insercion y consulta focal usando `IDapperCrudEngine` y `QueryOptions`. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI | Registro de repositorios nuevos en extension modular. |
| `DocuArchiCore` | `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/estructura-tablas-contexto-historico-respuestas.sql` | SQL | `operation_id` obligatorio en eventos y eliminacion de `extracted_text` del indice documental. |

## Funciones y Parametros

| Interface | Funcion | Parametros | Retorno | Observaciones |
|---|---|---|---|---|
| `IRespuestaHistoricalContextIndexRepository` | `InsertAsync` | `RespuestaHistoricalContextIndexRecord record`, `string defaultDbAlias`, `string requestId` | `AppResponses<int>` | Inserta contexto indexado. Valida `id_respuesta_radicado`. |
| `IRespuestaHistoricalContextIndexRepository` | `GetByIdRespuestaRadicadoAsync` | `long idRespuestaRadicado`, `string defaultDbAlias`, `string requestId` | `AppResponses<List<RespuestaHistoricalContextIndexRecord>>` | Consulta por respuesta radicada. |
| `IRespuestaHistoricalDocumentIndexRepository` | `InsertAsync` | `RespuestaHistoricalDocumentIndexRecord record`, `string defaultDbAlias`, `string requestId` | `AppResponses<int>` | Inserta documento indexado. Valida `stable_source_id`, `gabinete`, `id_documento`. |
| `IRespuestaHistoricalDocumentIndexRepository` | `InsertFragmentAsync` | `RespuestaHistoricalDocumentFragmentRecord record`, `string defaultDbAlias`, `string requestId` | `AppResponses<int>` | Inserta fragmento citable por `fragment_id`. |
| `IRespuestaHistoricalDocumentIndexRepository` | `GetByStableSourceIdAsync` | `string stableSourceId`, `string defaultDbAlias`, `string requestId` | `AppResponses<List<RespuestaHistoricalDocumentIndexRecord>>` | Consulta por identidad estable no nullable. |
| `IRespuestaHistoricalDocumentIndexRepository` | `SearchByIdRespuestaRadicadoAsync` | `long idRespuestaRadicado`, `bool includeFailed`, `string defaultDbAlias`, `string requestId` | `AppResponses<List<RespuestaHistoricalDocumentIndexRecord>>` | Excluye `failed` salvo solicitud explicita. |
| `IRespuestaHistoricalContextEventRepository` | `InsertAsync` | `RespuestaHistoricalContextEventRecord record`, `string defaultDbAlias`, `string requestId` | `AppResponses<int>` | Inserta evento; `operation_id` es obligatorio. |
| `IRespuestaHistoricalContextEventRepository` | `SearchByOperationAsync` | `string operationId`, `string defaultDbAlias`, `string requestId` | `AppResponses<List<RespuestaHistoricalContextEventRecord>>` | Consulta eventos de una ejecucion operativa. |
| `IRespuestaHistoricalIndexOperationRepository` | `InsertAsync` | `RespuestaHistoricalIndexOperationRecord record`, `string defaultDbAlias`, `string requestId` | `AppResponses<int>` | Inserta operacion; `force=true` exige `reason`. |
| `IRespuestaHistoricalIndexOperationRepository` | `GetByOperationIdAsync` | `string operationId`, `string defaultDbAlias`, `string requestId` | `AppResponses<List<RespuestaHistoricalIndexOperationRecord>>` | Consulta operacion por identificador unico. |
| `IRespuestaHistoricalContextCheckpointRepository` | `InsertAsync` | `RespuestaHistoricalContextCheckpointRecord record`, `string defaultDbAlias`, `string requestId` | `AppResponses<int>` | Inserta checkpoint operativo. |
| `IRespuestaHistoricalContextCheckpointRepository` | `GetByProcessAsync` | `string processName`, `string checkpointType`, `string defaultDbAlias`, `string requestId` | `AppResponses<List<RespuestaHistoricalContextCheckpointRecord>>` | Consulta checkpoint por proceso/tipo. |

## Alcance de Seguridad

- Los logs no incluyen texto documental, payloads completos, paths, tokens ni SQL sensible.
- `document_index` conserva resumen y metadata, pero no texto extraido completo.
- `document_fragment` conserva fragmentos acotados para citacion.
- `operation_id` permite correlacionar eventos con una operacion administrativa.

## Ubicacion en Repo

La implementacion del dominio queda bajo `GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico` en repositorios de API y persistencia. Los modelos se ubican en `MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico` siguiendo la estructura existente del contexto historico.

## Pull Requests

| Repo | PR |
|---|---|
| `MiApp.Models` | https://github.com/miguelurueta/MiApp.Models/pull/83 |
| `MiApp.Repository` | https://github.com/miguelurueta/MiApp.Repository/pull/110 |
| `DocuArchi.Api` | https://github.com/miguelurueta/DocuArchi.Api/pull/146 |
| `DocuArchiCore` | https://github.com/miguelurueta/DocuArchiCore/pull/381 |

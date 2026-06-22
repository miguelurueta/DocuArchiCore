# Cambios Tecnicos

## Alcance De La Solucion

SCRUM-287 implementa la base contractual para consultar contexto historico de respuestas desde un read model preparado. La solucion crea el endpoint, DTOs, modelos internos, service, repository de lectura, DI modular, pruebas focales y documentacion tecnica.

Este alcance corresponde al Prompt 01. Por diseno, esta entrega no construye el contexto historico ni procesa documentos. Solo define y habilita la frontera de consulta para consumidores tipo tool-calling.

Incluye:

- API HTTP de solo lectura para consultar contexto historico.
- Validacion de claims `defaulalias` y `usuarioid`.
- Validacion de filtros minimos.
- Topes internos para `maxRespuestas` y `maxDocumentos`.
- Advertencia cuando se usa solo `tramiteDocumento`.
- Consulta del read model `ra_context_history_context_index`.
- Consulta del read model `ra_context_history_document_index`.
- Respuesta con `requestId`, `contextStatus`, `warnings`, `limits`, fuentes y cobertura.
- Registro DI mediante extension modular.

No incluye:

- Backfill historico.
- Indexacion incremental.
- API operativa de indexacion.
- OCR.
- Extraccion documental pesada.
- Escritura en tablas fuente.
- Reindexacion, reconciliacion o reintentos.
- Busqueda semantica/embeddings.
- URLs temporales, bytes o paths fisicos como evidencia.

## Tabla General De Cambios

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs` | Controller | Expone `POST api/GestionCorrespondencia/respuestas/contexto-historico`, valida claims y delega al service. | `RespuestaHistoricalContextRequestDto`, claims `defaulalias`, `usuarioid`, header `X-Request-Id`. | `ActionResult<AppResponses<RespuestaHistoricalContextResponseDto>>` | Frontera HTTP de consulta. No SQL, no repositorio directo, no procesos batch. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` | DI modular | Registra dependencias del componente con `AddRespuestaHistoricalContext`. | `IServiceCollection`, `IConfiguration`. | `IServiceCollection` | Composicion modular del componente. |
| `DocuArchi.Api` | `Program.cs` | Composicion | Invoca `builder.Services.AddRespuestaHistoricalContext(builder.Configuration)`. | `builder.Configuration`. | Registro activo en contenedor DI. | Solo llamada de alto nivel; no registra detalles internos. |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextRequestDto.cs` | DTO request | Define filtros y opciones de consulta. | `tramiteDocumento`, `radicado`, `idTareaWf`, `idRespuestaRadicado`, limites y flags. | Contrato JSON de entrada. | Contrato publico para tool-calling. |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs` | DTO response | Define respuesta consolidada de contexto historico. | Datos mapeados desde service. | `requestId`, `contextStatus`, `respuestas`, `documentos`, `warnings`, `limits`, `sourceCoverage`. | Contrato publico de salida. |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextItemDto.cs` | DTO item | Representa una respuesta historica individual. | Fila de `ra_context_history_context_index`. | Item trazable con metadata de respuesta. | Evidencia historica de respuesta. |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentContextDto.cs` | DTO documento | Representa documento historico preparado sin exponer ubicacion fisica. | Fila de `ra_context_history_document_index`. | Documento con `stableSourceId`, estado y resumen/fragmentos preparados. | Evidencia documental segura. |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalClassificationDto.cs` | DTO clasificacion | Expone señales de clasificacion y posible mala clasificacion. | Metadata del read model. | `posibleMalaClasificacion`, `classificationConfidence`, `candidateTramites`. | Advertencias para consumo IA. |
| `MiApp.Models` | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalContextReadModel.cs` | Model interno | Mapea filas de contexto historico. | Columnas de `ra_context_history_context_index`. | Modelo interno para service. | Read model relacional. |
| `MiApp.Models` | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentReadModel.cs` | Model interno | Mapea filas de documentos historicos. | Columnas de `ra_context_history_document_index`. | Modelo interno para service. | Read model documental. |
| `MiApp.Models` | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalContextQuery.cs` | Query interna | Normaliza filtros, limites y flags entre service y repository. | Request validado. | Query para repository. | Evita pasar DTO publico a persistencia. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextService.cs` | Service | Valida request, aplica limites, consulta read model y compone respuesta. | Request, `defaultDbAlias`, `usuarioId`, `requestId`. | `AppResponses<RespuestaHistoricalContextResponseDto>`. | Regla funcional de consulta. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextService.cs` | Error catalog/factory | Centraliza codigos funcionales y sanitiza detalles tecnicos. | Codigo, `requestId`, detalle tecnico. | `AppResponses<RespuestaHistoricalContextResponseDto>` error. | Manejo uniforme de errores. |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs` | Repository | Consulta respuestas historicas preparadas usando `IDapperCrudEngine` y `QueryOptions`. | `RespuestaHistoricalContextQuery`, `defaultDbAlias`, `requestId`. | Lista de `RespuestaHistoricalContextReadModel`. | Lectura parametrizada del read model. |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs` | Repository | Consulta documentos historicos preparados asociados a respuestas encontradas. | IDs de respuesta, query, `defaultDbAlias`, `requestId`. | Lista de `RespuestaHistoricalDocumentReadModel`. | Lectura documental segura, sin bytes ni paths. |
| `DocuArchiCore` | `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-287-agente-resp-context-history-contrato/` | Documentacion | Documenta requerimientos, cambios, funciones, contratos, pruebas, observabilidad y riesgos. | Implementacion SCRUM-287. | Documentos tecnicos y diagramas Mermaid. | Evidencia tecnica del cambio. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalContextServiceTests.cs` | Tests | Cubre validaciones, limites por `tramiteDocumento` y respuesta empty. | Service con repository mock. | Tests xUnit. | Pruebas focales de service. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalContextDependencyInjectionTests.cs` | Tests | Verifica registro DI modular. | `ServiceCollection`. | Tests xUnit. | Pruebas focales de composicion. |

## Flujo Tecnico Implementado

```text
Cliente / Tool caller
  -> RespuestaHistoricalContextController
     -> valida claims defaulalias y usuarioid
     -> genera/resuelve requestId
     -> delega en RespuestaHistoricalContextService
        -> valida request y filtros
        -> normaliza limites
        -> consulta contexto historico preparado
        -> consulta documentos historicos preparados
        -> arma contextStatus, warnings, limits y cobertura
        -> retorna AppResponses<RespuestaHistoricalContextResponseDto>
```

## API

### RespuestaHistoricalContextController

Ubicacion:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs
```

Namespace:

```csharp
DocuArchi.Api.Controllers.GestionCorrespondencia.GestionRespuesta.AgentContext
```

Responsabilidad:

- Exponer el endpoint `POST api/GestionCorrespondencia/respuestas/contexto-historico`.
- Exigir autenticacion con `[Authorize]`.
- Validar claims requeridos mediante `IClaimValidationService`.
- Resolver `requestId` desde header `X-Request-Id` o `HttpContext.TraceIdentifier`.
- Delegar la logica funcional a `IRespuestaHistoricalContextService`.
- Retornar siempre `AppResponses<RespuestaHistoricalContextResponseDto>`.

Firma principal:

```csharp
Task<ActionResult<AppResponses<RespuestaHistoricalContextResponseDto>>> GetContext(
    RespuestaHistoricalContextRequestDto request)
```

Parametros:

- `request`: cuerpo JSON con filtros y opciones de consulta.

Claims requeridos:

- `defaulalias`: alias/base de datos de trabajo.
- `usuarioid`: identificador del usuario autenticado.

Retorno:

- `200 OK` cuando la consulta es valida, incluso si no hay resultados.
- `400 BadRequest` cuando faltan claims, filtros o limites validos.

Restricciones cumplidas:

- No contiene SQL.
- No accede a repositorios.
- No ejecuta procesos batch.
- No abre documentos.
- No devuelve bytes, paths fisicos ni URLs temporales.

## DTOs

Ubicacion base:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/
```

### RespuestaHistoricalContextRequestDto

Archivo:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextRequestDto.cs
```

Responsabilidad:

Representar el contrato de entrada para consultar contexto historico.

Propiedades:

- `TramiteDocumento`: clasificador del tipo de tramite. No identifica un caso unico.
- `Radicado`: radicado asociado al caso o respuesta.
- `IdTareaWf`: identificador de tarea workflow.
- `IdRespuestaRadicado`: identificador puntual de respuesta radicada.
- `MaxRespuestas`: limite solicitado de respuestas historicas.
- `MaxDocumentos`: limite solicitado de documentos historicos.
- `IncluirResumen`: indica si se deben incluir resumenes preparados.
- `IncluirFragmentos`: indica si se deben incluir fragmentos preparados.
- `IncluirUrlsTemporales`: existe por compatibilidad conceptual, pero por defecto es `false` y no se usa para devolver URLs.
- `Modo`: modo de consulta, por defecto `contexto`.

Validacion funcional:

- Debe existir al menos uno entre `TramiteDocumento`, `Radicado`, `IdTareaWf` o `IdRespuestaRadicado`.
- `MaxRespuestas` y `MaxDocumentos`, si llegan, deben ser mayores que cero.

### RespuestaHistoricalContextResponseDto

Archivo:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs
```

Responsabilidad:

Representar la respuesta estructurada para consumo por tool-calling.

Propiedades principales:

- `RequestId`: identificador trazable de la consulta.
- `ContextStatus`: estado consolidado del contexto.
- `Clasificacion`: metadata de clasificacion y posible mala clasificacion.
- `Respuestas`: historicos de respuesta encontrados.
- `Documentos`: documentos preparados asociados.
- `DatosFaltantes`: datos requeridos o faltantes.
- `Warnings`: advertencias de uso, limites y seguridad.
- `Limits`: limites solicitados/aplicados.
- `SourceCoverage`: cobertura de fuentes consultadas.

Estados posibles:

- `ready`
- `partial`
- `empty`
- `stale`
- `failed`

### RespuestaHistoricalContextItemDto

Archivo:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextItemDto.cs
```

Responsabilidad:

Representar una respuesta historica individual retornada desde el read model.

Campos relevantes:

- `SourceId`
- `IdRespuestaRadicado`
- `TramiteDocumento`
- `Radicado`
- `IdTareaWf`
- `FechaRespuesta`
- `Destinatario`
- `AreaResponsable`
- `UsuarioResponsable`
- `ContextStatus`
- `QualityScore`
- `CompletenessScore`
- `FreshnessScore`
- `SummaryText`

### RespuestaHistoricalDocumentContextDto

Archivo:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentContextDto.cs
```

Responsabilidad:

Representar evidencia documental preparada, sin exponer contenido sensible ni ubicaciones fisicas.

Campos relevantes:

- `SourceId`: identificador logico de la fuente en la respuesta.
- `StableSourceId`: identificador estable del documento historico.
- `FragmentId`: identificador de fragmento cuando aplique.
- `IdRespuestaRadicado`
- `SourceType`
- `IdDocumento`
- `Gabinete`
- `ExtractionStatus`
- `SummaryText`
- `Fragmentos`
- `PageCount`
- `FragmentCount`

Restricciones:

- No contiene bytes.
- No contiene path fisico.
- No contiene URL temporal.

### RespuestaHistoricalClassificationDto

Archivo:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalClassificationDto.cs
```

Responsabilidad:

Representar señales de clasificacion del contexto historico.

Campos:

- `PosibleMalaClasificacion`
- `ClassificationConfidence`
- `CandidateTramites`

## Models

Ubicacion base:

```text
MiApp.Models/Models/GestionCorrespondencia/AgentContext/
```

### RespuestaHistoricalContextReadModel

Archivo:

```text
MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalContextReadModel.cs
```

Responsabilidad:

Modelo interno para mapear filas de `ra_context_history_context_index`.

Campos principales:

- `Id`
- `IdRespuestaRadicado`
- `TramiteDocumento`
- `Radicado`
- `IdTareaWf`
- `FechaRespuesta`
- `Destinatario`
- `AreaResponsable`
- `UsuarioResponsable`
- `ContextStatus`
- `QualityScore`
- `CompletenessScore`
- `FreshnessScore`
- `ClassificationConfidence`
- `PossibleMisclassification`
- `CandidateTramitesJson`
- `SummaryText`
- `IndexedAt`
- `SourceUpdatedAt`

### RespuestaHistoricalDocumentReadModel

Archivo:

```text
MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentReadModel.cs
```

Responsabilidad:

Modelo interno para mapear filas de `ra_context_history_document_index`.

Campos principales:

- `Id`
- `IdRespuestaRadicado`
- `StableSourceId`
- `SourceType`
- `IdAnexoRespuesta`
- `IdDocumento`
- `Gabinete`
- `ExtractionStatus`
- `SummaryText`
- `FragmentsJson`
- `PageCount`
- `FragmentCount`
- `IndexedAt`

### RespuestaHistoricalContextQuery

Archivo:

```text
MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalContextQuery.cs
```

Responsabilidad:

Modelo interno normalizado usado entre service y repository.

Campos:

- `TramiteDocumento`
- `Radicado`
- `IdTareaWf`
- `IdRespuestaRadicado`
- `MaxRespuestas`
- `MaxDocumentos`
- `IncludeFailedDocuments`

## Services

Ubicacion base:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/
```

### IRespuestaHistoricalContextService

Archivo:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextService.cs
```

Firma:

```csharp
Task<AppResponses<RespuestaHistoricalContextResponseDto>> GetContextAsync(
    RespuestaHistoricalContextRequestDto? request,
    string defaultDbAlias,
    int usuarioId,
    string requestId);
```

Parametros:

- `request`: DTO de entrada recibido por el controller.
- `defaultDbAlias`: alias/base de datos extraido del claim `defaulalias`.
- `usuarioId`: usuario autenticado extraido del claim `usuarioid`.
- `requestId`: identificador de trazabilidad.

Retorno:

- `AppResponses<RespuestaHistoricalContextResponseDto>`.

### RespuestaHistoricalContextService

Archivo:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextService.cs
```

Responsabilidad:

- Validar request nulo.
- Validar `defaultDbAlias`.
- Validar presencia de filtros.
- Validar limites positivos.
- Normalizar limites internos.
- Tratar `TramiteDocumento` como clasificador.
- Consultar respuestas historicas preparadas.
- Consultar documentos historicos preparados.
- Calcular `contextStatus`.
- Construir warnings y cobertura de fuentes.
- Retornar respuesta segura para tool-calling.

Topes internos:

- `DefaultMaxRespuestas`: 10.
- `DefaultMaxDocumentos`: 20.
- `MaxRespuestas`: 25.
- `MaxDocumentos`: 50.
- Si solo llega `tramiteDocumento`:
  - `TramiteOnlyMaxRespuestas`: 5.
  - `TramiteOnlyMaxDocumentos`: 10.

Reglas de estado:

- `empty`: no hay filas de contexto.
- `failed`: alguna fila de contexto viene con estado `failed`.
- `stale`: alguna fila de contexto viene con estado `stale`.
- `partial`: hay documentos pendientes, `pending_ocr` o `unsupported`.
- `ready`: existe contexto listo sin pendientes relevantes.

### RespuestaHistoricalContextErrorCatalog

Archivo:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextService.cs
```

Responsabilidad:

Centralizar codigos funcionales del componente.

Codigos:

- `CTX_HIST_INVALID_REQUEST`
- `CTX_HIST_DEFAULT_ALIAS_REQUIRED`
- `CTX_HIST_FILTER_REQUIRED`
- `CTX_HIST_INVALID_LIMIT`
- `CTX_HIST_REPOSITORY_FAILED`
- `CTX_HIST_UNEXPECTED`

### RespuestaHistoricalContextErrorResponseFactory

Archivo:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextService.cs
```

Responsabilidad:

Construir errores `AppResponses<RespuestaHistoricalContextResponseDto>` con:

- `requestId`.
- codigo funcional.
- mensaje tecnico sanitizado.
- `UserMessage`.
- `meta.Status`.

Tambien evita exponer detalles sensibles como SQL, tokens, passwords o connection strings.

## Repository

Ubicacion base:

```text
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/
```

### IRespuestaHistoricalContextReadRepository

Archivo:

```text
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs
```

Firmas:

```csharp
Task<AppResponses<List<RespuestaHistoricalContextReadModel>>> SearchContextAsync(
    RespuestaHistoricalContextQuery query,
    string defaultDbAlias,
    string requestId);
```

```csharp
Task<AppResponses<List<RespuestaHistoricalDocumentReadModel>>> SearchDocumentsAsync(
    IReadOnlyCollection<long> idRespuestaRadicado,
    RespuestaHistoricalContextQuery query,
    string defaultDbAlias,
    string requestId);
```

### SearchContextAsync

Responsabilidad:

Consultar `ra_context_history_context_index` usando `IDapperCrudEngine.GetAllAsync<T>` y `QueryOptions`.

Parametros:

- `query`: filtros normalizados y limites.
- `defaultDbAlias`: alias de base de datos.
- `requestId`: trazabilidad.

Columnas mapeadas:

- `id`
- `id_respuesta_radicado`
- `tramite_documento`
- `radicado`
- `id_tarea_wf`
- `fecha_respuesta`
- `destinatario`
- `area_responsable`
- `usuario_responsable`
- `context_status`
- `quality_score`
- `completeness_score`
- `freshness_score`
- `classification_confidence`
- `possible_misclassification`
- `candidate_tramites_json`
- `summary_text`
- `indexed_at`
- `source_updated_at`

Orden:

- `fecha_respuesta DESC`
- `id_respuesta_radicado DESC`

### SearchDocumentsAsync

Responsabilidad:

Consultar `ra_context_history_document_index` para las respuestas historicas encontradas.

Parametros:

- `idRespuestaRadicado`: IDs encontrados en la consulta de contexto.
- `query`: limites y flags normalizados.
- `defaultDbAlias`: alias de base de datos.
- `requestId`: trazabilidad.

Reglas:

- Si no hay IDs, retorna `success=true` con lista vacia.
- Excluye documentos con `extraction_status = failed` salvo que `IncludeFailedDocuments` sea `true`.
- Aplica `MaxDocumentos` como `Limit`.

Columnas mapeadas:

- `id`
- `id_respuesta_radicado`
- `stable_source_id`
- `source_type`
- `id_anexo_respuesta`
- `id_documento`
- `gabinete`
- `extraction_status`
- `summary_text`
- `fragments_json`
- `page_count`
- `fragment_count`
- `indexed_at`

## Dependency Injection

### RespuestaHistoricalContextServiceCollectionExtensions

Ubicacion:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs
```

Funcion:

```csharp
IServiceCollection AddRespuestaHistoricalContext(
    IServiceCollection services,
    IConfiguration configuration)
```

Responsabilidad:

Registrar las dependencias del modulo:

```csharp
services.AddScoped<IRespuestaHistoricalContextService, RespuestaHistoricalContextService>();
services.AddScoped<IRespuestaHistoricalContextReadRepository, RespuestaHistoricalContextReadRepository>();
```

### Program.cs

Ubicacion:

```text
DocuArchi.Api/Program.cs
```

Cambio:

```csharp
builder.Services.AddRespuestaHistoricalContext(builder.Configuration);
```

Motivo:

Mantener la composicion por extension modular y evitar registrar detalles internos del componente directamente en `Program.cs`.

## Seguridad Y Fronteras

La solucion mantiene estas fronteras:

- Controller: claims, HTTP y delegacion.
- Service: reglas funcionales, limites y composicion de respuesta.
- Repository: acceso al read model.
- DTOs: contrato publico.
- Models: modelos internos de lectura.
- DI: composicion modular.

No se introducen dependencias externas nuevas.

No se introducen endpoints administrativos.

No se implementa lectura directa de documentos fisicos.

## Impacto En Repos

### DocuArchi.Api

- Nuevo controller.
- Nueva extension DI.
- Registro modular en `Program.cs`.

### MiApp.DTOs

- Nuevos DTOs de request/response para tool-calling.

### MiApp.Models

- Nuevos modelos internos del read model.

### MiApp.Services

- Nuevo service de consulta y catalogo/factory de errores.

### MiApp.Repository

- Nuevo repository de lectura parametrizada sobre tablas de contexto historico.

### DocuArchiCore

- Documentacion tecnica.
- OpenSpec.
- Pruebas focales.

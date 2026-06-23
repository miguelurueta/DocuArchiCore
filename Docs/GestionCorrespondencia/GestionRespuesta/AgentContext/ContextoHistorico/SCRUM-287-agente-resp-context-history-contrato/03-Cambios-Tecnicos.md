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
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/IRespuestaHistoricalContextService.cs` | Interface | Define contrato funcional de consulta. | Request, `defaultDbAlias`, `usuarioId`, `requestId`. | `AppResponses<RespuestaHistoricalContextResponseDto>`. | Contrato del caso de uso consulta. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs` | Service | Valida request, aplica limites, consulta read model y compone respuesta. | Request validado y dependencias de repository. | `AppResponses<RespuestaHistoricalContextResponseDto>`. | Regla funcional de consulta. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorCatalog.cs` | Error catalog | Centraliza codigos funcionales. | Codigo funcional. | Descriptor de error. | Catalogo uniforme de errores. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorResponseFactory.cs` | Error factory | Sanitiza detalles tecnicos y construye respuesta funcional de error. | Codigo, `requestId`, detalle tecnico. | `AppResponses<RespuestaHistoricalContextResponseDto>` error. | Manejo uniforme de errores. |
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
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/IRespuestaHistoricalContextService.cs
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
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs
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
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorCatalog.cs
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
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorResponseFactory.cs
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

## Actualizacion SCRUM-295 - Eliminacion De Compatibilidad Core

### Resumen Ejecutivo

SCRUM-295 retira la compatibilidad temporal creada durante SCRUM-287 para sostener namespaces antiguos mientras se completaban merges multi-repo. El cambio deja como unica superficie valida las rutas canonicas `Core` para contratos base de `GestionRespuesta` y mantiene `AgentContext/ContextoHistorico` para el dominio propio del agente historico.

La implementacion no cambia contratos HTTP, SQL, tablas, columnas ni comportamiento funcional. Es una limpieza arquitectonica de wrappers, namespaces obsoletos y clases duplicadas de transicion.

### Problema Arquitectonico Resuelto

Los archivos `CoreCompatibility.cs` y `*.Compatibility.cs` permitian compilar consumidores antiguos, pero mantenian deuda tecnica: tipos duplicados, interfaces delegadas, atributos `[Obsolete]` y riesgo de que nuevos consumidores importaran namespaces no canonicos. SCRUM-295 elimina esa capa temporal y obliga a que el codigo activo use los namespaces finales.

### Alcance Exacto Por Repo

| Repo | Archivo | Tipo de cambio | Namespace anterior | Namespace final | Consumidores actualizados | Validacion |
|---|---|---|---|---|---|---|
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/DocumentoAdjuntoRespuestaRadicadoDto.Compatibility.cs` | Eliminado | `MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta` | `MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core` | API, services, repositories y tests ya usan `Core` | `dotnet build MiApp.DTOs.csproj` PASS |
| `MiApp.Models` | `Models/GestionCorrespondencia/CoreCompatibility.cs` | Eliminado | `MiApp.Models.Models.GestionCorrespondencia` | `MiApp.Models.Models.GestionCorrespondencia.Core` | API, services, repositories y tests ya usan `Core` | `dotnet build MiApp.Models.csproj` PASS |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs` | Eliminado | `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta` | `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core` | DI, services, storage transaction y tests usan `Core` | `dotnet build MiApp.Repository.csproj` PASS |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs` | Eliminado | `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta` | `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core` | Controllers, editor service, DI y tests usan `Core` | `dotnet build MiApp.Services.csproj` PASS |
| `DocuArchi.Api` | `Program.cs` y controllers de `GestionRespuesta` | Verificado | Usings antiguos de services/repositories | Usings `GestionRespuesta.Core` | Registros DI resuelven interfaces finales | `dotnet build DocuArchi.Api.csproj` PASS |
| `DocuArchiCore` | `Docs/.../03-Cambios-Tecnicos.md` y `06-Documento-Tecnico-Frontend.md` | Actualizado | Documentacion sin evidencia de retiro | Documentacion con evidencia SCRUM-295 | Arquitectura, QA y frontend | Revision documental |

### Archivos Eliminados

| Repo | Archivo eliminado | Motivo |
|---|---|---|
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/DocumentoAdjuntoRespuestaRadicadoDto.Compatibility.cs` | Duplicaba el DTO final y mantenia namespace anterior. |
| `MiApp.Models` | `Models/GestionCorrespondencia/CoreCompatibility.cs` | Reexportaba/duplicaba modelos base desde namespace raiz. |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs` | Mantenia interfaces y clases delegadas hacia repositories finales. |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs` | Mantenia interfaces y services duplicados en namespace antiguo. |

### Namespaces Finales

| Tipo | Namespace final |
|---|---|
| `DocumentoAdjuntoRespuestaRadicadoDto` | `MiApp.DTOs.DTOs.GestionCorrespondencia.GestionRespuesta.Core` |
| `RaRespuestaRadicado` | `MiApp.Models.Models.GestionCorrespondencia.Core` |
| `RaAnexoRespuesta` | `MiApp.Models.Models.GestionCorrespondencia.Core` |
| `ISolicitaEstructuraRespuestaIdTareaRepository` | `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core` |
| `SolicitaEstructuraRespuestaIdTareaRepository` | `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core` |
| `ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository` | `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core` |
| `SolicitaDocumentosAdjuntosRespuestaRadicadoRepository` | `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core` |
| `IRespuestaRadicadoAnexoWriteRepository` | `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core` |
| `RespuestaRadicadoAnexoWriteRepository` | `MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core` |
| `IServiceSolicitaEstructuraRespuesta` | `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core` |
| `ServiceSolicitaEstructuraRespuesta` | `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core` |
| `IServiceSolicitaDocumentosAdjuntosRespuestaRadicado` | `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core` |
| `ServiceSolicitaDocumentosAdjuntosRespuestaRadicado` | `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core` |

### Impacto En DI, API, Services Y Repository

| Area | Impacto |
|---|---|
| API | No cambia rutas, verbos, parametros, auth ni formato JSON. Controllers ya consumen services finales bajo `GestionRespuesta.Core`. |
| DI | Los registros de `Program.cs` resuelven interfaces/clases finales importadas desde `Core`. No quedan registros hacia wrappers antiguos. |
| Services | Se retiran interfaces/clases duplicadas. Los consumidores deben importar `MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core`. |
| Repository | Se retiran interfaces/clases delegadas. La implementacion final permanece en `GestionRespuesta.Core` usando `IDapperCrudEngine` y `QueryOptions` donde corresponde. |
| DTOs | Se retira el DTO duplicado de namespace raiz. El contrato valido vive en `GestionRespuesta.Core`. |
| Models | Se retiran modelos duplicados/reexportados de namespace raiz. Los modelos base validos viven en `GestionCorrespondencia.Core`. |

### Evidencia De Busqueda

Comandos ejecutados contra codigo activo:

```powershell
rg -n "CoreCompatibility|\.Compatibility|Compatibility\.cs" D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests
rg -n "using MiApp\.DTOs\.DTOs\.GestionCorrespondencia\.GestionRespuesta;|using MiApp\.Models\.Models\.GestionCorrespondencia;|using MiApp\.Repository\.Repositorio\.GestionCorrespondencia\.GestionRespuesta;|using MiApp\.Services\.Service\.GestionCorrespondencia\.GestionRespuesta;" D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests --glob "*.cs"
Get-ChildItem -Path D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs,D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models,D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository,D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services,D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api -Recurse -Include *CoreCompatibility.cs,*.Compatibility.cs -File
```

Resultado: sin coincidencias en codigo activo de los repos principales despues de eliminar los wrappers.

### Validaciones Ejecutadas

| Comando | Resultado |
|---|---|
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\MiApp.DTOs.csproj` | PASS con warnings preexistentes |
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\MiApp.Models.csproj` | PASS con warnings preexistentes |
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\MiApp.Repository.csproj` | PASS |
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj` | PASS |
| `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj` | PASS con warnings preexistentes |

Nota: una ejecucion paralela inicial produjo `CS2012` por lock de `MiApp.Repository.dll`. Se ejecuto `dotnet build-server shutdown` y se repitieron builds secuenciales de Repository y Services con resultado PASS.

### Validacion GitHub Actions Multi-Repo

| Orden | Repo | PR | Resultado | Observacion |
|---|---|---|---|---|
| 1 | `MiApp.Services` | https://github.com/miguelurueta/MiApp.Services/pull/190 | PASS y merged | Se elimino `Service/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs`. |
| 2 | `MiApp.Repository` | https://github.com/miguelurueta/MiApp.Repository/pull/109 | PASS y merged | Se re-ejecuto despues de actualizar `main` de Services; se elimino `Repositorio/GestionCorrespondencia/GestionRespuesta/CoreCompatibility.cs`. |
| 3 | `MiApp.DTOs` | https://github.com/miguelurueta/MiApp.DTOs/pull/99 | PASS y merged | Se re-ejecuto despues de actualizar `main` de Repository; se elimino `DocumentoAdjuntoRespuestaRadicadoDto.Compatibility.cs`. |
| 4 | `MiApp.Models` | https://github.com/miguelurueta/MiApp.Models/pull/81 | PASS y merged | Se re-ejecuto despues de actualizar `main` de Repository; se elimino `Models/GestionCorrespondencia/CoreCompatibility.cs`. |

No se modifico `multirepo-backend-build.yml`, no se creo PR de puente, no se agregaron wrappers nuevos y no se uso force merge, admin bypass ni omision de validaciones.

### Riesgos Residuales

- No hay cambio funcional esperado en endpoints ni contratos JSON.
- El riesgo principal es que algun consumidor externo compile contra los namespaces antiguos; queda mitigado al fallar compilacion y obligar migracion al namespace final.
- Las carpetas locales historicas `DocuArchi.Api.scrum205-local` y `DocuArchi.Api.scrum250-anexo` pueden contener referencias antiguas, pero no forman parte de los repos activos compilados en esta validacion.

### Pruebas Focales

| Comando | Resultado | Observacion |
|---|---|---|
| `dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore` | BLOCKED | El proyecto no compila por `EmailContractsTests.cs(7,27): CS0234`, falta `MiApp.Models.Models.Email`. El bloqueo no corresponde a SCRUM-295 ni a los namespaces `GestionRespuesta.Core`. |

### E2E

No se ejecuto E2E HTTP local porque SCRUM-295 no modifica rutas, contratos JSON, controllers ni comportamiento de endpoints; la validacion de compilacion de `DocuArchi.Api` confirma que DI y tipos finales resuelven. Riesgo residual: un consumidor externo compilado contra namespaces antiguos debera migrar a `Core`.

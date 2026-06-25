# Cambios Tecnicos

## Tabla General De Cambios

> Actualizacion SCRUM-298: el extractor documental historico fue extendido para soportar `.docx`, `.xlsx` y `.doc` legacy mediante servicios Office en `MiApp.Services/.../DocumentExtraction/Office`. La API administrativa y los contratos de `extraer-documentos` no cambian; los nuevos estados/codigos se documentan en `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-298-agente-resp-context-history-extraccion-office/`.

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext` | `RespuestaHistoricalContextIndexacionController` | Expone endpoints administrativos de estado, extraccion y reintento | JWT, query/body DTO | `AppResponses<T>` | API, claims, permisos |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection` | `RespuestaHistoricalContextServiceCollectionExtensions` | Registra servicios del modulo | `IServiceCollection`, `IConfiguration` | DI modular | Composicion |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion` | DTOs de indexacion/extraccion | Contratos HTTP | JSON request/query | DTO response | Contratos |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction` | `IRespuestaHistoricalDocumentExtractionAdminService` | Orquesta extraccion administrativa | filtros, limites, alias, usuario | conteos sanitizados | Servicio |
| `MiApp.Services` | `.../DocumentExtraction` | `IRespuestaHistoricalDocumentExtractionService` | Extrae texto, evalua calidad y persiste fragmentos | `stableSourceIds`, opciones | resultados por documento | Extraccion |
| `MiApp.Services` | `.../Indexacion` | `RespuestaHistoricalContextIndexacionAdminService` | Estado y retry documental | filtros/rango/scope | estado/retry | Operacion |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico` | `IRespuestaHistoricalContextPersistenceRepository` | Busca documentos y cuenta fragmentos | `QueryOptions`, filtros | modelos persistencia | DB |
| `MiApp.Models` | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico` | Modelos de extraccion | Estados y modelos internos | datos persistencia | constantes/modelos | Dominio |
| `DocuArchiCore` | `Tools/e2e-agent/test` | E2E live | Valida full pipeline con API y BD reales | variables entorno | pass/fail | Pruebas |
| `DocuArchiCore` | `Docs/.../SCRUM-297...` | Documentacion tecnica | Evidencia, contratos, funciones, diagramas | OpenSpec/SKILL | markdown | Documentacion |

## API

Archivo:

```text
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs
```

Cambios:

- Inyecta `IRespuestaHistoricalDocumentExtractionAdminService`.
- Agrega `POST extraer-documentos`.
- Mantiene `[Authorize]` y permiso `gcor.ctxhist.index.operar`.
- Extiende `GET estado` con filtros opcionales por query string.

## DTOs

Archivo:

```text
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion/RespuestaHistoricalIndexacionDtos.cs
```

DTOs agregados o extendidos:

- `RespuestaHistoricalDocumentExtractionRunRequestDto`
- `RespuestaHistoricalDocumentExtractionRunResponseDto`
- `RespuestaHistoricalDocumentExtractionRunItemDto`
- `RespuestaHistoricalIndexacionStatusRequestDto`
- `RespuestaHistoricalIndexacionDocumentStatusDto`
- `RespuestaHistoricalRetryFailedRequestDto.Scope`
- `RespuestaHistoricalRetryFailedRequestDto.StableSourceIds`
- `RespuestaHistoricalRetryFailedRequestDto.DesdeIdRespuestaRadicado`
- `RespuestaHistoricalRetryFailedRequestDto.HastaIdRespuestaRadicado`

## Servicios

Archivo nuevo:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionAdminService.cs
```

Responsabilidades:

- Validar alias, usuario, seleccion, limites y `force/reason`.
- Seleccionar documentos por `idRespuestaRadicado`, rango o `stableSourceIds`.
- Filtrar por estados.
- Limitar ejecucion sincronica a `maxDocumentos <= 20` y `batchSize <= 20`.
- Deduplicar dentro del lote por `gabinete + id_documento`.
- Delegar la extraccion real a `IRespuestaHistoricalDocumentExtractionService`.
- Retornar conteos sanitizados sin texto documental, rutas, bytes ni URLs.

Archivo extendido:

```text
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion/RespuestaHistoricalContextIndexacionAdminService.cs
```

Cambios:

- `GetStatusAsync` acepta filtros documentales y agrega conteos por estado.
- `RetryFailedAsync` soporta `scope=document_extraction`.

## Repositorio

Archivo:

```text
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextPersistenceRepository.cs
```

Metodos agregados:

- `SearchByRangeAsync`
- `SearchByStableSourceIdsAsync`

Regla tecnica:

- Los filtros por columna usan `QueryOptions.Filters`.
- Los rangos usan `RawConditions` con valores numericos ya validados para evitar columnas artificiales.

## Modelos

Archivo:

```text
MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentExtractionModels.cs
```

Estado agregado:

```text
skipped_duplicate
```

Uso:

- Marca duplicados fisicos dentro del lote cuando otro `stableSourceId` ya cubre el mismo `gabinete + id_documento`.

## DI

Archivo:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs
```

Registros agregados:

- `IRespuestaHistoricalDocumentExtractionAdminService`
- `IRespuestaHistoricalDocumentExtractionService`

Lifetime:

- Registros `Scoped`, alineados con servicios/repositorios del modulo y acceso a request context.

## Fuera De Alcance Tecnico

- OCR real.
- Motor Office/LibreOffice.
- Worker asincrono nuevo.
- Embeddings o busqueda vectorial.
- Cambios de UI.

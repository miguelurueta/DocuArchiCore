# Funciones

## Resumen De Piezas

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext` | `RespuestaHistoricalContextIndexacionController` | Frontera HTTP administrativa | JWT, query/body | `AppResponses<T>` | API, claims, permisos |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | `RespuestaHistoricalContextServiceCollectionExtensions` | Composicion DI modular | `IServiceCollection` | servicios registrados | DI |
| MiApp.DTOs | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion` | DTOs de indexacion | Contratos request/response | JSON HTTP | AppResponses data | Contrato |
| MiApp.Services | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction` | `IRespuestaHistoricalDocumentExtractionAdminService` | Orquestacion operativa | request validado, alias, usuario | resumen extraccion | Servicio |
| MiApp.Services | `.../DocumentExtraction` | `IRespuestaHistoricalDocumentExtractionService` | Extraccion real | `stableSourceIds`, opciones | resultados por documento | Servicio |
| MiApp.Services | `.../Indexacion` | `RespuestaHistoricalContextIndexacionAdminService` | Estado/retry indexacion | filtros, scope | estado/retry | Servicio |
| MiApp.Repository | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico` | `IRespuestaHistoricalContextPersistenceRepository` | Busqueda y persistencia | filtros `QueryOptions` | modelos persistencia | DB |
| MiApp.Models | `Models/GestionCorrespondencia/AgentContext/ContextoHistorico` | `RespuestaHistoricalDocumentExtractionModels` | Estados y modelos internos | datos extraccion | constantes/modelos | Dominio |
| DocuArchiCore | `Tools/e2e-agent/test` | E2E live | Validacion full pipeline | variables entorno | pass/fail | Pruebas |

## Controller: ExtraerDocumentos

Nombre: `ExtraerDocumentos`

Ruta: `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs`

Repo: `DocuArchi.Api`

Clase: `RespuestaHistoricalContextIndexacionController`

Firma:

```csharp
public async Task<ActionResult<AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>>> ExtraerDocumentos(
    [FromBody] RespuestaHistoricalDocumentExtractionRunRequestDto request)
```

Responsabilidad:

- Validar contexto autenticado.
- Validar permiso tecnico `gcor.ctxhist.index.operar`.
- Delegar al servicio administrativo de extraccion.
- Retornar `AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>`.

Parametros:

| Parametro | Tipo | Descripcion |
|---|---|---|
| `request` | `RespuestaHistoricalDocumentExtractionRunRequestDto` | Seleccion, limites, estados, `dryRun`, `force` y `reason`. |

Retorno:

- `200 OK` con `success=true` cuando la operacion termina.
- `400 BadRequest` para validaciones.
- `403 Forbidden` si falta permiso tecnico.
- `500` para errores no controlados sanitizados.

Errores/excepciones:

- Faltan claims.
- Falta permiso.
- Request sin seleccion.
- Limites invalidos.
- `force=true` sin `reason`.

Observabilidad:

- Log con `endpoint=extraer-documentos`, `requestId`, `operationId`, `usuarioId`, `alias`, conteos y `success`.

Pruebas que la cubren:

- E2E live `scrum293ContextHistoryFullPipeline.live.e2e.test.js`.
- Tests focales `RespuestaHistoricalDocumentExtractionServiceTests`.

## Controller: Estado

Nombre: `Estado`

Ruta: `RespuestaHistoricalContextIndexacionController.cs`

Responsabilidad:

- Consultar estado operativo sin mutar datos.
- Aceptar filtros por respuesta, rango, estados, `stableSourceIds` y limite.
- Retornar conteos documentales y fragmentos persistidos.

Entradas:

| Query | Tipo | Uso |
|---|---|---|
| `idRespuestaRadicado` | long? | Filtra una respuesta. |
| `desdeIdRespuestaRadicado` | long? | Inicio de rango. |
| `hastaIdRespuestaRadicado` | long? | Fin de rango. |
| `stableSourceIds` | string? | Fuentes explicitas. |
| `estados` | string? | Estados de extraccion. |
| `maxDocumentos` | int? | Limite de muestra documental. |

Retorno:

- `AppResponses<RespuestaHistoricalIndexacionStatusResponseDto>`.

Datos prohibidos:

- Texto documental.
- Paths fisicos.
- Bytes.
- URLs temporales.

## Controller: ReintentarFallidos

Nombre: `ReintentarFallidos`

Responsabilidad:

- Reintentar fallidos de indexacion o extraccion.
- Cuando `scope=document_extraction`, delegar a la logica de extraccion documental.

Entrada principal:

```json
{
  "scope": "document_extraction",
  "desdeIdRespuestaRadicado": 573,
  "hastaIdRespuestaRadicado": 573,
  "maxRegistros": 1,
  "force": false,
  "reason": "SCRUM-297 reintento documental"
}
```

Retorno:

- `AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>`.

## Service: RunAsync

Nombre: `RunAsync`

Ruta: `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionAdminService.cs`

Repo: `MiApp.Services`

Responsabilidad:

- Validar request operativo.
- Resolver documentos por respuesta, rango o `stableSourceIds`.
- Filtrar por estados.
- Aplicar limites sincronicos.
- Deduplicar por `gabinete + id_documento`.
- Construir opciones del extractor.
- Consolidar conteos.

Parametros:

| Parametro | Tipo | Descripcion |
|---|---|---|
| `request` | `RespuestaHistoricalDocumentExtractionRunRequestDto` | Contrato operativo. |
| `defaultDbAlias` | string | Alias de base de datos de trabajo. |
| `usuarioId` | long/int | Usuario autenticado. |
| `requestId` | string | Correlacion HTTP. |

Retorno:

- `RespuestaHistoricalDocumentExtractionRunResponseDto`.

Validaciones:

- Seleccion obligatoria.
- Rango valido.
- Estados permitidos.
- `maxDocumentos <= 20`.
- `batchSize <= 20`.
- `force=true` requiere `reason`.

Dependencias:

- `IRespuestaHistoricalContextPersistenceRepository`.
- `IRespuestaHistoricalDocumentExtractionService`.
- Logger.

## Service: RunBatchAsync

Nombre: `RunBatchAsync`

Ruta: `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/IRespuestaHistoricalDocumentExtractionService.cs`

Responsabilidad:

- Procesar cada documento seleccionado.
- Resolver ubicacion documental.
- Validar extension y tamano.
- Extraer texto cuando el formato lo permite.
- Evaluar calidad textual.
- Fragmentar y persistir fragmentos.
- Actualizar estado terminal.

Estados de salida:

| Estado | Uso |
|---|---|
| `ready` | Texto util fragmentado. |
| `pending_ocr` | Requiere OCR o texto no usable. |
| `unsupported` | Extension no soportada. |
| `failed` | Error recuperable/infraestructura. |
| `skipped` | Omitido por regla operacional. |
| `skipped_duplicate` | Duplicado fisico del lote. |

## Repository: SearchByRangeAsync

Nombre: `SearchByRangeAsync`

Ruta: `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextPersistenceRepository.cs`

Responsabilidad:

- Buscar documentos en `ra_context_history_document_index` por rango de respuesta.
- Aplicar filtros de estado y limites.

Tabla:

- `ra_context_history_document_index`.

Filtros relevantes:

- `id_respuesta_radicado`.
- `extraction_status`.
- `stable_source_id`.

Mecanismo:

- `DapperCrudEngine`.
- `QueryOptions`.
- Condiciones parametrizadas o valores numericos previamente validados.

## Repository: SearchByStableSourceIdsAsync

Responsabilidad:

- Buscar documentos explicitos por lista de `stable_source_id`.

Tabla:

- `ra_context_history_document_index`.

Retorno:

- Lista de modelos de indice documental con estado, fuente, gabinete, documento y metadatos.

## E2E: scrum293ContextHistoryIndexacion.live.e2e.test.js

Responsabilidad:

- Ejecutar flujo real contra API y BD.
- Validar JWT real con `perm=gcor.ctxhist.index.operar`.
- Ejecutar fases de estado, backfill, reindex, reconciliacion, extraccion y reintentos.
- Fallar si quedan documentos seleccionados en `pending`.
- Fallar si hay documentos `ready` sin fragmentos persistidos.

Variables relevantes:

| Variable | Uso |
|---|---|
| `RUN_SCRUM293_LIVE_E2E` | Habilita prueba mutante real. |
| `E2E_DEFAULT_ALIAS` | Alias DB, ejemplo `DA`. |
| `SCRUM293_FROM_ID` | Inicio del rango. |
| `SCRUM293_TO_ID` | Fin del rango. |
| `SCRUM293_REINDEX_ID` | Respuesta para reindexacion puntual. |
| `SCRUM293_DOC_EXTRACTION_ID` | Respuesta para extraccion documental. |
| `SCRUM293_REQUIRED_PERMISSION` | Permiso esperado en JWT real. |
| `SCRUM293_EXPECT_PENDING_OCR` | Permite casos sin pendientes OCR, ejemplo `573`. |

Nota de compatibilidad:

- La prueba live ya no fabrica ni firma permisos locales. El JWT debe salir del login real con el claim requerido.

# Funciones, parametros, retorno y errores

| Funcion | Ruta | Objetivo | Parametros | Retorno | Errores/observabilidad |
|---|---|---|---|---|---|
| `Get` | `DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs` | Validar claims y seleccionar V1/V2 | request query; `defaulalias`, `usuarioid`, `defaulaliaswf` | HTTP `AppResponses` | 400/500 catalogado; requestId |
| `SolicitaListaTipologiasDocumentalesV2Async` | `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs` | Resolver contexto, política, lista y consolidación | request, alias, requestId, usuarioId, alias WF | `AppResponses<TipologiasDocumentalesResponseDto>` | factory sanitizada; durationMs, fuente, cantidades |
| `SolicitaDetallePorTramiteAsync` | `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs` | Leer ID, descripción y banderas | idTipoTramite, esEntrante, alias, requestId | `List<TipologiaDocumentalDto>` | propaga fallo técnico al service; registra conteo |
| `SolicitaPoliticaGlobalAsync` | misma ruta | Leer `OBLIGA_LISTA_CHEQUEO` | idTipoTramite, esEntrante, alias, requestId | `bool` | ausencia=false; registra política sin SQL |
| `ResolveErrorStatus` | controller | Mapear error funcional a HTTP | mensaje sanitizado con code | 400 o 500 | sin datos sensibles |

Dependencias: `IContextoTipologiaResolverService`, `ISolicitaListaTipologiasDocumentalesRepository`, `IDapperCrudEngine`, `ILogger`. Todas las funciones de service/repository están en interfaces para pruebas.

## Firmas y responsabilidad detalladas

### Get

Firma: `Task<IActionResult> Get(SolicitaListaTipologiasDocumentalesRequest? request)`. Responsabilidad: boundary HTTP; normaliza request, valida claims, selecciona V1/V2 y traduce el resultado a 200/400/500. No contiene SQL ni reglas de negocio.

### SolicitaListaTipologiasDocumentalesV2Async

Firma: `Task<AppResponses<TipologiasDocumentalesResponseDto>> SolicitaListaTipologiasDocumentalesV2Async(SolicitaListaTipologiasDocumentalesRequest request, string defaultDbAlias, string requestId, int? usuarioId = null, string? defaultWorkflowDbAlias = null)`. Responsabilidad: caso de uso V2, resolución, coordinación de consultas, deduplicación y respuesta.

### SolicitaDetallePorTramiteAsync

Firma: `Task<List<TipologiaDocumentalDto>> SolicitaDetallePorTramiteAsync(long idTipoTramite, bool esEntrante, string defaultDbAlias, string requestId)`. Responsabilidad: proyectar ID canónico, descripción, obligatorio y único mediante QueryOptions.

### SolicitaPoliticaGlobalAsync

Firma: `Task<bool> SolicitaPoliticaGlobalAsync(long idTipoTramite, bool esEntrante, string defaultDbAlias, string requestId)`. Responsabilidad: consultar la política por dirección; ausencia, null o valor distinto de 1 retorna false.

### ResolveErrorStatus

Firma: `int ResolveErrorStatus(string? message)`. Responsabilidad: convertir códigos ya sanitizados de infraestructura a 500 y validaciones a 400.

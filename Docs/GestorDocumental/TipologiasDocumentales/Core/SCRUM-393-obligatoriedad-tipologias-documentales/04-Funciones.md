# Funciones, parametros, retorno y errores

| Funcion | Ruta | Objetivo | Parametros | Retorno | Errores/observabilidad |
|---|---|---|---|---|---|
| `Get` | `DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs` | Validar claims y seleccionar V1/V2 | request query; `defaulalias`, `usuarioid`, `defaulaliaswf` | HTTP `AppResponses` | 400/500 catalogado; requestId |
| `SolicitaListaTipologiasDocumentalesV2Async` | `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs` | Resolver contexto, política, lista y consolidación | request, alias, requestId, usuarioId, alias WF | `AppResponses<TipologiasDocumentalesResponseDto>` | factory sanitizada; durationMs, fuente, cantidades |
| `SolicitaDetallePorTramiteAsync` | `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs` | Leer ID, descripción y banderas | idTipoTramite, esEntrante, alias, requestId | `List<TipologiaDocumentalDto>` | propaga fallo técnico al service; registra conteo |
| `SolicitaPoliticaGlobalAsync` | misma ruta | Leer `OBLIGA_LISTA_CHEQUEO` | idTipoTramite, esEntrante, alias, requestId | `bool` | ausencia=false; registra política sin SQL |
| `ResolveErrorStatus` | controller | Mapear error funcional a HTTP | mensaje sanitizado con code | 400 o 500 | sin datos sensibles |

Dependencias: `IContextoTipologiaResolverService`, `ISolicitaListaTipologiasDocumentalesRepository`, `IDapperCrudEngine`, `ILogger`. Todas las funciones de service/repository están en interfaces para pruebas.

# Contratos API

## Estado

SCRUM-291 no crea ni modifica endpoints HTTP. El alcance es un servicio interno de extraccion documental para worker/indexacion.

## Contrato Interno

| Elemento | Valor |
|---|---|
| Interface | `IRespuestaHistoricalDocumentExtractionService` |
| Metodo | `RunBatchAsync(RespuestaHistoricalDocumentExtractionOptions options)` |
| Retorno | `AppResponses<RespuestaHistoricalDocumentExtractionBatchResult>` |
| Ubicacion | `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/` |

## Consideraciones Para API Futura

Si se habilita una API administrativa en otra tarea:

- Debe estar en `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/`.
- Debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI.
- No debe acceder a SQL ni repositorios directamente.
- Debe delegar en `IRespuestaHistoricalDocumentExtractionService`.
- No debe devolver bytes, path fisico, URL temporal ni texto completo.
- Debe exponer `requestId`, `Code` y `UserMessage` en errores funcionales.


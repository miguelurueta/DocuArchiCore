# Funciones

## RespuestaHistoricalContextController.GetContext

- Ruta: `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs`
- Metodo: `POST api/GestionCorrespondencia/respuestas/contexto-historico`
- Responsabilidad: validar claims `defaulalias` y `usuarioid`, delegar consulta al service y retornar `AppResponses<RespuestaHistoricalContextResponseDto>`.

## RespuestaHistoricalContextService.GetContextAsync

- Ruta: `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs`
- Responsabilidad: validar request, normalizar limites, consultar read model, calcular `contextStatus`, warnings y cobertura.
- Retorno: `AppResponses<RespuestaHistoricalContextResponseDto>`.

## RespuestaHistoricalContextReadRepository.SearchContextAsync

- Ruta: `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs`
- Responsabilidad: consultar `ra_context_history_context_index` con `QueryOptions`.

## RespuestaHistoricalContextReadRepository.SearchDocumentsAsync

- Ruta: `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs`
- Responsabilidad: consultar `ra_context_history_document_index` por respuestas encontradas.

## AddRespuestaHistoricalContext

- Ruta: `DocuArchi.Api/Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs`
- Responsabilidad: registrar service y repository del modulo.

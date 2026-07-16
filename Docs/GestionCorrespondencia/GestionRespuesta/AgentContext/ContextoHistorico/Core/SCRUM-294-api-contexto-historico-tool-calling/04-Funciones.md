# Funciones

## RespuestaHistoricalContextService.GetContextAsync

- Ruta: `MiApp.Services/.../ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs`
- Parametros: `request`, `defaultDbAlias`, `usuarioId`, `requestId`
- Retorno: `AppResponses<RespuestaHistoricalContextResponseDto>`
- Responsabilidad: validar filtros, aplicar limites, consultar read model, construir respuesta tool-calling y warnings.
- Errores: usa `RespuestaHistoricalContextErrorResponseFactory`.
- Observabilidad: registra requestId, usuarioId, filtros seguros, conteos, status y duracion.

## RespuestaHistoricalContextReadRepository.SearchDocumentsAsync

- Ruta: `MiApp.Repository/.../ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs`
- Parametros: ids de respuesta, query, alias y requestId.
- Retorno: `AppResponses<List<RespuestaHistoricalDocumentReadModel>>`
- Responsabilidad: consultar `ra_context_history_document_index`.
- Seguridad: usa `QueryOptions.MultiValueFilters` para ids y no concatena valores del request en SQL.

## RespuestaHistoricalContextResponseDto

- Ruta: `MiApp.DTOs/.../ContextoHistorico/RespuestaHistoricalContextResponseDto.cs`
- Responsabilidad: contrato estable de salida para tool calling.
- Campos agregados: `Fuentes`, `Truncated`, `FragmentosOmitidos`, `ResumenOmitido`, `AfirmacionesSinSoporte`.

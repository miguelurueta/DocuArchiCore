# Funciones

Cada función documenta Ruta, Firma, Responsabilidad, Parametros, Retorno, Errores, Dependencias, Observabilidad y Pruebas.

## `InstrumentosArchivisticosController.ListSeries`

- Ruta: `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs`.
- Firma: `Task<ActionResult<AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>>> ListSeries(int idInstrumento)`.
- Responsabilidad: frontera HTTP y observabilidad.
- Parámetros: `idInstrumento:int` desde ruta.
- Retorno: wrapper tipado y status HTTP.
- Errores: 400, 401, 403, 404 o 500 según contrato.
- Dependencias: query service, current user y logger.
- Observabilidad: requestId, usuarioId, fase, duración, error code y HTTP status.
- Pruebas: contrato sin `areaId`, estados y log sanitizado.

## `InstrumentoArchivisticoQueryService.ListSeriesAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoQueryService.cs`.
- Firma: `Task<AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>> ListSeriesAsync(int idInstrumento, string alias, string requestId)`.
- Responsabilidad: validación, autorización, consulta y mapping.
- Parámetros: ID, alias interno y requestId.
- Retorno: `AppResponses` con lista, que puede ser vacía.
- Errores: catálogo sanitizado; no propaga excepción cruda.
- Dependencias: scope policy, repository y error factory.
- Observabilidad: datos devueltos al controller para evento final.
- Pruebas: manager, restringido, TRD/TVD, 400, 404, vacío y error.

## `InstrumentoArchivisticoScopePolicy.ResolveAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoScopePolicy.cs`.
- Firma: `Task<InstrumentoArchivisticoScope> ResolveAsync(string alias)`.
- Responsabilidad: calcular global o áreas backend.
- Parámetros: alias interno.
- Retorno: scope con organigrama y áreas.
- Errores: `UnauthorizedAccessException` controlada si no hay alcance.
- Dependencias: current user y repository.
- Observabilidad: el resultado se refleja en status/código final.
- Pruebas: manager, principal, adicional y ausencia de alcance.

## Funciones de Repository

- Ruta: `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoRepository.cs`.
- Firma: `GetAuthorizedAreaIdsAsync(int idUsuario, int idOrganigrama, string defaultAlias)` y `ListSeriesAsync(int idInstrumento, IReadOnlyCollection<int>? authorizedAreaIds, string defaultAlias)`.
- Responsabilidad: resolver áreas y consultar series.
- Parámetros: IDs tipados, conjunto de áreas y alias interno.
- Retorno: listas de IDs o filas internas.
- Errores: códigos estables sin SQL ni conexión.
- Dependencias: `IDapperCrudEngine` y `QueryOptions`.
- Observabilidad: no registra datos sensibles; el controller registra el resultado.
- Pruebas: filtros, parámetros, deduplicación, exclusión y manager sin filtro.

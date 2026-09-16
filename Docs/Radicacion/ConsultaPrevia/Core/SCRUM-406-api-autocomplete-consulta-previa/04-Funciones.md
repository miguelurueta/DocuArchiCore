# Funciones

## GetAutocompleteAsync

- Ruta: `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`.
- Firma: `GetAutocompleteAsync(long idPlantilla, string nombreCanonico, ConsultaPreviaRadicadoAutocompleteRequestDto request, CancellationToken cancellationToken)`.
- Responsabilidad: frontera HTTP autenticada.
- Parametros: plantilla, campo canónico, body y cancelación.
- Retorno: `Task<ActionResult<AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>>>`.
- Errores: HTTP 400, 401 y 500.
- Dependencias: fachada y validación de claims.
- Observabilidad: requestId en meta.
- Pruebas: controller contract tests.

## Service.GetAutocompleteAsync

- Ruta: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteService.cs`.
- Firma: parámetros públicos más alias, usuarioId y requestId.
- Responsabilidad: validación, catálogo, provider y respuesta.
- Parametros: no acepta tabla ni columna.
- Retorno: `Task<AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>>`.
- Errores: catálogo sanitizado.
- Dependencias: estructura, catálogo, providers y factory.
- Observabilidad: requestId propagado.
- Pruebas: suite focal autocomplete.

## Repository.GetDistinctValuesAsync

- Ruta: `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Autocomplete/ConsultaPreviaRadicadoAutocompleteRepository.cs`.
- Firma: `GetDistinctValuesAsync(ConsultaPreviaRadicadoAutocompleteQuery, string, string, CancellationToken)`.
- Responsabilidad: consultar valores históricos distintos.
- Parametros: query interno y alias proveniente del claim.
- Retorno: `Task<ConsultaPreviaRadicadoAutocompleteResult>`.
- Errores: InvalidOperationException convertida por Service.
- Dependencias: IDapperCrudEngine.
- Observabilidad: requestId propagado; sin datos sensibles.
- Pruebas: opciones, allowlist, parámetros y E2E.

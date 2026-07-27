# Funciones

## ConsultaPreviaRadicadoController.GetEstructuraAsync

Ruta: `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`

Firma esperada:

```csharp
Task<ActionResult<AppResponses<ConsultaPreviaRadicadoEstructuraDto>>> GetEstructuraAsync(long idPlantilla, string tipo, CancellationToken cancellationToken)
```

Responsabilidad: validar parametros y claims, resolver `requestId`, delegar a `IConsultaPreviaRadicadoService` y mapear respuesta a HTTP status.
Retorno: `200`, `400` o `500` con `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`.
Errores: claims ausentes, `idPlantilla` invalido, `tipo` invalido, errores repository e inesperados catalogados.
Dependencias: `IClaimValidationService`, `IConsultaPreviaRadicadoService`, `ConsultaPreviaRadicadoErrorResponseFactory`.
Observabilidad: propaga `HttpContext.TraceIdentifier` como `requestId`.
Pruebas: `ConsultaPreviaRadicadoServiceTests.Controller_CuandoTipoInvalido_RetornaBadRequestCatalogado`.

## IConsultaPreviaRadicadoService.GetEstructuraAsync

Ruta: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/`

Responsabilidad: fachada del componente. Debe coordinar el servicio especifico sin duplicar reglas funcionales.
Retorno: `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`.
Errores: delegados al servicio especifico.
Dependencias: `IConsultaPreviaRadicadoEstructuraService`.
Observabilidad: conserva `requestId` recibido.
Pruebas: cubierto indirectamente por controller y service focal.

## IConsultaPreviaRadicadoEstructuraService.GetEstructuraAsync

Ruta: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/`

Responsabilidad: normalizar `tipo`, validar request, consultar repository, normalizar nombres legacy, mapear DTOs y construir `AppResponses`.
Retorno: `AppResponses<ConsultaPreviaRadicadoEstructuraDto>`.
Errores: `CONSULTA_PREVIA_ESTRUCTURA_*` desde catalogo.
Dependencias: `IConsultaPreviaRadicadoEstructuraRepository`, `ConsultaPreviaRadicadoErrorResponseFactory`.
Observabilidad: incluye `requestId` y `cantidadCampos` en metadata de respuesta.
Pruebas: `GetEstructuraAsync_CuandoMetadataLegacy_RetornaCamposCanonicos`, `GetEstructuraAsync_CuandoRequestInvalido_RetornaCodigoCatalogado`.

Funciones internas esperadas:

- `NormalizeTipo`
- `ValidateEstructuraRequest`
- `NormalizeCampoLegacy`
- `MapToDto`
- `BuildEmptyOrNotConfiguredResponse`

## IConsultaPreviaRadicadoEstructuraRepository.GetCamposEstructuraAsync

Ruta: `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraRepository.cs`

Responsabilidad: leer metadata con `DapperCrudEngine` + `QueryOptions`, sin SQL concatenado ni parametros estructurales recibidos desde frontend.
Parametros: `ConsultaPreviaRadicadoEstructuraQuery`, `defaultDbAlias`, `requestId`, `CancellationToken`.
Retorno: `IReadOnlyList<ConsultaPreviaRadicadoCampoMetadata>`.
Errores: lanza error controlado para que service lo convierta en `CONSULTA_PREVIA_ESTRUCTURA_REPOSITORY_ERROR`.
Dependencias: `IDapperCrudEngine`.
Observabilidad: recibe `requestId` para trazabilidad futura y no registra datos sensibles.
Pruebas: cubierto mediante mock en tests de service; pendiente integration/live con DB real.

## ConsultaPreviaRadicadoErrorResponseFactory

Ruta: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs`

Responsabilidad: construir respuestas de error con codigo funcional, `UserMessage`, `requestId`, `metaStatus` y sanitizacion.
Retorno: `AppResponses<T>` de error.
Errores: no lanza por entradas nulas; usa `Unexpected` como fallback.
Dependencias: `ConsultaPreviaRadicadoErrorCatalog`.
Observabilidad: inserta `requestId` y `meta.Status`.
Pruebas: `ErrorResponseFactory_SanitizaSqlPathsYSecretos`.

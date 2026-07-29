# Funciones

## ConsultaPreviaRadicadoController.GetDetalleAsync

Ruta: `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`
Firma: `Task<ActionResult<AppResponses<ConsultaPreviaRadicadoDetalleDto>>> GetDetalleAsync(string radicado, long idPlantilla, string tipo, CancellationToken cancellationToken)`
Responsabilidad: validar claims, resolver `requestId`, delegar al service y mapear status desde catalogo.
Errores: 400, 401, 404, 500.
Dependencias: `IClaimValidationService`, `IConsultaPreviaRadicadoService`, `ConsultaPreviaRadicadoErrorResponseFactory`.
Observabilidad: usa `HttpContext.TraceIdentifier` como `requestId` y conserva status desde catalogo.
Pruebas: `Controller_GetDetalleAsync_DelegaYMapeaStatus`.

## ConsultaPreviaRadicadoDetalleService.GetDetalleAsync

Ruta: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/ConsultaPreviaRadicadoDetalleService.cs`
Responsabilidad: normalizar request, obtener estructura, construir whitelist visible, consultar repository y mapear DTO vertical.
Parametros: `radicado`, `idPlantilla`, `tipo`, `defaultDbAlias`, `usuarioId`, `requestId`.
Retorno: `AppResponses<ConsultaPreviaRadicadoDetalleDto>`.
Errores: `DETALLE_RADICADO_INVALIDO`, `DETALLE_ID_PLANTILLA_INVALIDO`, `DETALLE_TIPO_INVALIDO`, `DETALLE_CLAIM_REQUIRED`, `DETALLE_NOT_FOUND`, `DETALLE_REPOSITORY_ERROR`, `DETALLE_UNEXPECTED`.
Dependencias: `IConsultaPreviaRadicadoEstructuraService`, `IConsultaPreviaRadicadoRepository`, `ConsultaPreviaRadicadoErrorResponseFactory`.
Observabilidad: propaga `requestId`; agrega `camposCount` y `destacadosCount` en `meta.Metadata`.
Pruebas: `GetDetalleAsync_CuandoExiste_RetornaCamposVerticalesYDestacados`, `GetDetalleAsync_CuandoRequestInvalido_RetornaCodigoCatalogado`, `GetDetalleAsync_CuandoNoExiste_RetornaNotFoundCatalogado`.

## ConsultaPreviaRadicadoRepository.GetDetalleRadicadoAsync

Ruta: `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs`
Responsabilidad: consultar una fila de `rad_gestion` con `DapperCrudEngine` y `QueryOptions`.
Parametros: `ConsultaPreviaRadicadoDetalleQuery`, `defaultDbAlias`, `requestId`.
Retorno: `ConsultaPreviaRadicadoDetalleResult`.
Dependencias: `IDapperCrudEngine`, `QueryOptions`, tabla `rad_gestion`.
Observabilidad: no registra datos sensibles; el `requestId` viaja para trazabilidad de errores tecnicos.
Pruebas: `Repository_GetDetalleRadicadoAsync_UsaQueryOptionsParametrosYWhitelist`.

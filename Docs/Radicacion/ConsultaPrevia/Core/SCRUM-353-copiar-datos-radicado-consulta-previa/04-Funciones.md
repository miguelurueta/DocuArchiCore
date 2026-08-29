# Funciones

## Funciones agregadas por SCRUM-391

`GetReferenciasEspecialesOrigenAsync` consulta los IDs técnicos con radicado, plantilla, tipo y alias ya validados. `TerceroExternoExistsAsync` valida existencia. `ResolverReferenciasEspecialesAsync` sólo adjunta referencias de la lista blanca; una precondición funcional incumplida devuelve el preview sin esa propiedad.

## `ConsultaPreviaRadicadoController.CopiarDatosAsync`

Ruta: `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`

Firma: `Task<ActionResult<AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>>> CopiarDatosAsync(ConsultaPreviaRadicadoCopiarDatosRequestDto request, CancellationToken cancellationToken)`

Responsabilidad: validar request body, resolver `defaulalias`, `usuarioid` y `requestId`, delegar al service y mapear HTTP status desde `AppResponses`.

Parametros: `request` body JSON; `cancellationToken`.

Retorno: `ActionResult<AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>>`.

Errores: 400 request/claims invalidos, 404 origen inexistente, 409 sin campos compatibles, 500 tecnico sanitizado.

Observabilidad: usa `HttpContext.TraceIdentifier` como `requestId`; los detalles se registran en service.

Pruebas: `Controller_CopiarDatosAsync_DelegaYMapeaStatus` y E2E live SCRUM-353.

## `IConsultaPreviaRadicadoService.CopiarDatosAsync`

Ruta: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs`

Responsabilidad: exponer el caso de uso a la capa API sin acoplar controller al servicio especifico.

Parametros: DTO request, `defaultDbAlias`, `usuarioId`, `requestId`, `CancellationToken`.

Retorno: `AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>`.

Observabilidad: conserva `requestId` y delega logging al servicio de acciones.

Pruebas: focales `CopiarDatosAsync_*` y DI test de registro.

## `ConsultaPreviaRadicadoActionService.CopiarDatosAsync`

Ruta: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs`

Responsabilidad: validar comando, cargar detalle origen, cargar estructura destino, construir mapeo por `NombreCanonico`, excluir campos operativos, detectar sobrescritura y construir respuesta.

Dependencias: `IConsultaPreviaRadicadoDetalleService`, `IConsultaPreviaRadicadoEstructuraService`, `ConsultaPreviaRadicadoErrorResponseFactory`, `ILogger`.

Parametros: DTO request, alias de base, usuario, requestId y cancellation token.

Retorno: `AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>` con `success=true` o error catalogado.

Observabilidad: logs estructurados de inicio, validacion, sin compatibles, exito y errores con `elapsedMs`, conteos y hash de radicado.

Pruebas: exito con sobrescritura, request invalido, origen inexistente, sin compatibles, E2E real.

Funciones internas:

| Funcion | Responsabilidad |
|---|---|
| `ValidateCopiarDatosRequest` | Valida radicado, plantillas, tipo, modo, alias y usuario. |
| `LoadOrigenDetalle` | Reutiliza BE-03 para obtener campos reales del radicado origen. |
| `LoadPlantillaDestino` | Reutiliza BE-01 para obtener metadata destino. |
| `BuildCampoMapping` | Cruza visibles por canonico y separa no mapeados. |
| `DetectSobrescritura` | Compara valores actuales del formulario destino contra nuevo valor. |
| `BuildCopiarDatosResponse` | Construye DTO final con arrays no nulos. |
| `FromDependencyFailure` | Traduce errores de dependencias a codigos `COPIAR_*`. |

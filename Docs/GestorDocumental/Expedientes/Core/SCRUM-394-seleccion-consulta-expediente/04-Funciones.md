# Inventario técnico de funciones

Inventario de la implementación efectiva. Las rutas son relativas al repositorio indicado.

## Responsabilidad

La tabla asigna a cada función una única responsabilidad y su frontera de capa.

## Parametros

Las entradas exactas se consignan por función; `alias` y `requestId` proceden del backend, no del body frontend.

## Observabilidad

Controllers propagan `HttpContext.TraceIdentifier`; las respuestas incluyen `meta.Status` y `meta.RequestId`. Los errores se convierten a códigos funcionales sin SQL, credenciales ni stack trace.

## Pruebas

La columna Prueba enlaza cada función con `ExpedientesApiTests`, el E2E real o `AppInputTags.test.tsx`.

## Matriz completa

| Capa | Función | Ruta física objetivo | Objetivo | Entradas | Retorno | Reglas/errores | Prueba |
|---|---|---|---|---|---|---|---|
| API | `BusquedaExpedientesController.Search` | `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/BusquedaExpedientesController.cs` | Exponer búsqueda y traducir resultado a HTTP | Body search, claim `defaulalias`, requestId | `ActionResult<AppResponses<PagedResultDto<ExpedienteSearchResultDto>>>` | 200/400; `[Authorize]`; delega al service | Search focal; E2E 9097 |
| API | `BusquedaExpedientesController.Alias` | misma ruta | Leer alias confiable | Claim `defaulalias` | string | El frontend no envía alias | E2E autenticado |
| API | `DetalleExpedientesController.Get` | `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/DetalleExpedientesController.cs` | Consultar detalle por ID | Path ID, claim, requestId | `ActionResult<AppResponses<ExpedienteDetalleDto>>` | 200; 404 not found; 400 demás | Detail focal/E2E |
| API | `SeleccionExpedientesController.Validate` | `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/SeleccionExpedientesController.cs` | Validar selección | Path ID, body, claim, requestId | `ActionResult<AppResponses<ValidarSeleccionExpedienteResponseDto>>` | 200/400 | Validate focal/E2E |
| API | `CapacidadesExpedientesController.Get` | `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/CapacidadesExpedientesController.cs` | Informar capacidades efectivas | JWT, requestId, `CancellationToken` | `Task<ActionResult<AppResponses<ExpedienteCapabilitiesDto>>>` | 200/400/403/500 catalogados; 401 por middleware | SCRUM-414 unit/contract/E2E |
| Service | `IExpedienteService.SearchAsync` | `MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteService.cs` | Contrato de búsqueda | request, alias, requestId | página envuelta | Interfaz DI | Search focal |
| Service | `ExpedienteService.SearchAsync` | misma ruta | Validar, normalizar y consultar | texto, limit, offset, flags | página | limit 1..50; offset >= 0; `EXPEDIENTE_SEARCH_TEXT_REQUIRED/FAILED` | Search focal/E2E |
| Service | `IExpedienteService.GetByIdAsync` | misma ruta | Contrato de detalle | id, alias, requestId | detalle envuelto | Interfaz DI | Detail focal |
| Service | `ExpedienteService.GetByIdAsync` | misma ruta | Validar ID y leer detalle | id > 0, alias, requestId | detalle | `ID_INVALID`, `NOT_FOUND`, `READ_FAILED` | Detail focal/E2E |
| Service | `IExpedienteService.ValidateAsync` | misma ruta | Contrato de validación | id, request, alias, requestId | decisión envuelta | Interfaz DI | Validate focal |
| Service | `ExpedienteService.ValidateAsync` | misma ruta | Validar módulo, existencia y estado | ID, módulo, contexto | selección/warnings | whitelist; estado 1 seleccionable | Validate focal/E2E |
| Service | `ExpedienteService.CapabilitiesAsync` | misma ruta | Construir capacidades desde claims y alcance real | requestId, `CancellationToken` | `Task<AppResponses<ExpedienteCapabilitiesDto>>` | crear=`gd.exp.registrar`; editar=`gd.exp.editar` o manager; global=manager | SCRUM-414 matriz/E2E |
| Service | `ExpedienteCapabilitiesErrorResponseFactory.Build` | `MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteCapabilitiesErrors.cs` | Construir error público seguro | code, requestId, detalle técnico interno | `AppResponses<ExpedienteCapabilitiesDto>` | no expone detalle técnico | SCRUM-414 sanitización/contrato |
| Service | `ExpedienteService.Ok<T>` | misma ruta | Crear sobre exitoso | data, requestId | `AppResponses<T>` | status success | Contrato |
| Service | `ExpedienteService.Fail<T>` | misma ruta | Crear error sanitizado | code, mensaje, requestId | `AppResponses<T>` | No expone excepción/SQL | Tests de error |
| Repository | `IExpedienteRepository.SearchAsync` | `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs` | Contrato persistente | texto, paginación, flags, alias | lista | Interfaz DI | Search focal |
| Repository | `ExpedienteRepository.SearchAsync` | misma ruta | Buscar por seis columnas con LIKE/OR | texto trim, limit, offset, flags, alias | lista normalizada | parametrizado; máximo 50; orden código DESC | E2E 9097 |
| Repository | `IExpedienteRepository.GetByIdAsync` | misma ruta | Contrato de lectura | ID, alias | detalle nullable | Interfaz DI | Detail focal |
| Repository | `ExpedienteRepository.GetByIdAsync` | misma ruta | Proyectar una fila sin contenido documental | ID, alias | detalle/null | `Limit=1`; parametrizado | Detail E2E |
| Repository | `ExpedienteSearchRow` | misma ruta | Materializar búsqueda | columnas permitidas | fila privada | No se serializa | Contrato |
| Repository | `ExpedienteDetailRow` | misma ruta | Materializar detalle | columnas permitidas | fila privada | No se serializa | Contrato |
| DI | `AddGestionExpedientes` | `DocuArchi.Api/Infrastructure/DependencyInjection/GestionExpedientesServiceCollectionExtensions.cs` | Registrar módulo | services, configuration | services | Service/repository scoped | Test DI |
| DTO/UI | `ExpedienteSearchResultDto.Id` | `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs` | Alias numérico UI | idExpediente | number | Igual al ID de dominio | Contrato |
| DTO/UI | `ExpedienteSearchResultDto.Value` | misma ruta | Identidad estable UI | idExpediente | string | No usa código repetible | Duplicados/E2E |
| DTO/UI | `ExpedienteSearchResultDto.Label` | misma ruta | Texto visible | código, responsable | string | Código solo si no hay responsable | Contrato/E2E |
| DTO/UI | `ExpedienteSearchResultDto.Disabled` | misma ruta | Estado del control | seleccionable | boolean | `!seleccionable` | Contrato/E2E |
| Frontend | `AppInputTags.addTag` | `src/app/Components/UI/AppInputTags/AppInputTags.tsx` | Agregar valor y emitir callback histórico | string | estado + `onAddTag` | single/multiple; disabled | Vitest |
| Frontend | `AppInputTags.addSelectedOption` | misma ruta | Seleccionar opción completa | value, options | callbacks | Rechaza inexistente/disabled | Vitest estricto |
| Frontend | `AppInputTags.handleInputChange` | misma ruta | Buscar con debounce | texto | estado + `onSearch` | minLength/debounce | Vitest |
| Frontend | `AppInputTags.handleKeyDown` | misma ruta | Confirmar o limpiar | Enter/Escape | selección/limpieza | Sin texto libre si `allowCustomValue=false` | Vitest |

## Campos físicos de búsqueda

La búsqueda aplica LIKE parametrizado y OR sobre `CODIGO_UNICO`, `ALEAS_EXPEDIENTE`, `NOMBRE_PERSONA_EXPEDIENTE`, `IDENTIFICACION_PERSONA_EXPEDIENTE`, `NOMBRE_RESPONSABLE_EXPEDIENTE` e `IDENFICACION_RESPONSABLE_EXPEDIENTE`. El frontend sólo envía `texto`, nunca columnas.

## Cadena de dependencias

`Controller -> IExpedienteService -> IExpedienteRepository -> IDapperCrudEngine -> expediente_archivo`. Los DTOs son el contrato compartido. Ningún controller conoce tablas, QueryOptions o SQL.

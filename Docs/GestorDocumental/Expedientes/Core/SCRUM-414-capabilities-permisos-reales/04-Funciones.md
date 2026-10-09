# Funciones e inventario técnico

Este inventario explicita por función la Ruta, Firma, Responsabilidad, Parametros, Retorno, Errores, Dependencias, Observabilidad y Pruebas. La tabla concentra firma y responsabilidad; los apartados posteriores detallan errores, logs y cobertura compartida.

| Tipo | Repositorio / ruta | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Endpoint | DocuArchi.Api / `Controllers/GestorDocumental/Expedientes/CapacidadesExpedientesController.cs` | `CapacidadesExpedientesController` | `Get` | `CancellationToken cancellationToken` | `Task<ActionResult<AppResponses<ExpedienteCapabilitiesDto>>>` | GET autenticado | `IExpedienteService` |
| Interfaz | MiApp.Services / `Service/GestorDocumental/Expedientes/ExpedienteService.cs` | `IExpedienteService` | `CapabilitiesAsync` | `string requestId, CancellationToken cancellationToken = default` | `Task<AppResponses<ExpedienteCapabilitiesDto>>` | Contrato de capacidades | No aplica |
| Interfaz compatible | misma ruta | `IExpedienteService` | `Capabilities` | `string requestId` | `AppResponses<ExpedienteCapabilitiesDto>` | Puente obsoleto para compilación secuencial; delega en `CapabilitiesAsync` | Se retiene temporalmente por compatibilidad binaria/fuente |
| Servicio | misma ruta | `ExpedienteService` | `CapabilitiesAsync` | `string requestId, CancellationToken cancellationToken = default` | `Task<AppResponses<ExpedienteCapabilitiesDto>>` | Proyecta claims y scope | Usuario actual, política de scope, logger |
| Interfaz | MiApp.Services / `Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs` | `ICurrentUserService` | `ResolveUsuarioIdOrThrow` | No aplica | `int` | Identificador autenticado o excepción | `IHttpContextAccessor` |
| Interfaz | misma ruta | `ICurrentUserService` | `ResolveAliasOrThrow` | No aplica | `string` | Alias seguro o excepción | `IHttpContextAccessor` |
| Interfaz | misma ruta | `ICurrentUserService` | `HasPermission` | `string permission` | `bool` | Comprueba claim `perm` | `ClaimsPrincipal` |
| Interfaz | MiApp.Services / `Service/GestorDocumental/InstrumentosArchivisticos/IInstrumentoArchivisticoScopePolicy.cs` | `IInstrumentoArchivisticoScopePolicy` | `ResolveAsync` | `string alias` | `Task<InstrumentoArchivisticoScope>` | Resuelve alcance efectivo | Configuración y repositorios existentes |
| Factory | MiApp.Services / `Service/GestorDocumental/Expedientes/ExpedienteCapabilitiesErrors.cs` | `ExpedienteCapabilitiesErrorResponseFactory` | `Build` | `string code, string? requestId, string? technicalDetail` | `AppResponses<ExpedienteCapabilitiesDto>` | Crea error tipado y sanitizado | Catálogo |
| Factory | misma ruta | misma | `EnsureRequestId` | `string? requestId` | `string` | Normaliza o genera requestId | No aplica |
| Factory | misma ruta | misma | `Sanitize` | `string? value` | `string` | Elimina secretos y limita longitud | Expresiones regulares |
| Factory | misma ruta | misma | `ResolveHttpStatus` | `string? code` | `int` | Convierte código funcional en HTTP | Catálogo |
| DTO | MiApp.DTOs / `DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs` | `ExpedienteCapabilitiesDto` | Propiedades | seis propiedades públicas | No aplica | Contrato de salida | `AppResponses<T>` |

## Propiedades del DTO

| Propiedad | Tipo | Obligatoria | Validación / fuente |
|---|---|---:|---|
| `PuedeConsultar` | `bool` | Sí | Política actual del endpoint autenticado |
| `PuedeRelacionar` | `bool` | Sí | Política actual del endpoint autenticado |
| `PuedeCrear` | `bool` | Sí | `gd.exp.registrar` |
| `PuedeEditar` | `bool` | Sí | `gd.exp.editar OR gd.manager.gestion` |
| `PuedeVerInstrumentosGlobales` | `bool` | Sí | `gd.manager.gestion` |
| `ScopeInstrumentos` | `string` | Sí | `ScopeEfectivo`; no se acepta desde HTTP |

## Errores, observabilidad y pruebas

- Errores: `CapabilitiesAsync` traduce contexto inválido, scope no resoluble y fallo inesperado mediante el catálogo; la cancelación se propaga.
- Observabilidad: la operación registra requestId, usuario, fase, duración, código funcional, meta status y HTTP.
- Pruebas: `ExpedienteCapabilitiesTests` valida firmas, matriz, scope, errores, cancelación, controller y DI; `Scrum414DocumentationContractTests` valida las referencias de los diagramas.
- Compatibilidad multi-repo: `Capabilities_PuenteLegado_DelegaEnImplementacionAsincrona` prueba el adaptador síncrono que permite mergear Services antes de API. La API final consume exclusivamente `CapabilitiesAsync`.

# Cambios técnicos

## Inventario del cambio

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs` | `ExpedienteCapabilitiesDto` | Contrato | No aplica | DTO | Predeterminado de scope vacío |
| MiApp.Services | `Service/GestorDocumental/Expedientes/ExpedienteService.cs` | `IExpedienteService` | `CapabilitiesAsync` | `string requestId, CancellationToken` | `Task<AppResponses<ExpedienteCapabilitiesDto>>` | Firma asíncrona |
| MiApp.Services | misma ruta | `ExpedienteService` | `CapabilitiesAsync` | requestId y cancelación | Respuesta tipada | Claims, scope, logs y errores |
| MiApp.Services | `Service/GestorDocumental/Expedientes/ExpedienteCapabilitiesErrors.cs` | Catálogo y factory | `Build` | código, requestId, detalle | Error tipado | Sanitización y HTTP |
| DocuArchi.Api | `Controllers/GestorDocumental/Expedientes/CapacidadesExpedientesController.cs` | Controller | `Get` | `CancellationToken` | `Task<ActionResult<AppResponses<ExpedienteCapabilitiesDto>>>` | Mapeo HTTP |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/ExpedienteCapabilitiesTests.cs` | Pruebas | matriz y contratos | No aplica | Aserciones | Claims, scope, errores y DI |
| DocuArchiCore | `Tools/e2e-agent/test/scrum414ExpedienteCapabilities.live.e2e.test.js` | E2E real | solicitud HTTP | credenciales seguras | evidencia sanitizada | 401, 200 y contrato real |

## Recorrido técnico

`Cliente → CapacidadesExpedientesController.Get → IExpedienteService.CapabilitiesAsync → ICurrentUserService + IInstrumentoArchivisticoScopePolicy → AppResponses<ExpedienteCapabilitiesDto> → HTTP`

La política de alcance usa su infraestructura existente. No se añadió un repositorio de capacidades ni acceso SQL al controller o al servicio de expedientes.

## Capas revisadas sin cambio

- Repository: se reutiliza indirectamente la persistencia existente de la política de scope; no se agregó consulta.
- DI: el registro modular de `IExpedienteService` y sus dependencias existentes resuelve el grafo sin duplicación.

## Composición

`ExpedienteService` recibe por DI:

- `IExpedienteRepository` para las operaciones preexistentes del servicio.
- `ICurrentUserService` para identidad, alias y claims.
- `IInstrumentoArchivisticoScopePolicy` para el alcance efectivo.
- `ILogger<ExpedienteService>` para observabilidad estructurada.

La API reutiliza su registro actual de `IExpedienteService`; no se duplicó el grafo.


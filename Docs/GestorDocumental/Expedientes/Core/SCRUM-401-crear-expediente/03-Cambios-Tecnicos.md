# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs` | Controller | `Create` delega y mapea HTTP | request, token, IP, requestId | `ActionResult<AppResponses<CrearExpedienteResponseDto>>` | Frontera HTTP |
| DocuArchi.Api | `Infrastructure/DependencyInjection/GestionExpedientesServiceCollectionExtensions.cs` | DI | registra caso de uso, repository, XML y engine transaccional | `IServiceCollection` | `IServiceCollection` | Composición |
| MiApp.DTOs | `DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs` | DTO | contratos request/response | JSON público | tipos compilados | Contrato |
| MiApp.Services | `Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs` | Service | autorización, scope, retención, orquestación y XML | request, IP, requestId, token | `AppResponses` | Aplicación |
| MiApp.Services | `Service/GestorDocumental/Expedientes/CrearExpedienteErrors.cs` | Service | catálogo/factory de errores | código, requestId | error sanitizado | Errores |
| MiApp.Repository | `Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs` | Repository | lookup parametrizado y escritura atómica | comando, alias, callbacks | `ExpedienteWriteResult` | Persistencia |

## Persistencia y transacción

`CreateAsync` abre `ReadCommitted`, lee el contador con `QueryLockMode.ForUpdate`, genera códigos, inserta `expediente_archivo`, actualiza el contador por compare-and-set, inserta `ra_log_expediente`, crea XML y confirma. Cualquier excepción provoca rollback; si ya existe ruta final, ejecuta compensación.

## Seguridad

`[Authorize]`, permiso `GA_REGISTRA_EXPEDIENTES`, claims resueltos mediante `ICurrentUserService` y scope calculado por `IInstrumentoArchivisticoScopePolicy`. Todas las lecturas y escrituras usan `DapperCrudEngine`/`QueryOptions`; no existe SQL concatenado con valores entrantes.

## Implementación relacionada: SCRUM-426

El detalle de diagnóstico seguro se documenta en su [carpeta propia](../SCRUM-426-expediente-corregir-control-error/03-Cambios-Tecnicos.md).

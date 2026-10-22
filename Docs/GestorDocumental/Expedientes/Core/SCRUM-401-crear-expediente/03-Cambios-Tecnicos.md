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

## SCRUM-426 — diagnóstico seguro

| Capa / archivo | Cambio y finalidad |
|---|---|
| Repository / `DapperCrudEngine.cs` | Conserva `QueryResult.Cause` en las dos lecturas existentes; no altera los campos públicos del resultado. |
| Repository / `ExpedienteWriteException.cs` | Contexto interno con operación, código técnico, causa principal, rollback, compensación y liberación. Clasifica MySQL mediante `Number`, sin leer texto libre. |
| Repository / `ExpedienteWriteRepository.cs` | Conserva causas de lookup y contextualiza apertura, begin, consecutivo, insert, actualización, auditoría, XML y commit; intenta liberar ambos recursos. Mantiene orden, parámetros, filtros y bloqueo existentes. |
| Repository / `InstrumentoArchivisticoRetencionRepository.cs` | `EnsureSuccess<T>` conserva causa o detalle disponible bajo el código exterior existente. |
| Services / `CrearExpedienteDiagnostic.cs` | Proyección pura a vocabulario controlado, antes de limitar a 300 caracteres. Sin dependencia del proveedor MySQL en Services. |
| Services / `CrearExpedienteErrors.cs` | Cuarto argumento diagnóstico opcional; Metadata únicamente para infraestructura. |
| Services / `CrearExpedienteUseCase.cs` | Transporta etapa/operación reales y registra exclusivamente valores seguros. Distingue autorización de acceso XML. Preserva fallo de escritura temporal y limpieza secundaria. |
| Services / `InstrumentoArchivisticoRetencionService.cs` | El catch genérico deja de pasar la excepción al logger, porque ahora contiene la causa preservada. Registra su tipo y conserva la respuesta pública; regresión serializada específica. |
| API / controlador canónico | Descripción OpenAPI del POST existente con ejemplos y distinción 403/500. Sin nueva ruta ni DI. |

Rollback y compensación son intentos y pueden fallar. Esos errores secundarios no sustituyen la causa principal. Un fallo de commit deja el resultado por verificar; no se garantiza reversión. Si la escritura ya fue confirmada y falla Dispose, se informa `release-resources` y se solicita consultar antes de reintentar. DB y XML no forman una transacción distribuida.

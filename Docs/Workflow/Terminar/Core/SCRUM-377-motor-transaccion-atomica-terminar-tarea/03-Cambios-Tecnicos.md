# Índice de cambios técnicos para revisión enterprise

Este índice mantiene compatibilidad con el nombre de archivo exigido por la revisión
automática. El detalle técnico vigente y completo se conserva en
[`02-Cambios-Tecnicos.md`](02-Cambios-Tecnicos.md); no sustituye ni duplica decisiones.

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs` | Controller | Valida request, claim y header; construye comando ligado al servidor. | Ruta, body, claim, `Idempotency-Key`. | `AppResponses<...>`. | HTTP, sin SQL ni repositorios. |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs` | DI | Registra puertos y adaptadores del módulo. | `IServiceCollection`, configuración. | Contenedor compuesto. | Sólo composición modular. |
| `MiApp.DTOs` | `DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs` | DTO | Define request allowlisted y resultado público. | JSON y header documentado. | Contrato serializable. | No conoce persistencia. |
| `MiApp.Models` | `Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs` | Modelo | Expresa comando, clave/hash, topología y resultado. | Hechos resueltos por servidor. | Invariantes tipados. | Sin HTTP ni acceso a datos. |
| `MiApp.Services` | `Service/Workflow/Terminar/CompleteWorkflowTaskService.cs` | Service | Orquesta validaciones, reserva, CAS y resultado. | Comando y preparación confiable. | Estado tipado o resultado. | Sin SQL; llama puertos. |
| `MiApp.Repository` | `Repositorio/Workflow/Terminar/` | Repository | Compone UoW, gate, stores, idempotencia, tarea, sucesora, DA y auditoría. | Scope, topología y datos tipados. | Mutaciones con conteos exactos. | Una transacción local o rechazo. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/` | Tests | Comprueba contrato, error, UoW, stores y DI. | Dobles controlados. | 52 pruebas focales aprobadas. | No prueba fixture real. |

## Referencias de detalle

- Arquitectura, límites y persistencia: `02-Cambios-Tecnicos.md`.
- Fichas con ruta, firma, parámetros, retorno, errores, dependencias, observabilidad y
  pruebas: `03-Funciones.md`.
- Contrato de API: `05-Contratos-Api.md`.
- Evidencia ejecutada y límites de integración: `07-Pruebas.md`.

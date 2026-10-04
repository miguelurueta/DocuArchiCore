# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `DocuArchi.Api` | `Controllers/Workflow/Terminar` | Controller | Claims, HTTP y respuesta con alarma | ruta, DTO, header, JWT | `AppResponses<CompleteWorkflowTaskResponseDto>` | frontera HTTP |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection` | DI | Composición condicional de correo/Workflow | configuración | servicios registrados | composición |
| `MiApp.DTOs` | `DTOs/Workflow/Terminar`, `DTOs/Email/Core` | DTO | Contratos de respuesta y despacho | propiedades JSON/C# | objetos tipados | contratos |
| `MiApp.Models` | `Models/Workflow/Terminar` | Modelos | Referencia, proyección y resultado | datos confiables | modelos internos | dominio |
| `MiApp.Repository` | `Repositorio/Workflow/Terminar`, `Repositorio/Email` | Repositories | Contexto, destinatarios y remitentes | IDs/alias/empresa | proyecciones/listas | persistencia parametrizada |
| `MiApp.Services` | `Service/Workflow/Terminar`, `Service/Email` | Services | Poscommit, contenido, request y outbox | comando/proyección | resultado notificación | aplicación |
| `DocuArchiCore` | `tests`, `Docs`, `openspec` | Pruebas/documentación | Contratos y evidencia | ensamblados/archivos | fallos accionables | gobierno |

## Flujo implementado

```text
[Cliente autenticado]
        |
        v
[WorkflowTaskTerminationsController.CompleteAsync]
  valida idTarea, selección, Idempotency-Key,
  claims IdUsuarioWorkflow y emp
        |
        v
[CompleteWorkflowTaskService.CompleteAsync]
        |
        v
{¿transición y reglas válidas?} -- No --> [error HTTP existente; sin correo]
        |
       Sí
        v
[IWorkflowTransitionUnitOfWork.ExecuteAsync]
  cierra estado + crea estado nuevo/final + auditoría + resultado canónico
        |
        v
{¿commit exitoso?} -- No --> [rollback; sin correo]
        |
       Sí
        v
{¿correo habilitado?} -- No --> [HTTP 200; NotRequested]
        |
       Sí
        v
{¿rollout EmailDispatch habilitado?} -- No --> [DisabledWorkflowTaskNotificationDispatcher]
        |                                      |
       Sí                                      \--> [HTTP 200; NotRequested; sin I/O]
        v
[WorkflowTaskNotificationDispatcher.DispatchAsync]
        |
        +--> [ContextRepository.ResolveAsync]
        +--> {Individual?} --> [ResolveIndividualAsync]
        |          \-- No --> [ResolveGroupAsync]
        +--> [MessageComposer.Compose]
        +--> [RequestFactory.Create]
        |
        v
[IServiceDespachoCorreo.SolicitarEnvioAsync]
  valida + resuelve remitente por empresa + persiste outbox + publica
        |
        v
{¿aceptación durable?}
  Sí --> [HTTP 200 + IDs de correo]
  No --> [HTTP 200 + alarma sanitizada; sin rollback]
```

La aplicación no espera que el worker entregue el mensaje. `FromEmail`, proveedor y tipo se envían nulos para que el servicio de correo aplique el catálogo empresarial. La fábrica fija `NOTIFICACION_TAREA_WORKFLOW`, `workflow_tarea` y claves derivadas de tarea/estado.

El flag de rollout y la bandera funcional no representan lo mismo. La bandera funcional indica si la transición solicita correo. El flag `EmailDispatch:EnableDispatchService` habilita la integración técnica. Apagado, conserva el comportamiento anterior mediante `NotRequested`; encendido, un fallo real o de configuración genera alarma.

## Finalización

La búsqueda de la actividad final existente no se sustituyó. `Final` crea el estado final con `IWorkflowStateRepository.CreateStateAsync`; no construye una tarea sucesora. La notificación referencia `workflow_tarea:{TaskId}:estado:{CreatedStateId}`.

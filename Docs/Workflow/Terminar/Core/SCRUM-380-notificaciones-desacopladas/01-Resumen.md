# SCRUM-380: notificaciones desacopladas al terminar tarea

## Objetivo

Solicitar de forma durable el correo asociado a una terminación Workflow después de confirmar la transición, reutilizando `IServiceDespachoCorreo`, sin crear otro worker y sin convertir un fallo de correo en rollback de la tarea.

## Resultado implementado

`WorkflowTaskTerminationsController.CompleteAsync` conserva el contrato de terminación existente. El servidor obtiene el usuario Workflow y la empresa de los claims `IdUsuarioWorkflow` y `emp`; el body no controla destinatarios, empresa, remitente ni tipo de transición.

`CompleteWorkflowTaskService.CompleteAsync` confirma primero la transición en su unidad de trabajo. Solo después del commit llama a `IWorkflowTaskNotificationDispatcher.DispatchAsync`. Workflow espera la aceptación durable del servicio de correo, no la entrega física. El broker y su worker pertenecen al servicio de correo; SCRUM-380 no agrega un worker a Workflow.

La entrega inicial queda como **capacidad instalada y apagada**. Si `EmailDispatch:EnableDispatchService` es `false` o no existe, DI resuelve `DisabledWorkflowTaskNotificationDispatcher`: no consulta destinatarios, base, broker ni servicio de correo y devuelve `NotRequested`. Al habilitar el rollout, DI usa `WorkflowTaskNotificationDispatcher`; desde ese momento, un intento requerido que falle genera la alarma no bloqueante.

La finalización crea un estado final relacionado con la tarea cerrada y mantiene `IdTareaSucesora = null`. La identidad del correo usa la tarea y el nuevo estado. Si el correo falla, la terminación continúa exitosa y expone una alarma sanitizada.

## Repositorios revisados

| Repositorio | Alcance comprobado |
|---|---|
| `DocuArchiCore` | OpenSpec, documentación, pruebas de Workflow/correo y contrato de diagramas |
| `DocuArchi.Api` | endpoint, claims, respuesta HTTP y registro DI |
| `MiApp.Services` | terminación poscommit, dispatcher, contenido, fábrica y contrato de correo |
| `MiApp.Repository` | contexto confiable, destinatarios y remitentes por empresa |
| `MiApp.Models` | proyección, referencia y resultado de notificación |
| `MiApp.DTOs` | request/response de terminación y despacho de correo |

No se revisó exhaustivamente todo Workflow histórico ni la implementación interna completa del worker de correo. El servicio operativo, el E2E real y la configuración de una base con esquema de correo permanecen pendientes según `07-Pruebas.md` y `11-Preflight-Resultados.md`.

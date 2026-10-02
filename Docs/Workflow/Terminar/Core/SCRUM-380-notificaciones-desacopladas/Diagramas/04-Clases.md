# Clases y relaciones

```mermaid
classDiagram
  class WorkflowTaskTerminationsController
  class CompleteWorkflowTaskService
  class IWorkflowTaskNotificationDispatcher
  class DisabledWorkflowTaskNotificationDispatcher
  class WorkflowTaskNotificationDispatcher
  class IWorkflowTaskNotificationContextRepository
  class IWorkflowTaskNotificationRecipientRepository
  class IWorkflowTaskNotificationMessageComposer
  class IWorkflowTaskEmailDispatchRequestFactory
  class IServiceDespachoCorreo
  class CompleteWorkflowTaskNotificationDto
  class SolicitudEnvioCorreoDto
  class RespuestaEnvioCorreoDto
  WorkflowTaskTerminationsController --> CompleteWorkflowTaskService
  CompleteWorkflowTaskService --> IWorkflowTaskNotificationDispatcher
  DisabledWorkflowTaskNotificationDispatcher ..|> IWorkflowTaskNotificationDispatcher
  WorkflowTaskNotificationDispatcher ..|> IWorkflowTaskNotificationDispatcher
  WorkflowTaskNotificationDispatcher --> IWorkflowTaskNotificationContextRepository
  WorkflowTaskNotificationDispatcher --> IWorkflowTaskNotificationRecipientRepository
  WorkflowTaskNotificationDispatcher --> IWorkflowTaskNotificationMessageComposer
  WorkflowTaskNotificationDispatcher --> IWorkflowTaskEmailDispatchRequestFactory
  WorkflowTaskNotificationDispatcher --> IServiceDespachoCorreo
  IWorkflowTaskEmailDispatchRequestFactory --> SolicitudEnvioCorreoDto
  IServiceDespachoCorreo --> RespuestaEnvioCorreoDto
  WorkflowTaskTerminationsController --> CompleteWorkflowTaskNotificationDto
```

`CompleteWorkflowTaskNotificationDto` es aditivo al response existente. `SolicitudEnvioCorreoDto` deja nulos remitente/proveedor/tipo para resolución server-side del servicio de correo.

# Secuencia poscommit

```mermaid
sequenceDiagram
  actor EXT as EXT:Cliente autenticado
  participant API as CODE:WorkflowTaskTerminationsController
  participant SVC as CODE:CompleteWorkflowTaskService
  participant TX as CONCEPT:Unidad de trabajo
  participant OFF as CODE:DisabledWorkflowTaskNotificationDispatcher
  participant DSP as CODE:WorkflowTaskNotificationDispatcher
  participant CTX as CODE:IWorkflowTaskNotificationContextRepository
  participant REC as CODE:IWorkflowTaskNotificationRecipientRepository
  participant MSG as CODE:IWorkflowTaskNotificationMessageComposer
  participant FAC as CODE:IWorkflowTaskEmailDispatchRequestFactory
  participant MAIL as CODE:IServiceDespachoCorreo
  participant WORKER as EXT:Worker correo
  EXT->>API: CompleteAsync(long, CompleteWorkflowTaskRequestDto, string?, CancellationToken) : Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>>
  API->>SVC: CompleteAsync(CompleteWorkflowTaskCommand, CancellationToken) : Task<CompleteWorkflowTaskServiceResult>
  SVC->>TX: cerrar estado y crear estado nuevo o final
  alt validación o transacción falla
    TX-->>SVC: rollback
    SVC-->>API: error existente sin solicitar correo
  else commit exitoso
    TX-->>SVC: CompleteWorkflowTaskResult con CreatedStateId
    alt correo deshabilitado
      SVC-->>API: Completed con NotRequested
    else correo habilitado funcionalmente
      alt rollout EmailDispatch apagado
        SVC->>OFF: DispatchAsync(TrustedWorkflowTaskNotificationReference, string, int, CancellationToken) : Task<WorkflowTaskNotificationResult>
        OFF-->>SVC: NotRequested sin I/O
      else rollout EmailDispatch habilitado
      SVC->>DSP: DispatchAsync(TrustedWorkflowTaskNotificationReference, string, int, CancellationToken) : Task<WorkflowTaskNotificationResult>
      DSP->>CTX: ResolveAsync(TrustedWorkflowTaskNotificationReference, string, CancellationToken) : Task<WorkflowTaskNotificationProjectionResult>
      alt contexto faltante ambiguo o inválido
        CTX-->>DSP: estado no Ready
        DSP-->>SVC: Warning EMAIL_NOTIFICATION_CONTEXT_UNAVAILABLE
      else contexto confiable
        alt destino individual
          DSP->>REC: ResolveIndividualAsync(int, string, CancellationToken) : Task<IReadOnlyList<WorkflowTaskNotificationRecipient>>
        else destino grupal
          DSP->>REC: ResolveGroupAsync(int, string, CancellationToken) : Task<IReadOnlyList<WorkflowTaskNotificationRecipient>>
        end
        alt sin destinatarios válidos
          DSP-->>SVC: Warning EMAIL_NOTIFICATION_NO_RECIPIENT
        else destinatarios disponibles
          DSP->>MSG: Compose(WorkflowTaskNotificationProjection) : WorkflowTaskNotificationMessage
          DSP->>FAC: Create(WorkflowTaskNotificationProjection, IReadOnlyList<WorkflowTaskNotificationRecipient>, WorkflowTaskNotificationMessage) : SolicitudEnvioCorreoDto
          DSP->>MAIL: SolicitarEnvioAsync(SolicitudEnvioCorreoDto, string, int, CancellationToken) : Task<AppResponses<RespuestaEnvioCorreoDto>>
          MAIL-->>DSP: aceptación IDs parcial rechazo o persistido incierto
          MAIL-->>WORKER: mensaje publicado después del outbox
          DSP-->>SVC: Accepted o Warning sanitizado
        end
      end
      end
      SVC-->>API: Completed o Replayed sin rollback
    end
  end
  API-->>EXT: HTTP 200 exitoso o error de transición
```

<!-- CODE-REF: DocuArchi.Api.Controllers.Workflow.Terminar.WorkflowTaskTerminationsController.CompleteAsync(System.Int64,MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskRequestDto,System.String?,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Workflow.Terminar.CompleteWorkflowTaskResponseDto>>> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskService.CompleteAsync(MiApp.Models.Models.Workflow.Terminar.CompleteWorkflowTaskCommand,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.Workflow.Terminar.CompleteWorkflowTaskServiceResult> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.IWorkflowTaskNotificationDispatcher.DispatchAsync(MiApp.Models.Models.Workflow.Terminar.TrustedWorkflowTaskNotificationReference,System.String,System.Int32,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationResult> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.DisabledWorkflowTaskNotificationDispatcher.DispatchAsync(MiApp.Models.Models.Workflow.Terminar.TrustedWorkflowTaskNotificationReference,System.String,System.Int32,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowTaskNotificationContextRepository.ResolveAsync(MiApp.Models.Models.Workflow.Terminar.TrustedWorkflowTaskNotificationReference,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationProjectionResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowTaskNotificationRecipientRepository.ResolveIndividualAsync(System.Int32,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationRecipient>> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.Workflow.Terminar.IWorkflowTaskNotificationRecipientRepository.ResolveGroupAsync(System.Int32,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationRecipient>> -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.IWorkflowTaskNotificationMessageComposer.Compose(MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationProjection) : MiApp.Services.Service.Workflow.Terminar.WorkflowTaskNotificationMessage -->
<!-- CODE-REF: MiApp.Services.Service.Workflow.Terminar.IWorkflowTaskEmailDispatchRequestFactory.Create(MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationProjection,System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Workflow.Terminar.WorkflowTaskNotificationRecipient>,MiApp.Services.Service.Workflow.Terminar.WorkflowTaskNotificationMessage) : MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto -->
<!-- CODE-REF: MiApp.Services.Service.Email.IServiceDespachoCorreo.SolicitarEnvioAsync(MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto,System.String,System.Int32,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto>> -->

# Funciones implementadas

| Repositorio | Clase/interfaz y función | Contrato exacto | Responsabilidad y errores |
|---|---|---|---|
| `DocuArchi.Api` | `WorkflowTaskTerminationsController.CompleteAsync` | `(long, CompleteWorkflowTaskRequestDto, string?, CancellationToken) -> Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>>` | Valida HTTP/claims, compone comando y conserva HTTP 200 ante alarma de correo |
| `MiApp.Services` | `CompleteWorkflowTaskService.CompleteAsync` | `(CompleteWorkflowTaskCommand, CancellationToken) -> Task<CompleteWorkflowTaskServiceResult>` | Ejecuta transición; solicita notificación solo después del commit; captura excepción poscommit |
| `MiApp.Services` | `IWorkflowTaskNotificationDispatcher.DispatchAsync` | `(TrustedWorkflowTaskNotificationReference, string, int, CancellationToken) -> Task<WorkflowTaskNotificationResult>` | Orquesta contexto, destinatarios, contenido y servicio de correo |
| `MiApp.Services` | `DisabledWorkflowTaskNotificationDispatcher.DispatchAsync` | `(TrustedWorkflowTaskNotificationReference, string, int, CancellationToken) -> Task<WorkflowTaskNotificationResult>` | Modo de rollout apagado; no realiza I/O y devuelve `NotRequested` |
| `MiApp.Repository` | `IWorkflowTaskNotificationContextRepository.ResolveAsync` | `(TrustedWorkflowTaskNotificationReference, string, CancellationToken) -> Task<WorkflowTaskNotificationProjectionResult>` | Lee estado ya confirmado y datos funcionales confiables; rechaza faltantes, ambiguos e identificadores dinámicos inválidos |
| `MiApp.Repository` | `IWorkflowTaskNotificationRecipientRepository.ResolveIndividualAsync` | `(int, string, CancellationToken) -> Task<IReadOnlyList<WorkflowTaskNotificationRecipient>>` | Devuelve el único usuario activo con correo válido |
| `MiApp.Repository` | `IWorkflowTaskNotificationRecipientRepository.ResolveGroupAsync` | `(int, string, CancellationToken) -> Task<IReadOnlyList<WorkflowTaskNotificationRecipient>>` | Devuelve integrantes activos, valida y deduplica correo |
| `MiApp.Services` | `IWorkflowTaskNotificationMessageComposer.Compose` | `(WorkflowTaskNotificationProjection) -> WorkflowTaskNotificationMessage` | Construye asunto, HTML codificado y texto; exige nombre para grupo |
| `MiApp.Services` | `IWorkflowTaskEmailDispatchRequestFactory.Create` | `(WorkflowTaskNotificationProjection, IReadOnlyList<WorkflowTaskNotificationRecipient>, WorkflowTaskNotificationMessage) -> SolicitudEnvioCorreoDto` | Construye trazabilidad y request sin asumir remitente/proveedor/tipo |
| `MiApp.Services` | `IServiceDespachoCorreo.SolicitarEnvioAsync` | `(SolicitudEnvioCorreoDto, string, int, CancellationToken) -> Task<AppResponses<RespuestaEnvioCorreoDto>>` | Valida, resuelve remitente empresarial, persiste outbox y publica |
| `MiApp.Services` | `IServiceDespachoCorreo.SolicitarEnvioAsync` (sobrecarga obsoleta) | `(SolicitudEnvioCorreoDto, string, CancellationToken) -> Task<AppResponses<RespuestaEnvioCorreoDto>>` | Puente binario/fuente para consumidores anteriores durante la secuencia multirrepositorio; delega con empresa `0` y termina en `EMAIL_COMPANY_REQUIRED` antes de repositorio o cola. Workflow no la utiliza |
| `MiApp.Repository` | `IRepositorioCorreo.ObtenerRemitentesEmpresaAsync` | `(int, string?, string, CancellationToken) -> Task<AppResponses<List<RaEmailConfiguracionEmpresa>>>` | Busca hasta dos remitentes activos para distinguir único/ambiguo |

Los métodos privados de mapeo y logging se verificaron en código, pero no forman contrato público ni aparecen como participantes de los diagramas.

## Ficha de la orquestación poscommit

Nombre: `CompleteWorkflowTaskService.CompleteAsync`.

Ruta: `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`.

Parametros: `CompleteWorkflowTaskCommand command`; `CancellationToken cancellationToken`.

Retorno: `Task<CompleteWorkflowTaskServiceResult>`.

Dependencias: preparación, reglas, UoW, repositorios de transición y `IWorkflowTaskNotificationDispatcher`; DI siempre resuelve la implementación real o la inerte.

Observabilidad: logs estructurados con request, tarea, estado creado, `MessageId` y código; contenido sensible excluido.

Pruebas: `CompleteWorkflowTaskServiceTests` cubre commit, rollback, Final, rechazo, excepción y replay.

## Ficha del dispatcher

Nombre: `WorkflowTaskNotificationDispatcher.DispatchAsync`.

Ruta: `MiApp.Services/Service/Workflow/Terminar/WorkflowTaskNotificationDispatcher.cs`.

Parametros: `TrustedWorkflowTaskNotificationReference reference`; `string workflowAlias`; `int companyId`; `CancellationToken cancellationToken`.

Retorno: `Task<WorkflowTaskNotificationResult>`.

Dependencias: repositorios de contexto/destinatarios, compositor, fábrica e `IServiceDespachoCorreo`.

Observabilidad: devuelve códigos sanitizados; el servicio invocador registra el resultado.

Pruebas: `WorkflowTaskNotificationDispatcherTests` cubre destinos y cuatro clases de respuesta de correo.

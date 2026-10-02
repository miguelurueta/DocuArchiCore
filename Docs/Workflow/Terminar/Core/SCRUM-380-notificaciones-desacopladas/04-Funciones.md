# Funciones implementadas

| Repositorio | Clase/interfaz y función | Contrato exacto | Responsabilidad y errores |
|---|---|---|---|
| `DocuArchi.Api` | `WorkflowTaskTerminationsController.CompleteAsync` | `(long, CompleteWorkflowTaskRequestDto, string?, CancellationToken) -> Task<ActionResult<AppResponses<CompleteWorkflowTaskResponseDto>>>` | Valida HTTP/claims, compone comando y conserva HTTP 200 ante alarma de correo |
| `MiApp.Services` | `CompleteWorkflowTaskService.CompleteAsync` | `(CompleteWorkflowTaskCommand, CancellationToken) -> Task<CompleteWorkflowTaskServiceResult>` | Ejecuta transición; solicita notificación solo después del commit; captura excepción poscommit |
| `MiApp.Services` | `IWorkflowTaskNotificationDispatcher.DispatchAsync` | `(TrustedWorkflowTaskNotificationReference, string, int, CancellationToken) -> Task<WorkflowTaskNotificationResult>` | Orquesta contexto, destinatarios, contenido y servicio de correo |
| `MiApp.Repository` | `IWorkflowTaskNotificationContextRepository.ResolveAsync` | `(TrustedWorkflowTaskNotificationReference, string, CancellationToken) -> Task<WorkflowTaskNotificationProjectionResult>` | Lee estado ya confirmado y datos funcionales confiables; rechaza faltantes, ambiguos e identificadores dinámicos inválidos |
| `MiApp.Repository` | `IWorkflowTaskNotificationRecipientRepository.ResolveIndividualAsync` | `(int, string, CancellationToken) -> Task<IReadOnlyList<WorkflowTaskNotificationRecipient>>` | Devuelve el único usuario activo con correo válido |
| `MiApp.Repository` | `IWorkflowTaskNotificationRecipientRepository.ResolveGroupAsync` | `(int, string, CancellationToken) -> Task<IReadOnlyList<WorkflowTaskNotificationRecipient>>` | Devuelve integrantes activos, valida y deduplica correo |
| `MiApp.Services` | `IWorkflowTaskNotificationMessageComposer.Compose` | `(WorkflowTaskNotificationProjection) -> WorkflowTaskNotificationMessage` | Construye asunto, HTML codificado y texto; exige nombre para grupo |
| `MiApp.Services` | `IWorkflowTaskEmailDispatchRequestFactory.Create` | `(WorkflowTaskNotificationProjection, IReadOnlyList<WorkflowTaskNotificationRecipient>, WorkflowTaskNotificationMessage) -> SolicitudEnvioCorreoDto` | Construye trazabilidad y request sin asumir remitente/proveedor/tipo |
| `MiApp.Services` | `IServiceDespachoCorreo.SolicitarEnvioAsync` | `(SolicitudEnvioCorreoDto, string, int, CancellationToken) -> Task<AppResponses<RespuestaEnvioCorreoDto>>` | Valida, resuelve remitente empresarial, persiste outbox y publica |
| `MiApp.Repository` | `IRepositorioCorreo.ObtenerRemitentesEmpresaAsync` | `(int, string?, string, CancellationToken) -> Task<AppResponses<List<RaEmailConfiguracionEmpresa>>>` | Busca hasta dos remitentes activos para distinguir único/ambiguo |

Los métodos privados de mapeo y logging se verificaron en código, pero no forman contrato público ni aparecen como participantes de los diagramas.

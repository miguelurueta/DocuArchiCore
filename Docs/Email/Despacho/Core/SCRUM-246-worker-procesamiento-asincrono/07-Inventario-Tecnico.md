# Inventario técnico compilado — Worker y contratos compartidos

Subconjunto hist?rico del Worker; inventario integral actual: [07-Inventario-Email-Completo.md](07-Inventario-Email-Completo.md). Generado desde los ensamblados del proyecto principal. Incluye interfaces, implementaciones y DTO/modelos inspeccionados. Los tipos y firmas conservan nulabilidad, opcionalidad y sobrecargas; las propiedades incluyen validaciones declaradas. No acredita comportamiento por sí solo.

| Repositorio | Archivo | Propietario | Tipo | Firma |
|---|---|---|---|---|
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | type | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | method | ConsumirAsync(ct: CancellationToken): Task |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | method | ProcessMessageAsync(args: ProcessMessageEventArgs): Task |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | method | DisposeAsync(): ValueTask |
| MiApp.Services | Service/Email/Queue/AzureServiceBusEmailConsumer.cs | MiApp.Services.Service.Email.Queue.AzureServiceBusEmailConsumer | constructor | .ctor(options: IOptions<EmailQueueOptions>, scopeFactory: IServiceScopeFactory, logger: ILogger<AzureServiceBusEmailConsumer>, dispatchOptions: IOptions<EmailDispatchOptions>, clientOverride: ServiceBusClient? = default, status: EmailWorkerStatus? = default): No aplica |
| MiApp.Services | Service/Email/Queue/EmailWorkerTelemetry.cs | MiApp.Services.Service.Email.Queue.EmailWorkerTelemetry | type | MiApp.Services.Service.Email.Queue.EmailWorkerTelemetry |
| MiApp.Services | Service/Email/Queue/EmailWorkerTelemetry.cs | MiApp.Services.Service.Email.Queue.EmailWorkerTelemetry | method | MeasureAsync<T>(stage: string, action: Func<Task<T>>): Task<T> |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | type | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | method | RecordProviderFailure(error: Exception, outboxId: int): EmailProviderFailureDiagnostic |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | method | ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | constructor | .ctor(repository: IRepositorioCorreo, providers: IEmailProviderResolver, options: IOptions<EmailQueueOptions>, attachmentStore: IEmailAttachmentStore?, attachmentOptions: IOptions<EmailAttachmentOptions>?): No aplica |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | constructor | .ctor(repository: IRepositorioCorreo, providers: IEmailProviderResolver, options: IOptions<EmailQueueOptions>): No aplica |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.ProcesadorMensajeCorreo | constructor | .ctor(repository: IRepositorioCorreo, providers: IEmailProviderResolver, options: IOptions<EmailQueueOptions>, attachmentStore: IEmailAttachmentStore?, attachmentOptions: IOptions<EmailAttachmentOptions>?, logger: ILogger<ProcesadorMensajeCorreo>): No aplica |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | type | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | method | FromException(error: Exception): EmailProviderFailureDiagnostic |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | method | TypeCode(error: Exception): string |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | constructor | .ctor(Stage: string, ExceptionType: string, CauseType: string, HttpStatus: Nullable<int>, SocketCode: string?, TransportCode: string?, RequestId: string?): No aplica |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | constructor | .ctor(original: EmailProviderFailureDiagnostic): No aplica |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | property | EqualityContract: Type;  |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | property | Stage: string;  |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | property | ExceptionType: string;  |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | property | CauseType: string;  |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | property | HttpStatus: Nullable<int>;  |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | property | SocketCode: string?;  |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | property | TransportCode: string?;  |
| MiApp.Services | Service/Email/Queue/EmailProviderFailureDiagnostic.cs | MiApp.Services.Service.Email.Queue.EmailProviderFailureDiagnostic | property | RequestId: string?;  |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo | type | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo |
| MiApp.Services | Service/Email/Queue/ProcesadorMensajeCorreo.cs | MiApp.Services.Service.Email.Queue.IProcesadorMensajeCorreo | method | ProcesarAsync(mensaje: EmailQueueMessageV1, entrega: int, alias: string, ct: CancellationToken): Task<ResultadoMensajeCorreo> |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | type | MiApp.Services.Service.Email.Queue.EmailQueueOptions |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | method | IsValid(): bool |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | constructor | .ctor(): No aplica |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | LogicalQueueName: string;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | QueueName: string;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | DeadLetterQueueName: string;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | MaxRetries: Nullable<int>;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | RetryDelaySeconds: Nullable<int>;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | PrefetchCount: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | MaxConcurrentCalls: Nullable<int>;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | BrokerPrefetchCount: Nullable<int>;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | MaxProcessingAttempts: Nullable<int>;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | HandlerTimeoutSeconds: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | MaxAutoLockRenewalSeconds: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | ShutdownTimeoutSeconds: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | EffectiveMaxDeliveries: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | EffectiveMaxProcessingAttempts: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | EffectiveMaxConcurrentCalls: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | EffectivePrefetchCount: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | RecoveryIntervalSeconds: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | RecoveryStaleAfterSeconds: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | RecoveryPageSize: int;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | UseAzureServiceBus: bool;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | ConnectionString: string?;  |
| MiApp.Services | Service/Email/Queue/EmailQueueOptions.cs | MiApp.Services.Service.Email.Queue.EmailQueueOptions | property | FullyQualifiedNamespace: string?;  |
| MiApp.Services | Service/Email/Queue/EmailDispatchWorkerHostedService.cs | MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService | type | MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService |
| MiApp.Services | Service/Email/Queue/EmailDispatchWorkerHostedService.cs | MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService | method | ExecuteAsync(stoppingToken: CancellationToken): Task |
| MiApp.Services | Service/Email/Queue/EmailDispatchWorkerHostedService.cs | MiApp.Services.Service.Email.Queue.EmailDispatchWorkerHostedService | constructor | .ctor(scopeFactory: IServiceScopeFactory, logger: ILogger<EmailDispatchWorkerHostedService>): No aplica |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | type | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | method | RecuperarAsync(defaultDbAlias: string, ct: CancellationToken): Task<int> |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryService.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryService | constructor | .ctor(repository: IRepositorioCorreo, queue: IServicioColaCorreo, options: IOptions<EmailQueueOptions>, logger: ILogger<EmailOutboxRecoveryService>, dispatchOptions: IOptions<EmailDispatchOptions>): No aplica |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryWorker.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker | type | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryWorker.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker | method | ExecuteAsync(ct: CancellationToken): Task |
| MiApp.Services | Service/Email/Queue/EmailOutboxRecoveryWorker.cs | MiApp.Services.Service.Email.Queue.EmailOutboxRecoveryWorker | constructor | .ctor(scopeFactory: IServiceScopeFactory, options: IOptions<EmailQueueOptions>, logger: ILogger<EmailOutboxRecoveryWorker>, dispatchOptions: IOptions<EmailDispatchOptions>): No aplica |
| MiApp.Services | Service/Email/Queue/EmailWorkerHealthCheck.cs | MiApp.Services.Service.Email.Queue.EmailWorkerHealthCheck | type | MiApp.Services.Service.Email.Queue.EmailWorkerHealthCheck |
| MiApp.Services | Service/Email/Queue/EmailWorkerHealthCheck.cs | MiApp.Services.Service.Email.Queue.EmailWorkerHealthCheck | method | CheckHealthAsync(context: HealthCheckContext, ct: CancellationToken = default): Task<HealthCheckResult> |
| MiApp.Services | Service/Email/Queue/EmailWorkerHealthCheck.cs | MiApp.Services.Service.Email.Queue.EmailWorkerHealthCheck | constructor | .ctor(repository: IRepositorioCorreo, options: IOptions<EmailQueueOptions>, dispatch: IOptions<EmailDispatchOptions>, status: EmailWorkerStatus): No aplica |
| MiApp.Services | Service/Email/Queue/EmailWorkerHealthCheck.cs | MiApp.Services.Service.Email.Queue.EmailWorkerStatus | type | MiApp.Services.Service.Email.Queue.EmailWorkerStatus |
| MiApp.Services | Service/Email/Queue/EmailWorkerHealthCheck.cs | MiApp.Services.Service.Email.Queue.EmailWorkerStatus | method | SetRunning(value: bool): void |
| MiApp.Services | Service/Email/Queue/EmailWorkerHealthCheck.cs | MiApp.Services.Service.Email.Queue.EmailWorkerStatus | constructor | .ctor(): No aplica |
| MiApp.Services | Service/Email/Queue/EmailWorkerHealthCheck.cs | MiApp.Services.Service.Email.Queue.EmailWorkerStatus | property | IsRunning: bool;  |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | type | MiApp.Services.Service.Email.IEmailProvider |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | method | SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult> |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProvider | property | ProviderCode: string;  |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | type | MiApp.Services.Service.Email.EmailProviderResult |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | constructor | .ctor(Success: bool, ProviderMessageId: string? = default, ErrorCode: string? = default, ErrorMessage: string? = default): No aplica |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | constructor | .ctor(original: EmailProviderResult): No aplica |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | property | EqualityContract: Type;  |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | property | Success: bool;  |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | property | ProviderMessageId: string?;  |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | property | ErrorCode: string?;  |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | property | ErrorMessage: string?;  |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResult | property | PermanentFailure: bool;  |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProviderResolver | type | MiApp.Services.Service.Email.IEmailProviderResolver |
| MiApp.Services | Service/Email/IEmailProvider.cs | MiApp.Services.Service.Email.IEmailProviderResolver | method | Resolve(providerCode: string): IEmailProvider |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | type | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | method | SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult> |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | method | SendWithAttachmentsAsync(outbox: RaEmailOutbox, attachments: IReadOnlyList<EmailAttachmentContent>, ct: CancellationToken): Task<EmailProviderResult> |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | method | SendCoreAsync(outbox: RaEmailOutbox, attachments: IReadOnlyList<EmailAttachmentContent>, ct: CancellationToken): Task<EmailProviderResult> |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | method | CreateClient(options: EmailAcsOptions): EmailClient |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | method | IsAddress(value: string?, maximumLength: int): bool |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | method | TryParseRecipients(json: string?, out addresses: List<EmailAddress>): bool |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | constructor | .ctor(options: IOptions<EmailAcsOptions>, logger: ILogger<AzureCommunicationServicesEmailProvider>, client: EmailClient? = default): No aplica |
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider | property | ProviderCode: string;  |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.CertimailEmailProvider | type | MiApp.Services.Service.Email.CertimailEmailProvider |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.CertimailEmailProvider | method | SendAsync(outbox: RaEmailOutbox, ct: CancellationToken): Task<EmailProviderResult> |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.CertimailEmailProvider | constructor | .ctor(): No aplica |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.CertimailEmailProvider | property | ProviderCode: string;  |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResolver | type | MiApp.Services.Service.Email.EmailProviderResolver |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResolver | method | Resolve(providerCode: string): IEmailProvider |
| MiApp.Services | Service/Email/CertimailEmailProvider.cs | MiApp.Services.Service.Email.EmailProviderResolver | constructor | .ctor(providers: IEnumerable<IEmailProvider>): No aplica |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | type | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | constructor | .ctor(): No aplica |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | IdEmailOutbox: long;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | MessageId: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | CorrelationId: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | CodigoProceso: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | EntidadNegocio: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | IdEntidadNegocio: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | NumeroRadicado: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | ReferenciaFuncional: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | ProveedorEnvio: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | TipoEnvio: string;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | RequiereCertificado: int;  |
| MiApp.DTOs | DTOs/Email/Queue/EmailQueueMessageV1.cs | MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1 | property | CreatedAtUtc: DateTime;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | type | MiApp.Models.Models.Email.RaEmailOutbox |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | constructor | .ctor(): No aplica |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | CantidadAdjuntos: int;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | HashManifiestoAdjuntos: string?; MaxLength(64) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | IdEmailOutbox: int; Key() |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | IdEmailProceso: Nullable<int>;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | CodigoProceso: string?; MaxLength(80) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | EntidadNegocio: string?; MaxLength(100) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | IdEntidadNegocio: string?; MaxLength(100) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | NumeroRadicado: string?; MaxLength(80) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | ReferenciaFuncional: string?; MaxLength(150) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | MessageId: string; Required(), MaxLength(80) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | CorrelationId: string; Required(), MaxLength(120) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | IdempotencyKey: string?; MaxLength(180) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | ProveedorEnvio: string; Required(), MaxLength(50) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | TipoEnvio: string; Required(), MaxLength(50) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | RequiereCertificado: int;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | FromEmail: string; Required(), MaxLength(255) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | FromName: string?; MaxLength(255) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | ToEmails: string; Required() |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | CcEmails: string?;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | BccEmails: string?;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | Subject: string; Required(), MaxLength(500) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | HtmlBody: string?;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | TextBody: string?;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | EstadoEnvio: string; Required(), MaxLength(50) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | Intento: int;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | ProviderMessageId: string?; MaxLength(150) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | QueuedAt: Nullable<DateTime>;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | LastAttemptAt: Nullable<DateTime>;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | SentAt: Nullable<DateTime>;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | DeliveredAt: Nullable<DateTime>;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | FailedAt: Nullable<DateTime>;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | ErrorCode: string?; MaxLength(120) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | ErrorMessage: string?;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | IdEmailOutboxOrigen: Nullable<int>;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | MessageIdOrigen: string?; MaxLength(80) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | TipoOperacion: string; Required(), MaxLength(30) |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | Estado: int;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | CreatedAt: DateTime;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | UpdatedAt: Nullable<DateTime>;  |
| MiApp.Models | Models/Email/RaEmailOutbox.cs | MiApp.Models.Models.Email.RaEmailOutbox | property | CreatedBy: string?; MaxLength(50) |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | type | MiApp.Repository.Repositorio.Email.IRepositorioCorreo |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerAdjuntosAsync(idEmailOutbox: int, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<List<RaEmailOutboxAdjunto>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | RegistrarDespachoConAdjuntosAtomicoAsync(outbox: RaEmailOutbox, reservation: RaEmailIdempotencia, initialState: RaEmailEstado, attachments: IReadOnlyList<RaEmailOutboxAdjunto>, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<int>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerRemitentesEmpresaAsync(idEmpresa: int, fromEmail: string?, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<List<RaEmailConfiguracionEmpresa>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | RegistrarDespachoAtomicoAsync(outbox: RaEmailOutbox, reservation: RaEmailIdempotencia, initialState: RaEmailEstado, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<int>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | RegistrarEnvioAtomicoAsync(entity: RaEmailOutbox, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<int>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerEnvioPorIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerProcesoAsync(codigoProceso: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProceso?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerProveedorAsync(codigoProveedor: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProveedor?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerTipoEnvioAsync(codigoTipoEnvio: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailTipoEnvio?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerEstadoCatalogoAsync(codigoEstado: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailEstadoCatalogo?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ExisteIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailIdempotencia?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | RegistrarOutboxAsync(entity: RaEmailOutbox, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<int>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | RegistrarIdempotenciaAsync(entity: RaEmailIdempotencia, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<int>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | RegistrarEstadoAsync(entity: RaEmailEstado, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<int>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ActualizarEstadoOutboxAsync(entity: RaEmailOutbox, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | RegistrarDlqAsync(entity: RaEmailDlq, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<int>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerDlqPorIdAsync(idEmailDlq: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailDlq?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ListarDlqPendientesAsync(codigoProceso: string?, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailDlq>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | MarcarDlqReprocesadoAsync(entity: RaEmailDlq, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | RegistrarEvidenciaCertificadaAsync(entity: RaEmailEvidenciaCertificada, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<int>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ActualizarEvidenciaCertificadaAsync(entity: RaEmailEvidenciaCertificada, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerOutboxPorMessageIdAsync(messageId: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerOutboxPorIdAsync(idEmailOutbox: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerOutboxPendientePublicacionAsync(pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailOutbox>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerOutboxPorRadicadoAsync(numeroRadicado: string, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailOutbox>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerOutboxPorEntidadAsync(codigoProceso: string, entidadNegocio: string, idEntidadNegocio: string, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailOutbox>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerOutboxPorCorrelationIdAsync(correlationId: string, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailOutbox>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerOutboxPorReferenciaFuncionalAsync(referenciaFuncional: string, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailOutbox>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerEstadosPorRadicadoAsync(numeroRadicado: string, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailEstado>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerEstadosPorMessageIdAsync(messageId: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailEstado>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerEstadosPorEntidadAsync(codigoProceso: string, entidadNegocio: string, idEntidadNegocio: string, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailEstado>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerEvidenciasPorRadicadoAsync(numeroRadicado: string, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailEvidenciaCertificada>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerEvidenciasPorMessageIdAsync(messageId: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailEvidenciaCertificada>>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | method | ObtenerDlqPorRadicadoAsync(numeroRadicado: string, page: int, pageSize: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<List<RaEmailDlq>>> |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | type | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | method | PrepareAsync(request: EmailAttachmentSourceRequest, context: EmailAttachmentContext, ct: CancellationToken): Task<string> |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | method | DescribeAsync(reference: string, context: EmailAttachmentContext, ct: CancellationToken): Task<PreparedEmailAttachment> |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | method | ReadVerifiedAsync(metadata: RaEmailOutboxAdjunto, ct: CancellationToken): Task<EmailAttachmentContent> |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | method | Resolve(reference: string, extension: string): string |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | method | EnsureEnabled(): void |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | method | ValidateContext(context: EmailAttachmentContext): void |
| MiApp.Services | Service/Email/Attachments/FileEmailAttachmentStore.cs | MiApp.Services.Service.Email.Attachments.FileEmailAttachmentStore | constructor | .ctor(settings: IOptions<EmailAttachmentOptions>, source: IEmailAttachmentSource, scanner: IEmailAttachmentScanner): No aplica |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | type | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | method | PrepareAsync(request: EmailAttachmentSourceRequest, context: EmailAttachmentContext, ct: CancellationToken): Task<string> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | method | DescribeAsync(reference: string, context: EmailAttachmentContext, ct: CancellationToken): Task<PreparedEmailAttachment> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | method | ReadVerifiedAsync(metadata: RaEmailOutboxAdjunto, ct: CancellationToken): Task<EmailAttachmentContent> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider | type | MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentProvider | method | SendWithAttachmentsAsync(outbox: RaEmailOutbox, attachments: IReadOnlyList<EmailAttachmentContent>, ct: CancellationToken): Task<EmailProviderResult> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent | type | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent | constructor | .ctor(FileName: string, ContentType: string, Bytes: Byte[]): No aplica |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent | constructor | .ctor(original: EmailAttachmentContent): No aplica |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent | property | EqualityContract: Type;  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent | property | FileName: string;  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent | property | ContentType: string;  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentContent | property | Bytes: Byte[];  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | type | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | method | IsValid(): bool |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | constructor | .ctor(): No aplica |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | property | Enabled: bool;  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | property | StorageRoot: string;  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | property | MaxAttachments: int;  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | property | MaxFileBytes: long;  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | property | MaxEncodedMessageBytes: long;  |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentOptions.cs | MiApp.Services.Service.Email.Attachments.EmailAttachmentOptions | property | AllowedContentTypes: string[];  |
| MiApp.Services | Service/Email/Attachments/ClamAvEmailAttachmentScanner.cs | MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner | type | MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner |
| MiApp.Services | Service/Email/Attachments/ClamAvEmailAttachmentScanner.cs | MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner | method | IsSafeAsync(content: Stream, contentType: string, ct: CancellationToken): Task<bool> |
| MiApp.Services | Service/Email/Attachments/ClamAvEmailAttachmentScanner.cs | MiApp.Services.Service.Email.Attachments.ClamAvEmailAttachmentScanner | constructor | .ctor(settings: IOptions<EmailAttachmentScannerOptions>, attachmentSettings: IOptions<EmailAttachmentOptions>): No aplica |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | type | MiApp.Models.Models.Email.RaEmailOutboxAdjunto |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | constructor | .ctor(): No aplica |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | IdEmailOutboxAdjunto: long; Key() |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | IdEmailOutbox: int;  |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | ReferenciaArchivo: string; Required(), MaxLength(1024) |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | NombreArchivo: string; Required(), MaxLength(255) |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | TipoContenido: string; Required(), MaxLength(255) |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | TamanoBytes: long;  |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | HashSha256: string; Required(), StringLength(64) |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | Orden: int;  |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | RolAdjunto: string; Required(), MaxLength(20) |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | NombreGabineteOrigen: string?; MaxLength(10) |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | IdDocumentoOrigen: Nullable<long>;  |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | VersionOrigen: string?; MaxLength(100) |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | CreatedAt: DateTime;  |
| MiApp.Models | Models/Email/RaEmailOutboxAdjunto.cs | MiApp.Models.Models.Email.RaEmailOutboxAdjunto | property | CreatedBy: string; Required(), MaxLength(50) |

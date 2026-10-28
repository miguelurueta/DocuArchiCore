# Despacho HTTP, commit y publicacion

Convencion y limites: [alcance](../09-Alcance-y-Casos-De-Uso.md). Las flechas conceptuales describen decisiones; las llamadas de codigo usan firmas compiladas.

```mermaid
sequenceDiagram
    participant external_Cliente as Cliente autenticado [external]
    participant code_ControladorCorreo as ControladorCorreo [code]
    participant code_IClaimValidationService as IClaimValidationService [code]
    participant code_ServicioDespachoCorreo as ServicioDespachoCorreo [code]
    participant code_IEmailRecipientExistenceValidator as IEmailRecipientExistenceValidator [code]
    participant code_IRepositorioCorreo as IRepositorioCorreo [code]
    participant code_IIdempotencyKeyFactory as IIdempotencyKeyFactory [code]
    participant code_ServicioColaCorreo as ServicioColaCorreo [code]
    participant code_IMessageBus as IMessageBus [code]
    external_Cliente->>code_ControladorCorreo: EnviarAsync(request: SolicitudEnvioCorreoDto?, ct: CancellationToken): Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>>
    alt request nulo o CRLF en cabeceras
    code_ControladorCorreo-->>external_Cliente: [concept] HTTP 400 con AppResponses
    else request presente
    code_ControladorCorreo->>code_IClaimValidationService: ValidateClaim<T>(claimName: string): ClaimValidationResult<T>
    Note over code_ControladorCorreo,code_IClaimValidationService: [concept] defaulalias requerido y emp entero positivo, fallo devuelve 401
    code_ControladorCorreo->>code_ServicioDespachoCorreo: SolicitarEnvioAsync(solicitud: SolicitudEnvioCorreoDto, defaultDbAlias: string, idEmpresa: int, ct: CancellationToken = default): Task<AppResponses<RespuestaEnvioCorreoDto>>
    Note over code_ServicioDespachoCorreo: [concept] Empresa, opciones, alias configurado, contenido y todos los destinatarios, fallo previo a persistir
    opt EnableRecipientExistenceValidation
    code_ServicioDespachoCorreo->>code_IEmailRecipientExistenceValidator: ValidateAsync(emailAddresses: IReadOnlyCollection<string>, cancellationToken: CancellationToken): Task<EmailRecipientExistenceResult>
    Note over code_ServicioDespachoCorreo: [concept] No soportado: EMAIL_RECIPIENT_VALIDATION_UNAVAILABLE, invalidos: EMAIL_RECIPIENT_NOT_FOUND
    end
    code_ServicioDespachoCorreo->>code_IRepositorioCorreo: ObtenerProcesoAsync(codigoProceso: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProceso?>>
    Note over code_ServicioDespachoCorreo: [concept] Catalogo activo, radicado y entidad segun proceso, proveedor/tipo permitidos
    code_ServicioDespachoCorreo->>code_IRepositorioCorreo: ObtenerProveedorAsync(codigoProveedor: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProveedor?>>
    code_ServicioDespachoCorreo->>code_IRepositorioCorreo: ObtenerTipoEnvioAsync(codigoTipoEnvio: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailTipoEnvio?>>
    code_ServicioDespachoCorreo->>code_IRepositorioCorreo: ObtenerRemitentesEmpresaAsync(idEmpresa: int, fromEmail: string?, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<List<RaEmailConfiguracionEmpresa>>>
    alt cero o varios remitentes o configuracion invalida
    code_ServicioDespachoCorreo-->>code_ControladorCorreo: [concept] EMAIL_SENDER_NOT_CONFIGURED o EMAIL_SENDER_SELECTION_REQUIRED o EMAIL_SENDER_CONFIGURATION_INVALID
    else un remitente autorizado
    Note over code_ServicioDespachoCorreo: [concept] Snapshot FromEmail/FromName, clave con prefijo empresa y SHA256
    opt Llamada interna sin clave explicita
    code_ServicioDespachoCorreo->>code_IIdempotencyKeyFactory: Crear(correo: RaEmailOutbox, defaultDbAlias: string): string
    end
    code_ServicioDespachoCorreo->>code_IRepositorioCorreo: ObtenerEnvioPorIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>>
    alt existe reserva
    code_ServicioDespachoCorreo->>code_IIdempotencyKeyFactory: EsEquivalente(original: RaEmailOutbox, candidato: RaEmailOutbox, strict: bool): bool
    code_ServicioDespachoCorreo-->>code_ControladorCorreo: [concept] Replay equivalente 200 sin publicar, contenido cambiado 409
    else nuevo despacho
    code_ServicioDespachoCorreo->>code_IRepositorioCorreo: RegistrarDespachoAtomicoAsync(outbox: RaEmailOutbox, reservation: RaEmailIdempotencia, initialState: RaEmailEstado, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<int>>
    Note over code_IRepositorioCorreo: [concept] Outbox, reserva y estado inicial en un commit, duplicado consulta ganador y compara
    alt commit confirmado
    code_ServicioDespachoCorreo->>code_ServicioColaCorreo: PublicarAsync(mensaje: EmailQueueMessageV1, ct: CancellationToken): Task
    Note over code_ServicioColaCorreo: [concept] Outbox positivo, MessageId y CorrelationId requeridos, cancelacion se propaga
    code_ServicioColaCorreo->>code_IMessageBus: PublishAsync<T>(message: T, ct: CancellationToken): Task
    code_ServicioDespachoCorreo->>code_IRepositorioCorreo: ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>
    code_ServicioDespachoCorreo-->>code_ControladorCorreo: [concept] PUBLICADO condicional en DB, respuesta compatible ENVIANDO, no entrega
    else persistencia fallida
    code_ServicioDespachoCorreo-->>code_ControladorCorreo: [concept] EMAIL_REPOSITORY_ERROR sin publicacion
    end
    end
    end
    Note over code_ControladorCorreo,code_IMessageBus: [concept] Publicacion incierta devuelve 503 con persisted/recoveryRequired, cancelacion se propaga
    code_ControladorCorreo-->>external_Cliente: [concept] 200, 400, 401, 409, 500 o 503 segun MapStatus
    end
```

## Trazabilidad

| Repositorio | Ruta relativa | Simbolo |
|---|---|---|
| DocuArchi.Api | [Controllers/Email/Despacho/ControladorCorreo.cs](https://github.com/miguelurueta/DocuArchi.Api/blob/fb817bed74e51fdb2d5ff2123fb177beb620e891/Controllers/Email/Despacho/ControladorCorreo.cs) | `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` |
| MiApp.Services | [Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs) | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService` |
| MiApp.Services | [Service/Email/ServicioDespachoCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/ServicioDespachoCorreo.cs) | `MiApp.Services.Service.Email.ServicioDespachoCorreo` |
| MiApp.Services | [Service/Email/IEmailRecipientExistenceValidator.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IEmailRecipientExistenceValidator.cs) | `MiApp.Services.Service.Email.IEmailRecipientExistenceValidator` |
| MiApp.Repository | [Repositorio/Email/IRepositorioCorreo.cs](https://github.com/miguelurueta/MiApp.Repository/blob/fc6accf44d350b892ffd00cd7f3728ba3b6bc3a9/Repositorio/Email/IRepositorioCorreo.cs) | `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` |
| MiApp.Services | [Service/Email/IIdempotencyKeyFactory.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/IIdempotencyKeyFactory.cs) | `MiApp.Services.Service.Email.IIdempotencyKeyFactory` |
| MiApp.Services | [Service/Email/Queue/ServicioColaCorreo.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/ServicioColaCorreo.cs) | `MiApp.Services.Service.Email.Queue.ServicioColaCorreo` |
| MiApp.Services | [Service/Email/Queue/IMessageBus.cs](https://github.com/miguelurueta/MiApp.Services/blob/9c8dbc2dc007d7546fda92a4cde7e3aadcb9fe7a/Service/Email/Queue/IMessageBus.cs) | `MiApp.Services.Service.Email.Queue.IMessageBus` |

## Firmas participantes

| Propietario | Archivo | Firma exacta |
|---|---|---|
| `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` | DocuArchi.Api/`Controllers/Email/Despacho/ControladorCorreo.cs` | `EnviarAsync(request: SolicitudEnvioCorreoDto?, ct: CancellationToken): Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>>` |
| `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService` | MiApp.Services/`Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs` | `ValidateClaim<T>(claimName: string): ClaimValidationResult<T>` |
| `MiApp.Services.Service.Email.ServicioDespachoCorreo` | MiApp.Services/`Service/Email/ServicioDespachoCorreo.cs` | `SolicitarEnvioAsync(solicitud: SolicitudEnvioCorreoDto, defaultDbAlias: string, idEmpresa: int, ct: CancellationToken = default): Task<AppResponses<RespuestaEnvioCorreoDto>>` |
| `MiApp.Services.Service.Email.IEmailRecipientExistenceValidator` | MiApp.Services/`Service/Email/IEmailRecipientExistenceValidator.cs` | `ValidateAsync(emailAddresses: IReadOnlyCollection<string>, cancellationToken: CancellationToken): Task<EmailRecipientExistenceResult>` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ObtenerProcesoAsync(codigoProceso: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProceso?>>` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ObtenerProveedorAsync(codigoProveedor: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProveedor?>>` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ObtenerTipoEnvioAsync(codigoTipoEnvio: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailTipoEnvio?>>` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ObtenerRemitentesEmpresaAsync(idEmpresa: int, fromEmail: string?, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<List<RaEmailConfiguracionEmpresa>>>` |
| `MiApp.Services.Service.Email.IIdempotencyKeyFactory` | MiApp.Services/`Service/Email/IIdempotencyKeyFactory.cs` | `Crear(correo: RaEmailOutbox, defaultDbAlias: string): string` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ObtenerEnvioPorIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>>` |
| `MiApp.Services.Service.Email.IIdempotencyKeyFactory` | MiApp.Services/`Service/Email/IIdempotencyKeyFactory.cs` | `EsEquivalente(original: RaEmailOutbox, candidato: RaEmailOutbox, strict: bool): bool` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `RegistrarDespachoAtomicoAsync(outbox: RaEmailOutbox, reservation: RaEmailIdempotencia, initialState: RaEmailEstado, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<int>>` |
| `MiApp.Services.Service.Email.Queue.ServicioColaCorreo` | MiApp.Services/`Service/Email/Queue/ServicioColaCorreo.cs` | `PublicarAsync(mensaje: EmailQueueMessageV1, ct: CancellationToken): Task` |
| `MiApp.Services.Service.Email.Queue.IMessageBus` | MiApp.Services/`Service/Email/Queue/IMessageBus.cs` | `PublishAsync<T>(message: T, ct: CancellationToken): Task` |
| `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` | MiApp.Repository/`Repositorio/Email/IRepositorioCorreo.cs` | `ActualizarEstadoOutboxCondicionalAsync(entity: RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>` |
| `MiApp.Services.Service.Email.ServicioDespachoCorreo` | MiApp.Services/`Service/Email/ServicioDespachoCorreo.cs` | `Validate(request: SolicitudEnvioCorreoDto, out to: List<CorreoDestinatarioDto>, out cc: List<CorreoDestinatarioDto>, out bcc: List<CorreoDestinatarioDto>, out partial: bool): string?` |
| `MiApp.Services.Service.Email.ServicioDespachoCorreo` | MiApp.Services/`Service/Email/ServicioDespachoCorreo.cs` | `Validate.CleanRecipients(source: IReadOnlyList<CorreoDestinatarioDto>, destination: List<CorreoDestinatarioDto>): bool` |
| `MiApp.Services.Service.Email.ServicioDespachoCorreo` | MiApp.Services/`Service/Email/ServicioDespachoCorreo.cs` | `Replay(original: RaEmailOutbox, candidate: RaEmailOutbox, partial: bool, requestId: string): AppResponses<RespuestaEnvioCorreoDto>` |
| `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` | DocuArchi.Api/`Controllers/Email/Despacho/ControladorCorreo.cs` | `MapStatus(result: AppResponses<RespuestaEnvioCorreoDto>): int` |

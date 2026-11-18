# Solicitud HTTP, alias, remitente, idempotencia y publicación



Convención: `[CODE]` símbolo resuelto contra código; `[EXTERNAL]` actor/sistema externo; `[CONCEPT]` estado o regla, nunca método inventado. Las llamadas CODE incluyen tipos totalmente cualificados. Flechas discontinuas son resultados.

```mermaid
sequenceDiagram
  participant external_cliente as [EXTERNAL] Cliente HTTP con JWT
  participant code_controller as [CODE] DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo
  participant code_service as [CODE] MiApp.Services.Service.Email.ServicioDespachoCorreo
  participant code_repo as [CODE] MiApp.Repository.Repositorio.Email.IRepositorioCorreo
  participant code_context as [CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentContextAccessor
  participant code_store as [CODE] MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore
  participant code_queue as [CODE] MiApp.Services.Service.Email.Queue.IServicioColaCorreo
  external_cliente->>code_controller: EnviarAsync(request: MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto?, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto>>>
  Note over code_controller: [CONCEPT] null/CRLF -> 400, alias o emp inválidos -> 401, cancelación se propaga
  code_controller->>code_service: SolicitarEnvioAsync(solicitud: MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto, defaultDbAlias: string, idEmpresa: int, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto>>
  Note over code_service: [CONCEPT] Validar opciones, origen DA/WF explícito, destinatarios y contenido
  code_service->>code_repo: ObtenerProcesoAsync(codigoProceso: string, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailProceso?>>
  code_service->>code_repo: ObtenerProveedorAsync(codigoProveedor: string, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailProveedor?>>
  code_service->>code_repo: ObtenerTipoEnvioAsync(codigoTipoEnvio: string, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailTipoEnvio?>>
  code_service->>code_repo: ObtenerRemitentesEmpresaAsync(idEmpresa: int, fromEmail: string?, defaultDbAlias: string, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.Models.Models.Email.RaEmailConfiguracionEmpresa>>>
  Note over code_service: [CONCEPT] Catálogos activos, radicado/entidad requeridos y único remitente activo de emp
  opt Adjuntos por referencia
  code_service->>code_context: Get(request: MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto, alias: string, companyId: int): MiApp.Services.Service.Email.Attachments.EmailAttachmentContext
  code_service->>code_store: DescribeAsync(reference: string, context: MiApp.Services.Service.Email.Attachments.EmailAttachmentContext, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Attachments.PreparedEmailAttachment>
  end
  code_service->>code_repo: ObtenerEnvioPorIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailOutbox?>>
  alt Existe solicitud con la misma clave
    code_service-->>code_controller: [CONCEPT] Mismo contenido: replay, distinto: EMAIL_IDEMPOTENCY_CONFLICT
  else Solicitud nueva
  code_service->>code_repo: RegistrarDespachoConAdjuntosAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, reservation: MiApp.Models.Models.Email.RaEmailIdempotencia, initialState: MiApp.Models.Models.Email.RaEmailEstado, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailOutboxAdjunto>, defaultDbAlias: string, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<int>>
    Note over code_service: [CONCEPT] Duplicado concurrente: releer ganador y comparar, si no, error de repositorio
    alt Persistencia confirmada
  code_service->>code_queue: PublicarAsync(mensaje: MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task
  code_service->>code_repo: ActualizarEstadoOutboxCondicionalAsync(entity: MiApp.Models.Models.Email.RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>>
      code_service-->>code_controller: [CONCEPT] success=true, respuesta ENVIANDO, CAS de publicación busca PUBLICADO
    else Registro o publicación falla
      code_service-->>code_controller: [CONCEPT] Error controlado, si persistido y publicación incierta, recoveryRequired=true
    end
  end
  code_controller-->>external_cliente: [EXTERNAL] 200 o MapStatus: 400 / 403 / 409 / 500 / 503
  Note over code_controller: [CONCEPT] APIController y Authorize también pueden rechazar antes del método
```

## Trazabilidad

| Repositorio | Ruta relativa | Símbolo CODE | Firma exacta |
|---|---|---|---|
| DocuArchi.Api | Controllers/Email/Despacho/ControladorCorreo.cs | DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo | EnviarAsync(request: MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto?, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto>>> |
| MiApp.Services | Service/Email/ServicioDespachoCorreo.cs | MiApp.Services.Service.Email.ServicioDespachoCorreo | SolicitarEnvioAsync(solicitud: MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto, defaultDbAlias: string, idEmpresa: int, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Email.Core.RespuestaEnvioCorreoDto>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ObtenerProcesoAsync(codigoProceso: string, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailProceso?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ObtenerProveedorAsync(codigoProveedor: string, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailProveedor?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ObtenerTipoEnvioAsync(codigoTipoEnvio: string, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailTipoEnvio?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ObtenerRemitentesEmpresaAsync(idEmpresa: int, fromEmail: string?, defaultDbAlias: string, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.Models.Models.Email.RaEmailConfiguracionEmpresa>>> |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentContextAccessor | Get(request: MiApp.DTOs.DTOs.Email.Core.SolicitudEnvioCorreoDto, alias: string, companyId: int): MiApp.Services.Service.Email.Attachments.EmailAttachmentContext |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | DescribeAsync(reference: string, context: MiApp.Services.Service.Email.Attachments.EmailAttachmentContext, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.Email.Attachments.PreparedEmailAttachment> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ObtenerEnvioPorIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.Models.Models.Email.RaEmailOutbox?>> |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | RegistrarDespachoConAdjuntosAtomicoAsync(outbox: MiApp.Models.Models.Email.RaEmailOutbox, reservation: MiApp.Models.Models.Email.RaEmailIdempotencia, initialState: MiApp.Models.Models.Email.RaEmailEstado, attachments: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Email.RaEmailOutboxAdjunto>, defaultDbAlias: string, ct: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<int>> |
| MiApp.Services | Service/Email/Queue/IServicioColaCorreo.cs | MiApp.Services.Service.Email.Queue.IServicioColaCorreo | PublicarAsync(mensaje: MiApp.DTOs.DTOs.Email.Queue.EmailQueueMessageV1, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | ActualizarEstadoOutboxCondicionalAsync(entity: MiApp.Models.Models.Email.RaEmailOutbox, estadoEsperado: string, intentoEsperado: int, defaultDbAlias: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<bool>> |
| DocuArchi.Api | Controllers/Email/Despacho/ControladorCorreo.cs | DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo | DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo |
| MiApp.Services | Service/Email/ServicioDespachoCorreo.cs | MiApp.Services.Service.Email.ServicioDespachoCorreo | MiApp.Services.Service.Email.ServicioDespachoCorreo |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs | MiApp.Repository.Repositorio.Email.IRepositorioCorreo | MiApp.Repository.Repositorio.Email.IRepositorioCorreo |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentContextAccessor | MiApp.Services.Service.Email.Attachments.IEmailAttachmentContextAccessor |
| MiApp.Services | Service/Email/Attachments/EmailAttachmentContracts.cs | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore | MiApp.Services.Service.Email.Attachments.IEmailAttachmentStore |
| MiApp.Services | Service/Email/Queue/IServicioColaCorreo.cs | MiApp.Services.Service.Email.Queue.IServicioColaCorreo | MiApp.Services.Service.Email.Queue.IServicioColaCorreo |

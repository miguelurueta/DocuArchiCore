# Secuencia de despacho y alternativas

Las etiquetas son firmas declaradas completas, incluyendo retorno Task. Los argumentos efectivos se describen en las notas. La llamada genérica ValidateClaim<T> se instancia con string para ambos claims. Las validaciones de existencia de buzón son opcionales y se detallan en el flujo completo.

Convención y alcance: [01-Resumen](../01-Resumen.md). Firmas y propiedades: [inventario](../07-Inventario-Tecnico.md).

```mermaid
sequenceDiagram
  participant external_Client as Cliente HTTP [external]
  participant code_Controller as ControladorCorreo [code]
  participant code_Claim as IClaimValidationService [code]
  participant code_Service as ServicioDespachoCorreo [code]
  participant code_Repository as IRepositorioCorreo [code]
  participant code_Factory as IIdempotencyKeyFactory [code]
  participant code_Queue as IServicioColaCorreo [code]
external_Client->>code_Controller: EnviarAsync(request: SolicitudEnvioCorreoDto?, ct: CancellationToken): Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>>
alt request nulo
code_Controller-->>external_Client: [concept] 400 EMAIL_REQUEST_INVALID
else request presente
code_Controller->>code_Controller: ContainsHeaderInjection(request: SolicitudEnvioCorreoDto): bool
alt CRLF en encabezados
code_Controller-->>external_Client: [concept] 400 EMAIL_CRLF_INVALID
else sin CRLF
code_Controller->>code_Claim: ValidateClaim<T>(claimName: string): ClaimValidationResult<T>
Note over code_Controller,code_Claim: T=string, claimName=defaulalias, después claimName=emp
alt alias inválido o empresa no entera positiva
code_Controller-->>external_Client: [concept] 401 EMAIL_ALIAS_REQUIRED o EMAIL_EMPRESA_REQUIRED
else claims válidos
code_Controller->>code_Service: SolicitarEnvioAsync(solicitud: SolicitudEnvioCorreoDto, defaultDbAlias: string, idEmpresa: int, ct: CancellationToken = default): Task<AppResponses<RespuestaEnvioCorreoDto>>
code_Service->>code_Service: Validate(request: SolicitudEnvioCorreoDto, out to: List<CorreoDestinatarioDto>, out cc: List<CorreoDestinatarioDto>, out bcc: List<CorreoDestinatarioDto>, out partial: bool): string?
alt solicitud inválida u opciones inválidas
code_Service-->>code_Controller: [concept] AppResponses error
else solicitud válida
code_Service->>code_Repository: ObtenerProcesoAsync(codigoProceso: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProceso?>>
code_Service->>code_Repository: ObtenerProveedorAsync(codigoProveedor: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailProveedor?>>
code_Service->>code_Repository: ObtenerTipoEnvioAsync(codigoTipoEnvio: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailTipoEnvio?>>
code_Service->>code_Repository: ObtenerRemitentesEmpresaAsync(idEmpresa: int, fromEmail: string?, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<List<RaEmailConfiguracionEmpresa>>>
code_Service->>code_Repository: ObtenerEnvioPorIdempotenciaAsync(idempotencyKey: string, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<RaEmailOutbox?>>
Note over code_Service,code_Repository: Validar cada resultado y detener ante fallo, remitente único activo de emp
alt idempotencia existente
code_Service->>code_Factory: EsEquivalente(original: RaEmailOutbox, candidato: RaEmailOutbox, strict: bool): bool
code_Service-->>code_Controller: [concept] replay equivalente o EMAIL_IDEMPOTENCY_CONFLICT
else solicitud nueva
code_Service->>code_Repository: RegistrarDespachoAtomicoAsync(outbox: RaEmailOutbox, reservation: RaEmailIdempotencia, initialState: RaEmailEstado, defaultDbAlias: string, ct: CancellationToken = default): Task<AppResponses<int>>
alt duplicado concurrente
Note over code_Service,code_Repository: ObtenerEnvioPorIdempotenciaAsync y Replay del ganador
else persistencia confirmada
code_Service->>code_Queue: PublicarAsync(mensaje: EmailQueueMessageV1, ct: CancellationToken): Task
alt excepción de publicación
code_Service-->>code_Controller: [concept] EMAIL_QUEUE_PUBLISH_ERROR con persisted y recoveryRequired
else publicación aceptada
code_Service->>code_Repository: ActualizarEstadoOutboxAsync(entity: RaEmailOutbox, defaultDbAlias: string, cancellationToken: CancellationToken = default): Task<AppResponses<bool>>
Note over code_Service,code_Repository: ENVIANDO, si success=false registra warning y conserva éxito
code_Service-->>code_Controller: [concept] éxito de publicación
end
end
end
end
code_Controller->>code_Controller: MapStatus(result: AppResponses<RespuestaEnvioCorreoDto>): int
Note over code_Controller: MapStatus solo si result.success=false, añade meta.RequestId y xRequestId
code_Controller-->>external_Client: [concept] 200 o 400/409/503/500 según primer AppError
end
end
end
Note over code_Controller,code_Service: OperationCanceledException se propaga, no tiene HTTP fijo definido aquí
Note over code_Controller: Excepción inesperada captura ILogger.LogError(ex,...) y retorna 500 seguro
```

## Trazabilidad

| Símbolo del diagrama | Repositorio | Archivo relativo | Clase o interfaz |
|---|---|---|---|
| external_Client | No aplica | No aplica | external: Cliente HTTP [external] |
| code_Controller | DocuArchi.Api | `Controllers/Email/Despacho/ControladorCorreo.cs` | `DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo` |
| code_Claim | MiApp.Services | `Service/Seguridad/Autorizacion/CurrentClaim/ClaimValidationService.cs` | `MiApp.Services.Service.Seguridad.Autorizacion.CurrentClaim.IClaimValidationService` |
| code_Service | MiApp.Services | `Service/Email/ServicioDespachoCorreo.cs` | `MiApp.Services.Service.Email.ServicioDespachoCorreo` |
| code_Repository | MiApp.Repository | `Repositorio/Email/IRepositorioCorreo.cs` | `MiApp.Repository.Repositorio.Email.IRepositorioCorreo` |
| code_Factory | MiApp.Services | `Service/Email/IIdempotencyKeyFactory.cs` | `MiApp.Services.Service.Email.IIdempotencyKeyFactory` |
| code_Queue | MiApp.Services | `Service/Email/Queue/IServicioColaCorreo.cs` | `MiApp.Services.Service.Email.Queue.IServicioColaCorreo` |

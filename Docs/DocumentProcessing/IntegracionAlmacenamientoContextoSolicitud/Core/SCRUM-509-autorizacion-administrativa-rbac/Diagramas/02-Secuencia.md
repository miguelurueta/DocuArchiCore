# A01 — GET /api/document-processing/storage/policy | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

Recorrido contrastado con las fuentes del alcance; firmas exactas obtenidas por Roslyn. La decision de capacidad aparece en la guarda real, y la frontera HTTP incluye callback, correlacion, validacion, proyeccion de error y finally. El permiso de menu no participa.

```mermaid
sequenceDiagram
  participant external_Cliente as Consumidor autenticado [external]
  participant code_Filtro as StorageProcessingHttpBoundaryAttribute [code]
  participant code_Sesion as CurrentUserService [code]
  participant code_Errores as StorageProcessingApiErrors [code]
  participant code_Api as StorageProcessingController [code]
  participant code_Servicio as StorageProcessingAdministrationService [code]
  participant external_DB as MySQL InnoDB [external]
  participant code_Politicas as StorageProcessingPolicyRepository [code]
  participant code_P2 as StorageProcessingAdministrativeReadRepository [code]
  participant code_ResolverPolitica as StorageProcessingPolicyResolver [code]
  participant external_Logs as ILogger y proveedor de logs [external]
  Note over external_Cliente,code_Filtro: JWT y Authorize se ejecutan antes de MVC, sin JWT la respuesta es 401
  external_Cliente->>code_Filtro: OnActionExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate): System.Threading.Tasks.Task
  code_Filtro->>code_Filtro: ResolverCorrelacion(http: Microsoft.AspNetCore.Http.HttpContext): string
  code_Filtro->>code_Filtro: TieneConsultaPermitida(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, action: Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor): bool
  alt ModelState invalido o selector query ajeno
  Note over code_Filtro: 400, codigo de validacion correspondiente al action, causa disponible preservada y saneada
  code_Filtro->>code_Filtro: CrearRechazo(code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null): Microsoft.AspNetCore.Mvc.ObjectResult
  code_Filtro->>code_Errores: CrearError<T>(code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Errores->>code_Errores: ResolverDescriptor(code: string): MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor
  code_Filtro->>code_Errores: ResolverDescriptor(code: string): MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor
  else Binding publico valido
  actor external_Cliente as Consumidor autenticado [external]
  code_Filtro->>code_Api: ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>>>
  code_Api->>code_Servicio: ConsultarPoliticaAsync(request: MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyQueryDto, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto>
  code_Servicio->>code_Servicio: AcreditarAdministrador(permisoRequerido: string): int
  Note over code_Servicio,code_Sesion: Capacidad exacta ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR
  code_Servicio->>code_Sesion: HasPermission(permission: string): bool
  alt Capacidad ausente, historica o distinta
  Note over code_Servicio,code_Filtro: Se lanza StorageProcessingException antes de datos, executed.Exception llega al callback
  code_Filtro->>code_Errores: ResolverCodigoPublico(error: System.Exception): string
  Note over code_Filtro: 403 STORAGE_PROCESSING_ADMIN_REQUIRED, causa disponible preservada y saneada
  code_Filtro->>code_Filtro: CrearRechazo(code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null): Microsoft.AspNetCore.Mvc.ObjectResult
  code_Filtro->>code_Errores: CrearError<T>(code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Errores->>code_Errores: ResolverDescriptor(code: string): MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor
  code_Filtro->>code_Errores: ResolverDescriptor(code: string): MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor
  else Capacidad exacta presente
  code_Servicio->>code_Sesion: ResolveUsuarioIdOrThrow(): int
  code_Servicio->>code_Servicio: ResolverAmbito(): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
  code_Servicio->>code_Sesion: ResolveAliasOrThrow(): string
  code_Servicio->>code_Servicio: ResolverGabineteAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<string>
  code_Servicio->>code_Politicas: GetAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?>
  Note over code_Politicas: Lectura base y, si corresponde, override del gabinete
  code_Politicas->>external_DB: SELECT ra_docproc_storage_policy por scope y cabinet [external]
  external_DB-->>code_Politicas: Resultado de persistencia o causa interna preservada [external]
  code_Servicio->>code_Servicio: ResolverPoliticaAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, basis: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinet: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy>
  opt Politica habilitada y profileKey disponible
  code_Servicio->>code_P2: ConsultarPerfilConfiguradoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, profileKey: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?>
  code_P2->>external_DB: SELECT ra_ocr_profile_config por clave configurada [external]
  opt Perfil existente
  code_Servicio->>code_P2: ConsultarMotorConfiguradoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, engineId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?>
  code_P2->>external_DB: SELECT ra_ocr_engine_config del perfil [external]
  end
  end
  code_Servicio->>code_ResolverPolitica: Resolve(basePolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinetPolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, profile: MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?, engine: MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy
  code_Servicio->>code_Servicio: ProyectarPolitica(cabinet: string, basis: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, cabinetPolicy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicy?, effective: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy): MiApp.DTOs.DTOs.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingPolicyDto
  code_Servicio-->>code_Api: DTO publico proyectado explicitamente sin mapper registrado [concept]
  code_Api->>code_Api: ProyectarRespuesta<T>(data: T, message: string): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Api-->>code_Filtro: ActionResult publico de exito, MVC serializa tras completar el callback [concept]
  end
  opt Excepcion de negocio o persistencia no manejada por el action
  alt Cancelacion del cliente con RequestAborted
  Note over code_Filtro: Conserva cancelacion, no fabrica respuesta de error
  else Fallo principal distinto de cancelacion
  code_Filtro->>code_Errores: ResolverCodigoPublico(error: System.Exception): string
  Note over code_Filtro: HTTP y codigo del catalogo vigente, sin detalle crudo, causa disponible preservada y saneada
  code_Filtro->>code_Filtro: CrearRechazo(code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null): Microsoft.AspNetCore.Mvc.ObjectResult
  code_Filtro->>code_Errores: CrearError<T>(code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
  code_Errores->>code_Errores: ResolverDescriptor(code: string): MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor
  code_Filtro->>code_Errores: ResolverDescriptor(code: string): MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor
  end
  end
  end
  Note over code_Filtro,code_Sesion: finally lee UsuarioIdInt para observabilidad, una falla del logger no sustituye la respuesta
  code_Filtro->>external_Logs: RequestId, Stage, Operation, ErrorCode, MetaStatus, DurationMs y actor resuelto [external]
  code_Filtro-->>external_Cliente: Resultado MVC serializado y X-Correlation-ID, diagnostico seguro tambien en Production [external]
```

Las llamadas a repositorios conservan sus transacciones, CAS y replay existentes. Las respuestas de error se proyectan desde executed.Exception y no desde texto crudo. El diagrama no acredita ejecucion E2E; resultados actuales y limites en [07-Pruebas](../07-Pruebas.md).

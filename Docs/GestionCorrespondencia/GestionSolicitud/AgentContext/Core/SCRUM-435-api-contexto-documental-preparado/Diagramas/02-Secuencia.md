# 02-Secuencia

Alcance explícito SCRUM-435, detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado, no se ejecuta desde la lectura HTTP.

```mermaid
sequenceDiagram
participant code_ResultadoAutorizacionSolicitudDocumental as ResultadoAutorizacionSolicitudDocumental [code]
participant code_FronteraHttpSolicitudDocumental as FronteraHttpSolicitudDocumental [code]
participant code_SolicitudDocumentalContextController as SolicitudDocumentalContextController [code]
participant code_ConsultaContextoPreparadoSolicitudService as ConsultaContextoPreparadoSolicitudService [code]
participant code_SolicitudDocumentalExtractionService as SolicitudDocumentalExtractionService [code]
participant code_SolicitudDocumentalContextErrorResponseFactory as SolicitudDocumentalContextErrorResponseFactory [code]
participant external_Cliente as Cliente autenticado [external]
participant external_MVC as ASP.NET Core MVC y autenticacion [external]
Note over external_MVC: Middleware autentica JWT y evalua Authorize antes de MVC
external_MVC->>code_ResultadoAutorizacionSolicitudDocumental: HandleAsync(next: Microsoft.AspNetCore.Http.RequestDelegate, context: Microsoft.AspNetCore.Http.HttpContext, policy: Microsoft.AspNetCore.Authorization.AuthorizationPolicy, authorizeResult: Microsoft.AspNetCore.Authorization.Policy.PolicyAuthorizationResult): System.Threading.Tasks.Task
alt Challenge o forbid de esta ruta
code_ResultadoAutorizacionSolicitudDocumental-->>external_Cliente: [concept] HTTP 401 o 403, sin accion
else Autorizacion superada y handler previo continua
external_MVC->>code_FronteraHttpSolicitudDocumental: OnResourceExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ResourceExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ResourceExecutionDelegate): System.Threading.Tasks.Task
code_FronteraHttpSolicitudDocumental->>code_FronteraHttpSolicitudDocumental: PrepararRespuestaSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): void
code_FronteraHttpSolicitudDocumental->>code_FronteraHttpSolicitudDocumental: ObtenerCorrelacionSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): string
alt Hay parametros query
code_FronteraHttpSolicitudDocumental-->>external_Cliente: [concept] HTTP 400, sin binding ni accion
else Sin query
Note over external_MVC: Binding JSON y callbacks MVC, el Controller no invoca filtros
external_MVC->>code_FronteraHttpSolicitudDocumental: OnActionExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate): System.Threading.Tasks.Task
alt ModelState invalido o cuerpo ausente
code_FronteraHttpSolicitudDocumental-->>external_Cliente: [concept] HTTP 400, sin accion
else Modelo enlazado
external_MVC->>code_SolicitudDocumentalContextController: ConsultarContextoDocumentalSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_SolicitudDocumentalContextController->>code_FronteraHttpSolicitudDocumental: ObtenerCorrelacionSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): string
code_SolicitudDocumentalContextController->>code_ConsultaContextoPreparadoSolicitudService: ConsultarContextoPreparadoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>
code_ConsultaContextoPreparadoSolicitudService->>code_ConsultaContextoPreparadoSolicitudService: ObtenerUsuarioCorrelacionSolicitud(actor: System.Security.Claims.ClaimsPrincipal): int
code_ConsultaContextoPreparadoSolicitudService->>code_SolicitudDocumentalExtractionService: LeerReferenciasPreparadasAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>
Note over code_SolicitudDocumentalExtractionService: Detalle 05: metadata autorizada, inventario, disponibilidad, referencias y lector comun, revalidacion final
alt Lectura preparada acreditada
code_SolicitudDocumentalExtractionService-->>code_ConsultaContextoPreparadoSolicitudService: [concept] DTO v2, ready / partial / empty / failed / stale
code_ConsultaContextoPreparadoSolicitudService-->>code_SolicitudDocumentalContextController: [concept] success true, message SOL_CTX_OK
else Causa de rechazo o fallo conservada
code_ConsultaContextoPreparadoSolicitudService->>code_SolicitudDocumentalContextErrorResponseFactory: CrearErrorSolicitud(codigo: string, requestId: string, etapa: string, causa: System.Exception? = null, usuarioId: int = 0, duracionMs: long = 0): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>
code_ConsultaContextoPreparadoSolicitudService-->>code_SolicitudDocumentalContextController: [concept] success false, codigo publico y diagnostico seguro
end
code_SolicitudDocumentalContextController->>code_FronteraHttpSolicitudDocumental: CrearResultadoSolicitud(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>): Microsoft.AspNetCore.Mvc.JsonResult
code_FronteraHttpSolicitudDocumental->>code_SolicitudDocumentalContextErrorResponseFactory: ObtenerEstadoHttpSolicitud(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>): int
code_SolicitudDocumentalContextController-->>external_MVC: [concept] JsonResult con HTTP 200/400/401/403/404/409/500
Note over external_MVC: Serializacion JSON posterior al retorno, no-store y X-Request-Id
end
end
end
opt Excepcion MVC y respuesta disponible
external_MVC->>code_FronteraHttpSolicitudDocumental: OnExceptionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ExceptionContext): System.Threading.Tasks.Task
Note over code_FronteraHttpSolicitudDocumental: Cancelacion del cliente se conserva, respuesta iniciada no se reemplaza
end
```


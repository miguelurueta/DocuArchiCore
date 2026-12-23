# 02-Secuencia

Alcance explícito SCRUM-434, detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente, el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
sequenceDiagram
participant code_ResultadoAutorizacionSolicitudDocumental as ResultadoAutorizacionSolicitudDocumental [code]
participant code_FronteraHttpSolicitudDocumental as FronteraHttpSolicitudDocumental [code]
participant code_SolicitudDocumentalContextController as SolicitudDocumentalContextController [code]
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
participant code_SolicitudDocumentalContextErrorResponseFactory as SolicitudDocumentalContextErrorResponseFactory [code]
participant external_Cliente as Cliente autenticado [external]
participant external_MVC as ASP.NET Core MVC y autenticacion [external]
Note over external_MVC: Middleware autentica JWT y evalua Authorize antes de MVC
external_MVC->>code_ResultadoAutorizacionSolicitudDocumental: HandleAsync(next: Microsoft.AspNetCore.Http.RequestDelegate, context: Microsoft.AspNetCore.Http.HttpContext, policy: Microsoft.AspNetCore.Authorization.AuthorizationPolicy, authorizeResult: Microsoft.AspNetCore.Authorization.Policy.PolicyAuthorizationResult): System.Threading.Tasks.Task
alt Challenge o forbid de la ruta
code_ResultadoAutorizacionSolicitudDocumental-->>external_Cliente: [concept] 401 SOL_CTX_UNAUTHORIZED o 403 SOL_CTX_FORBIDDEN, sin accion
else Autorizacion superada, handler previo continua
external_MVC->>code_FronteraHttpSolicitudDocumental: OnResourceExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ResourceExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ResourceExecutionDelegate): System.Threading.Tasks.Task
code_FronteraHttpSolicitudDocumental->>code_FronteraHttpSolicitudDocumental: PrepararRespuestaSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): void
code_FronteraHttpSolicitudDocumental->>code_FronteraHttpSolicitudDocumental: ObtenerCorrelacionSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): string
alt Query string presente
code_FronteraHttpSolicitudDocumental-->>external_Cliente: [concept] 400 SOL_CTX_INVALID_REQUEST, sin binding/accion
else Sin query string
Note over external_MVC: Binding JSON, callbacks MVC, no llamadas del Controller
external_MVC->>code_FronteraHttpSolicitudDocumental: OnActionExecutionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext, next: Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate): System.Threading.Tasks.Task
alt ModelState invalido o cuerpo ausente
code_FronteraHttpSolicitudDocumental-->>external_Cliente: [concept] 400 SOL_CTX_INVALID_REQUEST, sin accion
else Modelo enlazado
external_MVC->>code_SolicitudDocumentalContextController: ConsultarContextoDocumentalSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
code_SolicitudDocumentalContextController->>code_FronteraHttpSolicitudDocumental: ObtenerCorrelacionSolicitud(contexto: Microsoft.AspNetCore.Http.HttpContext): string
code_SolicitudDocumentalContextController->>code_SolicitudDocumentalContextService: ConsultarContextoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>
Note over code_SolicitudDocumentalContextService: Resolucion RA/WF/respuesta, listado autorizado y revalidacion, detalle en flujo TXT
alt Fallo de contrato, pertenencia o consulta
code_SolicitudDocumentalContextService->>code_SolicitudDocumentalContextErrorResponseFactory: CrearErrorSolicitud(codigo: string, requestId: string, etapa: string, causa: System.Exception? = null, usuarioId: int = 0, duracionMs: long = 0): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>
else Metadata autorizada
code_SolicitudDocumentalContextService-->>code_SolicitudDocumentalContextController: [concept] success, partial/empty, fragments vacios
end
code_SolicitudDocumentalContextController->>code_FronteraHttpSolicitudDocumental: CrearResultadoSolicitud(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>): Microsoft.AspNetCore.Mvc.JsonResult
code_FronteraHttpSolicitudDocumental->>code_SolicitudDocumentalContextErrorResponseFactory: ObtenerEstadoHttpSolicitud(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>): int
code_SolicitudDocumentalContextController-->>external_MVC: [concept] JsonResult, MVC serializa despues
end
end
end
opt Excepcion MVC y respuesta disponible
external_MVC->>code_FronteraHttpSolicitudDocumental: OnExceptionAsync(context: Microsoft.AspNetCore.Mvc.Filters.ExceptionContext): System.Threading.Tasks.Task
Note over code_FronteraHttpSolicitudDocumental: Cancelacion del cliente no se transforma, respuesta iniciada no se sustituye
end
```

# POST contexto-documental: campos válidos de respuesta

Verbo/ruta: POST /api/GestionCorrespondencia/solicitudes/contexto-documental. [Authorize], frontera HTTP, claims, permiso funcional y errores existentes se conservan. La consulta de respuesta y revalidación aplica únicamente cuando el origen es Gestión de respuesta o se aporta idRespuestaRadicado; RA/WF sin esa referencia no leen la tabla. La secuencia representa el caso con respuesta opcional presente.

```mermaid
sequenceDiagram
participant external_Controller as Controller y frontera HTTP [external]
participant code_Servicio as SolicitudDocumentalContextService [code]
participant code_Repositorio as SolicitudDocumentalContextRepository [code]
participant external_Contextos as Resolutor canonico RA WF [external]
participant external_Listado as Listado y ACL documental [external]
external_Controller->>code_Servicio: ConsultarContextoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>
code_Servicio->>code_Servicio: ResolverRespuestaAutorizadaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, usuarioId: int, alias: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>
code_Servicio->>code_Repositorio: ConsultarContextosRespuestaAsync(radicado: string?, idRespuestaRadicado: long?, alias: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>>
code_Repositorio-->>code_Servicio: ID respuesta, radicado, responsable y area [concept]
alt origen GESTION_RESPUESTA
code_Servicio->>code_Servicio: ResolverGabineteRespuestaAsync(respuesta: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow, actor: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental.ContextoDocumentalRadicadoDto>
code_Servicio->>external_Contextos: ResolveAsync con WF explicito o RA sin referencias WF [external]
else origen RADICACION o WORKFLOW
code_Servicio->>external_Contextos: ConsultarDocumentosRelacionadosSolicitudAsync con contexto del request [external]
end
alt origen no autorizado o incoherente
external_Contextos-->>code_Servicio: rechazo controlado y causa preservada [concept]
else contexto autorizado
code_Servicio->>external_Listado: listado documentsOnly y comprobacion de permisos por candidato [external]
code_Servicio->>code_Repositorio: ConsultarContextosRespuestaAsync(radicado: string?, idRespuestaRadicado: long?, alias: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>>
Note over code_Servicio: Revalidar ID, radicado, responsable, area y contexto canonico. Las cuatro columnas legacy no participan [concept]
end
code_Servicio-->>external_Controller: AppResponses con resultado o error existente [concept]
```

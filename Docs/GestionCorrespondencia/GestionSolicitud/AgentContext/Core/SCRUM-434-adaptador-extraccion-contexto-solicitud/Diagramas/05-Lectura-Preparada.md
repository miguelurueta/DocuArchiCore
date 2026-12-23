# 05-Lectura-Preparada

Alcance explícito SCRUM-434, detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente, el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
sequenceDiagram
participant code_SolicitudDocumentalExtractionService as SolicitudDocumentalExtractionService [code]
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
participant code_SolicitudDocumentalContextIndexRepository as SolicitudDocumentalContextIndexRepository [code]
participant code_StorageProcessingPreparedTextReadService as StorageProcessingPreparedTextReadService [code]
participant external_ConsumidorInterno as Invocador interno autorizado [external]
participant external_NucleoPersistido as DisponibilidadPersistidaProcesamientoService y repositorios comunes [external]
external_ConsumidorInterno->>code_SolicitudDocumentalExtractionService: LeerReferenciasPreparadasAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: ConsultarInventarioLecturaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.ResultadoConsultaConInventario>
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalContextService: ConsultarContextoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>
alt Fallo de inventario o permisos
code_SolicitudDocumentalExtractionService-->>external_ConsumidorInterno: [concept] StorageProcessingException con causa, no texto
else Inventario autorizado
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: ResolverAmbitoLectura(actor: System.Security.Claims.ClaimsPrincipal, out usuarioDocumental: long, out usuarioGestion: int): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalContextIndexRepository: ConsultarContextoAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoPersistido?>
loop Documentos autorizados ordenados y limitados
code_SolicitudDocumentalExtractionService->>external_NucleoPersistido: [external] ResolveAsync y ConsultarDisponibilidadPersistidaAsync, sin abrir originales
alt Estado no disponible, asociacion ausente o version distinta
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: [concept] conservar estado, pending/stale sin texto
else Version, extraccion y referencias preparadas vigentes
code_SolicitudDocumentalExtractionService->>code_StorageProcessingPreparedTextReadService: LeerFragmentosPreparadosAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, usuarioDocumental: long, versionOrigen: string, referenciaExtraccion: string, referencias: System.Collections.Generic.IReadOnlyList<string>, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: SanitizarYLimitarFragmento(texto: string, caracteresDisponibles: int, tokensDisponibles: int, out tokensEstimados: int, out truncado: bool): string
Note over code_SolicitudDocumentalExtractionService: IDs comunes, summary null, pagina conocida o null, presupuesto global
end
end
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: ConsultarInventarioLecturaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.ResultadoConsultaConInventario>
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalContextIndexRepository: ConsultarContextoAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoPersistido?>
code_SolicitudDocumentalExtractionService->>external_NucleoPersistido: [external] Revalidar Sellos de documentos observados
alt Cambio de permisos, inventario, revision o sello
code_SolicitudDocumentalExtractionService-->>external_ConsumidorInterno: [concept] descartar toda la salida y propagar causa
else Observacion estable
code_SolicitudDocumentalExtractionService-->>external_ConsumidorInterno: [concept] DTO limitado, ready/partial/empty/failed/stale
end
end
```

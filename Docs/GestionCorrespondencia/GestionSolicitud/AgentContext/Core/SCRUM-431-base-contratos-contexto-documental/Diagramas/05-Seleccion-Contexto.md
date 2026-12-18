# Servicio: selección y referencias

Una vista del mismo POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Los saltos a otras vistas son de documentación, no llamadas adicionales. Las firmas de flechas son exactas; los valores/decisiones se precisan en notas y en el TXT.

```mermaid
sequenceDiagram
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
participant code_SolicitudDocumentalConsultaAdapter as SolicitudDocumentalConsultaAdapter [code]
participant code_ContextoDocumentalRadicadoService as ContextoDocumentalRadicadoService [code]
participant code_ListaDocumentosRadicadosRepository as ListaDocumentosRadicadosRepository [code]
code_SolicitudDocumentalContextService->>code_SolicitudDocumentalContextService: ObtenerClaimUnico(actor: System.Security.Claims.ClaimsPrincipal, nombre: string): string?
Note over code_SolicitudDocumentalContextService: usuarioid / defaulalias / IdUsuarioDa únicos, sin identidad 403. Origen inferido solo desde PK positiva.
code_SolicitudDocumentalContextService->>code_SolicitudDocumentalContextService: EsSolicitudValida(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, origen: string?): bool
Note over code_SolicitudDocumentalContextService: 400 si combinación/rangos inválidos, ID opcional 1..uint.MaxValue, tarea <= int.MaxValue
opt GESTION_RESPUESTA o PK opcional en RA/WF
code_SolicitudDocumentalContextService->>code_SolicitudDocumentalContextService: ResolverRespuestaAutorizadaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, usuarioId: int, alias: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>
code_SolicitudDocumentalContextService->>code_SolicitudDocumentalContextService: ResolverGabineteRespuestaAsync(respuesta: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow, actor: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestorDocumental.ContextoDocumental.ContextoDocumentalRadicadoDto>
Note over code_SolicitudDocumentalContextService: Se ejecuta ANTES de listar para todos los orígenes con respuesta. Detalle 07.
end
alt origen RA o WF
code_SolicitudDocumentalContextService->>code_SolicitudDocumentalConsultaAdapter: ConsultarDocumentosRelacionadosSolicitudAsync(contexto: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest?, pagina: int, tamanoPagina: int, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.ResultadoConsultaDocumentosSolicitud>
code_SolicitudDocumentalConsultaAdapter->>code_ContextoDocumentalRadicadoService: ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalServiceResult>
alt contexto acreditado
code_SolicitudDocumentalConsultaAdapter->>code_ListaDocumentosRadicadosRepository: SolicitaDocumentosRelacionadosAsync(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto, defaultDbAlias: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosQueryResultDto>>
else rechazo
Note over code_SolicitudDocumentalConsultaAdapter: No consulta listado, conserva código/cadena de causa.
end
else GESTION_RESPUESTA
code_SolicitudDocumentalContextService->>code_ListaDocumentosRadicadosRepository: SolicitaDocumentosRelacionadosAsync(request: MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto, defaultDbAlias: string): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosQueryResultDto>>
end
Note over code_ListaDocumentosRadicadosRepository: Gabinete/campo/radicado acreditados, page 1, size 201, documentsOnly, filtros vacíos. Listado fallido jamás se transforma en empty.
```

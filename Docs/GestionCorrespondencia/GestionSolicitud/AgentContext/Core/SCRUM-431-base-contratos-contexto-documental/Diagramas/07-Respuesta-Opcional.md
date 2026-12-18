# Respuesta: responsabilidad y gabinete nullable

Una vista del mismo POST /api/GestionCorrespondencia/solicitudes/contexto-documental. Los saltos a otras vistas son de documentación, no llamadas adicionales. Las firmas de flechas son exactas; los valores/decisiones se precisan en notas y en el TXT.

```mermaid
sequenceDiagram
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
participant code_PreparacionRespuestaRepository as PreparacionRespuestaRepository [code]
participant code_SolicitudDocumentalContextRepository as SolicitudDocumentalContextRepository [code]
participant code_ContextoDocumentalRadicadoService as ContextoDocumentalRadicadoService [code]
participant code_ContextoDocumentalRepository as ContextoDocumentalRepository [code]
Note over code_SolicitudDocumentalContextService: Dentro de ResolverRespuestaAutorizadaAsync: perm ra.gestion.respuesta y emp positivo, sin bypass de administrador.
code_SolicitudDocumentalContextService->>code_PreparacionRespuestaRepository: Identidad(usuarioId: int, alias: string, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.IdentidadPreparacionRow?>
code_PreparacionRespuestaRepository->>code_PreparacionRespuestaRepository: Read<T>(options: MiApp.Repository.DataAccess.QueryOptions, operation: MiApp.Models.Models.GestionCorrespondencia.GestionRespuesta.Core.Preparacion.LecturaPreparacion, ct: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<T>>
Note over code_PreparacionRespuestaRepository: Solo Identidad/Read: remit_dest_interno habilitado para Gestión, empresa/área coinciden. No ejecuta Preparar ni Documentos/Contexto de este repo.
code_SolicitudDocumentalContextService->>code_SolicitudDocumentalContextRepository: ConsultarContextosRespuestaAsync(radicado: string?, idRespuestaRadicado: long?, alias: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>>
Note over code_SolicitudDocumentalContextRepository: Tabla fija ra_respuesta_radicado, PK o radicado, Limit 2, parámetros y sin audit. Ausencia 404, área/responsable 403, varias filas 409.
alt hay ruta o tarea Workflow persistida
Note over code_SolicitudDocumentalContextService: Ambas positivas y tarea <= int.MaxValue, si no, 409.
code_SolicitudDocumentalContextService->>code_ContextoDocumentalRadicadoService: ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalServiceResult>
Note over code_ContextoDocumentalRadicadoService: Source WORKFLOW, mode GESTION_RESPUESTA, rechazo se conserva, no prueba RA para esconderlo.
else sin Workflow y gabinete origen vacío
code_SolicitudDocumentalContextService->>code_ContextoDocumentalRadicadoService: ResolveAsync(request: MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalRequest, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.ContextoDocumental.ContextoDocumentalServiceResult>
Note over code_ContextoDocumentalRadicadoService: Source RADICACION, Tipo/ruta/tarea/mode null, usa radicador de claims.
else gabinete origen presente
Note over code_SolicitudDocumentalContextService: Usa gabinete persistido, imagen null/0 permitida, imagen negativa rechazada.
end
code_SolicitudDocumentalContextService->>code_ContextoDocumentalRepository: HasDocumentRelationFieldAsync(nombreGabinete: string, documentAlias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<bool>
Note over code_SolicitudDocumentalContextService: Valida identificador y ENLASE, compara radicado/gabinete resueltos. Imagen positiva debe existir en inventario completo. Columnas *_RESPUESTA excluidas.
```

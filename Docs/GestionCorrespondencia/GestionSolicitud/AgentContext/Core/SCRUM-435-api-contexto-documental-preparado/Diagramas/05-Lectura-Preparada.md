# Lectura preparada: detalle del POST

Solo lectura, sin productores ni indexacion online. La cancelacion se propaga desde todos los niveles. Dependencias compartidas externas al inventario se identifican por sus nombres reales y se explican en el flujo TXT.

```mermaid
sequenceDiagram
participant code_SolicitudDocumentalExtractionService as SolicitudDocumentalExtractionService [code]
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
participant code_SolicitudDocumentalContextIndexRepository as SolicitudDocumentalContextIndexRepository [code]
participant code_StorageProcessingPreparedTextReadService as StorageProcessingPreparedTextReadService [code]
participant code_ConsultaContextoPreparadoSolicitudService as ConsultaContextoPreparadoSolicitudService [code]
participant external_NucleoPersistido as DisponibilidadPersistidaProcesamientoService y repositorios comunes [external]
code_ConsultaContextoPreparadoSolicitudService->>code_SolicitudDocumentalExtractionService: LeerReferenciasPreparadasAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: ConsultarInventarioLecturaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.ResultadoConsultaConInventario>
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalContextService: ConsultarContextoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>
alt Inventario o permisos rechazados
code_SolicitudDocumentalExtractionService-->>code_ConsultaContextoPreparadoSolicitudService: [concept] StorageProcessingException con causa y etapa conservadas
else Inventario autorizado
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: ResolverAmbitoLectura(actor: System.Security.Claims.ClaimsPrincipal, out usuarioDocumental: long, out usuarioGestion: int): MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalContextIndexRepository: ConsultarContextoAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoPersistido?>
loop Todos los IDs autorizados ordenados, hasta inventario200
code_SolicitudDocumentalExtractionService->>external_NucleoPersistido: [external] ResolveAsync y ConsultarDisponibilidadPersistidaAsync, sin abrir originales
Note over code_SolicitudDocumentalExtractionService: Acreditar scope y alias, observar Sello, resolver asociacion y referencias por SelectionOrder
Note over code_SolicitudDocumentalExtractionService: Ready/partial sin asociacion produce pending, incompatible o sin referencias produce stale
alt MaxDocuments ya alcanzado
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: ContarDisponibilidadFuente(cobertura: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudSourceCoverageDto, estado: string): void
Note over code_SolicitudDocumentalExtractionService: Continuar proximo documento sin leer texto, conservar observacion para revalidar
else Documento seleccionado
alt incluirFragmentos false
Note over code_SolicitudDocumentalExtractionService: No invocar lector, agregar source metadata y fragments vacio, summary null
else incluirFragmentos true
alt Asociacion vigente y disponible y referencias seleccionadas
code_SolicitudDocumentalExtractionService->>code_StorageProcessingPreparedTextReadService: LeerFragmentosPreparadosAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, usuarioDocumental: long, versionOrigen: string, referenciaExtraccion: string, referencias: System.Collections.Generic.IReadOnlyList<string>, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
Note over code_SolicitudDocumentalExtractionService: Cantidad, orden, IDs, pagina y ManifestFileId deben coincidir, si no excepcion
loop Textos comunes seleccionados
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: SanitizarYLimitarFragmento(texto: string, caracteresDisponibles: int, tokensDisponibles: int, out tokensEstimados: int, out truncado: bool): string
Note over code_SolicitudDocumentalExtractionService: Blanco no se entrega, presupuesto global conserva Unicode, IDs de fuente por fragmento
end
Note over code_SolicitudDocumentalExtractionService: Limite marca partial/output_limit, texto vacio sin limite marca failed/common_text_empty
else Sin preparacion legible
Note over code_SolicitudDocumentalExtractionService: Conservar estado comun o pending/stale sin inventar texto
end
end
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: ContarDisponibilidadFuente(cobertura: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudSourceCoverageDto, estado: string): void
Note over code_SolicitudDocumentalExtractionService: Agregar documento y cobertura exclusiva, los limites de salida no reclasifican fuente ready
end
end
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: ConsultarInventarioLecturaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.ResultadoConsultaConInventario>
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalContextIndexRepository: ConsultarContextoAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoPersistido?>
code_SolicitudDocumentalExtractionService->>external_NucleoPersistido: [external] Revalidar Sellos de TODOS los documentos observados
alt Cambio de inventario o revision o Sello
code_SolicitudDocumentalExtractionService-->>code_ConsultaContextoPreparadoSolicitudService: [concept] Descartar toda la salida, propagar causa conservada
else Observacion estable
Note over code_SolicitudDocumentalExtractionService: Calcular conteos de salida y agregado, empty solo con inventario completo vacio
code_SolicitudDocumentalExtractionService-->>code_ConsultaContextoPreparadoSolicitudService: [concept] DTO v2 limitado, ready/partial/empty/failed/stale
end
end
opt Excepcion no cancelada
code_SolicitudDocumentalExtractionService->>code_SolicitudDocumentalExtractionService: NormalizarCodigoRegistroPreparado(codigo: string): string
Note over code_SolicitudDocumentalExtractionService: Registrar codigo cerrado y correlacion sin excepcion cruda, conservar causa y propagar
end
```


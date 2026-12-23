# 07-Preparacion-De-Referencias

Alcance explícito SCRUM-434, detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente, el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
sequenceDiagram
participant code_SolicitudDocumentalContextIndexingService as SolicitudDocumentalContextIndexingService [code]
participant code_SolicitudDocumentalExtractionService as SolicitudDocumentalExtractionService [code]
participant code_SolicitudDocumentalContextIndexRepository as SolicitudDocumentalContextIndexRepository [code]
participant external_ConsumidorInterno as Invocador interno autorizado [external]
participant external_NucleoPersistido as DisponibilidadPersistidaProcesamientoService y repositorios comunes [external]
external_ConsumidorInterno->>code_SolicitudDocumentalContextIndexingService: IndexarContextoSolicitudAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, eventoOrigen: string, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
Note over code_SolicitudDocumentalContextIndexingService: Autorizar, inventario completo, evento y revision existentes, no cambia el mecanismo de SCRUM-433
loop Documentos autorizados
code_SolicitudDocumentalContextIndexingService->>external_NucleoPersistido: [external] ConsultarDisponibilidadPersistidaAsync, preparacion comun solo si su gate lo permite
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalExtractionService: PrepararReferenciasDocumentoAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, resultado: MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.DisponibilidadPersistidaDocumento, identidadContexto: string, eventoOrigen: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoProyeccion>
code_SolicitudDocumentalExtractionService-->>code_SolicitudDocumentalContextIndexingService: [concept] proyeccion validada, no texto ni persistencia propia
end
Note over code_SolicitudDocumentalContextIndexingService: Revalidacion existente antes de commit
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextIndexRepository: GuardarProyeccionAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, proyeccion: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoProyeccion, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
alt CAS o comprobacion falla
code_SolicitudDocumentalContextIndexingService-->>external_ConsumidorInterno: [concept] error sin anunciar commit exitoso
else Commit confirmado
code_SolicitudDocumentalContextIndexingService-->>external_ConsumidorInterno: [concept] contexto y revision persistidos
end
```

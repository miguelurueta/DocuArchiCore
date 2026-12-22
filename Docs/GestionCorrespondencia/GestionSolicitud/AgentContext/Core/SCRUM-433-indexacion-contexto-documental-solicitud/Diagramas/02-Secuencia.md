# 02-Secuencia

Alcance: coordinación interna de SCRUM-433. Los colaboradores compartidos externos conservan su clase/método real y se enlazan con documentación previa; no se afirma expandir cada instrucción de esos módulos. Decisiones completas y errores en Flujo-Tecnico-Operacion.txt.

```mermaid
sequenceDiagram
participant external_Invocador as Invocador interno autorizado [external]
participant code_SolicitudDocumentalContextIndexingService as SolicitudDocumentalContextIndexingService [code]
participant code_SolicitudDocumentalContextService as SolicitudDocumentalContextService [code]
participant code_SolicitudDocumentalContextEventRepository as SolicitudDocumentalContextEventRepository [code]
participant code_DisponibilidadPersistidaProcesamientoService as DisponibilidadPersistidaProcesamientoService [code]
participant code_PreparacionDocumentoProcesamientoRepository as PreparacionDocumentoProcesamientoRepository [code]
participant code_Persistencia as SolicitudDocumentalContextIndexRepository [code]
external_Invocador->>code_SolicitudDocumentalContextIndexingService: IndexarContextoSolicitudAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, eventoOrigen: string, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextIndexingService: EjecutarIndexacionSolicitudAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, eventoOrigen: string, requestId: string, reserva: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudLeaseIndexacion?, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
alt Actor, evento o correlacion invalidos
code_SolicitudDocumentalContextIndexingService-->>external_Invocador: Rechazo controlado, sin efectos [concept]
else Referencias admitidas
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextIndexingService: CompletarReferenciaTareaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, usuarioId: int, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto>
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextIndexingService: ConsultarInventarioIndexacionAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.InventarioContextoSolicitud>
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextService: ConsultarContextoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>
alt Fallo, inventario incompleto o mas de 200
code_SolicitudDocumentalContextIndexingService-->>external_Invocador: Error, nunca empty supuesto [concept]
else Inventario completo
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextEventRepository: ConsultarEventoOrigenAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, eventoOrigen: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudEventoFila?>
alt Evento ya confirmado
code_SolicitudDocumentalContextIndexingService-->>external_Invocador: Contexto actual sin nuevas escrituras [concept]
else Evento nuevo
loop Documentos autorizados
code_SolicitudDocumentalContextIndexingService->>code_DisponibilidadPersistidaProcesamientoService: ConsultarDisponibilidadPersistidaAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, limiteFragmentos: int, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.DisponibilidadPersistidaDocumento>
opt PuedePreparar verdadero
code_SolicitudDocumentalContextIndexingService->>code_PreparacionDocumentoProcesamientoRepository: SolicitarPreparacionDocumentoAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, generacion: string, usuarioId: int, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill?>
code_SolicitudDocumentalContextIndexingService->>code_DisponibilidadPersistidaProcesamientoService: ConsultarDisponibilidadPersistidaAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, limiteFragmentos: int, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.DisponibilidadPersistidaDocumento>
end
end
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextIndexingService: ConsultarInventarioIndexacionAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.InventarioContextoSolicitud>
loop Revalidacion de observaciones
code_SolicitudDocumentalContextIndexingService->>code_DisponibilidadPersistidaProcesamientoService: ConsultarDisponibilidadPersistidaAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, limiteFragmentos: int, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.DisponibilidadPersistidaDocumento>
end
alt Inventario o sello cambia
code_SolicitudDocumentalContextIndexingService-->>external_Invocador: Conflicto, sin commit del contexto [concept]
else Observaciones conservadas
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextEventRepository: ConsultarCheckpointAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, particion: string, proceso: string, tipo: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointFila?>
code_SolicitudDocumentalContextIndexingService->>code_Persistencia: GuardarProyeccionAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, proyeccion: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoProyeccion, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
alt Commit confirmado
code_Persistencia-->>code_SolicitudDocumentalContextIndexingService: Contexto confirmado [concept]
code_SolicitudDocumentalContextIndexingService-->>external_Invocador: SolicitudContextoFila [concept]
else Rollback o conflicto
code_Persistencia-->>code_SolicitudDocumentalContextIndexingService: Excepcion, sin contexto confirmado [concept]
code_SolicitudDocumentalContextIndexingService-->>external_Invocador: Propaga error, sin retorno de exito [concept]
end
end
end
end
end
```

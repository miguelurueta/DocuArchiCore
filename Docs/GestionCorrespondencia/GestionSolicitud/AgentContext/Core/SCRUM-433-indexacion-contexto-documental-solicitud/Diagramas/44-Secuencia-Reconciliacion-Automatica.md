# Reconciliación desde el worker OCR existente

Proceso interno sin endpoint HTTP. Parámetros/tipos completos y rutas en 04-Funciones.md; cada flecha nombra el método real. La admisión inicial es un contrato interno, y el seguimiento usa los hosts comunes existentes.

```mermaid
sequenceDiagram
participant code_OcrWorkerHostedService as OcrWorkerHostedService [code]
participant code_ReconciliacionIndexacionSolicitudService as ReconciliacionIndexacionSolicitudService [code]
participant code_SeguimientoIndexacionSolicitudRepository as SeguimientoIndexacionSolicitudRepository [code]
participant code_ActorIndexacionSolicitudRepository as ActorIndexacionSolicitudRepository [code]
participant code_SolicitudDocumentalContextIndexingService as SolicitudDocumentalContextIndexingService [code]
code_OcrWorkerHostedService->>code_OcrWorkerHostedService: EjecutarLoteAsync(stoppingToken: System.Threading.CancellationToken): System.Threading.Tasks.Task
code_OcrWorkerHostedService->>code_OcrWorkerHostedService: EjecutarAliasAsync(alias: string, stoppingToken: System.Threading.CancellationToken): System.Threading.Tasks.Task
Note over code_OcrWorkerHostedService: Scope existente, recovery y dispatcher antes, backfill y procesador después
code_OcrWorkerHostedService->>code_ReconciliacionIndexacionSolicitudService: ReconciliarPendientesAsync(alias: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<int>
alt HttpContext previo
code_ReconciliacionIndexacionSolicitudService-->>code_OcrWorkerHostedService: SOLO_SEGUNDO_PLANO, sin reservar [concept]
else Integración deshabilitada o alias desconocido
code_ReconciliacionIndexacionSolicitudService-->>code_OcrWorkerHostedService: 0, sin efectos [concept]
else Ciclo habilitado
loop Hasta cinco trabajos vencidos
code_ReconciliacionIndexacionSolicitudService->>code_SeguimientoIndexacionSolicitudRepository: ReservarSiguienteAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, propietario: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudTrabajoIndexacion?>
Note over code_SeguimientoIndexacionSolicitudRepository: La reserva ocurre fuera del try de procesamiento, error de reserva propaga al host
alt Sin trabajo válido vencido
code_SeguimientoIndexacionSolicitudRepository-->>code_ReconciliacionIndexacionSolicitudService: null, termina ciclo, payload inválido queda failed [concept]
else Reserva obtenida
code_ReconciliacionIndexacionSolicitudService->>code_ActorIndexacionSolicitudRepository: ConsultarActorVigenteAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, seguimiento: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudSeguimientoIndexacion, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudActorIndexacion?>
opt Cuenta vigente y relaciones coherentes
code_ReconciliacionIndexacionSolicitudService->>code_ReconciliacionIndexacionSolicitudService: ReconstruirActorSolicitud(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, seguimiento: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudSeguimientoIndexacion, cuenta: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudActorIndexacion): System.Security.Claims.ClaimsPrincipal
Note over code_ReconciliacionIndexacionSolicitudService: Principal actual sin JWT y HttpContext temporal exclusivo
code_ReconciliacionIndexacionSolicitudService->>code_SolicitudDocumentalContextIndexingService: ReconciliarContextoSolicitudAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, eventoOrigen: string, requestId: string, reserva: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudLeaseIndexacion, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextIndexingService: EjecutarIndexacionSolicitudAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, eventoOrigen: string, requestId: string, reserva: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudLeaseIndexacion?, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
Note over code_SolicitudDocumentalContextIndexingService: Reautoriza origen/asignación/listado/ACL, observa disponibilidad y confirma CAS con lease
end
alt Cancelación del worker durante consulta o indexación
code_ReconciliacionIndexacionSolicitudService-->>code_OcrWorkerHostedService: Propaga ANTES de clasificar, lease recuperable, sin contar fallo [concept]
else Excepción por cuenta ausente/inactiva o consulta/indexación
code_ReconciliacionIndexacionSolicitudService->>code_ReconciliacionIndexacionSolicitudService: ObtenerCodigoReconciliacion(causa: System.Exception): string
code_ReconciliacionIndexacionSolicitudService->>code_SeguimientoIndexacionSolicitudRepository: RegistrarFalloAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, trabajo: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudTrabajoIndexacion, revocado: bool, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<bool>
Note over code_SeguimientoIndexacionSolicitudRepository: Lease perdido devuelve false, reintento a60s, revocación o cinco fallos invalidan stale sin empty
else Éxito
code_SolicitudDocumentalContextIndexingService-->>code_ReconciliacionIndexacionSolicitudService: Contexto confirmado con seguimiento avanzado [concept]
end
Note over code_ReconciliacionIndexacionSolicitudService: finally limpia HttpContext en éxito, rechazo y cancelación
end
end
end
Note over code_OcrWorkerHostedService: OfficeWorkerHostedService usa el mismo reconciliador desde EjecutarAliasAsync
```

# Commit de índice, seguimiento y checkpoint

Proceso interno sin endpoint HTTP. Parámetros/tipos completos y rutas en 04-Funciones.md; cada flecha nombra el método real. La admisión inicial es un contrato interno, y el seguimiento usa los hosts comunes existentes.

```mermaid
sequenceDiagram
participant code_SolicitudDocumentalContextIndexingService as SolicitudDocumentalContextIndexingService [code]
participant code_SolicitudDocumentalContextIndexRepository as SolicitudDocumentalContextIndexRepository [code]
participant code_PersistenciaContextoSolicitud as PersistenciaContextoSolicitud [code]
participant code_SolicitudDocumentalContextEventRepository as SolicitudDocumentalContextEventRepository [code]
participant code_SeguimientoIndexacionSolicitudRepository as SeguimientoIndexacionSolicitudRepository [code]
code_SolicitudDocumentalContextIndexingService->>code_SolicitudDocumentalContextIndexRepository: GuardarProyeccionAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, proyeccion: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoProyeccion, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
Note over code_SolicitudDocumentalContextIndexRepository: ValidarProyeccion antes de abrir transacción
code_SolicitudDocumentalContextIndexRepository->>code_PersistenciaContextoSolicitud: EjecutarTransaccionAsync<T>(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operacion: System.Func<MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, System.Threading.Tasks.Task<T>>, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<T>
Note over code_PersistenciaContextoSolicitud: BEGIN, ejecuta el delegado sesion que llama GuardarLoteAsync
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextIndexRepository: GuardarLoteAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, proyeccion: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoProyeccion): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
alt Evento equivalente ya aplicado
code_SolicitudDocumentalContextIndexRepository-->>code_PersistenciaContextoSolicitud: Retorna contexto sin nuevas escrituras [concept]
else Colisión de evento o revisión incompatible
code_SolicitudDocumentalContextIndexRepository-->>code_PersistenciaContextoSolicitud: Excepción controlada, ROLLBACK, sin retorno de éxito [concept]
else Evento nuevo con revisión vigente
loop Cada asociación nueva o existente y omitidos de inventario completo
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextIndexRepository: GuardarAsociacionAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, eventoOrigen: string, contexto: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila, entrada: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoProyeccion, fila: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoFila?, ahora: System.DateTime, vinculado: bool = true): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoFila>
end
Note over code_SolicitudDocumentalContextIndexRepository: Auditoría/referencias, contexto y evento actualizados, todavía sin COMMIT
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextEventRepository: AvanzarCheckpointAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, avance: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointAvance, ahora: System.DateTime): System.Threading.Tasks.Task
code_SolicitudDocumentalContextIndexRepository->>code_SeguimientoIndexacionSolicitudRepository: GuardarSeguimientoEnTransaccionAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, contexto: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila, seguimiento: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudSeguimientoIndexacion, reserva: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudLeaseIndexacion?): System.Threading.Tasks.Task
alt Definición incompatible o lease de worker perdido
code_SeguimientoIndexacionSolicitudRepository-->>code_PersistenciaContextoSolicitud: CONFLICTO o LEASE_PERDIDO, ROLLBACK de índice/eventos/checkpoint [concept]
else Admisión inicial sin reserva
code_SeguimientoIndexacionSolicitudRepository-->>code_SolicitudDocumentalContextIndexRepository: Crear/conservar/reactivar seguimiento sin robar lease vigente [concept]
else Reserva vigente del worker
code_SeguimientoIndexacionSolicitudRepository-->>code_SolicitudDocumentalContextIndexRepository: Ciclo+1, próxima observación+60s, liberar lease, processed_at actual [concept]
end
end
Note over code_PersistenciaContextoSolicitud: Solo sin excepción y sin cancelación antes de confirmar se hace COMMIT, en otro caso ROLLBACK conservando causa
Note over code_SolicitudDocumentalContextIndexingService: Retorno exitoso al servicio únicamente después del commit confirmado, ver flujo textual para condiciones completas
```

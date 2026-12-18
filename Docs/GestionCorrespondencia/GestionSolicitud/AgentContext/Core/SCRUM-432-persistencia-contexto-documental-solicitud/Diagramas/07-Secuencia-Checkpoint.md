# 07-Secuencia-Checkpoint

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
sequenceDiagram
participant external_Indexador as Indexador autorizado [external]
participant code_SolicitudDocumentalContextIndexRepository as SolicitudDocumentalContextIndexRepository [code]
participant code_SolicitudDocumentalContextEventRepository as SolicitudDocumentalContextEventRepository [code]
participant code_Sesion as Sesion [code]
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextEventRepository: AvanzarCheckpointAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, avance: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointAvance, ahora: System.DateTime): System.Threading.Tasks.Task
Note over code_SolicitudDocumentalContextEventRepository: Helper interno llamado por GuardarLoteAsync - no constituye otra transaccion ni acceso publico
code_SolicitudDocumentalContextEventRepository->>code_SolicitudDocumentalContextEventRepository: ConsultarCheckpointInternoAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, particion: string, proceso: string, tipo: string): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointFila?>
code_SolicitudDocumentalContextEventRepository->>code_Sesion: ConsultarFilasAsync<T>(filtros: System.Collections.Generic.Dictionary<string, object>, limite: int = 2001): System.Threading.Tasks.Task<T[]>
alt revision distinta o cursor menor
Note over code_SolicitudDocumentalContextEventRepository: CHECKPOINT_CONFLICTO o CURSOR_RETROCESO - rollback de lote completo
else avance valido
alt alta
code_SolicitudDocumentalContextEventRepository->>code_Sesion: InsertarFilaAsync<T>(fila: T): System.Threading.Tasks.Task<long>
else existente
code_SolicitudDocumentalContextEventRepository->>code_Sesion: ActualizarFilaAsync<T>(fila: T, revision: long, columnaRevision: string = "context_version"): System.Threading.Tasks.Task
end
end
Note over code_SolicitudDocumentalContextEventRepository: Revision +1 y Cursor en JSON LONGTEXT - commit pertenece a EjecutarTransaccionAsync
```

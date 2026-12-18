# 06-Secuencia-Lecturas

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
sequenceDiagram
participant external_Indexador as Indexador autorizado [external]
participant code_SolicitudDocumentalContextIndexRepository as SolicitudDocumentalContextIndexRepository [code]
participant code_SolicitudDocumentalContextEventRepository as SolicitudDocumentalContextEventRepository [code]
participant code_PersistenciaContextoSolicitud as PersistenciaContextoSolicitud [code]
participant code_Sesion as Sesion [code]
external_Indexador->>code_SolicitudDocumentalContextIndexRepository: ConsultarContextoAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoPersistido?>
code_SolicitudDocumentalContextIndexRepository->>code_PersistenciaContextoSolicitud: EjecutarTransaccionAsync<T>(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operacion: System.Func<MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, System.Threading.Tasks.Task<T>>, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<T>
code_PersistenciaContextoSolicitud->>code_SolicitudDocumentalContextIndexRepository: ConsultarFilaContextoAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, clave: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingCanonicalKey): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila?>
alt contexto no existe
Note over code_SolicitudDocumentalContextIndexRepository: Retorna null - no intenta RA/WF ni otro scope
else contexto existe
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: ConsultarFilasAsync<T>(filtros: System.Collections.Generic.Dictionary<string, object>, limite: int = 2001): System.Threading.Tasks.Task<T[]>
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextIndexRepository: ConsultarVinculoVigente(json: string?): bool
loop asociados Linked true en ready o partial
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: ConsultarFilasAsync<T>(filtros: System.Collections.Generic.Dictionary<string, object>, limite: int = 2001): System.Threading.Tasks.Task<T[]>
Note over code_SolicitudDocumentalContextIndexRepository: Rechaza extractionRef inconsistente - ordena por SelectionOrder - devuelve filas internas sin texto
end
end
external_Indexador->>code_SolicitudDocumentalContextEventRepository: ConsultarEventosAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudEventoFila>>
Note over code_SolicitudDocumentalContextEventRepository: Transaccion - contexto del scope - canonical original - eventos por scope y context_id
external_Indexador->>code_SolicitudDocumentalContextEventRepository: ConsultarCheckpointAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, particion: string, proceso: string, tipo: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointFila?>
code_SolicitudDocumentalContextEventRepository->>code_SolicitudDocumentalContextEventRepository: ConsultarCheckpointInternoAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, particion: string, proceso: string, tipo: string): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointFila?>
Note over code_SolicitudDocumentalContextEventRepository: Scope + particion + proceso + tipo - canonical original - fila o null
```

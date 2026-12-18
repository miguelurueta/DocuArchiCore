# 02-Secuencia

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
sequenceDiagram
participant external_Indexador as Indexador autorizado [external]
participant code_SolicitudDocumentalContextIndexRepository as SolicitudDocumentalContextIndexRepository [code]
participant code_SolicitudContextoReglas as SolicitudContextoReglas [code]
participant code_PersistenciaContextoSolicitud as PersistenciaContextoSolicitud [code]
participant code_Sesion as Sesion [code]
participant code_SolicitudDocumentalContextEventRepository as SolicitudDocumentalContextEventRepository [code]
external_Indexador->>code_SolicitudDocumentalContextIndexRepository: GuardarProyeccionAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, proyeccion: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoProyeccion, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudContextoReglas: ValidarProyeccion(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, proyeccion: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoProyeccion): void
alt validacion falla
Note over code_SolicitudContextoReglas: Error controlado antes de abrir conexion
else lote valido
code_SolicitudDocumentalContextIndexRepository->>code_PersistenciaContextoSolicitud: EjecutarTransaccionAsync<T>(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, operacion: System.Func<MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, System.Threading.Tasks.Task<T>>, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<T>
Note over code_PersistenciaContextoSolicitud: Alias existente y mysql - ReadCommitted - callback sobre sesion prestada
code_PersistenciaContextoSolicitud->>code_SolicitudDocumentalContextIndexRepository: GuardarLoteAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, proyeccion: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoProyeccion): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextIndexRepository: ConsultarFilaContextoAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, clave: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingCanonicalKey): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila?>
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: ConsultarFilasAsync<T>(filtros: System.Collections.Generic.Dictionary<string, object>, limite: int = 2001): System.Threading.Tasks.Task<T[]>
alt evento previo compatible
Note over code_SolicitudDocumentalContextIndexRepository: Retorna contexto actual sin escrituras adicionales - payload diferente genera conflicto
else evento nuevo
Note over code_SolicitudDocumentalContextIndexRepository: Revision esperada debe coincidir con contexto o 0 para alta
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextIndexRepository: GuardarAsociacionAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, eventoOrigen: string, contexto: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila, entrada: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoProyeccion, fila: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoFila?, ahora: System.DateTime, vinculado: bool = true): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoFila>
Note over code_SolicitudDocumentalContextIndexRepository: Iteracion en orden de source_key - detalle en vista 05
Note over code_SolicitudDocumentalContextIndexRepository: Omitido con inventario parcial se conserva - con inventario completo se desvincula y audita
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextIndexRepository: ActualizarCobertura(contexto: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila, documentos: System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoFila>): void
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: ActualizarFilaAsync<T>(fila: T, revision: long, columnaRevision: string = "context_version"): System.Threading.Tasks.Task
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: InsertarFilaAsync<T>(fila: T): System.Threading.Tasks.Task<long>
opt checkpoint recibido
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextEventRepository: AvanzarCheckpointAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, avance: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointAvance, ahora: System.DateTime): System.Threading.Tasks.Task
Note over code_SolicitudDocumentalContextEventRepository: Revision y cursor monotono - cualquier fallo revierte todo
end
end
Note over code_PersistenciaContextoSolicitud: Token antes del commit - Commit confirmado devuelve resultado - fallo captura causa y Rollback secundario separado
end
```

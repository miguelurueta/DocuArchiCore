# 05-Secuencia-Asociacion

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
sequenceDiagram
participant external_Indexador as Indexador autorizado [external]
participant code_SolicitudDocumentalContextIndexRepository as SolicitudDocumentalContextIndexRepository [code]
participant code_Sesion as Sesion [code]
participant code_DapperCrudEngine as DapperCrudEngine [code]
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextIndexRepository: GuardarAsociacionAsync(sesion: MiApp.Repository.Repositorio.GestionCorrespondencia.GestionSolicitud.AgentContext.PersistenciaContextoSolicitud.Sesion, ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, eventoOrigen: string, contexto: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila, entrada: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoProyeccion, fila: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoFila?, ahora: System.DateTime, vinculado: bool = true): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentoFila>
Note over code_SolicitudDocumentalContextIndexRepository: Helper privado llamado por GuardarLoteAsync - continuacion de la vista 02
opt asociacion existente
code_SolicitudDocumentalContextIndexRepository->>code_SolicitudDocumentalContextIndexRepository: ValidarIdentidadOriginal(json: string?, original: string): void
Note over code_SolicitudDocumentalContextIndexRepository: Compara canonical original y captura referencias anteriores
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: ConsultarFilasAsync<T>(filtros: System.Collections.Generic.Dictionary<string, object>, limite: int = 2001): System.Threading.Tasks.Task<T[]>
end
alt asociacion nueva
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: InsertarFilaAsync<T>(fila: T): System.Threading.Tasks.Task<long>
else existente
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: ActualizarFilaAsync<T>(fila: T, revision: long, columnaRevision: string = "context_version"): System.Threading.Tasks.Task
end
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: EliminarReferenciasAsync(asociacion: long): System.Threading.Tasks.Task
code_Sesion->>code_DapperCrudEngine: EliminarReferenciasContextoAsync(opciones: MiApp.Repository.DataAccess.QueryOptions, conexion: System.Data.IDbConnection, transaccion: System.Data.IDbTransaction, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Repository.DataAccess.QueryResult<int>>
loop referencias de la nueva extraccion
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: InsertarFilaAsync<T>(fila: T): System.Threading.Tasks.Task<long>
Note over code_Sesion: extractionRef e IDs se conservan - fragment_key digest - pagina nullable - sin texto
end
code_SolicitudDocumentalContextIndexRepository->>code_Sesion: InsertarFilaAsync<T>(fila: T): System.Threading.Tasks.Task<long>
Note over code_Sesion: Evento association o unlink contiene punteros y referencias anteriores/actuales - mismo commit
```

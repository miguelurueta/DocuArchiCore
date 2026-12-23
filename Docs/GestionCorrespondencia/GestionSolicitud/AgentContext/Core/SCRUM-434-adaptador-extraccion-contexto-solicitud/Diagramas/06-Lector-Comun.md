# 06-Lector-Comun

Alcance explícito SCRUM-434, detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente, el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
sequenceDiagram
participant code_StorageProcessingPreparedTextReadService as StorageProcessingPreparedTextReadService [code]
participant code_StorageProcessingTextQueryRepository as StorageProcessingTextQueryRepository [code]
participant external_ConsumidorInterno as Invocador interno autorizado [external]
participant external_NucleoPersistido as DisponibilidadPersistidaProcesamientoService y repositorios comunes [external]
external_ConsumidorInterno->>code_StorageProcessingPreparedTextReadService: LeerFragmentosPreparadosAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, usuarioDocumental: long, versionOrigen: string, referenciaExtraccion: string, referencias: System.Collections.Generic.IReadOnlyList<string>, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
code_StorageProcessingPreparedTextReadService->>code_StorageProcessingPreparedTextReadService: ValidarPermisoLecturaPreparadaAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, usuarioDocumental: long, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task
code_StorageProcessingPreparedTextReadService->>external_NucleoPersistido: [external] Disponibilidad actual, LatestAsync y GetAsync por archivo
alt Referencia ajena, version distinta o artefacto faltante
code_StorageProcessingPreparedTextReadService-->>external_ConsumidorInterno: [concept] excepcion controlada, no entrega
else Artefacto plain_text unico acreditado
loop Archivos de referencias seleccionadas
code_StorageProcessingPreparedTextReadService->>code_StorageProcessingTextQueryRepository: ConsultarFragmentosAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, intentId: long, fileId: long, artifactId: long, processor: string, literal: string?, limit: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingQueryChunk>>
Note over code_StorageProcessingTextQueryRepository: Identidad + intencion + archivo + artefacto, literal null, presupuesto referencias archivo + 1
code_StorageProcessingPreparedTextReadService->>code_StorageProcessingPreparedTextReadService: [concept] validar conjunto, IDs unicos, job, artefacto y pagina, seleccionar referencias
end
code_StorageProcessingPreparedTextReadService->>external_NucleoPersistido: [external] Reconsultar disponibilidad y contrastar Sello
code_StorageProcessingPreparedTextReadService->>code_StorageProcessingPreparedTextReadService: ValidarPermisoLecturaPreparadaAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, usuarioDocumental: long, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task
alt Cambio o cancelacion
code_StorageProcessingPreparedTextReadService-->>external_ConsumidorInterno: [concept] rechazo completo o cancelacion propagada
else Sin cambios
code_StorageProcessingPreparedTextReadService-->>external_ConsumidorInterno: [concept] fragmentos exactos en orden pedido
end
end
```

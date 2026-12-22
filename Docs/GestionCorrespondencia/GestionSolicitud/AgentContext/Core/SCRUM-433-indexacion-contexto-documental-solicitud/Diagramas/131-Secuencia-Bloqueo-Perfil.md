# Adquisición de lease por catálogo

Detalle interno, sin endpoint nuevo. Firmas y rutas completas en [04-Funciones.md](../04-Funciones.md). Las notas resumen condiciones reales y no equivalen a llamadas.

```mermaid
sequenceDiagram
participant code_StorageProcessingDispatcher as StorageProcessingDispatcher [code]
participant code_StorageProcessingDispatchRepository as StorageProcessingDispatchRepository [code]
code_StorageProcessingDispatcher->>code_StorageProcessingDispatcher: ResolverPoliticaIntencionAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, row: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent, token: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy>
Note over code_StorageProcessingDispatcher: Pausa o deshabilitación conserva observación de hijos, perfil inválido no autoriza nueva creación
code_StorageProcessingDispatcher->>code_StorageProcessingDispatchRepository: ClaimAsync(identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, id: long, revision: long, policy: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy, owner: string, leaseSeconds: int, maxConcurrentDocuments: int, token: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingClaim?>
code_StorageProcessingDispatchRepository->>code_StorageProcessingDispatchRepository: ConsultarProcesadorIntencion(intencion: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent): string?
code_StorageProcessingDispatchRepository->>code_StorageProcessingDispatchRepository: BloquearPerfilProcesamientoAsync(sesion: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, clave: string, procesador: string?): System.Threading.Tasks.Task<MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchRepository.PerfilBloqueado>
Note over code_StorageProcessingDispatchRepository: En transacción, OFFICE bloquea perfil/motor Office, null histórico bloquea OCR, desconocido se rechaza
code_StorageProcessingDispatchRepository->>code_StorageProcessingDispatchRepository: CoincidePoliticaPerfilAsync(s: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.Session, identity: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, effective: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingEffectivePolicy, perfil: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingDispatchRepository.PerfilBloqueado, forReconciliation: bool = false): System.Threading.Tasks.Task<bool>
Note over code_StorageProcessingDispatchRepository: Revalida revisiones, clave, familia, huella, límites y capacidad, además del lease de intención
alt Revisión, plazo, ocupación o configuración incompatibles
code_StorageProcessingDispatchRepository-->>code_StorageProcessingDispatcher: null, espera o rechazo controlado según condición [concept]
else Claim válido
code_StorageProcessingDispatchRepository-->>code_StorageProcessingDispatcher: Claim con CanCreateJobs y fencing [concept]
end
Note over code_StorageProcessingDispatchRepository: CreateAsync y RetryFailedChildAsync vuelven a bloquear y revalidar, conservan jobs e identidad. No se dibujan como llamadas obligatorias de ClaimAsync
```

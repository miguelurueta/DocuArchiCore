# 08-Clases-Eventos

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextEventRepository["SolicitudDocumentalContextEventRepository [code]"]
class code_ISolicitudDocumentalContextEventRepository["ISolicitudDocumentalContextEventRepository [code]"]
code_SolicitudDocumentalContextEventRepository : -_persistencia PersistenciaContextoSolicitud
code_SolicitudDocumentalContextEventRepository : +SolicitudDocumentalContextEventRepository(conexiones  IDbConnectionFactory, motor  IDapperCrudEngine) void
code_SolicitudDocumentalContextEventRepository : ~AvanzarCheckpointAsync(sesion  Sesion, ambito  StorageProcessingScope, avance  SolicitudCheckpointAvance, ahora  DateTime) Task
code_SolicitudDocumentalContextEventRepository : +ConsultarCheckpointAsync(ambito  StorageProcessingScope, particion  string, proceso  string, tipo  string, cancelacion  CancellationToken   default) Task~SolicitudCheckpointFilaNullable~
code_SolicitudDocumentalContextEventRepository : -ConsultarCheckpointInternoAsync(sesion  Sesion, ambito  StorageProcessingScope, particion  string, proceso  string, tipo  string) Task~SolicitudCheckpointFilaNullable~
code_SolicitudDocumentalContextEventRepository : +ConsultarEventosAsync(ambito  StorageProcessingScope, identidadResuelta  string, cancelacion  CancellationToken   default) Task~IReadOnlyList~SolicitudEventoFila~~
code_SolicitudDocumentalContextEventRepository ..|> code_ISolicitudDocumentalContextEventRepository
code_ISolicitudDocumentalContextEventRepository : +ConsultarCheckpointAsync(ambito  StorageProcessingScope, particion  string, proceso  string, tipo  string, cancelacion  CancellationToken   default) Task~SolicitudCheckpointFilaNullable~
code_ISolicitudDocumentalContextEventRepository : +ConsultarEventosAsync(ambito  StorageProcessingScope, identidadResuelta  string, cancelacion  CancellationToken   default) Task~IReadOnlyList~SolicitudEventoFila~~
```

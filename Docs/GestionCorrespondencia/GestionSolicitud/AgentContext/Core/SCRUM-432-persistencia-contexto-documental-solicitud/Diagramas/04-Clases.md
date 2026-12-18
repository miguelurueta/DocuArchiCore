# 04-Clases

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextIndexRepository["SolicitudDocumentalContextIndexRepository [code]"]
class code_ISolicitudDocumentalContextIndexRepository["ISolicitudDocumentalContextIndexRepository [code]"]
code_SolicitudDocumentalContextIndexRepository : -_persistencia PersistenciaContextoSolicitud
code_SolicitudDocumentalContextIndexRepository : +SolicitudDocumentalContextIndexRepository(conexiones  IDbConnectionFactory, motor  IDapperCrudEngine) void
code_SolicitudDocumentalContextIndexRepository : -ActualizarCobertura(contexto  SolicitudContextoFila, documentos  IReadOnlyList~SolicitudDocumentoFila~) void
code_SolicitudDocumentalContextIndexRepository : +ConsultarContextoAsync(ambito  StorageProcessingScope, identidadResuelta  string, cancelacion  CancellationToken   default) Task~SolicitudContextoPersistidoNullable~
code_SolicitudDocumentalContextIndexRepository : -ConsultarFilaContextoAsync(sesion  Sesion, clave  StorageProcessingCanonicalKey) Task~SolicitudContextoFilaNullable~
code_SolicitudDocumentalContextIndexRepository : -ConsultarVinculoVigente(json  stringNullable) bool
code_SolicitudDocumentalContextIndexRepository : -GuardarAsociacionAsync(sesion  Sesion, ambito  StorageProcessingScope, eventoOrigen  string, contexto  SolicitudContextoFila, entrada  SolicitudDocumentoProyeccion, fila  SolicitudDocumentoFilaNullable, ahora  DateTime, vinculado  bool   true) Task~SolicitudDocumentoFila~
code_SolicitudDocumentalContextIndexRepository : -GuardarLoteAsync(sesion  Sesion, ambito  StorageProcessingScope, proyeccion  SolicitudContextoProyeccion) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexRepository : +GuardarProyeccionAsync(ambito  StorageProcessingScope, proyeccion  SolicitudContextoProyeccion, cancelacion  CancellationToken   default) Task~SolicitudContextoFila~
code_SolicitudDocumentalContextIndexRepository : ~ValidarIdentidadOriginal(json  stringNullable, original  string) void
code_SolicitudDocumentalContextIndexRepository ..|> code_ISolicitudDocumentalContextIndexRepository
code_ISolicitudDocumentalContextIndexRepository : +ConsultarContextoAsync(ambito  StorageProcessingScope, identidadResuelta  string, cancelacion  CancellationToken   default) Task~SolicitudContextoPersistidoNullable~
code_ISolicitudDocumentalContextIndexRepository : +GuardarProyeccionAsync(ambito  StorageProcessingScope, proyeccion  SolicitudContextoProyeccion, cancelacion  CancellationToken   default) Task~SolicitudContextoFila~
```

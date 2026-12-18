# 09-Clases-Sesion

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_PersistenciaContextoSolicitud["PersistenciaContextoSolicitud [code]"]
class code_Sesion["Sesion [code]"]
code_PersistenciaContextoSolicitud : +PersistenciaContextoSolicitud(conexiones  IDbConnectionFactory, motor  IDapperCrudEngine) void
code_PersistenciaContextoSolicitud : ~EjecutarTransaccionAsync(ambito  StorageProcessingScope, operacion  Func~Sesion, Task~T~~, cancelacion  CancellationToken) Task~T~
code_Sesion : -Tablas IReadOnlyDictionary~Type, string~
code_Sesion : +Sesion(ambito  StorageProcessingScope, motor  IDapperCrudEngine, conexion  IDbConnection, transaccion  IDbTransaction, cancelacion  CancellationToken) void
code_Sesion : ~ActualizarFilaAsync(fila  T, revision  long, columnaRevision  string   "context_version") Task
code_Sesion : ~ConsultarFilasAsync(filtros  Dictionary~string, object~, limite  int   2001) Task~TArrayOf~
code_Sesion : -CrearOpciones(filtros  Dictionary~string, object~) QueryOptions
code_Sesion : ~EliminarReferenciasAsync(asociacion  long) Task
code_Sesion : ~InsertarFilaAsync(fila  T) Task~long~
code_Sesion : -ValidarResultado(resultado  QueryResult~T~) void
code_Sesion : ~ClaveAmbito string
code_Sesion : -Escrituras IDapperCrudTransactionalEngine
```

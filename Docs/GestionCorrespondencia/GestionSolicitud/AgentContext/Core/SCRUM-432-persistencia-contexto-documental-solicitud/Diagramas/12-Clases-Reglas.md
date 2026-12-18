# 12-Clases-Reglas

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_SolicitudContextoReglas["SolicitudContextoReglas [code]"]
class code_SolicitudCheckpointAvance["SolicitudCheckpointAvance [code]"]
class code_SolicitudContextoPersistido["SolicitudContextoPersistido [code]"]
code_SolicitudContextoReglas : +Estados IReadOnlySet~string~
code_SolicitudContextoReglas : +ObtenerClaveAmbito(ambito  StorageProcessingScope) StorageProcessingCanonicalKey
code_SolicitudContextoReglas : +ObtenerClaveContexto(ambito  StorageProcessingScope, identidad  string) StorageProcessingCanonicalKey
code_SolicitudContextoReglas : +ValidarProyeccion(ambito  StorageProcessingScope, proyeccion  SolicitudContextoProyeccion) void
code_SolicitudContextoReglas : +ValidarReferencia(valor  string, limite  int   500) string
code_SolicitudCheckpointAvance : +Cursor long
code_SolicitudCheckpointAvance : +Particion string
code_SolicitudCheckpointAvance : +Proceso string
code_SolicitudCheckpointAvance : +RevisionEsperada long
code_SolicitudCheckpointAvance : +Tipo string
code_SolicitudContextoPersistido : +Contexto SolicitudContextoFila
code_SolicitudContextoPersistido : +Documentos IReadOnlyList~SolicitudDocumentoFila~
code_SolicitudContextoPersistido : +Fragmentos IReadOnlyList~SolicitudFragmentoFila~
```

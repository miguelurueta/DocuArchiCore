# Atributos y operaciones — StorageProcessingTextQueryService

Tipos abreviados suprimiendo espacios de nombres para facilitar la lectura. Propietarios, parámetros, retornos, atributos y dependencias completos están en [04-Funciones.md](../../04-Funciones.md). Los constructores largos tienen una vista individual; sus parámetros no se omiten. Las relaciones se contrastan con interfaces y dependencias obtenidas por Roslyn.

```mermaid
classDiagram
  class code_Clase["StorageProcessingTextQueryService [code]"]
  code_Clase : - AcreditarDocumentoAsync(context ContextoLectura, documentId long, token CancellationToken) Task
  code_Clase : + BuscarTextoGabineteAsync(request StorageProcessingSearchQueryDto, cancellationToken CancellationToken = default) Task~StorageProcessingSearchPageDto~
  code_Clase : + ConsultarTextoDocumentoAsync(documentId long, request StorageProcessingTextQueryDto, cancellationToken CancellationToken = default) Task~StorageProcessingDocumentTextDto~
  code_Clase : - CrearExtracto(text string, literal string) string
  code_Clase : - EjecutarConPresupuestoAsync~T~(operation Func~PresupuestoLectura, CancellationToken, Task~T~~, cancellationToken CancellationToken) Task~T~
  code_Clase : - LeerDocumentoAsync(context ContextoLectura, candidate StorageProcessingQueryCandidate, fileId long?, literal string?, budget PresupuestoLectura, token CancellationToken) Task~LecturaDocumento~
  code_Clase : - ProyectarDiagnosticoArchivo(documentId long, file StorageProcessingFileResult) StorageProcessingTextDiagnosticDto
  code_Clase : - ResolverContextoAsync(cabinet string, documentId long?, token CancellationToken) Task~ContextoLectura~
  code_Clase : - ValidarSolicitud(request object) void
```

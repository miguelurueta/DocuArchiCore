# 05-Clases-IPreparacionDocumentoProcesamientoRepository

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_IPreparacionDocumentoProcesamientoRepository["IPreparacionDocumentoProcesamientoRepository [code]"]
<<interface>> code_IPreparacionDocumentoProcesamientoRepository
code_IPreparacionDocumentoProcesamientoRepository : +ConsultarPreparacionDocumentoAsync(identidad, generacion, cancelacion) Task~StorageProcessingBackfillNullable~
code_IPreparacionDocumentoProcesamientoRepository : +SolicitarPreparacionDocumentoAsync(identidad, generacion, usuarioId, requestId, cancelacion) Task~StorageProcessingBackfillNullable~
class code_PreparacionDocumentoProcesamientoRepository["PreparacionDocumentoProcesamientoRepository [code]"]
code_PreparacionDocumentoProcesamientoRepository : +PreparacionDocumentoProcesamientoRepository(persistencia)
code_PreparacionDocumentoProcesamientoRepository : -CoincidirIdentidadDemanda(carga, prefijo) bool
code_PreparacionDocumentoProcesamientoRepository : +ConsultarPreparacionDocumentoAsync(identidad, generacion, cancelacion) Task~StorageProcessingBackfillNullable~
code_PreparacionDocumentoProcesamientoRepository : +SolicitarPreparacionDocumentoAsync(identidad, generacion, usuarioId, requestId, cancelacion) Task~StorageProcessingBackfillNullable~
code_PreparacionDocumentoProcesamientoRepository : -SolicitarPreparacionDocumentoAsync.AdmitirPreparacionDocumentoAsync() Task~StorageProcessingBackfillNullable~
code_PreparacionDocumentoProcesamientoRepository ..|> code_IPreparacionDocumentoProcesamientoRepository
```

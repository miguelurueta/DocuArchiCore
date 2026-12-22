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
note for code_PreparacionDocumentoProcesamientoRepository "Funcion local de SolicitarPreparacionDocumentoAsync: AdmitirPreparacionDocumentoAsync()"
code_PreparacionDocumentoProcesamientoRepository ..|> code_IPreparacionDocumentoProcesamientoRepository
```

Función local del cuerpo de `SolicitarPreparacionDocumentoAsync`, representada como nota y conservada en el inventario; no es un método de instancia declarado por la clase: `SolicitarPreparacionDocumentoAsync.AdmitirPreparacionDocumentoAsync(): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill?>`.

# 06-Clases-IStorageProcessingTextQueryRepository

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_IStorageProcessingTextQueryRepository["IStorageProcessingTextQueryRepository [code]"]
<<interface>> code_IStorageProcessingTextQueryRepository
code_IStorageProcessingTextQueryRepository : +ConsultarCandidatosAsync(scope, cabinet, documentId, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryCandidate~~
code_IStorageProcessingTextQueryRepository : +ConsultarFragmentosAsync(identity, intentId, fileId, artifactId, processor, literal, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_IStorageProcessingTextQueryRepository : +ConsultarReferenciasFragmentosAsync(identity, intentId, fileId, artifactId, processor, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_IStorageProcessingTextQueryRepository : +ContarFragmentosAsync(identity, intentId, fileId, artifactId, processor, cancellationToken) Task~long~
class code_StorageProcessingTextQueryRepository["StorageProcessingTextQueryRepository [code]"]
code_StorageProcessingTextQueryRepository : +StorageProcessingTextQueryRepository(store, engine)
code_StorageProcessingTextQueryRepository : +ConsultarCandidatosAsync(scope, cabinet, documentId, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryCandidate~~
code_StorageProcessingTextQueryRepository : +ConsultarFragmentosAsync(identity, intentId, fileId, artifactId, processor, literal, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingTextQueryRepository : +ConsultarReferenciasFragmentosAsync(identity, intentId, fileId, artifactId, processor, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingTextQueryRepository : +ContarFragmentosAsync(identity, intentId, fileId, artifactId, processor, cancellationToken) Task~long~
code_StorageProcessingTextQueryRepository : -CrearConsultaFragmentos(identity, intentId, fileId, artifactId, processor, literal, limit) QueryOptions
class code_TotalFragmentos["TotalFragmentos [code]"]
code_TotalFragmentos : +long Value
code_StorageProcessingTextQueryRepository ..|> code_IStorageProcessingTextQueryRepository
```

# 16-Clases-IStorageProcessingTextQueryReposito

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_IStorageProcessingTextQueryRepository["IStorageProcessingTextQueryRepository [code]"]
class code_StorageProcessingTextQueryRepository["StorageProcessingTextQueryRepository [code]"]
class code_TotalFragmentos["TotalFragmentos [code]"]
code_IStorageProcessingTextQueryRepository : +ConsultarCandidatosAsync(scope, cabinet, documentId, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryCandidate~~
code_IStorageProcessingTextQueryRepository : +ConsultarFragmentosAsync(identity, intentId, fileId, artifactId, processor, literal, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_IStorageProcessingTextQueryRepository : +ConsultarReferenciasFragmentosAsync(identity, intentId, fileId, artifactId, processor, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_IStorageProcessingTextQueryRepository : +ContarFragmentosAsync(identity, intentId, fileId, artifactId, processor, cancellationToken) Task~long~
code_StorageProcessingTextQueryRepository : +StorageProcessingTextQueryRepository(store, engine)
code_StorageProcessingTextQueryRepository : +ConsultarCandidatosAsync(scope, cabinet, documentId, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryCandidate~~
code_StorageProcessingTextQueryRepository : +ConsultarFragmentosAsync(identity, intentId, fileId, artifactId, processor, literal, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingTextQueryRepository : +ConsultarReferenciasFragmentosAsync(identity, intentId, fileId, artifactId, processor, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingTextQueryRepository : +ContarFragmentosAsync(identity, intentId, fileId, artifactId, processor, cancellationToken) Task~long~
code_StorageProcessingTextQueryRepository : -CrearConsultaFragmentos(identity, intentId, fileId, artifactId, processor, literal, limit) QueryOptions
code_StorageProcessingTextQueryRepository ..|> code_IStorageProcessingTextQueryRepository
code_TotalFragmentos : +Value long
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.

# 16-Clases-IStorageProcessingTextQueryRepository

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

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
code_StorageProcessingTextQueryRepository : +StorageProcessingTextQueryRepository(store, engine) void
code_StorageProcessingTextQueryRepository : +ConsultarCandidatosAsync(scope, cabinet, documentId, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryCandidate~~
code_StorageProcessingTextQueryRepository : +ConsultarFragmentosAsync(identity, intentId, fileId, artifactId, processor, literal, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingTextQueryRepository : +ConsultarReferenciasFragmentosAsync(identity, intentId, fileId, artifactId, processor, limit, cancellationToken) Task~IReadOnlyList~StorageProcessingQueryChunk~~
code_StorageProcessingTextQueryRepository : +ContarFragmentosAsync(identity, intentId, fileId, artifactId, processor, cancellationToken) Task~long~
code_StorageProcessingTextQueryRepository : -CrearConsultaFragmentos(identity, intentId, fileId, artifactId, processor, literal, limit) QueryOptions
code_StorageProcessingTextQueryRepository ..|> code_IStorageProcessingTextQueryRepository
code_TotalFragmentos : +Value long
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.

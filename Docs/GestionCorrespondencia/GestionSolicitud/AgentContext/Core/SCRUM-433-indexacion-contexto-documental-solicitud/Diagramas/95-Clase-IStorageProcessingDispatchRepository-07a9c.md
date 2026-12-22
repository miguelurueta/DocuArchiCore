# 95-Clase-IStorageProcessingDispatchRepository-07a9c

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_07a9c44116c9["IStorageProcessingDispatchRepository [code]"]
<<interface>> code_class_07a9c44116c9
code_class_07a9c44116c9 : +ClaimAsync(identity, id, revision, policy, owner, leaseSeconds, maxConcurrentDocuments, token) Task~StorageProcessingClaimNullable~
code_class_07a9c44116c9 : +ConsecutiveFailuresAsync(identity, intentId, limit, token) Task~int~
code_class_07a9c44116c9 : +CreateAsync(claim, file, parent, ocr, office, token) Task~StorageProcessingDispatch~
code_class_07a9c44116c9 : +FilePageAsync(identity, intentId, afterId, limit, token) Task~IReadOnlyList~StorageProcessingManifestFile~~
code_class_07a9c44116c9 : +GetAsync(identity, intentId, fileId, token) Task~StorageProcessingDispatchNullable~
code_class_07a9c44116c9 : +PageAsync(scope, afterId, limit, token) Task~IReadOnlyList~StorageProcessingIntent~~
code_class_07a9c44116c9 : +ReleaseAsync(claim, finalState, errorCode, nextAttemptAt, token, retryAfterSeconds) Task~bool~
code_class_07a9c44116c9 : +RenewAsync(claim, leaseSeconds, token) Task~bool~
code_class_07a9c44116c9 : +RetryFailedChildAsync(claim, fileId, maxAttempts, maxBackoffSeconds, token) Task~StorageProcessingRetry~
```

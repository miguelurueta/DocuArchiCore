# 14-Clases-IStorageProcessingIntentRepository

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_IStorageProcessingIntentRepository["IStorageProcessingIntentRepository [code]"]
<<interface>> code_IStorageProcessingIntentRepository
code_IStorageProcessingIntentRepository : +CancelAtomicAsync(identity, id, token) Task~bool~
code_IStorageProcessingIntentRepository : +CancelPendingAsync(identity, id, revision, token) Task~bool~
code_IStorageProcessingIntentRepository : +DocumentExistsAsync(identity, token) Task~bool~
code_IStorageProcessingIntentRepository : +GetAsync(identity, id, token) Task~StorageProcessingIntentNullable~
code_IStorageProcessingIntentRepository : +IsJobLinkedAsync(identity, intentId, jobId, token) Task~bool~
code_IStorageProcessingIntentRepository : +LatestAsync(identity, token) Task~StorageProcessingIntentNullable~
code_IStorageProcessingIntentRepository : +ListAsync(identity, token) Task~IReadOnlyList~StorageProcessingIntent~~
code_IStorageProcessingIntentRepository : +MaterializeAsync(identity, id, expectedRevision, manifestId, policy, token) Task~StorageProcessingIntent~
code_IStorageProcessingIntentRepository : +PendingPageAsync(scope, afterId, limit, token) Task~IReadOnlyList~StorageProcessingIntent~~
code_IStorageProcessingIntentRepository : +RegisterAsync(identity, storageOperationId, operation, profileKey, profileVersion, extractorVersion, policySnapshot, requestId, token) Task~StorageProcessingIntent~
code_IStorageProcessingIntentRepository : +RegisterEnlistedAsync(admission, requestId, connection, transaction, token) Task~StorageProcessingIntent~
code_IStorageProcessingIntentRepository : +TransitionAsync(identity, id, expectedRevision, from, to, context, leaseOwner, leaseUntil, nextAttemptAt, token) Task~bool~
```

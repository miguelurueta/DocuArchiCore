# 15-Clases-StorageProcessingIntentRepository

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_StorageProcessingIntentRepository["StorageProcessingIntentRepository [code]"]
code_StorageProcessingIntentRepository : +StorageProcessingIntentRepository(store)
code_StorageProcessingIntentRepository : +CancelAtomicAsync(identity, id, token) Task~bool~
code_StorageProcessingIntentRepository : +CancelPendingAsync(identity, id, revision, token) Task~bool~
code_StorageProcessingIntentRepository : +DocumentExistsAsync(identity, token) Task~bool~
code_StorageProcessingIntentRepository : -Filters(identity, id) Dictionary~string  object~
code_StorageProcessingIntentRepository : +GetAsync(identity, id, token) Task~StorageProcessingIntentNullable~
code_StorageProcessingIntentRepository : +IsJobLinkedAsync(identity, intentId, jobId, token) Task~bool~
code_StorageProcessingIntentRepository : +LatestAsync(identity, token) Task~StorageProcessingIntentNullable~
code_StorageProcessingIntentRepository : +ListAsync(identity, token) Task~IReadOnlyList~StorageProcessingIntent~~
code_StorageProcessingIntentRepository : +MaterializeAsync(identity, id, expectedRevision, manifestId, policy, token) Task~StorageProcessingIntent~
code_StorageProcessingIntentRepository : +PendingPageAsync(scope, afterId, limit, token) Task~IReadOnlyList~StorageProcessingIntent~~
code_StorageProcessingIntentRepository : +RegisterAsync(identity, storageOperationId, operation, profileKey, profileVersion, extractorVersion, policySnapshot, requestId, token) Task~StorageProcessingIntent~
code_StorageProcessingIntentRepository : +RegisterEnlistedAsync(admission, requestId, connection, transaction, token) Task~StorageProcessingIntent~
code_StorageProcessingIntentRepository : +TransitionAsync(identity, id, expectedRevision, from, to, context, leaseOwner, leaseUntil, nextAttemptAt, token) Task~bool~
```

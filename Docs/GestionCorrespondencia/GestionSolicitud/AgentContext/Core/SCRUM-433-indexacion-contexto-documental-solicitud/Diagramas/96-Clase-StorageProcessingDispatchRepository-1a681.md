# 96-Clase-StorageProcessingDispatchRepository-1a681

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_1a681d473e1c["StorageProcessingDispatchRepository [code]"]
code_class_1a681d473e1c : +StorageProcessingDispatchRepository(store)
code_class_1a681d473e1c : -BloquearPerfilProcesamientoAsync(sesion, clave, procesador) Task~PerfilBloqueado~
code_class_1a681d473e1c : +ClaimAsync(identity, id, revision, policy, owner, leaseSeconds, maxConcurrentDocuments, token) Task~StorageProcessingClaimNullable~
code_class_1a681d473e1c : -CoincidePoliticaPerfilAsync(s, identity, effective, perfil, forReconciliation) Task~bool~
code_class_1a681d473e1c : +ConsecutiveFailuresAsync(identity, intentId, limit, token) Task~int~
code_class_1a681d473e1c : -ConsultarProcesadorIntencion(intencion) stringNullable
code_class_1a681d473e1c : +CreateAsync(claim, file, parent, ocr, office, token) Task~StorageProcessingDispatch~
code_class_1a681d473e1c : +FilePageAsync(identity, intentId, afterId, limit, token) Task~IReadOnlyList~StorageProcessingManifestFile~~
code_class_1a681d473e1c : +GetAsync(identity, intentId, fileId, token) Task~StorageProcessingDispatchNullable~
code_class_1a681d473e1c : -IdentityFilter(identity, id) Dictionary~string  object~
code_class_1a681d473e1c : -Intent(s, identity, id) Task~StorageProcessingIntent~
code_class_1a681d473e1c : +PageAsync(scope, afterId, limit, token) Task~IReadOnlyList~StorageProcessingIntent~~
code_class_1a681d473e1c : +ReleaseAsync(claim, finalState, errorCode, nextAttemptAt, token, retryAfterSeconds) Task~bool~
code_class_1a681d473e1c : +RenewAsync(claim, leaseSeconds, token) Task~bool~
code_class_1a681d473e1c : -RequireOwner(row, claim, now) void
code_class_1a681d473e1c : +RetryFailedChildAsync(claim, fileId, maxAttempts, maxBackoffSeconds, token) Task~StorageProcessingRetry~
note for code_class_1a681d473e1c "Funcion local de CoincidePoliticaPerfilAsync: Min(first, second)"
```

Función local del cuerpo de `CoincidePoliticaPerfilAsync`, representada como nota y conservada en el inventario; no es un método de instancia declarado por la clase: `CoincidePoliticaPerfilAsync.Min<T>(first: T?, second: T?): T?`.

# 102-Clase-IStorageProcessingAdmissionService-fc65b

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_fc65b027edf2["IStorageProcessingAdmissionService [code]"]
<<interface>> code_class_fc65b027edf2
code_class_fc65b027edf2 : +CancelAsync(context, token) Task
code_class_fc65b027edf2 : +ConfirmAsync(context, token) Task
code_class_fc65b027edf2 : +EnlistAsync(context, connection, transaction, token) Task
code_class_fc65b027edf2 : +IsCurrentAsync(serverAlias, cabinet, documentId, jobId, token) Task~bool~
code_class_fc65b027edf2 : +PrepareAsync(context, reservation, token) Task
code_class_fc65b027edf2 : +ReconcileAsync(serverAlias, afterId, token) Task~StorageProcessingRecoveryPage~
code_class_fc65b027edf2 : +RevalidateAfterMutationAsync(serverAlias, cabinet, documentId, requestId, token) Task
```

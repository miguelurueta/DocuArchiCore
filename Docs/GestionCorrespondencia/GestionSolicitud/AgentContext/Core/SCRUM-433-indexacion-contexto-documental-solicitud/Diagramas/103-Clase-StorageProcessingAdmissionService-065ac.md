# 103-Clase-StorageProcessingAdmissionService-065ac

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_065acdacd19e["StorageProcessingAdmissionService [code]"]
code_class_065acdacd19e : +StorageProcessingAdmissionService(options, identities, policies, policyResolver, configurations, intents, manifests, plans, routes, paths, logger, configuracionesOffice)
code_class_065acdacd19e : +CancelAsync(context, token) Task
code_class_065acdacd19e : -ConfirmarAdmisionDocumentoAsync(row, identity, token) Task~bool~
code_class_065acdacd19e : +ConfirmAsync(context, token) Task
code_class_065acdacd19e : -Decision(context, decision) void
code_class_065acdacd19e : ~Describe(ordinal, name, path, token) Task~StorageProcessingFile~
code_class_065acdacd19e : +EnlistAsync(context, connection, transaction, token) Task
code_class_065acdacd19e : +IsCurrentAsync(serverAlias, cabinet, documentId, jobId, token) Task~bool~
code_class_065acdacd19e : +PrepareAsync(context, reservation, token) Task
code_class_065acdacd19e : +ReconcileAsync(serverAlias, afterId, token) Task~StorageProcessingRecoveryPage~
code_class_065acdacd19e : -ResolverPoliticaDocumentoAsync(identity, extension, token) Task~StorageProcessingEffectivePolicy~
code_class_065acdacd19e : +RevalidateAfterMutationAsync(serverAlias, cabinet, documentId, requestId, token) Task
```

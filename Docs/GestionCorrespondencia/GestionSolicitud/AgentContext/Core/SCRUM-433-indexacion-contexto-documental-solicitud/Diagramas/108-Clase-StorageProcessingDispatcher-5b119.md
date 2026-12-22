# 108-Clase-StorageProcessingDispatcher-5b119

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_5b11913197fc["StorageProcessingDispatcher [code]"]
code_class_5b11913197fc : +StorageProcessingDispatcher(integration, settings, identities, policies, policyResolver, configurations, dispatches, sources, processing, results, logger, configuracionesOffice)
code_class_5b11913197fc : +Code(error) string
code_class_5b11913197fc : -Heartbeat(claim, stop, processingStop) Task
code_class_5b11913197fc : +IsTransient(error) bool
code_class_5b11913197fc : -Process(claim, token) Task
code_class_5b11913197fc : -ResolverPoliticaIntencionAsync(identity, row, token) Task~StorageProcessingEffectivePolicy~
code_class_5b11913197fc : -RunClaim(claim, hostToken) Task
code_class_5b11913197fc : +RunPageAsync(serverAlias, afterId, token) Task~long~
code_class_5b11913197fc : +ValidateOptions(options) void
```

# 49-Clase-OfficeWorkerHostedService-6b8fc

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_6b8fce1a48c0["OfficeWorkerHostedService [code]"]
code_class_6b8fce1a48c0 : -Dictionary~string  long~ _backfillCursors
code_class_6b8fce1a48c0 : -StorageProcessingDispatchOptions _dispatch
code_class_6b8fce1a48c0 : -Dictionary~string  long~ _dispatchCursors
code_class_6b8fce1a48c0 : -StorageProcessingOptions _integration
code_class_6b8fce1a48c0 : -ILogger~OfficeWorkerHostedService~ _logger
code_class_6b8fce1a48c0 : -DocumentProcessingOfficeWorkerOptions _options
code_class_6b8fce1a48c0 : -Dictionary~string  long~ _recoveryCursors
code_class_6b8fce1a48c0 : -IServiceScopeFactory _scopeFactory
code_class_6b8fce1a48c0 : +OfficeWorkerHostedService(scopeFactory, options, logger, integration, dispatch)
code_class_6b8fce1a48c0 : -EjecutarAliasAsync(alias, stoppingToken) Task
code_class_6b8fce1a48c0 : -EjecutarLoteAsync(stoppingToken) Task
code_class_6b8fce1a48c0 : #ExecuteAsync(stoppingToken) Task
code_class_6b8fce1a48c0 : -GetInterval() TimeSpan
code_class_6b8fce1a48c0 : -SafeLogError(exception, message) void
```

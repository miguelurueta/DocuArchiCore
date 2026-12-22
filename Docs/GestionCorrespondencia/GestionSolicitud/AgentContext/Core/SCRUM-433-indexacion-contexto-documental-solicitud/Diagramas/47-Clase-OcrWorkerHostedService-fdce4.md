# 47-Clase-OcrWorkerHostedService-fdce4

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_fdce4be46e8c["OcrWorkerHostedService [code]"]
code_class_fdce4be46e8c : -Dictionary~string  long~ _backfillCursors
code_class_fdce4be46e8c : -StorageProcessingDispatchOptions _dispatch
code_class_fdce4be46e8c : -Dictionary~string  long~ _dispatchCursors
code_class_fdce4be46e8c : -StorageProcessingOptions _integration
code_class_fdce4be46e8c : -ILogger~OcrWorkerHostedService~ _logger
code_class_fdce4be46e8c : -DocumentProcessingOcrWorkerOptions _options
code_class_fdce4be46e8c : -Dictionary~string  long~ _recoveryCursors
code_class_fdce4be46e8c : -IServiceScopeFactory _scopeFactory
code_class_fdce4be46e8c : +OcrWorkerHostedService(scopeFactory, options, logger, integration, dispatch)
code_class_fdce4be46e8c : -EjecutarAliasAsync(alias, stoppingToken) Task
code_class_fdce4be46e8c : -EjecutarLoteAsync(stoppingToken) Task
code_class_fdce4be46e8c : #ExecuteAsync(stoppingToken) Task
code_class_fdce4be46e8c : -GetInterval() TimeSpan
code_class_fdce4be46e8c : -SafeLogError(exception, message) void
```

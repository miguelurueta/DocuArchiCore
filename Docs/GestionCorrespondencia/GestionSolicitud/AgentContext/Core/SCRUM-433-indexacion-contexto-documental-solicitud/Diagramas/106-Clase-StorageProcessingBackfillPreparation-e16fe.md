# 106-Clase-StorageProcessingBackfillPreparation-e16fe

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_e16fe3b39bba["StorageProcessingBackfillPreparation [code]"]
code_class_e16fe3b39bba : +StorageProcessingBackfillPreparation(identities, locations, routes, folders, paths, naming, policies, policyResolver, configurations, intents, dispatches, results, configuracionesOffice)
code_class_e16fe3b39bba : +PrepareAsync(scope, operation, documentId, token) Task~StorageProcessingBackfillItem~
```

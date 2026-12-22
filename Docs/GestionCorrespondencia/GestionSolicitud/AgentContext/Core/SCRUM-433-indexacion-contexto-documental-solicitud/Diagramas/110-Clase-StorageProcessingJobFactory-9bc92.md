# 110-Clase-StorageProcessingJobFactory-9bc92

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_9bc92ab3dc46["StorageProcessingJobFactory [code]"]
code_class_9bc92ab3dc46 : +StorageProcessingJobFactory(dispatches, sources, jobs, ocrConfigurations, officeConfigurations, ocrRuntime)
code_class_9bc92ab3dc46 : -Accepted(dispatch, alias, token) Task~DocumentProcessingJobAccepted~
code_class_9bc92ab3dc46 : +CreateAsync(claim, file, token) Task~DocumentProcessingJobAccepted~
```

# 134-Clase-StorageProcessingFileSourceResolver-4533e

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_4533e5611bb7["StorageProcessingFileSourceResolver [code]"]
code_class_4533e5611bb7 : +StorageProcessingFileSourceResolver(routes, paths)
code_class_4533e5611bb7 : +DetectNumberedFormatAsync(path, token) Task~string~
code_class_4533e5611bb7 : ~RequireNoReparse(root, path, allowMissingFile) void
code_class_4533e5611bb7 : +ResolveAsync(claim, file, token) Task~DocumentProcessingSourceResolution~
code_class_4533e5611bb7 : -Root(claim) Task~string~
code_class_4533e5611bb7 : -Snapshot(claim) StorageProcessingAdmissionSnapshot
code_class_4533e5611bb7 : +VerifySetAsync(claim, token) Task
```

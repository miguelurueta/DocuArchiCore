# 105-Clase-IStorageProcessingBackfillPreparation-40f2b

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_40f2be73441d["IStorageProcessingBackfillPreparation [code]"]
<<interface>> code_class_40f2be73441d
code_class_40f2be73441d : +PrepareAsync(scope, operation, documentId, token) Task~StorageProcessingBackfillItem~
```

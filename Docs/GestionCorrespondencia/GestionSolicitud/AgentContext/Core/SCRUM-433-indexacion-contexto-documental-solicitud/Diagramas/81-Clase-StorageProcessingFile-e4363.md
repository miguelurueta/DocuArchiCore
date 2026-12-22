# 81-Clase-StorageProcessingFile-e4363

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_e4363edf56fc["StorageProcessingFile [code]"]
code_class_e4363edf56fc : +StorageProcessingFile(Ordinal, LogicalFileId, FileHash, SizeBytes)
code_class_e4363edf56fc : +string FileHash
code_class_e4363edf56fc : +string LogicalFileId
code_class_e4363edf56fc : +int Ordinal
code_class_e4363edf56fc : +ulong SizeBytes
```

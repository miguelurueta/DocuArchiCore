# 85-Clase-StorageProcessingManifestDescriptor-d4377

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_d4377d270513["StorageProcessingManifestDescriptor [code]"]
code_class_d4377d270513 : +StorageProcessingManifestDescriptor(Content, Files)
code_class_d4377d270513 : +StorageProcessingCanonicalKey Content
code_class_d4377d270513 : +IReadOnlyList~StorageProcessingFile~ Files
```

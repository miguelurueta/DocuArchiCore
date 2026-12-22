# 133-Clase-IStorageProcessingFileSourceResolver-284da

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_284da53f30f7["IStorageProcessingFileSourceResolver [code]"]
<<interface>> code_class_284da53f30f7
code_class_284da53f30f7 : +ResolveAsync(claim, file, token) Task~DocumentProcessingSourceResolution~
code_class_284da53f30f7 : +VerifySetAsync(claim, token) Task
```

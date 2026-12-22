# 104-Clase-StorageProcessingPhysicalManifest-63b7f

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_63b7fdffa6eb["StorageProcessingPhysicalManifest [code]"]
code_class_63b7fdffa6eb : +EsArchivoAcompananteNumerado(nombreArchivo) bool
code_class_63b7fdffa6eb : -SafeName(value) bool
code_class_63b7fdffa6eb : -SafeRelative(value) bool
code_class_63b7fdffa6eb : +Validate(snapshot) void
code_class_63b7fdffa6eb : +VerifyAsync(snapshot, root, paths, token) Task~StorageProcessingManifestDescriptor~
```

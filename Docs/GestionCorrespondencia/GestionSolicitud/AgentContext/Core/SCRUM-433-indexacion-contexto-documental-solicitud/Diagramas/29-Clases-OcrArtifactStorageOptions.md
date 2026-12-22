# 29-Clases-OcrArtifactStorageOptions

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_OcrArtifactStorageOptions["OcrArtifactStorageOptions [code]"]
code_OcrArtifactStorageOptions : +bool CreateDirectories
code_OcrArtifactStorageOptions : +string Provider
code_OcrArtifactStorageOptions : +string RelativeBasePath
code_OcrArtifactStorageOptions : +string RootKey
code_OcrArtifactStorageOptions : +string RootPath
code_OcrArtifactStorageOptions : +bool WriteManifest
```

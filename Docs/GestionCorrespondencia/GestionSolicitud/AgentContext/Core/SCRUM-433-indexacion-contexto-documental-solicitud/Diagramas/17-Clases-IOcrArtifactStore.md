# 17-Clases-IOcrArtifactStore

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_IOcrArtifactStore["IOcrArtifactStore [code]"]
<<interface>> code_IOcrArtifactStore
code_IOcrArtifactStore : +BuildManifestAsync(ocrJobId, operationId, stableSourceId, defaultDbAlias, cancellationToken) Task~OcrArtifactManifest~
code_IOcrArtifactStore : +StoreAsync(request, cancellationToken) Task~OcrArtifactStoreResult~
code_IOcrArtifactStore : +WriteManifestAsync(ocrJobId, operationId, stableSourceId, defaultDbAlias, usuario, cancellationToken) Task~OcrArtifactStoreResult~
```

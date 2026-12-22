# 22-Clases-OcrArtifactStore

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_OcrArtifactStore["OcrArtifactStore [code]"]
code_OcrArtifactStore : -IOcrArtifactRepository _artifactRepository
code_OcrArtifactStore : -ILogger~OcrArtifactStore~ _logger
code_OcrArtifactStore : -RespuestaHistoricalOcrOptions _options
code_OcrArtifactStore : +OcrArtifactStore(artifactRepository, options, logger)
code_OcrArtifactStore : +BuildManifestAsync(ocrJobId, operationId, stableSourceId, defaultDbAlias, cancellationToken) Task~OcrArtifactManifest~
code_OcrArtifactStore : -BuildRelativeJobDirectory(createdAt, context, ocrJobId) string
code_OcrArtifactStore : -ComputeSha256Async(path, cancellationToken) Task~string~
code_OcrArtifactStore : -Fail(code, message) OcrArtifactStoreResult
code_OcrArtifactStore : -ResolveFileName(request) string
code_OcrArtifactStore : -ResolveProvider() string
code_OcrArtifactStore : -ResolveRootKey() string
code_OcrArtifactStore : -ResolveRootPath() string
code_OcrArtifactStore : -ResolveStorageTarget(request) (string DirectoryPath  string FullPath  string RelativePath)
code_OcrArtifactStore : -SanitizeSegment(value, fallback) string
code_OcrArtifactStore : +StoreAsync(request, cancellationToken) Task~OcrArtifactStoreResult~
code_OcrArtifactStore : -ToDescriptor(artifact, artifactId) OcrArtifactDescriptor
code_OcrArtifactStore : -ToRelativePath(path) string
code_OcrArtifactStore : -ValidateStoreRequest(request) (string Code  string Message)Nullable
code_OcrArtifactStore : +WriteManifestAsync(ocrJobId, operationId, stableSourceId, defaultDbAlias, usuario, cancellationToken) Task~OcrArtifactStoreResult~
```

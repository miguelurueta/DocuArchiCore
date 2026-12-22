# 16-Clases-DocumentProcessingOcrJobProcessor

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_DocumentProcessingOcrJobProcessor["DocumentProcessingOcrJobProcessor [code]"]
code_DocumentProcessingOcrJobProcessor : -IOcrArtifactStore _artifactStore
code_DocumentProcessingOcrJobProcessor : -IRespuestaHistoricalOcrEngine _engine
code_DocumentProcessingOcrJobProcessor : -ILogger~DocumentProcessingOcrJobProcessor~ _logger
code_DocumentProcessingOcrJobProcessor : -IOcrTextChunkService _textChunkService
code_DocumentProcessingOcrJobProcessor : +DocumentProcessingOcrJobProcessor(engine, artifactStore, textChunkService, logger)
code_DocumentProcessingOcrJobProcessor : -Fail(request, errorCode, errorMessage) OcrWorkerExecutionResult
code_DocumentProcessingOcrJobProcessor : -IsLowConfidenceWithText(result) bool
code_DocumentProcessingOcrJobProcessor : +ProcessAsync(request, cancellationToken) Task~OcrWorkerExecutionResult~
```

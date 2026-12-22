# 26-Clases-OcrTextChunkService

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_OcrTextChunkService["OcrTextChunkService [code]"]
code_OcrTextChunkService : -ILogger~OcrTextChunkService~ _logger
code_OcrTextChunkService : -RespuestaHistoricalOcrOptions _options
code_OcrTextChunkService : -IOcrTextChunkRepository _repository
code_OcrTextChunkService : +OcrTextChunkService(repository, options, logger)
code_OcrTextChunkService : +ChunkAsync(ocrJobId, artifactId, text, defaultDbAlias, usuario, cancellationToken) Task~OcrTextChunkResult~
code_OcrTextChunkService : -ConstruirFragmentosTexto(ocrJobId, artifactId, texto, paginas, cancelacion) IReadOnlyList~OcrTextChunk~
code_OcrTextChunkService : +CrearFragmentosPorPaginaAsync(ocrJobId, artifactId, texto, paginas, alias, usuario, cancelacion) Task~OcrTextChunkResult~
code_OcrTextChunkService : -EstimateTokenCount(value) int
code_OcrTextChunkService : -Fail(code, message) OcrTextChunkResult
code_OcrTextChunkService : -Sha256Text(value) string
code_OcrTextChunkService : -ValidarMapaPaginas(texto, paginas) bool
```

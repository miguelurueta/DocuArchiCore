# 35-Clases-TesseractRespuestaHistoricalOcrEngine

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_TesseractRespuestaHistoricalOcrEngine["TesseractRespuestaHistoricalOcrEngine [code]"]
code_TesseractRespuestaHistoricalOcrEngine : -ILogger~TesseractRespuestaHistoricalOcrEngine~ _logger
code_TesseractRespuestaHistoricalOcrEngine : -RespuestaHistoricalOcrOptions _options
code_TesseractRespuestaHistoricalOcrEngine : +TesseractRespuestaHistoricalOcrEngine(options, logger)
code_TesseractRespuestaHistoricalOcrEngine : -AdjuntarPaginasOcr(resultado, paginas) RespuestaHistoricalOcrResult
code_TesseractRespuestaHistoricalOcrEngine : -AppendToolDirectoryToPath(startInfo, executablePath) void
code_TesseractRespuestaHistoricalOcrEngine : -CreateArtifactDirectory(request) string
code_TesseractRespuestaHistoricalOcrEngine : +ExtractAsync(request, cancellationToken) Task~RespuestaHistoricalOcrResult~
code_TesseractRespuestaHistoricalOcrEngine : +ExtractConfiguredAsync(request, snapshot, token) Task~RespuestaHistoricalOcrResult~
code_TesseractRespuestaHistoricalOcrEngine : -ExtraerImagenConPaginasAsync(request, artifactDirectory, executable, provider, languages, sw, cancellationToken) Task~RespuestaHistoricalOcrResult~
code_TesseractRespuestaHistoricalOcrEngine : -ExtraerPdfConPaginasAsync(request, artifactDirectory, provider, languages, sw, cancellationToken) Task~RespuestaHistoricalOcrResult~
code_TesseractRespuestaHistoricalOcrEngine : -IsPdf(request) bool
code_TesseractRespuestaHistoricalOcrEngine : -LogUnexpected(request, error, provider) void
code_TesseractRespuestaHistoricalOcrEngine : -TruncateToolOutput(content) string
code_TesseractRespuestaHistoricalOcrEngine : -TryDeleteDirectory(directory) void
code_TesseractRespuestaHistoricalOcrEngine : -WriteToolOutput(path, content) void
```

# 32-Clases-RespuestaHistoricalOcrOptions

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_RespuestaHistoricalOcrOptions["RespuestaHistoricalOcrOptions [code]"]
code_RespuestaHistoricalOcrOptions : +string ArtifactsRootPath
code_RespuestaHistoricalOcrOptions : +OcrArtifactStorageOptions ArtifactStorage
code_RespuestaHistoricalOcrOptions : +bool Enabled
code_RespuestaHistoricalOcrOptions : +string GhostscriptExecutablePath
code_RespuestaHistoricalOcrOptions : +bool KeepArtifactsOnFailure
code_RespuestaHistoricalOcrOptions : +bool KeepArtifactsOnSuccess
code_RespuestaHistoricalOcrOptions : +string Languages
code_RespuestaHistoricalOcrOptions : +int MinMeanConfidence
code_RespuestaHistoricalOcrOptions : +int MinTextLength
code_RespuestaHistoricalOcrOptions : +bool OcrMyPdfDeskew
code_RespuestaHistoricalOcrOptions : +string OcrMyPdfExecutablePath
code_RespuestaHistoricalOcrOptions : +bool OcrMyPdfForceOcr
code_RespuestaHistoricalOcrOptions : +int OcrMyPdfJobs
code_RespuestaHistoricalOcrOptions : +int OcrMyPdfOptimize
code_RespuestaHistoricalOcrOptions : +bool OcrMyPdfRedoOcr
code_RespuestaHistoricalOcrOptions : +bool OcrMyPdfSkipText
code_RespuestaHistoricalOcrOptions : +string Provider
code_RespuestaHistoricalOcrOptions : +OcrSyncExecutionOptions SyncExecution
code_RespuestaHistoricalOcrOptions : +string TesseractExecutablePath
code_RespuestaHistoricalOcrOptions : +OcrTextChunkOptions TextChunking
code_RespuestaHistoricalOcrOptions : +int TimeoutSeconds
```

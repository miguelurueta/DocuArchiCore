# 34-Clases-RespuestaHistoricalOcrResult

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_RespuestaHistoricalOcrResult["RespuestaHistoricalOcrResult [code]"]
code_RespuestaHistoricalOcrResult : +Fail(code, message, provider, languages, durationMs, retryable, text, meanConfidence) RespuestaHistoricalOcrResult
code_RespuestaHistoricalOcrResult : +Ok(text, provider, languages, meanConfidence, durationMs) RespuestaHistoricalOcrResult
code_RespuestaHistoricalOcrResult : +long DurationMs
code_RespuestaHistoricalOcrResult : +stringNullable ErrorCode
code_RespuestaHistoricalOcrResult : +stringNullable ErrorMessage
code_RespuestaHistoricalOcrResult : +bool IsRetryable
code_RespuestaHistoricalOcrResult : +string Languages
code_RespuestaHistoricalOcrResult : +decimalNullable MeanConfidence
code_RespuestaHistoricalOcrResult : +IReadOnlyList~TramoPaginaOcr~Nullable Paginas
code_RespuestaHistoricalOcrResult : +string Provider
code_RespuestaHistoricalOcrResult : +bool Success
code_RespuestaHistoricalOcrResult : +string Text
```

# 23-Clases-OcrPdfaValidator

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_OcrPdfaValidator["OcrPdfaValidator [code]"]
code_OcrPdfaValidator : -ILogger~OcrPdfaValidator~ _logger
code_OcrPdfaValidator : +OcrPdfaValidator(logger)
code_OcrPdfaValidator : -Fail(code, message) OcrPdfaValidationResult
code_OcrPdfaValidator : +ValidateAsync(request, cancellationToken) Task~OcrPdfaValidationResult~
```

# 24-Clases-OcrPdfDeliveryPolicy

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_OcrPdfDeliveryPolicy["OcrPdfDeliveryPolicy [code]"]
code_OcrPdfDeliveryPolicy : -ILogger~OcrPdfDeliveryPolicy~ _logger
code_OcrPdfDeliveryPolicy : +OcrPdfDeliveryPolicy(logger)
code_OcrPdfDeliveryPolicy : -NormalizeAction(action) string
code_OcrPdfDeliveryPolicy : -Ready(status, pdfaRequested, pdfaReady, artifacts) OcrPdfDeliveryPolicyResult
code_OcrPdfDeliveryPolicy : +Resolve(request, artifacts) OcrPdfDeliveryPolicyResult
```

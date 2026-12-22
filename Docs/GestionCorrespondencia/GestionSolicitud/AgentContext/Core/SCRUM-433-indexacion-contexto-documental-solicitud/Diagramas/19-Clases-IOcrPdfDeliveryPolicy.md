# 19-Clases-IOcrPdfDeliveryPolicy

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_IOcrPdfDeliveryPolicy["IOcrPdfDeliveryPolicy [code]"]
<<interface>> code_IOcrPdfDeliveryPolicy
code_IOcrPdfDeliveryPolicy : +Resolve(request, artifacts) OcrPdfDeliveryPolicyResult
```

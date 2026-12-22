# 113-Clase-ExternalProcessOfficePdfaValidator-fec56

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_fec56551f856["ExternalProcessOfficePdfaValidator [code]"]
code_class_fec56551f856 : -RespuestaHistoricalOfficeExtractionOptions _options
code_class_fec56551f856 : +ExternalProcessOfficePdfaValidator(options)
code_class_fec56551f856 : -Invalid(reportPath, code, message) OfficePdfaValidationResult
code_class_fec56551f856 : +ValidateAsync(request, cancellationToken) Task~OfficePdfaValidationResult~
```

# 116-Clase-LibreOfficeDocumentConverter-fc2db

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_fc2dbfb4cb3c["LibreOfficeDocumentConverter [code]"]
code_class_fc2dbfb4cb3c : -AppendDocxText(document, builder, maxChars) void
code_class_fc2dbfb4cb3c : +ConvertAsync(request, cancellationToken) Task~OfficeDocumentConverterResult~
code_class_fc2dbfb4cb3c : -ExtractDocxText(filePath, maxChars) string
code_class_fc2dbfb4cb3c : -Fail(code, message) OfficeDocumentConverterResult
code_class_fc2dbfb4cb3c : -GetDocxEntryNames(archive) IEnumerable~string~
code_class_fc2dbfb4cb3c : -NormalizeMode(mode) string
code_class_fc2dbfb4cb3c : -QuoteArgument(value) string
code_class_fc2dbfb4cb3c : -ResolveExecutablePath(executablePath) string
code_class_fc2dbfb4cb3c : -SanitizeLibreOfficeEnvironment(startInfo) void
code_class_fc2dbfb4cb3c : -TryGeneratePdfaFallbackFromOpenXmlText(inputFilePath, outputPath) bool
```

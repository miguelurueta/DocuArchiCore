# 114-Clase-IOfficeDocumentConverter-2a9ef

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_2a9effadf1ae["IOfficeDocumentConverter [code]"]
<<interface>> code_class_2a9effadf1ae
code_class_2a9effadf1ae : +ConvertAsync(request, cancellationToken) Task~OfficeDocumentConverterResult~
```

# 55-Clase-SolicitudContextoPersistido-4757d

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_4757d771005e["SolicitudContextoPersistido [code]"]
code_class_4757d771005e : +SolicitudContextoFila Contexto
code_class_4757d771005e : +IReadOnlyList~SolicitudDocumentoFila~ Documentos
code_class_4757d771005e : +IReadOnlyList~SolicitudFragmentoFila~ Fragmentos
```

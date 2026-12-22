# 58-Clase-SolicitudDocumentoProyeccion-17c7e

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_17c7e9308da7["SolicitudDocumentoProyeccion [code]"]
code_class_17c7e9308da7 : +string Estado
code_class_17c7e9308da7 : +IReadOnlyList~SolicitudFragmentoReferencia~ Fragmentos
code_class_17c7e9308da7 : +StorageProcessingIdentity Identidad
code_class_17c7e9308da7 : +stringNullable MotivoDisponibilidad
code_class_17c7e9308da7 : +stringNullable ReferenciaExtraccion
code_class_17c7e9308da7 : +stringNullable VersionOrigen
```

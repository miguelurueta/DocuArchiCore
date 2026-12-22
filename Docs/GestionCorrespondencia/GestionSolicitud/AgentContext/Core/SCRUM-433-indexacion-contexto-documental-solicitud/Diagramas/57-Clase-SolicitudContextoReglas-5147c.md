# 57-Clase-SolicitudContextoReglas-5147c

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_5147c86148ce["SolicitudContextoReglas [code]"]
code_class_5147c86148ce : +IReadOnlySet~string~ Estados
code_class_5147c86148ce : +ObtenerClaveAmbito(ambito) StorageProcessingCanonicalKey
code_class_5147c86148ce : +ObtenerClaveContexto(ambito, identidad) StorageProcessingCanonicalKey
code_class_5147c86148ce : +ValidarProyeccion(ambito, proyeccion) void
code_class_5147c86148ce : +ValidarReferencia(valor, limite) string
```

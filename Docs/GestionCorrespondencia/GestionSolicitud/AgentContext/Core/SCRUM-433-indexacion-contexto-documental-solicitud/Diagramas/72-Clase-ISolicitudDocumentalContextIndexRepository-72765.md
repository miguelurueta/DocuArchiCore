# 72-Clase-ISolicitudDocumentalContextIndexRepository-72765

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_72765ddeb83d["ISolicitudDocumentalContextIndexRepository [code]"]
<<interface>> code_class_72765ddeb83d
code_class_72765ddeb83d : +ConsultarContextoAsync(ambito, identidadResuelta, cancelacion) Task~SolicitudContextoPersistidoNullable~
code_class_72765ddeb83d : +GuardarProyeccionAsync(ambito, proyeccion, cancelacion) Task~SolicitudContextoFila~
```

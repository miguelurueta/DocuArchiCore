# 07-Clases-IReferenciaTareaIndexacionRepository

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_IReferenciaTareaIndexacionRepository["IReferenciaTareaIndexacionRepository [code]"]
<<interface>> code_IReferenciaTareaIndexacionRepository
code_IReferenciaTareaIndexacionRepository : +ConsultarRadicadoTareaAsync(idRuta, idTarea, aliasWorkflow, cancelacion) Task~string~
class code_ReferenciaTareaIndexacionRepository["ReferenciaTareaIndexacionRepository [code]"]
code_ReferenciaTareaIndexacionRepository : +ReferenciaTareaIndexacionRepository(motor)
code_ReferenciaTareaIndexacionRepository : +ConsultarRadicadoTareaAsync(idRuta, idTarea, aliasWorkflow, cancelacion) Task~string~
class code_Relacion["Relacion [code]"]
code_Relacion : +string Radicado
class code_Ruta["Ruta [code]"]
code_Ruta : +string Nombre
code_ReferenciaTareaIndexacionRepository ..|> code_IReferenciaTareaIndexacionRepository
```

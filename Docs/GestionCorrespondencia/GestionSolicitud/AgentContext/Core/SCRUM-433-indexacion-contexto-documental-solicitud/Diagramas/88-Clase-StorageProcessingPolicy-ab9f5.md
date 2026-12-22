# 88-Clase-StorageProcessingPolicy-ab9f5

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_ab9f5fbf5bbb["StorageProcessingPolicy [code]"]
code_class_ab9f5fbf5bbb : +string Cabinet
code_class_ab9f5fbf5bbb : +DateTime CreatedAt
code_class_ab9f5fbf5bbb : +long Id
code_class_ab9f5fbf5bbb : +ulongNullable MaxBytes
code_class_ab9f5fbf5bbb : +intNullable MaxPages
code_class_ab9f5fbf5bbb : +string Mode
code_class_ab9f5fbf5bbb : +bool Paused
code_class_ab9f5fbf5bbb : +string PolicyKey
code_class_ab9f5fbf5bbb : +stringNullable ProfileKey
code_class_ab9f5fbf5bbb : +string RequestId
code_class_ab9f5fbf5bbb : +long Revision
code_class_ab9f5fbf5bbb : +string ScopeKey
code_class_ab9f5fbf5bbb : +DateTimeNullable UpdatedAt
code_class_ab9f5fbf5bbb : +int UpdatedBy
```

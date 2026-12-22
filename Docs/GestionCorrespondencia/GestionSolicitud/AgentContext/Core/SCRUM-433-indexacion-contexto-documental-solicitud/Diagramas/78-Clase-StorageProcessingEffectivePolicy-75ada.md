# 78-Clase-StorageProcessingEffectivePolicy-75ada

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_75ada4bc1d98["StorageProcessingEffectivePolicy [code]"]
code_class_75ada4bc1d98 : +StorageProcessingEffectivePolicy(Enabled, Paused, ProfileKey, ProfileVersion, MaxBytes, MaxPages, BaseRevision, CabinetRevision)
code_class_75ada4bc1d98 : +long BaseRevision
code_class_75ada4bc1d98 : +long CabinetRevision
code_class_75ada4bc1d98 : +bool CanDispatch
code_class_75ada4bc1d98 : +bool Enabled
code_class_75ada4bc1d98 : +ulongNullable MaxBytes
code_class_75ada4bc1d98 : +intNullable MaxPages
code_class_75ada4bc1d98 : +bool Paused
code_class_75ada4bc1d98 : +stringNullable ProcessorType
code_class_75ada4bc1d98 : +stringNullable ProfileKey
code_class_75ada4bc1d98 : +stringNullable ProfileVersion
```

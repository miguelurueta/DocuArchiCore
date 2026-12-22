# 112-Clase-StorageProcessingPolicyResolver-94cce

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_94cce8df97f3["StorageProcessingPolicyResolver [code]"]
code_class_94cce8df97f3 : -Min(a, b) TNullable
code_class_94cce8df97f3 : +Resolve(basePolicy, cabinetPolicy, profile, engine) StorageProcessingEffectivePolicy
code_class_94cce8df97f3 : -ResolverHerenciaPolitica(politicaBase, politicaGabinete) StorageProcessingEffectivePolicy
code_class_94cce8df97f3 : +ResolverPoliticaOffice(politicaBase, politicaGabinete, perfil, motor) StorageProcessingEffectivePolicy
code_class_94cce8df97f3 : +ShouldPausePending(state, policy) bool
```

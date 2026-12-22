# 69-Clase-ISeguimientoIndexacionSolicitudRepository-eae67

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_eae674473aaf["ISeguimientoIndexacionSolicitudRepository [code]"]
<<interface>> code_class_eae674473aaf
code_class_eae674473aaf : +RegistrarFalloAsync(ambito, trabajo, revocado, cancelacion) Task~bool~
code_class_eae674473aaf : +ReservarSiguienteAsync(ambito, propietario, cancelacion) Task~SolicitudTrabajoIndexacionNullable~
```

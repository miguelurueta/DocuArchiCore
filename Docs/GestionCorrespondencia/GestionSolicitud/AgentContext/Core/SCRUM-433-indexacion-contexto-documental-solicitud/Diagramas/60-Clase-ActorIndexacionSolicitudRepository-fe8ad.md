# 60-Clase-ActorIndexacionSolicitudRepository-fe8ad

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_fe8ade8dae3c["ActorIndexacionSolicitudRepository [code]"]
code_class_fe8ade8dae3c : +ActorIndexacionSolicitudRepository(motor)
code_class_fe8ade8dae3c : +ConsultarActorVigenteAsync(ambito, seguimiento, cancelacion) Task~SolicitudActorIndexacionNullable~
code_class_fe8ade8dae3c : -ConsultarFilaUnicaAsync(opciones, cancelacion) Task~TNullable~
```

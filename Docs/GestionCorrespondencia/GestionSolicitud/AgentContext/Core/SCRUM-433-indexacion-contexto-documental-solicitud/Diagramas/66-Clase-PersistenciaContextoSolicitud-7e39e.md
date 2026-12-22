# 66-Clase-PersistenciaContextoSolicitud-7e39e

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_7e39e535d9d4["PersistenciaContextoSolicitud [code]"]
code_class_7e39e535d9d4 : +PersistenciaContextoSolicitud(conexiones, motor)
code_class_7e39e535d9d4 : ~EjecutarTransaccionAsync(ambito, operacion, cancelacion) Task~T~
```

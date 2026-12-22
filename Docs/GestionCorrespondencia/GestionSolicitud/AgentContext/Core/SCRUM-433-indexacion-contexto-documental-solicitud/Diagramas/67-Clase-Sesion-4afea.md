# 67-Clase-Sesion-4afea

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_4afeafd7afc2["Sesion [code]"]
code_class_4afeafd7afc2 : -IReadOnlyDictionary~Type  string~ Tablas
code_class_4afeafd7afc2 : +Sesion(ambito, motor, conexion, transaccion, cancelacion)
code_class_4afeafd7afc2 : ~ActualizarEventoSeguimientoAsync(fila) Task
code_class_4afeafd7afc2 : ~ActualizarFilaAsync(fila, revision, columnaRevision) Task
code_class_4afeafd7afc2 : ~ConsultarFilasAsync(filtros, limite) Task~T[]~
code_class_4afeafd7afc2 : ~ConsultarSeguimientoVencidoAsync() Task~SolicitudEventoFilaNullable~
code_class_4afeafd7afc2 : -CrearOpciones(filtros) QueryOptions
code_class_4afeafd7afc2 : ~EliminarReferenciasAsync(asociacion) Task
code_class_4afeafd7afc2 : ~InsertarFilaAsync(fila) Task~long~
code_class_4afeafd7afc2 : ~ObtenerHoraServidorAsync() Task~DateTime~
code_class_4afeafd7afc2 : -ValidarResultado(resultado) void
code_class_4afeafd7afc2 : ~string ClaveAmbito
code_class_4afeafd7afc2 : -IDapperCrudTransactionalEngine Escrituras
```

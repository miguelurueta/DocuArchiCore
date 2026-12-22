# 73-Clase-SolicitudDocumentalContextIndexRepository-bad63

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_bad63adc20a8["SolicitudDocumentalContextIndexRepository [code]"]
code_class_bad63adc20a8 : -PersistenciaContextoSolicitud _persistencia
code_class_bad63adc20a8 : +SolicitudDocumentalContextIndexRepository(conexiones, motor)
code_class_bad63adc20a8 : -ActualizarCobertura(contexto, documentos) void
code_class_bad63adc20a8 : +ConsultarContextoAsync(ambito, identidadResuelta, cancelacion) Task~SolicitudContextoPersistidoNullable~
code_class_bad63adc20a8 : -ConsultarFilaContextoAsync(sesion, clave) Task~SolicitudContextoFilaNullable~
code_class_bad63adc20a8 : -ConsultarVinculoVigente(json) bool
code_class_bad63adc20a8 : -GuardarAsociacionAsync(sesion, ambito, eventoOrigen, contexto, entrada, fila, ahora, vinculado) Task~SolicitudDocumentoFila~
code_class_bad63adc20a8 : -GuardarLoteAsync(sesion, ambito, proyeccion) Task~SolicitudContextoFila~
code_class_bad63adc20a8 : +GuardarProyeccionAsync(ambito, proyeccion, cancelacion) Task~SolicitudContextoFila~
code_class_bad63adc20a8 : ~InvalidarContextoSeguimientoAsync(sesion, ambito, identidadResuelta, evento, ahora, motivo) Task
code_class_bad63adc20a8 : ~ValidarIdentidadOriginal(json, original) void
```

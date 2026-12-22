# 70-Clase-SeguimientoIndexacionSolicitudRepository-967f3

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_967f3139437f["SeguimientoIndexacionSolicitudRepository [code]"]
code_class_967f3139437f : -PersistenciaContextoSolicitud _persistencia
code_class_967f3139437f : ~string TipoEvento
code_class_967f3139437f : +SeguimientoIndexacionSolicitudRepository(conexiones, motor)
code_class_967f3139437f : ~GuardarSeguimientoEnTransaccionAsync(sesion, ambito, contexto, seguimiento, reserva) Task
code_class_967f3139437f : -LeerCargaSeguimiento(fila, ambito) CargaSeguimiento
code_class_967f3139437f : +RegistrarFalloAsync(ambito, trabajo, revocado, cancelacion) Task~bool~
code_class_967f3139437f : +ReservarSiguienteAsync(ambito, propietario, cancelacion) Task~SolicitudTrabajoIndexacionNullable~
```

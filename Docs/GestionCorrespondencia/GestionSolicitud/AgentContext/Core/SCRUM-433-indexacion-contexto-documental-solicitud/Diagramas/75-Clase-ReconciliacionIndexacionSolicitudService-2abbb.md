# 75-Clase-ReconciliacionIndexacionSolicitudService-2abbb

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_2abbbbdc14b1["ReconciliacionIndexacionSolicitudService [code]"]
code_class_2abbbbdc14b1 : +ReconciliacionIndexacionSolicitudService(trabajos, actores, indexador, opciones, http, logger)
code_class_2abbbbdc14b1 : -ObtenerCodigoReconciliacion(causa) string
code_class_2abbbbdc14b1 : +ReconciliarPendientesAsync(alias, cancelacion) Task~int~
code_class_2abbbbdc14b1 : -ReconstruirActorSolicitud(ambito, seguimiento, cuenta) ClaimsPrincipal
```

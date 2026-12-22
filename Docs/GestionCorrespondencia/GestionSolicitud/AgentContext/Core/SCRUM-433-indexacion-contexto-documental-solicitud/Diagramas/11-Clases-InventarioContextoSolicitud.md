# 11-Clases-InventarioContextoSolicitud

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_InventarioContextoSolicitud["InventarioContextoSolicitud [code]"]
code_InventarioContextoSolicitud : +InventarioContextoSolicitud(Gabinete, Radicado, Origen, Documentos, Completo, Tipo, IdRutaWorkflow, IdTareaWorkflow, IdRespuestaRadicado)
code_InventarioContextoSolicitud : +bool Completo
code_InventarioContextoSolicitud : +IReadOnlyList~long~ Documentos
code_InventarioContextoSolicitud : +string Gabinete
code_InventarioContextoSolicitud : +longNullable IdRespuestaRadicado
code_InventarioContextoSolicitud : +intNullable IdRutaWorkflow
code_InventarioContextoSolicitud : +longNullable IdTareaWorkflow
code_InventarioContextoSolicitud : +string Origen
code_InventarioContextoSolicitud : +string Radicado
code_InventarioContextoSolicitud : +stringNullable Tipo
class code_ResultadoConsultaConCausa["ResultadoConsultaConCausa [code]"]
code_ResultadoConsultaConCausa : +ExceptionNullable Causa
class code_ResultadoConsultaConInventario["ResultadoConsultaConInventario [code]"]
code_ResultadoConsultaConInventario : +InventarioContextoSolicitud Inventario
```

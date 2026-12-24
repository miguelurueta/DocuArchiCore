# 22-Clases-InventarioContextoSolicitud

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_InventarioContextoSolicitud["InventarioContextoSolicitud [code]"]
class code_ResultadoConsultaConCausa["ResultadoConsultaConCausa [code]"]
class code_ResultadoConsultaConInventario["ResultadoConsultaConInventario [code]"]
code_InventarioContextoSolicitud : +InventarioContextoSolicitud(Gabinete, Radicado, Origen, Documentos, Completo, Tipo, IdRutaWorkflow, IdTareaWorkflow, IdRespuestaRadicado)
code_InventarioContextoSolicitud : ~ObtenerIdentidadContexto(usuarioDocumental) string
code_InventarioContextoSolicitud : +Completo bool
code_InventarioContextoSolicitud : +Documentos IReadOnlyList~long~
code_InventarioContextoSolicitud : +Gabinete string
code_InventarioContextoSolicitud : +IdRespuestaRadicado longNullable
code_InventarioContextoSolicitud : +IdRutaWorkflow intNullable
code_InventarioContextoSolicitud : +IdTareaWorkflow longNullable
code_InventarioContextoSolicitud : +Origen string
code_InventarioContextoSolicitud : +Radicado string
code_InventarioContextoSolicitud : +Tipo stringNullable
code_ResultadoConsultaConCausa : +Causa System.ExceptionNullable
code_ResultadoConsultaConInventario : +Inventario InventarioContextoSolicitud
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.

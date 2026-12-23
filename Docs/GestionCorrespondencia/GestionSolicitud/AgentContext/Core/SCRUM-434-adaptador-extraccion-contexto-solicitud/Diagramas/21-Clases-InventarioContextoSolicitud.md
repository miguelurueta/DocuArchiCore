# 21-Clases-InventarioContextoSolicitud

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_InventarioContextoSolicitud["InventarioContextoSolicitud [code]"]
class code_ResultadoConsultaConCausa["ResultadoConsultaConCausa [code]"]
class code_ResultadoConsultaConInventario["ResultadoConsultaConInventario [code]"]
code_InventarioContextoSolicitud : +InventarioContextoSolicitud(Gabinete, Radicado, Origen, Documentos, Completo, Tipo, IdRutaWorkflow, IdTareaWorkflow, IdRespuestaRadicado) void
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

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.

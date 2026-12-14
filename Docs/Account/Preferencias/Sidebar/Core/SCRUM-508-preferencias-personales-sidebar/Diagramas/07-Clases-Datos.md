# Clases: solicitud, respuesta y datos persistidos

Propiedades reales de los DTOs y modelos. Estos tipos son contenedores de datos; no se les añaden operaciones que no existen en el código.

[Abrir SVG ampliable](Exportados/07-Clases-Datos.svg) · [Abrir PNG](Exportados/07-Clases-Datos.png) · [Visor con zoom](Visor.html)

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"14px"},"class":{"useMaxWidth":false}}}%%
classDiagram
direction TB
class code_request["GuardarPreferenciaSidebarSolicitud [code]"]
code_request : +int ExpectedRevision
code_request : +string SidebarColor
code_request : +string SidebarPattern
class code_response["PreferenciaSidebarRespuesta [code]"]
code_response : +int Revision
code_response : +string SidebarColor
code_response : +string SidebarPattern
code_response : +DateTime? UpdatedAt
class code_preference["PreferenciaSidebar [code]"]
code_preference : +DateTime CreatedAt
code_preference : +int Revision
code_preference : +string SidebarColor
code_preference : +string SidebarPattern
code_preference : +DateTime UpdatedAt
code_preference : +uint UsuarioGestionId
class code_result["ResultadoGuardadoSidebar [code]"]
code_result : +EstadoGuardadoSidebar Estado
code_result : +PreferenciaSidebar? Preferencia
```

`+` público; `-` privado; `~` interno. Se muestran campos, propiedades, constructores y operaciones del inventario. Las interfaces muestran sus operaciones; no se inventan atributos.

Para mantener el ancho legible se omiten espacios de nombres y tipos de parámetros en las cajas. Los parámetros conservan sus nombres; `Task` abrevia los retornos asíncronos. Las firmas completas con tipos y argumentos genéricos están en [04-Funciones.md](../04-Funciones.md) y cada miembro queda enlazado por su ID de símbolo en `diagram-contract.json`.

[Controlador y servicio](04-Clases.md) · [Identidad](05-Clases-Identidad.md) · [Persistencia](06-Clases-Persistencia.md) · [Datos](07-Clases-Datos.md)

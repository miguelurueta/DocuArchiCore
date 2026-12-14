# Clases: controlador y servicio

Entrada HTTP, contrato del servicio e implementación del caso de uso. Los campos del servicio enlazan con las vistas de identidad y persistencia.

[Abrir SVG ampliable](Exportados/04-Clases.svg) · [Abrir PNG](Exportados/04-Clases.png) · [Visor con zoom](Visor.html)

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"14px"},"class":{"useMaxWidth":false}}}%%
classDiagram
direction TB
class code_controller["PreferenciaSidebarController [code]"]
code_controller : -IPreferenciaSidebarService _servicio
code_controller : +PreferenciaSidebarController(servicio)
code_controller : +ConsultarPreferenciaSidebarAsync(cancelacion) Task
code_controller : +GuardarPreferenciaSidebarAsync(solicitud, cancelacion) Task
class code_service["PreferenciaSidebarService [code]"]
code_service : -PreferenciaSidebarErrorResponseFactory _errores
code_service : -IMapper _mapper
code_service : -IPreferenciaSidebarRepository _preferencias
code_service : -IPropietarioSidebarService _propietarios
code_service : -HashSet~string~ Colores
code_service : -HashSet~string~ Patrones
code_service : +PreferenciaSidebarService(propietarios, preferencias, mapper, errores)
code_service : +ConsultarPreferenciaSidebarAsync(principal, requestId, cancelacion) Task
code_service : -EjecutarOperacionSidebarAsync(principal, requestId, operacion, accion, solicitudValida, cancelacion) Task
code_service : -GuardarParSidebarAcreditadoAsync(propietario, solicitud, cancelacion) Task
code_service : +GuardarPreferenciaSidebarAsync(principal, solicitud, requestId, cancelacion) Task
class code_iservice["IPreferenciaSidebarService [code]"] {
  <<interface>>
}
code_iservice : +ConsultarPreferenciaSidebarAsync(principal, requestId, cancelacion) Task
code_iservice : +GuardarPreferenciaSidebarAsync(principal, solicitud, requestId, cancelacion) Task
code_controller --> code_iservice
code_service ..|> code_iservice
```

`+` público; `-` privado; `~` interno. Se muestran campos, propiedades, constructores y operaciones del inventario. Las interfaces muestran sus operaciones; no se inventan atributos.

Para mantener el ancho legible se omiten espacios de nombres y tipos de parámetros en las cajas. Los parámetros conservan sus nombres; `Task` abrevia los retornos asíncronos. Las firmas completas con tipos y argumentos genéricos están en [04-Funciones.md](../04-Funciones.md) y cada miembro queda enlazado por su ID de símbolo en `diagram-contract.json`.

[Controlador y servicio](04-Clases.md) · [Identidad](05-Clases-Identidad.md) · [Persistencia](06-Clases-Persistencia.md) · [Datos](07-Clases-Datos.md)

# Clases: identidad y propietario

Acreditación del propietario y lectura de los módulos y vínculos directos.

[Abrir SVG ampliable](Exportados/05-Clases-Identidad.svg) · [Abrir PNG](Exportados/05-Clases-Identidad.png) · [Visor con zoom](Visor.html)

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"14px"},"class":{"useMaxWidth":false}}}%%
classDiagram
direction TB
class code_owner["PropietarioSidebarService [code]"]
code_owner : -IDbConnectionFactory _conexiones
code_owner : -IIdentidadSidebarRepository _identidades
code_owner : +PropietarioSidebarService(identidades, conexiones)
code_owner : -ObtenerClaimUnicoSidebar(principal, nombre) string?
code_owner : +ResolverPropietarioSidebarAsync(principal, cancelacion) Task
class code_iowner["IPropietarioSidebarService [code]"] {
  <<interface>>
}
code_iowner : +ResolverPropietarioSidebarAsync(principal, cancelacion) Task
class code_identity["IdentidadSidebarRepository [code]"]
code_identity : -IDbConnectionFactory _conexiones
code_identity : -IDapperCrudEngine _motor
code_identity : +IdentidadSidebarRepository(motor, conexiones)
code_identity : +ConsultarIdentidadSidebarAsync(origen, usuarioId, aliasOrigen, cancelacion) Task
code_identity : +ConsultarModulosSidebarAsync(empresaId, cancelacion) Task
class code_iidentity["IIdentidadSidebarRepository [code]"] {
  <<interface>>
}
code_iidentity : +ConsultarIdentidadSidebarAsync(origen, usuarioId, aliasOrigen, cancelacion) Task
code_iidentity : +ConsultarModulosSidebarAsync(empresaId, cancelacion) Task
code_owner ..|> code_iowner
code_owner --> code_iidentity
code_identity ..|> code_iidentity
```

`+` público; `-` privado; `~` interno. Se muestran campos, propiedades, constructores y operaciones del inventario. Las interfaces muestran sus operaciones; no se inventan atributos.

Para mantener el ancho legible se omiten espacios de nombres y tipos de parámetros en las cajas. Los parámetros conservan sus nombres; `Task` abrevia los retornos asíncronos. Las firmas completas con tipos y argumentos genéricos están en [04-Funciones.md](../04-Funciones.md) y cada miembro queda enlazado por su ID de símbolo en `diagram-contract.json`.

[Controlador y servicio](04-Clases.md) · [Identidad](05-Clases-Identidad.md) · [Persistencia](06-Clases-Persistencia.md) · [Datos](07-Clases-Datos.md)

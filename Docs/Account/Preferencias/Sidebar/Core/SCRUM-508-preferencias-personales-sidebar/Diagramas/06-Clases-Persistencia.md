# Clases: persistencia

Campos de infraestructura, contrato del repositorio y operaciones públicas e internas del protocolo transaccional.

[Abrir SVG ampliable](Exportados/06-Clases-Persistencia.svg) · [Abrir PNG](Exportados/06-Clases-Persistencia.png) · [Visor con zoom](Visor.html)

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"14px"},"class":{"useMaxWidth":false}}}%%
classDiagram
direction TB
class code_repository["PreferenciaSidebarRepository [code]"]
code_repository : -IDbConnectionFactory _conexiones
code_repository : -IDapperCrudTransactionalEngine _escritura
code_repository : -IDapperCrudEngine _lectura
code_repository : -TimeProvider _reloj
code_repository : -string Tabla
code_repository : +PreferenciaSidebarRepository(lectura, escritura, conexiones, reloj)
code_repository : +ConsultarPreferenciaSidebarAsync(usuarioGestionId, aliasGestion, cancelacion) Task
code_repository : -CrearConsultaPreferencia(usuarioId, alias) QueryOptions
code_repository : -ExigirFilaAfectada(resultado, operacion) void
code_repository : -GuardarParProtegidoAsync(usuarioId, empresaId, alias, color, patron, revision, conexion, transaccion, cancelacion) Task
code_repository : +GuardarPreferenciaSidebarAsync(usuarioGestionId, empresaId, aliasGestion, color, patron, revisionEsperada, cancelacion) Task
code_repository : -LiberarRecursoPersistencia(recurso, operacion, diagnostico) void
code_repository : ~ObtenerFilaUnica(resultado, operacion) T?
code_repository : -ValidarDestinoPersistencia(usuarioId, alias) void
class code_irepository["IPreferenciaSidebarRepository [code]"] {
  <<interface>>
}
code_irepository : +ConsultarPreferenciaSidebarAsync(usuarioGestionId, aliasGestion, cancelacion) Task
code_irepository : +GuardarPreferenciaSidebarAsync(usuarioGestionId, empresaId, aliasGestion, color, patron, revisionEsperada, cancelacion) Task
code_repository ..|> code_irepository
```

`+` público; `-` privado; `~` interno. Se muestran campos, propiedades, constructores y operaciones del inventario. Las interfaces muestran sus operaciones; no se inventan atributos.

Para mantener el ancho legible se omiten espacios de nombres y tipos de parámetros en las cajas. Los parámetros conservan sus nombres; `Task` abrevia los retornos asíncronos. Las firmas completas con tipos y argumentos genéricos están en [04-Funciones.md](../04-Funciones.md) y cada miembro queda enlazado por su ID de símbolo en `diagram-contract.json`.

[Controlador y servicio](04-Clases.md) · [Identidad](05-Clases-Identidad.md) · [Persistencia](06-Clases-Persistencia.md) · [Datos](07-Clases-Datos.md)

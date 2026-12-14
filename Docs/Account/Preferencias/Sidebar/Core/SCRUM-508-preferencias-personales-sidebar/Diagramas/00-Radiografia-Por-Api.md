# Radiografía del recorrido por API

La frontera tiene dos vías de uso: callbacks ejecutados por MVC debido a `ServiceFilter`, y helpers estáticos invocados por el controlador. No es una condición implícita anterior al código de la API.

| API | Recorrido completo | Helpers y errores |
|---|---|---|
| GET | [Consulta con frontera HTTP](02-Secuencia-GET.md) | [Correlación y construcción del error](09-Secuencia-GET-Frontera-Errores.md) |
| PUT | [Guardado con frontera y convertidor](02-Secuencia.md) | [Correlación y construcción del error](10-Secuencia-PUT-Frontera-Errores.md) |

| Quién llama | Método de FronteraHttpPreferenciaSidebar | Momento y función |
|---|---|---|
| MVC / ServiceFilter | OnResourceExecutionAsync | Antes del binding. Prepara headers y rechaza query o cuerpo GET. |
| OnResourceExecutionAsync / autorización rechazada | PrepararRespuestaHttpSidebar | Asigna no-store, requestId y registra OnStarting. |
| PrepararRespuestaHttpSidebar / controlador / CrearErrorFronteraSidebar | ObtenerCorrelacionHttpSidebar | Obtiene y normaliza TraceIdentifier mediante la fábrica. |
| MVC | OnActionExecutionAsync | Después del binding y antes de la acción. Rechaza ModelState inválido o DTO PUT ausente. |
| OnResourceExecutionAsync / OnActionExecutionAsync / OnExceptionAsync | CrearErrorFronteraSidebar | Conserva causa, obtiene correlación, crea sobre y configura JsonResult. |
| Controlador / CrearErrorFronteraSidebar | CrearResultadoJsonSidebar | Pide el estado HTTP a la fábrica y devuelve JsonResult sin serializarlo. |
| MVC, solo por excepción de su ámbito | OnExceptionAsync | Si no empezó la respuesta, crea error y marca ExceptionHandled. En caso contrario no maneja la excepción. |

## Archivos contrastados

- `DocuArchi.Api/Controllers/Account/Preferencias/Sidebar/PreferenciaSidebarController.cs`: atributo ServiceFilter y llamadas explícitas a correlación/resultado.
- `DocuArchi.Api/Infrastructure/Account/Preferencias/Sidebar/FronteraHttpPreferenciaSidebar.cs`: filtros y sus siete métodos.
- `DocuArchi.Api/Infrastructure/Account/Preferencias/Sidebar/ResultadoAutorizacionPreferenciaSidebar.cs`: prepara la respuesta y usa la fábrica al rechazar autenticación/autorización, antes de entrar a la acción.
- `MiApp.DTOs/DTOs/Account/Preferencias/Sidebar/GuardarPreferenciaSidebarSolicitud.cs`: convertidor Read usado al enlazar el PUT.
- `MiApp.Services/Service/Account/Preferencias/Sidebar/PreferenciaSidebarService.cs`: coordinación interna, identidad y traducción de resultado.
- `MiApp.Services/Service/Account/Preferencias/Sidebar/PreferenciaSidebarErrorResponseFactory.cs`: saneamiento, catálogo y estado HTTP.

## Límites explícitos

Los gráficos principales muestran el ciclo de la frontera y los métodos que conectan acción, servicio y persistencia. La resolución interna de identidad y cada operación Dapper del repositorio siguen agrupadas en sus componentes; estas vistas no se presentan como un trazado de todas las instrucciones del motor o de las bibliotecas. El detalle de cada método está en [04-Funciones.md](../04-Funciones.md).

El filtro de excepción no cubre middleware, filtros de recurso, filtros de resultado ni la ejecución de JsonResult. El servicio ya captura sus errores funcionales/técnicos y normalmente devuelve un sobre. No se dibuja OnExceptionAsync como si siempre se ejecutara.

[Referencia del ciclo de filtros MVC, .NET 10](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-10.0#exception-filters).

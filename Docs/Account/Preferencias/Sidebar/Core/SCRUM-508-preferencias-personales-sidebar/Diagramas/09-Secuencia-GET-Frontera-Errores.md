# Radiografía de frontera y errores — GET

Desarrollo de las llamadas que el archivo de frontera realiza para preparar correlación, componer errores y construir el resultado JSON. Esta vista pertenece exclusivamente al endpoint indicado.

[SVG](Exportados/09-Secuencia-GET-Frontera-Errores.svg) · [PNG](Exportados/09-Secuencia-GET-Frontera-Errores.png) · [Visor con zoom](Visor.html)

```mermaid
%%{init: {"theme":"neutral","themeVariables":{"fontSize":"14px"},"sequence":{"useMaxWidth":false,"wrap":true,"width":185,"actorMargin":16,"diagramMarginX":16,"messageFontSize":14,"actorFontSize":14,"wrapPadding":10,"mirrorActors":false}}}%%
sequenceDiagram
participant code_controller as PreferenciaSidebarController [code]
participant code_frontera as FronteraHttpPreferenciaSidebar [code]
participant code_factory as PreferenciaSidebarErrorResponseFactory [code]
participant code_catalog as PreferenciaSidebarErrorCatalog [code]
alt Frontera compone un rechazo o maneja una excepcion de su ambito
code_frontera->>code_frontera: CrearErrorFronteraSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext, codigo: string?, operacion: MiApp.Services.Service.Account.Preferencias.Sidebar.OperacionSidebar, causa: System.Exception? = null): Microsoft.AspNetCore.Mvc.JsonResult
code_frontera->>code_frontera: ObtenerCorrelacionHttpSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext): string
code_frontera->>code_factory: ObtenerCorrelacionSidebarSegura(requestId: string?): string
code_factory-->>code_frontera: Correlacion segura [concept]
code_frontera->>code_factory: CrearRespuestaErrorSidebar(codigo: string?, requestId: string, operacion: MiApp.Services.Service.Account.Preferencias.Sidebar.OperacionSidebar, duracionMs: long, causa: System.Exception? = null, usuarioId: uint? = null, limiteRevision: bool = false): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>
code_factory->>code_factory: ObtenerCorrelacionSidebarSegura(requestId: string?): string
Note over code_factory: Si hay causa, clasifica con WorkflowTerminationDiagnostics, preserva el detalle privado [concept]
code_factory->>code_catalog: ResolverErrorSidebar(codigo: string): MiApp.Services.Service.Account.Preferencias.Sidebar.PreferenciaSidebarErrorDescriptor
code_catalog-->>code_factory: Codigo, UserMessage y HttpStatus [concept]
code_factory->>code_factory: ObtenerDiagnosticoPersistenciaSidebar(causa: System.Exception?): MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics?
Note over code_factory: Selecciona Stage y Operation, clasifica TechnicalCode si procede y registra evento saneado [concept]
code_factory-->>code_frontera: AppResponses con success false, data null y errors [concept]
code_frontera->>code_frontera: CrearResultadoJsonSidebar(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>): Microsoft.AspNetCore.Mvc.JsonResult
code_frontera->>code_factory: ObtenerEstadoHttpSidebar(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>): int
code_factory->>code_catalog: ResolverErrorSidebar(codigo: string): MiApp.Services.Service.Account.Preferencias.Sidebar.PreferenciaSidebarErrorDescriptor
code_catalog-->>code_factory: Descriptor HTTP del error [concept]
code_factory-->>code_frontera: 400, 401, 403, 409, 500 o 503 segun codigo [concept]
Note over code_frontera: Construye JsonResult con OpcionesJson y ContentType application/json [concept]
else El controlador obtiene respuesta del servicio
Note over code_controller,code_frontera: Antes de invocar el servicio [concept]
code_controller->>code_frontera: ObtenerCorrelacionHttpSidebar(contexto: Microsoft.AspNetCore.Http.HttpContext): string
code_frontera->>code_factory: ObtenerCorrelacionSidebarSegura(requestId: string?): string
code_factory-->>code_frontera: requestId validado o generado [concept]
code_frontera-->>code_controller: TraceIdentifier seguro [concept]
Note over code_controller: Invoca el servicio y espera su AppResponses, recorrido en la vista principal [concept]
Note over code_controller,code_frontera: Despues del servicio, tanto en exito como en error controlado [concept]
code_controller->>code_frontera: CrearResultadoJsonSidebar(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>): Microsoft.AspNetCore.Mvc.JsonResult
code_frontera->>code_factory: ObtenerEstadoHttpSidebar(respuesta: MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Account.Preferencias.Sidebar.PreferenciaSidebarRespuesta?>): int
alt success es true
code_factory-->>code_frontera: 200, sin consultar el catalogo [concept]
else success es false
code_factory->>code_catalog: ResolverErrorSidebar(codigo: string): MiApp.Services.Service.Account.Preferencias.Sidebar.PreferenciaSidebarErrorDescriptor
code_catalog-->>code_factory: Descriptor conocido o fallback de error 500 [concept]
code_factory-->>code_frontera: Estado HTTP del descriptor [concept]
end
code_frontera-->>code_controller: JsonResult configurado, sin ejecutar aun serializacion [concept]
end
```

- [Volver al recorrido completo de GET](02-Secuencia-GET.md).
- Las dos ramas desarrollan sitios de llamada alternativos. Un rechazo de transporte o modelo no continúa al controlador. En la rama del controlador, la correlación ocurre antes del servicio y la construcción del resultado después de recibir su respuesta.
- La fábrica no expone `ex.Message` ni SQL. `TechnicalCode` solo aparece cuando se dispone de una clasificación.
- En `OnExceptionAsync`, el código pasa `OperacionSidebar.ConsultarPreferencia` aun si el endpoint fue PUT. El diagrama conserva este detalle de la implementación.
- La preparación del recurso también llama a `ObtenerCorrelacionHttpSidebar` desde `PrepararRespuestaHttpSidebar`; ese paso se muestra en el recorrido completo.

[Mapa de llamadas y archivos](00-Radiografia-Por-Api.md) · [Fuente de errores](../Evidencias/Errores/matriz-mensajes.md)

# 08-Clases-DI-Modulo

Alcance explícito SCRUM-434; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La vista HTTP conserva la acción de metadata existente; el adaptador interno no está conectado al endpoint hasta SCRUM-435.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextServiceCollectionExtensions["SolicitudDocumentalContextServiceCollectionExtensions [code]"]
code_SolicitudDocumentalContextServiceCollectionExtensions : +AgregarContextoDocumentalSolicitud(servicios, configuracion) IServiceCollection
code_SolicitudDocumentalContextServiceCollectionExtensions : -CrearHandlerAnteriorSolicitud(proveedor, anterior) IAuthorizationMiddlewareResultHandler
```

Esta vista muestra los nombres reales de todos los parámetros, incluidos out/ref, y tipos abreviados para legibilidad; las firmas literales, tipos completos, valores predeterminados y retornos están en [04-Funciones.md](../04-Funciones.md). El constructor no devuelve un valor.

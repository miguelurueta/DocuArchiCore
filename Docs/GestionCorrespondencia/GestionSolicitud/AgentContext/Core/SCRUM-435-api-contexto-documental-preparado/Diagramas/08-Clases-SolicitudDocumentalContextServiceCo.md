# 08-Clases-SolicitudDocumentalContextServiceCo

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextServiceCollectionExtensions["SolicitudDocumentalContextServiceCollectionExtensions [code]"]
code_SolicitudDocumentalContextServiceCollectionExtensions : +AgregarContextoDocumentalSolicitud(servicios, configuracion) IServiceCollection
code_SolicitudDocumentalContextServiceCollectionExtensions : -CrearHandlerAnteriorSolicitud(proveedor, anterior) IAuthorizationMiddlewareResultHandler
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.

# 04-Clases

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_SolicitudDocumentalContextServiceCollectionExtensions["SolicitudDocumentalContextServiceCollectionExtensions [code]"]
code_SolicitudDocumentalContextServiceCollectionExtensions : +AgregarContextoDocumentalSolicitud(servicios, configuracion) IServiceCollection
code_SolicitudDocumentalContextServiceCollectionExtensions : -CrearHandlerAnteriorSolicitud(proveedor, anterior) IAuthorizationMiddlewareResultHandler
```

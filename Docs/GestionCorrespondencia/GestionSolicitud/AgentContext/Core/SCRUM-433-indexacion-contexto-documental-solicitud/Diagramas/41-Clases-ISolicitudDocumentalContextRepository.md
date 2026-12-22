# 41-Clases-ISolicitudDocumentalContextRepository

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_ISolicitudDocumentalContextRepository["ISolicitudDocumentalContextRepository [code]"]
<<interface>> code_ISolicitudDocumentalContextRepository
code_ISolicitudDocumentalContextRepository : +ConsultarContextosRespuestaAsync(radicado, idRespuestaRadicado, alias, cancelacion) Task~IReadOnlyList~SolicitudRespuestaContextoRow~~
```

# 14-Clases-Repositorio

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_SolicitudDocumentalContextRepository["SolicitudDocumentalContextRepository [code]"]
class code_ISolicitudDocumentalContextRepository["ISolicitudDocumentalContextRepository [code]"]
class code_SolicitudRespuestaContextoRow["SolicitudRespuestaContextoRow [code]"]
code_SolicitudDocumentalContextRepository : +SolicitudDocumentalContextRepository(motor  IDapperCrudEngine) void
code_SolicitudDocumentalContextRepository : +ConsultarContextosRespuestaAsync(radicado  stringNullable, idRespuestaRadicado  longNullable, alias  string, cancelacion  CancellationToken   default) Task~IReadOnlyList~SolicitudRespuestaContextoRow~~
code_SolicitudDocumentalContextRepository ..|> code_ISolicitudDocumentalContextRepository
code_ISolicitudDocumentalContextRepository : +ConsultarContextosRespuestaAsync(radicado  stringNullable, idRespuestaRadicado  longNullable, alias  string, cancelacion  CancellationToken   default) Task~IReadOnlyList~SolicitudRespuestaContextoRow~~
code_SolicitudRespuestaContextoRow : +GabineteOrigen stringNullable
code_SolicitudRespuestaContextoRow : +IdArea int
code_SolicitudRespuestaContextoRow : +IdDocumentoOrigen longNullable
code_SolicitudRespuestaContextoRow : +IdResponsable int
code_SolicitudRespuestaContextoRow : +IdRespuestaRadicado long
code_SolicitudRespuestaContextoRow : +IdRutaWorkflow intNullable
code_SolicitudRespuestaContextoRow : +IdTareaWorkflow longNullable
code_SolicitudRespuestaContextoRow : +Radicado string
```

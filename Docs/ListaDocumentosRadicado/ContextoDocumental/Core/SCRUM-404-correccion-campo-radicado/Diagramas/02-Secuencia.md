# Secuencia

Este diagrama conserva la vista integrada del flujo GET seguido de POST. Los endpoints tienen diagramas de detalle independientes:

- [GET contexto documental](02a-Secuencia-GET-Contexto.md)
- [POST listado de documentos](02b-Secuencia-POST-Listado.md)

```mermaid
sequenceDiagram
  autonumber
  participant C as Front
  participant G as ContextoDocumentalRadicadoController
  participant A as ListaDocumentosRadicadoController
  participant V as ClaimValidationService
  participant S as ListaDocumentosRadicadoService
  participant X as ContextoDocumentalRadicadoService
  participant R as ContextoDocumentalRepository
  participant D as ListaDocumentosRadicadosRepository
  participant E as DapperCrudEngine
  C->>G: GET contexto documental
  G->>V: Validar claim defaulalias
  V-->>G: alias documental
  G->>V: Validar claim usuarioid
  V-->>G: usuario id
  G->>V: Validar claim defaulaliaswf si WORKFLOW
  V-->>G: alias workflow
  G->>X: ResolveAsync con query y claims
  X->>X: Validar source y parametros
  alt RADICACION
    X->>R: ResolveRadicacionAsync
    R->>E: GetAllAsync estados de radicacion
    E-->>R: candidatos y gabinete
    R->>R: HasDocumentRelationFieldAsync
    R->>E: GetAllAsync detalle de gabinete
    E-->>R: metadata del campo relacional
  else WORKFLOW
    X->>R: ResolveWorkflowAsync
    R->>E: GetAllAsync rutas y tabla de tarea
    E-->>R: radicado e id de gabinete
    R->>E: GetAllAsync configuracion de gabinete
    E-->>R: nombre de gabinete
    R->>R: Validar coincidencia radicado tarea
    R->>R: HasDocumentRelationFieldAsync
    R->>E: GetAllAsync detalle de gabinete
    E-->>R: metadata del campo relacional
  end
  R-->>X: candidato o estado de error
  X-->>G: resultado de contexto
  G-->>C: HTTP 200 o error de contexto
  C->>A: POST query con DTO
  A->>V: Validar claim defaulalias
  V-->>A: alias documental
  A->>V: Validar claim usuarioid
  V-->>A: usuario id
  A->>V: Validar claim defaulaliaswf si WORKFLOW
  V-->>A: alias workflow
  A->>S: SolicitaListaDocumentosRadicadosTreeAsync
  S->>S: Normalizar y validar request
  S->>X: ResolveAsync con request y claims
  X->>X: Validar source module y source
  alt RADICACION
    X->>R: ResolveRadicacionAsync
    R->>E: GetAllAsync estados de radicacion
    E-->>R: candidatos por radicado y Tipo
    R-->>X: candidato unico o error
    X->>R: HasDocumentRelationFieldAsync
    R->>E: GetAllAsync detalle de gabinete
    E-->>R: metadata del campo relacional
    R-->>X: columna valida
  else WORKFLOW
    X->>R: ResolveWorkflowAsync
    R->>E: GetAllAsync rutas_workflow
    E-->>R: nombre de ruta
    R->>E: GetAllAsync tabla DAT ADIC TAR de la ruta
    E-->>R: radicado e id de gabinete
    R->>E: GetAllAsync configuracion_gabinete
    E-->>R: nombre de gabinete
    R->>R: Comparar radicado y tarea
    R->>E: GetAllAsync detalle_gabienete
    E-->>R: metadata del campo relacional
    R-->>X: candidato workflow o error
  end
  X-->>A: contexto canonico con campo relacional validado
  S->>S: Sobrescribir campos legacy del DTO
  S->>D: SolicitaDocumentosRelacionadosAsync
  D->>D: Validar identificadores, whitelist, scope y paginacion
  D->>D: Construir QueryOptions con campo relacional canonico
  D->>E: GetAllAsync filas paginadas
  E-->>D: documentos
  D->>E: GetAllAsync conteo total
  E-->>D: total de filas
  D-->>S: filas y total
  S->>S: MapRows y forzar solo lectura
  S-->>A: AppResponses con meta y requestId
  A-->>C: HTTP 200 o error controlado
```

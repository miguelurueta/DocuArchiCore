# Secuencia GET contexto documental

```mermaid
sequenceDiagram
  autonumber
  participant C as Front
  participant A as ContextoDocumentalRadicadoController
  participant V as ClaimValidationService
  participant X as ContextoDocumentalRadicadoService
  participant R as ContextoDocumentalRepository
  participant E as DapperCrudEngine
  C->>A: GET contexto documental
  A->>V: Validar defaulalias y usuarioid
  V-->>A: identidad y alias documental
  A->>V: Validar defaulaliaswf si WORKFLOW
  V-->>A: alias workflow
  A->>X: ResolveAsync con query, claims y requestId
  X->>X: Validar source module y parametros
  alt RADICACION
    X->>R: ResolveRadicacionAsync
    R->>E: GetAllAsync estados de radicacion
    E-->>R: candidatos por radicado y Tipo
    R->>R: HasDocumentRelationFieldAsync
    R->>E: GetAllAsync detalle de gabinete
    E-->>R: metadata del campo relacional
  else WORKFLOW
    X->>R: ResolveWorkflowAsync
    R->>E: GetAllAsync rutas_workflow
    E-->>R: nombre de ruta
    R->>E: GetAllAsync tabla DAT ADIC TAR
    E-->>R: radicado e id de gabinete
    R->>E: GetAllAsync configuracion de gabinete
    E-->>R: nombre de gabinete
    R->>R: Comparar radicado y tarea
    R->>R: HasDocumentRelationFieldAsync
    R->>E: GetAllAsync detalle de gabinete
    E-->>R: metadata del campo relacional
  end
  R-->>X: candidato o estado de error
  X-->>A: contexto canonico o error funcional
  A-->>C: HTTP 200, 400, 404, 409 o 500
```

# Secuencia POST listado de documentos

```mermaid
sequenceDiagram
  autonumber
  participant C as Front
  participant A as ListaDocumentosRadicadoController
  participant V as ClaimValidationService
  participant S as ListaDocumentosRadicadoService
  participant X as ContextoDocumentalRadicadoService
  participant R as ContextoDocumentalRepository
  participant D as ListaDocumentosRadicadosRepository
  participant E as DapperCrudEngine
  C->>A: POST query con DTO
  A->>V: Validar claims documentales y workflow
  V-->>A: identidad y aliases
  A->>S: SolicitaListaDocumentosRadicadosTreeAsync
  S->>S: Normalizar y validar request
  S->>X: ResolveAsync para revalidar contexto
  X-->>S: contexto canonico con gabinete y campo validado
  S->>S: Sobrescribir NombreGabinete y CampoRadicado legacy
  S->>D: SolicitaDocumentosRelacionadosAsync
  D->>D: Validar identificadores, whitelist, scope y paginacion
  D->>D: Construir QueryOptions con campo relacional canonico
  D->>E: GetAllAsync filas paginadas
  E-->>D: documentos
  D->>E: GetAllAsync conteo total
  E-->>D: total
  D-->>S: filas y total
  S->>S: MapRows y forzar solo lectura
  S-->>A: AppResponses con meta y requestId
  A-->>C: HTTP 200 o error controlado
```

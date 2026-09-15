# Secuencia operacional WORKFLOW

```mermaid
sequenceDiagram
  actor Cliente
  participant API as ListaDocumentosRadicadosOperacionalController
  participant S as ListaDocumentosRadicadosOperacionalService
  participant C as IContextoDocumentalRadicadoService
  participant R as IContextoDocumentalRepository
  participant L as IListaDocumentosRadicadosRepository
  Cliente->>API: POST query (WORKFLOW, ruta, tarea)
  API->>API: validar JWT, login y defaulaliaswf
  API->>S: QueryAsync(request, identidad, aliases, login, requestId, CT)
  S->>C: ResolveAsync(contexto WORKFLOW)
  C->>R: ResolveWorkflowAsync(radicado, ruta, tarea, aliases, login, CT)
  R->>R: validar ruta y nombre de tabla seguro
  R->>R: contrastar tarea, radicado y asignación del login
  alt sin asignación
    R-->>S: Forbidden
    S-->>Cliente: 403 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
  else mismatch o ambigüedad
    R-->>S: Conflict
    S-->>Cliente: 409 GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
  else contexto único y ENLASE válido
    S->>L: SolicitaDocumentosRelacionadosAsync(request canónico, alias documental)
    L-->>S: filas y total
    S-->>Cliente: 200 AppResponses tabla/filas con capacidades por fila
  end
```

No existe fallback a RADICACION. `Tipo` es incompatible con WORKFLOW; ruta y tarea son obligatorias y se verifican junto con el radicado y el login autenticado.

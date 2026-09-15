# Secuencia operacional RADICACION

```mermaid
sequenceDiagram
  actor Cliente
  participant API as ListaDocumentosRadicadosOperacionalController
  participant S as ListaDocumentosRadicadosOperacionalService
  participant C as IContextoDocumentalRadicadoService
  participant R as IContextoDocumentalRepository
  participant L as IListaDocumentosRadicadosRepository
  participant P as IStorageDeleteRestrictionPipeline
  Cliente->>API: POST query (RADICACION, GD_PRODUCCION)
  API->>API: validar JWT y claims
  API->>S: QueryAsync(request, identidad, aliases, requestId, CT)
  S->>C: ResolveAsync(contexto RADICACION)
  C->>R: ResolveRadicacionAsync(radicado, tipo, usuarioRadicadorId, alias, CT)
  alt inexistente
    R-->>S: NotFound
    S-->>Cliente: 404 GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND
  else existe sin propiedad
    R-->>S: Forbidden
    S-->>Cliente: 403 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
  else contexto único y ENLASE válido
    S->>L: SolicitaDocumentosRelacionadosAsync(request canónico, alias)
    L-->>S: filas y total
    loop cada documento
      S->>P: EvaluateAsync(restricciones, CT)
      P-->>S: CanDelete
    end
    S-->>Cliente: 200 AppResponses tabla/filas
  end
```

El flujo no acepta `usuarioRadicadorId`, alias, gabinete efectivo o permisos desde el body. El repository usa simultáneamente radicado y propietario; una comprobación separada permite distinguir 403 de 404.

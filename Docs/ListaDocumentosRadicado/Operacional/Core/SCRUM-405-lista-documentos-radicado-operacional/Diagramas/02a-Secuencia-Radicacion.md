# Secuencia operacional RADICACION

Alcance base SCRUM-405/SCRUM-407, conservado como antecedente. Para los cinco resolutores y menú ampliado ver [diagrama vigente SCRUM-503](../../SCRUM-503-listado-documental-permisos-acciones/Diagramas/02-Secuencia.md), [inventario actual](../../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md) y [contrato](../05-Contratos-Api.md). Esta actualización no atribuye los resultados históricos a la ampliación.


Convención: `EXT:` actor externo, `CODE:` símbolo compilado y `CONCEPT:` decisión o resultado. Solo `EXT:` y `CONCEPT:` se excluyen de la resolución estructural.

<!-- CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.Documentos.ListaDocumentosRadicadosOperacionalController.Query(MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto,System.Threading.CancellationToken) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Object>>> -->
<!-- CODE-REF: MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.IListaDocumentosRadicadosOperacionalService.QueryAsync(MiApp.DTOs.DTOs.GestorDocumental.Documentos.ListaDocumentosRadicados.ListaDocumentosRadicadosTreeQueryRequestDto,System.Int32,System.String,System.String?,System.String,System.Nullable<System.Int32>,System.String,System.String,System.Threading.CancellationToken) : System.Threading.Tasks.Task<MiApp.Services.Service.GestorDocumental.Documentos.ListaDocumentosRadicados.OperationalDocumentListExecutionResult> -->
<!-- CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.IContextoDocumentalRepository.ResolveRadicacionAsync(System.String,System.String?,System.String,System.Threading.CancellationToken,System.Nullable<System.Int32>) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.ContextoDocumental.ContextoDocumentalQueryResult> -->

```mermaid
sequenceDiagram
  actor Cliente as EXT: Cliente
  participant API as CODE: ListaDocumentosRadicadosOperacionalController
  participant S as CODE: IListaDocumentosRadicadosOperacionalService
  participant C as CODE: IContextoDocumentalRadicadoService
  participant R as CODE: IContextoDocumentalRepository
  participant L as CODE: IListaDocumentosRadicadosRepository
  participant M as CODE: DeleteSourceModuleCatalog
  participant P as CODE: IStorageDeleteRestrictionPipeline
  Cliente->>API: POST query (ResolutionSource=RADICACION, SourceModule=RADICACION)
  API->>API: validar JWT y claims
  API->>S: QueryAsync(request, identidad, aliases, requestId, CT)
  S->>M: TryNormalizePublicSource("RADICACION")
  M-->>S: publicSourceModule="RADICACION"
  S->>M: TryNormalize("RADICACION")
  M-->>S: effectivePolicySourceModule="PRODUCCION"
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
      S->>P: EvaluateAsync(SourceModule="PRODUCCION", CT)
      P-->>S: CanDelete
    end
    S-->>Cliente: 200 filas con Meta.SourceModule="RADICACION" y CanDelete
  end
```

El flujo no acepta `usuarioRadicadorId`, alias, gabinete efectivo o permisos desde el body. El repository usa simultáneamente radicado y propietario; una comprobación separada permite distinguir 403 de 404.

La fuente pública y la política efectiva son deliberadamente distintas. `RADICACION`
describe el origen funcional; `PRODUCCION` permanece encapsulado como política de
restricción. El mismo mapeo se repite al ejecutar el DELETE, por lo que `CanDelete`
no sustituye la autorización final.

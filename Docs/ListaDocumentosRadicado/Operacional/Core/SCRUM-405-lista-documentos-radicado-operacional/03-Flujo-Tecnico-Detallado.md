# Flujo técnico detallado final

## Convención

- `[Código]`: clase, interfaz o método compilado, escrito con su nombre exacto.
- `(Externo)`: cliente HTTP, JWT o MySQL.
- `{Decisión}`: bifurcación ejecutada por el código.
- Las rutas de archivos son relativas a la raíz del repositorio indicado.

```text
┌────────────────────────────────────────────────────────────────────────────┐
│ (Externo) CLIENTE                                                         │
│ POST /api/GestorDocumental/Documentos/                                    │
│      ListaDocumentosRadicadosOperacional/query                            │
│ Authorization: Bearer <JWT>                                               │
│ Body: ListaDocumentosRadicadosTreeQueryRequestDto                         │
│   Radicado:string; ResolutionSource:string; Tipo:string?                  │
│   IdRutaWorkflow:int?; IdTareaWorkflow:int?; SourceModule:string          │
│   NombreGabinete:string; CampoRadicado:string;                            │
│   DocumentRelationScope:string; Page:int; PageSize:int;                   │
│   StructuredFilters:list; IncludeConfig:bool                              │
└─────────────────────────────────┬──────────────────────────────────────────┘
                                  ▼
                         {¿JWT válido?}
                         ├─ No ───────────────▶ HTTP 401 (middleware)
                         └─ Sí
                                  ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ [Código] ListaDocumentosRadicadosOperacionalController.Query(             │
│   ListaDocumentosRadicadosTreeQueryRequestDto request,                    │
│   CancellationToken cancellationToken)                                   │
│   : Task<ActionResult<AppResponses<object>>>                              │
│ Claims obligatorios: defaulalias, usuarioid (>0), login.                  │
│ RADICACION exige IdUsuarioRadicador (>0).                                 │
│ WORKFLOW intenta resolver defaulaliaswf.                                  │
│ requestId = HttpContext.TraceIdentifier; IP = IIpHelper.                  │
└─────────────────────────────────┬──────────────────────────────────────────┘
                                  ▼
                  {¿Identidad/claim requerido resoluble?}
                  ├─ No ───────────────▶ HTTP 403
                  │                       GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
                  └─ Sí
                                  ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ [Código] IListaDocumentosRadicadosOperacionalService.QueryAsync(          │
│   request, usuarioId:int, defaultDbAlias:string,                          │
│   defaultWorkflowDbAlias:string?, usuarioLogin:string,                    │
│   usuarioRadicadorId:int?, requestId:string, ipAddress:string,            │
│   cancellationToken:CancellationToken)                                   │
│   : Task<OperationalDocumentListExecutionResult>                         │
│ Implementación: ListaDocumentosRadicadosOperacionalService.              │
└─────────────────────────────────┬──────────────────────────────────────────┘
                                  ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ VALIDACIÓN Y NORMALIZACIÓN                                                │
│ request != null; usuarioId > 0; alias/login no vacíos; Radicado no vacío;│
│ Page/PageSize > 0; StructuredFilters != null; ViewMode es                │
│ flatDocuments|hierarchical; ResolutionSource es RADICACION|WORKFLOW.      │
│ DocumentRelationScope distinto de documentsOnly ─────────────▶ HTTP 422   │
│                                           GD_OPERATIONAL_DOCUMENT_SCOPE_  │
│                                           UNSUPPORTED                     │
│ Request inválido ────────────────────────────────────────────▶ HTTP 400   │
│                                 GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST│
│ DeleteSourceModuleCatalog.TryNormalize(SourceModule):                    │
│ sólo fuentes operacionales reconocidas; el valor declara intención.      │
└─────────────────────────────────┬──────────────────────────────────────────┘
                                  ▼
               {¿ResolutionSource corresponde a SourceModule?}
               ├─ No ───────────────▶ HTTP 409
               │                       GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
               └─ Sí
                                  ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ [Código] IContextoDocumentalRadicadoService.ResolveAsync(                 │
│   ContextoDocumentalRequest request, CancellationToken cancellationToken) │
│   : Task<ContextoDocumentalServiceResult>                                 │
│ Implementación: ContextoDocumentalRadicadoService.                       │
│ Selecciona exactamente un IContextoDocumentalResolver; no hay fallback.   │
└───────────────────────┬───────────────────────────────┬────────────────────┘
                        │ RADICACION                    │ WORKFLOW
                        ▼                               ▼
┌──────────────────────────────────────┐  ┌──────────────────────────────────┐
│ RadicacionContextResolver.ResolveAsync│  │ WorkflowContextResolver.ResolveAsync│
│ Exige UsuarioRadicadorId.            │  │ Exige ruta/tarea >0, alias WF y │
│ IContextoDocumentalRepository.       │  │ login. IContextoDocumentalRepo. │
│ ResolveRadicacionAsync(radicado,     │  │ ResolveWorkflowAsync(radicado,  │
│ tipo, usuarioRadicadorId, alias, ct) │  │ ruta, tarea, wfAlias, docAlias, │
│ Filtra consecutivo_radicado +        │  │ usuarioLogin, ct).               │
│ id_usuario_radicado (+ tipo opcional)│  │ Verifica relación tarea/ruta,    │
│ y confirma campo ENLASE del gabinete.│  │ radicado/gabinete y asignación   │
│                                      │  │ mediante login_Usuario.          │
└──────────────────┬───────────────────┘  └─────────────────┬────────────────┘
                   └────────────────────┬────────────────────┘
                                        ▼
             {Resultado de resolución y autorización del recurso}
             ├─ inexistente ───────────────▶ HTTP 404
             │                 GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND
             ├─ existente sin acceso ──────▶ HTTP 403
             │                 GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN
             ├─ ambiguo/mismatch ──────────▶ HTTP 409
             │                 GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT
             ├─ configuración/error ───────▶ HTTP 500 sanitizado
             └─ Ready, candidato único
                                        ▼
                   {¿Gabinete/campo enviados coinciden?}
                   ├─ No ───────────────▶ HTTP 409 CONTEXT_CONFLICT
                   └─ Sí (o no enviados)
                                        ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ CONTEXTO EFECTIVO                                                         │
│ NombreGabinete = candidato canónico; CampoRadicado = ENLASE;              │
│ SourceModule = módulo normalizado; scope = documentsOnly.                 │
│ IListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync(  │
│   ListaDocumentosRadicadosTreeQueryRequestDto request, string alias)      │
│   : Task<AppResponses<ListaDocumentosRadicadosQueryResultDto>>            │
│ Reutiliza ListaDocumentosRadicadosRepository y QueryOptions parametrizado.│
└─────────────────────────────────┬──────────────────────────────────────────┘
                                  ▼
                      {¿Consulta repository exitosa?}
                      ├─ No ───────────────▶ HTTP 500 sanitizado
                      └─ Sí (cero o más filas)
                                  ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ CAPACIDAD POR FILA                                                        │
│ IStorageDeleteRestrictionPipeline.EvaluateAsync(                          │
│   StorageDeleteRestrictionContext, CancellationToken)                    │
│ Para cada ID real evalúa identidad, gabinete, fuente y restricciones.     │
│ Resultado no demostrable o regla denegada: CanDelete=false (fail closed). │
│ El listado no ejecuta DELETE, auditoría de borrado ni compensación.        │
└─────────────────────────────────┬──────────────────────────────────────────┘
                                  ▼
┌────────────────────────────────────────────────────────────────────────────┐
│ RESPUESTA                                                                │
│ ListaDocumentosRadicadoService.MapRows(...) y BuildTable(...) reutilizados│
│ IncludeConfig=true: DynamicUiTableDto; false: DynamicUiRowsOnlyDto.       │
│ Vacío legítimo: HTTP 200, Rows=[], Total=0.                              │
│ Éxito: HTTP 200 AppResponses<object>, meta.RequestId/ResponseVersion=1.0. │
│ Excepción inesperada: HTTP 500 GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED.   │
└────────────────────────────────────────────────────────────────────────────┘
```

## Flujo CONSULTA conservado

`ListaDocumentosRadicadoService.SolicitaListaDocumentosRadicadosTreeAsync(...)` impone `SourceModule=CONSULTA` y `DocumentRelationScope=documentsOnly` antes de validar, resolver contexto o invocar el repositorio. `MapRows` no recibe capacidades y deja `CanDelete=false`. Una fuente o scope enviados por el cliente no vuelven operacional esta ruta.

## Trazabilidad al código

| Repositorio | Archivo |
|---|---|
| DocuArchi.Api | `Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacionalController.cs` |
| DocuArchi.Api | `Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs` |
| MiApp.Services | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs` |
| MiApp.Services | `Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs` |
| MiApp.Services | `Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs` |
| MiApp.Repository | `Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs` |
| MiApp.Repository | `Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosRepository.cs` |

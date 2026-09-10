# Casos de uso

```mermaid
flowchart TB
  C[Consumidor autenticado]
  C --> GET[GET contexto documental]
  C --> POST[POST lista de documentos]
  C --> ACT[POST action solo lectura o agregar item]
  GET --> GC[ContextoDocumentalRadicadoController]
  GC --> CLAIM1[ValidateClaim defaulalias usuarioid defaulaliaswf]
  CLAIM1 --> XS[ContextoDocumentalRadicadoService ResolveAsync]
  XS --> SRC{ResolutionSource}
  SRC -->|RADICACION| RR[RadicacionContextResolver]
  SRC -->|WORKFLOW| RW[WorkflowContextResolver]
  RR --> CR[ContextoDocumentalRepository ResolveRadicacionAsync]
  RW --> CW[ContextoDocumentalRepository ResolveWorkflowAsync]
  CW --> WFDB[rutas_workflow DAT_ADIC_TAR configuracion_gabinete]
  CR --> META[HasDocumentRelationFieldAsync]
  CW --> META
  META --> POLICY[ContextoDocumentalPolicyCatalog]
  POLICY --> CTX[Contexto canonico campo relacional validado]
  CTX --> GETOK[AppResponses 200 o error funcional]
  POST --> LC[ListaDocumentosRadicadoController]
  LC --> CLAIM2[ValidateClaim aliases y usuarioid]
  CLAIM2 --> LS[ListaDocumentosRadicadoService]
  LS --> RE[RevalidateContextAsync]
  RE --> CTX2[Resolver gabinete y campo internamente]
  CTX2 --> D[ListaDocumentosRadicadosRepository]
  D --> QO[QueryOptions y whitelist]
  QO --> CRUD[IDapperCrudEngine GetAllAsync]
  CRUD --> DOCS[filas total y MapRows]
  DOCS --> POSTOK[AppResponses 200 solo lectura]
  ACT --> ACTION[EjecutaAccionListaDocumentosRadicadosTreeAsync]
  ACTION --> ACTIONOK[ver_documento o agregar_item]
  SRC --> E400[400 fuente o parametros invalidos]
  XS --> E404[404 no encontrado o 409 mismatch]
```

# Inventario de funciones implementadas

Este inventario refleja las funciones existentes en el código de SCRUM-404. No incluye nombres históricos que no existen en los repositorios actuales.

## API

### `ContextoDocumentalRadicadoController.Get`

- Ruta: `DocuArchi.Api/Controllers/GestorDocumental/ContextoDocumental/ContextoDocumentalRadicadoController.cs`.
- Endpoint: `GET /api/gestor-documental/radicados/{radicado}/contexto-documental`.
- Valida `defaulalias`, `usuarioid` y, para WORKFLOW, `defaulaliaswf`.
- Construye `ContextoDocumentalRequest`, delega en `IContextoDocumentalRadicadoService.ResolveAsync` y mapea `AppResponses` con `requestId`.

### `ListaDocumentosRadicadoController.Query`

- Ruta: `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadoController.cs`.
- Endpoint: `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`.
- Valida claims, obtiene aliases y delega en `SolicitaListaDocumentosRadicadosTreeAsync`.
- Devuelve éxito o error controlado con `GD_LISTA_DOCUMENTOS_QUERY_UNEXPECTED` ante excepción no controlada.

### `ListaDocumentosRadicadoController.Action`

- Endpoint: `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/action`.
- Delega acciones de UI en `EjecutaAccionListaDocumentosRadicadosTreeAsync`.
- `eliminar_item` se rechaza y debe utilizar el endpoint DELETE especializado.

## Servicios

### `ContextoDocumentalRadicadoService.ResolveAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs`.
- Valida request, `SourceModule`, `ResolutionSource` y parámetros exclusivos de cada fuente.
- Selecciona exactamente un resolver registrado por `ContextoDocumentalResolutionSource`.
- Convierte estados del repository en códigos `GD_DOCUMENT_CONTEXT_*` y construye `ContextoDocumentalRadicadoDto`.
- Conserva `requestId`, hash del radicado y duración en logs sin exponer el radicado.

### `RadicacionContextResolver.ResolveAsync`

- Delega `ResolveRadicacionAsync` al repository.
- Deduplica candidatos y llama `HasDocumentRelationFieldAsync` por gabinete.
- Devuelve el campo relacional definido por `ContextoDocumentalPolicyCatalog`.

### `WorkflowContextResolver.ResolveAsync`

- Delega `ResolveWorkflowAsync` con radicado, ruta, tarea, alias Workflow y alias documental.
- No hace fallback a RADICACION.

### `ListaDocumentosRadicadoService.SolicitaListaDocumentosRadicadosTreeAsync`

- Ruta: `MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs`.
- Normaliza y valida el request.
- Ejecuta `RevalidateContextAsync` antes de acceder a documentos.
- Sobrescribe `req.NombreGabinete` y `req.CampoRadicado` con el contexto resuelto.
- Delega `SolicitaDocumentosRelacionadosAsync`, calcula payload, llama `MapRows` y opcionalmente `BuildTable`.
- Fuerza respuesta de solo lectura (`CanDelete=false`).

### `RevalidateContextAsync`

- Construye `ContextoDocumentalRequest` con identidad, aliases, fuente, tipo, ruta, tarea y `requestId`.
- Rechaza el listado si el contexto no es válido; no compara ni acepta valores legacy del cliente.

### Funciones de composición del listado

- `ValidateAndNormalizeQueryRequest`: normaliza `Radicado`, fuente, scope, paginación y modo de vista.
- `MapRows`: transforma filas legacy en `UiRowDto` y marca solo lectura.
- `BuildTable`: compone la configuración de tabla cuando `IncludeConfig=true`.
- `EjecutaAccionListaDocumentosRadicadosTreeAsync`: atiende `ver_documento` y `agregar_item`; rechaza eliminación por este canal.

## Repositories

### `ContextoDocumentalRepository.ResolveRadicacionAsync`

- Usa `IDapperCrudEngine.GetAllAsync` sobre `ra_rad_estados_modulo_radicacion` con join a `tipo_doc_entrante`.
- Filtra por radicado y opcionalmente por tipo entrante/saliente.
- Devuelve `NotFound`, `Ambiguous` o candidato listo.

### `ContextoDocumentalRepository.ResolveWorkflowAsync`

- Consulta `rutas_workflow` por `idRutaWorkflow`.
- Valida el identificador de tabla dinámica `DAT_ADIC_TAR`.
- Consulta la tarea por `idTareaWorkflow` y verifica que su radicado coincida.
- Consulta `configuracion_gabinete`, obtiene el nombre y valida el campo relacional.
- Devuelve `WorkflowMismatch`, `NotFound`, `Ambiguous`, `InvalidConfiguration` o candidato listo.

### `ContextoDocumentalRepository.HasDocumentRelationFieldAsync`

- Consulta `detalle_gabienete` mediante `IDapperCrudEngine`.
- Verifica la existencia única del campo configurado por `ContextoDocumentalPolicyCatalog`.

### `ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync`

- Valida gabinete, campo, radicado, scope, filtros, ordenamiento y paginación.
- Construye `QueryOptions` con whitelist y filtro de relación canónico.
- Usa `IDapperCrudEngine.GetAllAsync` para filas y una segunda consulta para el total.
- Aplica las condiciones de `DocumentRelationScope` y devuelve `AppResponses`.

## Política y contratos

### `ContextoDocumentalPolicyCatalog.IsDocumentRelationField`

- Ruta: `MiApp.Models/Models/GestorDocumental/ContextoDocumental/ContextoDocumentalModels.cs`.
- Valida el campo relacional definido por la política; en SCRUM-404 el valor vigente es `ENLASE`.

### `ContextoDocumentalPolicyCatalog`

- Define `DocumentRelationField`, `DocumentsOnlyScope`, `ConsultaSourceModule`, código de implementación y nombre de módulo.
- Es la única fuente de la política; Controller y frontend no la codifican.

## Dependencias transversales

- `IClaimValidationService`: identidad y aliases desde JWT.
- `IDapperCrudEngine`: acceso parametrizado mediante `QueryOptions`.
- `CancellationToken`: propagado por GET, resolvers y repositories.
- `ILogger`: trazabilidad con requestId, resolver, duración y conteos sin datos sensibles.

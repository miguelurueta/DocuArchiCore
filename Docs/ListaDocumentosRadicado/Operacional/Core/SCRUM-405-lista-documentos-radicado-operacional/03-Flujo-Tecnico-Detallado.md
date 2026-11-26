# Flujo técnico detallado final

## Recorrido vigente tras SCRUM-503

1. El controller existente obtiene actor/aliases del JWT y conserva el HTTP de su fachada.
2. El servicio valida la versión del menú y referencias del origen; descarta predicados internos no acreditados.
3. El servicio de contexto selecciona uno de cinco resolutores. WF/RA conservan tarea/radicado/ENLASE; PR/DA/MIG acreditan referencias persistidas del documento sin radicado ficticio.
4. El repository compartido consulta filas y total con el mismo ámbito canónico, no sustituible por filtros del cliente.
5. La evaluación histórica de eliminación conserva su catálogo y CanDelete fail-closed; no decide las demás opciones.
6. El mapper conserva ID/gabinete/origen aunque CanDelete=false. El menú v2 agrega DocumentContext y cinco descriptores operacionales; Consulta v2 ofrece solo versiones.
7. Los fallos conservan causa interna y publican diagnóstico seguro/correlación. Listar no invoca ejecutores ni escritores SQL/XML o almacenamiento.

Firmas, diagramas y casos completos vigentes: [inventario 19](../SCRUM-503-listado-documental-permisos-acciones/19-Inventario-Tecnico.md), [secuencia](../SCRUM-503-listado-documental-permisos-acciones/Diagramas/02-Secuencia.md) y [casos 20](../SCRUM-503-listado-documental-permisos-acciones/20-Casos-De-Uso.md). La implementación/documentación propia de la ampliación no se acumula en esta carpeta original.

## Detalle base conservado SCRUM-405/SCRUM-407

El recorrido exhaustivo siguiente conserva la explicación original WF/RA, sus firmas/condiciones y respuesta anterior del menú. No cubre por sí solo los tres resolutores nuevos o la respuesta v2; se consulta junto al recorrido vigente anterior. La [copia previa completa](../SCRUM-503-listado-documental-permisos-acciones/Refinamiento-Historico/2026-11-26-antes-actualizar-documentacion-405/manifest.json) conserva trazabilidad.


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
│   IdRutaWorkflow:int?; IdTareaWorkflow:int?;                              │
│   WorkflowAccessMode:string?; SourceModule:string                         │
│   NombreGabinete:string?; CampoRadicado:string?;                          │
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
│ DeleteSourceModuleCatalog.TryNormalizePublicSource(SourceModule):        │
│ valida la fuente pública: RADICACION|WORKFLOW|PRODUCCION|DOCUARCHI.       │
│ Para ResolutionSource=RADICACION:                                        │
│   entrada RADICACION o PRODUCCION legado → fuente pública RADICACION.     │
│ DeleteSourceModuleCatalog.TryNormalize(fuente pública):                   │
│   RADICACION → política efectiva PRODUCCION.                              │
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
│ ResolveRadicacionAsync(radicado,     │  │ ResolveWorkflowTaskAsync(       │
│ tipo, usuarioRadicadorId, alias, ct) │  │ ruta, tarea, wfAlias, docAlias, │
│ Filtra consecutivo_radicado +        │  │ usuarioLogin, ct).               │
│ id_usuario_radicado (+ tipo opcional)│  │ Verifica relación tarea/ruta,    │
│ y confirma campo ENLASE del gabinete.│  │ radicado/gabinete y asignación   │
│                                      │  │ según identidad y modo efectivo.│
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
│ SourceModule = fuente pública normalizada; scope = documentsOnly.         │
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
│ Para cada ID real evalúa runtime y todas las reglas ordenadas de DELETE.  │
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

## Decisiones ejecutables, sin bifurcación implícita por rol

La operación no contiene una comprobación directa de nombres de rol. La seguridad efectiva se decide con autenticación JWT, claims de identidad, pertenencia al recurso resuelto y las reglas existentes del pipeline de eliminación. Por tanto, no se representa una rama ficticia de “administrador/usuario”: cualquier privilegio especial sólo influye donde las reglas reales consultan permisos u override.

```text
┌─ [Authorize] ─────────────────────────────────────────────────────────────┐
│ JWT ausente/no válido ─────────────────────────────────────────▶ HTTP 401 │
└──────────────────────────────────┬─────────────────────────────────────────┘
                                   ▼
┌─ Claims comunes ──────────────────────────────────────────────────────────┐
│ defaulalias no vacío + usuarioid entero > 0 + login no vacío             │
│ condición incumplida ─────────▶ HTTP 403 / ...LIST_FORBIDDEN              │
└──────────────────────────────────┬─────────────────────────────────────────┘
                                   ▼
                 {request.ResolutionSource normalizado}
                 ├─ RADICACION
                 │    └─ IdUsuarioRadicador entero > 0
                 │       ├─ no ─────▶ HTTP 403 / ...LIST_FORBIDDEN
                 │       └─ sí ─────▶ RadicacionContextResolver
                 ├─ WORKFLOW
                 │    └─ lee defaulaliaswf cuando el claim es válido
                 │       └─ alias ausente/vacío: el servicio de contexto
                 │          lo rechaza y la fachada lo expone como HTTP 400
                 │          / ...LIST_INVALID_REQUEST
                 └─ otro/vacío ────▶ HTTP 400 / ...LIST_INVALID_REQUEST
```

## Repository: consultas y filtros exactos

```text
┌─ ContextoDocumentalRepository.ResolveRadicacionAsync(...) ────────────────┐
│ Tabla: ra_rad_estados_modulo_radicacion r                                │
│ JOIN: tipo_doc_entrante t por id_Tipo_Doc_Entrante                       │
│ Filtros parametrizados obligatorios:                                     │
│   r.consecutivo_radicado = radicado.Trim()                               │
│   r.id_usuario_radicado = usuarioId                                      │
│ Filtro opcional por tipo: t.tipo_tramite_entrante_saliente = 1|2         │
│ 0 filas: segunda consulta por consecutivo, Limit=1                       │
│   ├─ existe ─▶ Forbidden   ─▶ HTTP 403                                   │
│   └─ no existe ─▶ NotFound ─▶ HTTP 404                                   │
│ >1 candidato distinto ─▶ Ambiguous ─▶ HTTP 409                           │
│ candidato único ─▶ HasDocumentRelationFieldAsync(...)                    │
└──────────────────────────────────┬─────────────────────────────────────────┘
                                   ▼
┌─ ContextoDocumentalRepository.HasDocumentRelationFieldAsync(...) ─────────┐
│ Tabla: detalle_gabienete; filtros GABINETE=<canónico>, CAMPO=ENLASE;      │
│ Limit=2. Sin fila: InvalidConfiguration; más de un valor distinto o      │
│ valor no canónico: excepción. Ambos caminos terminan en HTTP 500         │
│ sanitizado por la fachada operacional.                                   │
└────────────────────────────────────────────────────────────────────────────┘

┌─ ContextoDocumentalRepository.ResolveWorkflowTaskAsync(...) ──────────────┐
│ 1. rutas_workflow: id_Ruta=idRutaWorkflow, Limit=2.                       │
│    Nombre_Ruta debe ser identificador seguro ^[A-Za-z_][A-Za-z0-9_]*$.    │
│ 2. estados_tarea_workflow etw JOIN DAT_ADIC_TAR{Nombre_Ruta} DAT:         │
│    DAT.INICIO_TAREAS_WORKFLOW_ID_TAREA = etw.Inicio_Tareas...             │
│    filtro parametrizado por tarea; sin Limit para detectar duplicados.    │
│    Lee radicado/gabinete desde DAT y actividad, tipo de actividad,        │
│    usuario, selección, fin,                                               │
│    estado_tarea y ESTADO_ACTIVIDA_MODULO_RAD desde etw;                   │
│    estado_modulo_radicado se lee desde DAT.                               │
│    0 filas=404; >1=409; RADICADO distinto=409.                            │
└──────────────────────────────────┬─────────────────────────────────────────┘
                                   ▼
┌─ WorkflowContextResolver: autorización canónica ──────────────────────────┐
│ Identidad efectiva: IWorkflowInboxContextResolverService.ResolveAsync     │
│ (usuarioId autenticado). Exige ruta, nombre de ruta y actividad iguales.  │
│ Estado común: Fecha_Seleccion/Fecha_Fin null, estado_tarea=0 y            │
│ ESTADO_ACTIVIDA_MODULO_RAD=0.                                             │
│ GESTION_RESPUESTA: Id_Usuario=usuario autenticado y estado DAT=1.         │
│ WORKFLOW_INBOX: Id_Usuario debe ser el usuario autenticado.                │
│ Una tarea grupal debe asignarse antes del acceso documental.              │
│ Modo omitido en WORKFLOW: GESTION_RESPUESTA. Modo desconocido: HTTP 400. │
│ wf_gestion_tarea_usuario NO concede acceso; es historial, no autoridad.   │
└──────────────────────────────────┬─────────────────────────────────────────┘
                                   ▼
                    ┌──────────────────────────────┐
                    │ ¿Modo = WORKFLOW_INBOX?      │
                    └──────────────┬───────────────┘
                              SÍ   │   NO: continúa GESTION_RESPUESTA
                                   ▼
                    ┌──────────────────────────────┐
                    │ ¿TipoActividad = "ENLASE"?  │
                    └──────────────┬───────────────┘
                           SÍ      │      NO
                    ┌──────────────┴──────────────┐
                    ▼                             ▼
     ┌────────────────────────────┐ ┌──────────────────────────────┐
     │ EstadoModuloRadicado no   │ │ Exige EstadoModuloRadicado  │
     │ decide la autorización.   │ │ == 0.                       │
     │ Compatibilidad legacy.    │ │ Otro valor: HTTP 403.       │
     └──────────────┬─────────────┘ └──────────────┬───────────────┘
                    └───────────────┬───────────────┘
                                    ▼
┌─ ContextoDocumentalRepository.ResolveWorkflowCabinetAsync(...) ───────────┐
│ configuracion_gabinete: id_Gabinete=<tarea>, Limit=2; exige un único      │
│ Nombre_Gabinete no vacío y confirma ENLASE en detalle_gabienete.          │
└────────────────────────────────────────────────────────────────────────────┘

┌─ ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync ─┐
│ Tabla dinámica: NombreGabinete canónico; regex ^[a-zA-Z0-9_]+$.           │
│ Columnas: ID, DBT, PAG, TIPODOCUMENTO, ESTADO_FIRMA_DIGITAL, ENLASE.      │
│ Filtro base parametrizado: ENLASE = Radicado.                             │
│ StructuredFilters aceptados: ID, DBT, PAG, TIPODOCUMENTO,                 │
│ ESTADO_FIRMA_DIGITAL, ENLASE, RADICADO; sólo =|eq|equals.                 │
│ Filtros/campos no permitidos se ignoran.                                  │
│ SortField permitido: ID, DBT, PAG, TIPODOCUMENTO,                         │
│ ESTADO_FIRMA_DIGITAL, ENLASE; otro valor cae a ID.                        │
│ SortDir: DESC sólo si coincide; en otro caso ASC.                         │
│ PageSize efectivo=min(PageSize,5000); paginación: Limit/Offset.           │
│ scope efectivo documentsOnly agrega NOT EXISTS contra                    │
│ ra_anexos_respuesta por gabinete e ID. Si pagina, repite sin límite para  │
│ TotalRecords. Error/exception del repositorio ─▶ HTTP 500 sanitizado.     │
└────────────────────────────────────────────────────────────────────────────┘
```

## Capacidad y forma final de cada fila

`StorageDeleteRestrictionPipeline.EvaluateAsync(...)` valida `IdAlmacen > 0`, `UsuarioId > 0`, gabinete, `SourceModule`, `DefaultDbAlias` y `RequestId`. Para un contrato público RADICACION recibe internamente `SourceModule=PRODUCCION`; por ello no se omiten las reglas históricas de producción. Luego ejecuta todas las reglas registradas por `Order`: documento existente (10), ya eliminado (20), compartido (25), radicado activo de producción (27), propiedad (30), permiso de gabinete DocuArchi (35), estado Workflow (40), inventario/radicado (45), expediente (50), documento firmado (55), versiones firmadas (56) y consistencia del snapshot (60). Una validación inválida, una denegación o una excepción de regla agrega error y deja `CanDelete=false`; la consulta de lista continúa en HTTP 200.

`ListaDocumentosRadicadoService.MapRows(...)` produce `Id="doc-{ID}"`, valores `ID/DBT/PAG/TIPODOCUMENTO/ESTADO_FIRMA_DIGITAL/ENLASE` y metadata `NodeType=documento`, `ParentId=null` en `flatDocuments` o `root` en `hierarchical`, `HasChildren=false`, `CanAddChild=false`, `CanDelete`, `DocumentId=ID`, `IdAlmacen=ID` y gabinete canónico. En RADICACION publica `SourceModule=RADICACION` incluso cuando `CanDelete=false`, para conservar la procedencia sin convertirla en autorización. La política efectiva `PRODUCCION` no se expone en el contrato.

```text
                         {request.IncludeConfig}
                  ┌──────────────┴──────────────┐
                true                          false
                  ▼                              ▼
 DynamicUiTableDto mediante              DynamicUiRowsOnlyDto
 BuildTable(...): vista flat o           TableId + Rows + Pagination
 hierarchical; acción delete sólo        (null si EnablePagination=false)
 si alguna fila es eliminable;
 addActionsAvailable=false
                  └──────────────┬──────────────┘
                                 ▼
       HTTP 200 AppResponses<object>: success=true; message=OK o
       "Sin resultados"; data=<payload>; errors=[]; meta.Status=success,
       RequestId, ResponseVersion=1.0, Total, Page y PageSize.
```

## Matriz completa de salidas HTTP de la ruta operacional

| Condición observada | HTTP | Código estable |
|---|---:|---|
| JWT ausente o inválido, antes del controller | 401 | Respuesta del middleware; este código no lo fabrica la operación |
| Claims comunes inválidos o `IdUsuarioRadicador` inválido para RADICACION | 403 | `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| Request/identidad de servicio inválidos, fuente de resolución inválida, `SourceModule` no normalizable o validación de contexto 400 | 400 | `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST` |
| Alcance distinto de `documentsOnly` | 422 | `GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED` |
| Fuente/módulo incompatibles, gabinete/campo discrepante, contexto ambiguo o mismatch Workflow | 409 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` |
| Contexto inexistente | 404 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND` |
| Contexto existente sin pertenencia/acceso | 403 | `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` |
| Configuración inválida, fallo de persistencia/listado o excepción inesperada | 500 | `GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED` |
| Consulta válida, incluso sin filas o con todas las filas `CanDelete=false` | 200 | Sin código de error |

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
| MiApp.Repository | `Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs` |

# Prompt 04 - Consultas de operaciones, documentos, fragmentos y eventos

## ROL ESPERADO

Actua como arquitecto senior backend .NET especializado en diagnostico operacional, correlacion por `operationId`, trazabilidad documental y APIs de soporte tecnico.

## CONTEXTO

SCRUM-325 dejo evidencia real de operaciones como:

- `ctx-hist-index-doc-extract-*`;
- `ctx-hist-index-backfill-*`;
- `ctx-hist-index-reconciliation-*`;
- `ctx-hist-index-reindex-*`;
- `ctx-hist-index-retry-*`.

La nueva API debe permitir consultar esa evidencia sin ir directo a SQL.

## OBJETIVO

Implementar endpoints de lectura para:

- operaciones;
- detalle de operacion;
- documentos;
- detalle de documento;
- fragmentos;
- eventos.

## ENDPOINTS OBLIGATORIOS

### Listar operaciones

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/operaciones
```

Query:

```text
operationId
mode
status
usuarioId
idRespuestaRadicado
desde
hasta
dryRun
force
page
pageSize
sort
```

Sort permitido:

- `createdAt_desc`;
- `createdAt_asc`;
- `duration_desc`;
- `failed_desc`;
- `processed_desc`.

Item:

```json
{
  "operationId": "ctx-hist-index-reindex-...",
  "mode": "reindex",
  "status": "completed",
  "dryRun": false,
  "force": true,
  "usuarioId": 141,
  "reason": "sanitizado",
  "processed": 1,
  "ready": 1,
  "failed": 0,
  "durationMs": 23140,
  "createdAt": "2026-07-15T15:14:42Z",
  "completedAt": "2026-07-15T15:15:05Z"
}
```

### Detalle de operacion

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/operaciones/{operationId}
```

Debe incluir:

- cabecera;
- conteos;
- eventos principales;
- documentos afectados;
- jobs DocProc;
- jobs OCR/Office cuando existan;
- artefactos sanitizados;
- errores sanitizados.

No incluir:

- contenido documental;
- rutas fisicas;
- payload raw sin sanitizar.

### Listar documentos

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos
```

Query:

```text
idRespuestaRadicado
idDocumento
idAnexoRespuesta
documentContextId
stableSourceId
stableSourceHash
operationId
processorType
extractionStatus
errorCode
desde
hasta
page
pageSize
sort
```

Estados soportados:

- `ready`;
- `failed`;
- `pending`;
- `pending_ocr`;
- `unsupported`;
- `low_quality`;
- `skipped_duplicate`;
- `stale`.

### Detalle de documento

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos/{documentContextId}
```

Debe incluir:

- identidad documental;
- estado final;
- trace de Document Processing;
- `docprocJobId`;
- `processorType`;
- `ocrJobId` u `officeJobId` si aplica;
- conteo de fragmentos;
- hashes;
- errorCode;
- causa tecnica sanitizada;
- ultimo evento.

### Fragmentos

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/documentos/{documentContextId}/fragmentos
```

Query:

```text
page
pageSize
includePreview
```

Reglas:

- ordenar por `sequence ASC, id ASC`;
- devolver `fragmentHash`;
- devolver `stableSourceHash`;
- devolver `textLength`;
- preview truncado maximo 300 caracteres si `includePreview=true`;
- preview debe limpiarse de saltos excesivos y datos potencialmente sensibles cuando aplique.

### Eventos

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/admin/consultas/eventos
```

Query:

```text
operationId
documentContextId
stableSourceId
eventType
errorCode
desde
hasta
page
pageSize
```

Eventos relevantes:

- `ctx_hist_docproc_request_created`;
- `docproc_processor_selected`;
- `docproc_processor_completed`;
- `docproc_processor_failed`;
- `ctx_hist_status_updated`;
- `ctx_hist_fragment_persisted`;
- `ctx_hist_doc_quality_rejected`;
- `reindexed`;
- `retry_failed`.

## REGLAS DE CORRELACION

El detalle de operacion debe correlacionar:

```text
operationId
  -> ra_context_history_index_operation
  -> ra_context_history_context_events
  -> ra_context_history_document_index
  -> ra_context_history_document_fragment
  -> ra_docproc_job
  -> ra_docproc_event
  -> ra_docproc_artifact
  -> ra_ocr_job / ra_office_job
```

Cuando una tabla no tenga relacion directa, documentar la llave real usada y agregar prueba que demuestre que la correlacion funciona.

## REGLAS DE RESPUESTA VACIA

- Listados vacios responden `200` con `items=[]`.
- Detalle inexistente responde `404` con `CTX_HIST_ADMIN_QUERY_NOT_FOUND`.
- Filtro invalido responde `400`.
- Falta permiso responde `403`.

## PRUEBAS OBLIGATORIAS

- Listar operaciones con paginacion.
- Consultar detalle por `operationId` real.
- Consultar documentos por `idRespuestaRadicado=615` o fixture real documentado.
- Consultar fragmentos por `documentContextId` ready.
- Consultar eventos por `operationId`.
- Validar que no se devuelve contenido completo.
- Validar que no se devuelven rutas fisicas.
- Validar `404` para `operationId` inexistente.
- Validar filtros combinados.

## E2E MINIMO

Con API local y DB real:

1. Login real con permiso administrativo.
2. Ejecutar `GET /operaciones` y ubicar una operacion reciente de SCRUM-325 o generar una con `reindexar`.
3. Ejecutar `GET /operaciones/{operationId}`.
4. Validar que los conteos coinciden con SQL.
5. Ejecutar `GET /documentos?idRespuestaRadicado=615`.
6. Tomar un `documentContextId` ready.
7. Ejecutar `GET /documentos/{id}`.
8. Ejecutar `GET /documentos/{id}/fragmentos`.
9. Ejecutar `GET /eventos?operationId=...`.

## CRITERIOS DE ACEPTACION

- Las consultas principales cubren trazabilidad completa de una operacion.
- Soporte puede diagnosticar un documento sin SQL directo.
- Las respuestas estan paginadas y sanitizadas.
- Los conteos de API coinciden con evidencia SQL.

## ANEXO OPSXJ OBLIGATORIO

Rutas canonicas por repo:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

DI obligatorio:

- Usar extension method modular.
- `Program.cs` debe limitarse a `builder.Services.Add<Modulo>(builder.Configuration)`.
- Prohibido registrar servicios uno a uno en `Program.cs`.

Documentacion tecnica obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Documentar funciones, parametros, retorno y errores. Si el cambio es FIX, actualizacion, refactor o deuda tecnica, ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar comandos exactos de build, unit tests, pruebas focales, contract tests, DI tests, repository tests y E2E real en `Tools/e2e-agent/` o justificacion formal si no aplica.

Observabilidad y sanitizacion obligatorias:

- Incluir `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.
- No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

## ENTREGABLE FINAL

Reportar archivos modificados, contratos API, documentacion tecnica, pruebas ejecutadas, evidencia E2E, riesgos residuales y estado de `opsxj prompt-review`.

## RESTRICCIONES CRITICAS COMPLEMENTARIAS

- Todo controller nuevo debe usar `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI con request, response success/error y codigos HTTP.
- Controller sin SQL, no acceso directo a repositories desde controller y delegar a service/use case.
- API critica debe usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, Tests y `Sanitizacion`.
- Repository debe usar `DapperCrudEngine` + `QueryOptions`.

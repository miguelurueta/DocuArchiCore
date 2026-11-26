# Guía técnica de integración frontend

## Actualización de integración: SCRUM-503 — 2026-11-26

La ampliación de esta misma API está documentada en [SCRUM-503: integración frontend vigente](../SCRUM-503-listado-documental-permisos-acciones/06-Documento-Tecnico-Frontend.md) y su [traspaso de implementación React](../SCRUM-503-listado-documental-permisos-acciones/22-Prompt-Integracion-Frontend.md). Las secciones numeradas de este documento conservan el contrato y las evidencias originales de SCRUM-405; no constituyen por sí solas la especificación vigente de la ampliación.

| Aspecto de integración | Ampliación vigente y referencia |
|---|---|
| Negociación | `DocumentActionsVersion` ausente/1 conserva el menú anterior; solicitar `2` cuando estén preparados los handlers. `meta.ResponseVersion="2.0"` y `meta.Metadata.DocumentActionsVersion=2` identifican el menú ampliado. |
| Menú operacional v2 | Cinco entradas directas, en orden: Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento y Reemplazar documento. Consulta v2 ofrece solo versiones. La apertura permanece fuera de ese menú. |
| Datos y contexto | Mantener `Id/RowId`, `Values/Cells`, `ID`, gabinete y `Meta.DocumentContext`. Eliminar conserva `ID_ALMACEN/IdAlmacen`; las otras entradas usan `ID/IdDocumento`. Conservar el contexto recibido y despachar cada opción a su módulo. |
| Autorización | No reconstruir una matriz de permisos. Cada módulo valida su operación. `CanDelete` conserva la semántica existente de eliminación y no condiciona las otras cuatro opciones. |
| Orígenes | Además de WF/RA, hay resolutores propios PR/DA/MIG; entradas y precisión de IDs en [contrato de referencias 18](../SCRUM-503-listado-documental-permisos-acciones/18-Contrato-Referencias-Y-Traspaso-Resolutores.md). El alias histórico `SourceModule=PRODUCCION` con `ResolutionSource=RADICACION` sigue siendo Radicación. |
| Errores | Conservar HTTP, `errors[].Code`, `errors[].UserMessage` y `meta.RequestId`; consumir el diagnóstico seguro `meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail` cuando esté disponible. Su recepción no implica visualización automática en pantalla o consola. |

Para el JSON de salida y la semántica de `IncludeConfig`, consultar el [contrato HTTP vigente 05](../SCRUM-503-listado-documental-permisos-acciones/05-Contratos-Api.md). El cambio de tipología adapta únicamente las referencias permitidas al PATCH estricto de SCRUM-500; no reenvía todo `DocumentContext` ni obtiene soporte de escritura PR/DA/MIG por disponer de un resolutor de listado.

Los [resultados reales 24](../SCRUM-503-listado-documental-permisos-acciones/24-Resultados-E2E-Reales.md) acreditan 55 comprobaciones backend de listado/descriptores, con datos y commits identificados. No certifican React ni ejecución de opciones. El modo Workflow `GESTION_RESPUESTA` no equivale a un resolutor independiente de `GESTION_CORRESPONDENCIA`, cuya E2E no se acreditó en esa corrida. Los resultados históricos siguientes conservan su propia fecha y alcance.

## 1. Propósito y alcance

Este documento guía las pantallas que listan documentos relacionados con un radicado desde Radicación, Gestión de Respuesta o Bandeja Workflow. Describe el endpoint implementado, todas sus variables, ejemplos por contexto y el tratamiento de respuestas.

Código contrastado: controller operacional en `DocuArchi.Api`; servicios operacional y de contexto en `MiApp.Services`; repositories de contexto y listado en `MiApp.Repository`; contratos en `MiApp.DTOs`. Este cambio no implementa ni certifica React: define cómo integrarlo sin duplicar seguridad en el navegador.

## 2. Endpoint operacional

| Propiedad | Valor |
|---|---|
| Método | `POST` |
| Ruta | `/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query` |
| Autenticación | Bearer JWT obligatoria (`[Authorize]`) |
| Entrada | `ListaDocumentosRadicadosTreeQueryRequestDto` |
| Salida | `AppResponses<object>` |
| HTTP declarados | 200, 400, 401, 403, 404, 409, 422 y 500 |

El frontend no envía identidad, aliases ni permisos. El controller obtiene estos claims:

| Claim | Uso | Contexto |
|---|---|---|
| `usuarioid` | Identidad principal | Todos |
| `login` | Login autenticado | Todos |
| `defaulalias` | Alias documental | Todos |
| `IdUsuarioRadicador` | Propietario efectivo | RADICACION |
| `defaulaliaswf` | Alias Workflow | WORKFLOW |

Claims inválidos o faltantes producen 403. Un JWT ausente o inválido produce 401 desde el middleware.

## 3. Selección del contexto

| Pantalla | `ResolutionSource` | `SourceModule` | `WorkflowAccessMode` | Datos específicos |
|---|---|---|---|---|
| Radicación operacional | `RADICACION` | `RADICACION` | Omitir | `Radicado`; `Tipo` opcional |
| Gestión de Respuesta | `WORKFLOW` | `WORKFLOW` | `GESTION_RESPUESTA` | Radicado, ruta y tarea |
| Bandeja Workflow | `WORKFLOW` | `WORKFLOW` | `WORKFLOW_INBOX` | Radicado, ruta y tarea |
| Consulta Previa | No usa este endpoint | No aplica | No aplica | Conserva su endpoint de consulta |

`ResolutionSource` selecciona el resolver de autoridad. `SourceModule` declara el módulo público. `WorkflowAccessMode` selecciona la política dentro de Workflow.

- RADICACION resuelve por radicado y propietario autenticado.
- WORKFLOW resuelve la tarea canónica y valida asignación, actividad y estados.
- `SourceModule=PRODUCCION` solo se admite como compatibilidad transitoria para RADICACION y se normaliza a `RADICACION`. Código nuevo no debe enviarlo.

## 4. Contrato completo de entrada

| Campo JSON | Tipo | Obligatorio | Default | Validación y significado |
|---|---|---:|---|---|
| `radicado` | `string` | Sí | `""` | Se recorta; vacío produce 400. En WORKFLOW debe coincidir con la tarea o produce 409. |
| `resolutionSource` | `string` | Sí | `""` | `RADICACION` o `WORKFLOW`; otro valor produce 400. |
| `tipo` | `string \| null` | Condicional | `null` | Solo RADICACION. Si se informa: `entrante` o `saliente`, sin distinguir mayúsculas. En WORKFLOW se omite. |
| `idRutaWorkflow` | `number \| null` | WORKFLOW | `null` | Entero positivo. Se omite en RADICACION. |
| `idTareaWorkflow` | `number \| null` | WORKFLOW | `null` | Entero positivo. Se omite en RADICACION. |
| `workflowAccessMode` | `string \| null` | WORKFLOW recomendado | `null` | `GESTION_RESPUESTA` o `WORKFLOW_INBOX`. Omitido en WORKFLOW usa `GESTION_RESPUESTA`; informado en RADICACION produce 400. |
| `sourceModule` | `string` | Sí | `""` | `RADICACION` o `WORKFLOW` según la pantalla. No concede autorización. |
| `documentRelationScope` | `string` | No | `documentsOnly` | La fachada operacional solo admite `documentsOnly`; otro valor produce 422. |
| `nombreGabinete` | `string \| null` | No | `null` | Legacy no confiable. Si contradice el contexto canónico produce 409. Recomendado: omitir. |
| `campoRadicado` | `string \| null` | No | `null` | Legacy no confiable. Solo corresponde a `ENLASE`. Recomendado: omitir. |
| `page` | `number` | No | `1` | Entero mayor que cero. |
| `pageSize` | `number` | No | `25` | Mayor que cero; repository limita el valor efectivo a 5000. |
| `enablePagination` | `boolean \| null` | No | `null` | `null` equivale a `true`; `false` devuelve `Pagination=null`. |
| `sortField` | `string` | No | `ID` | `ID`, `DBT`, `PAG`, `TIPODOCUMENTO`, `ESTADO_FIRMA_DIGITAL` o `ENLASE`; otro vuelve a `ID`. |
| `sortDir` | `string` | No | `ASC` | Solo `DESC` selecciona descendente; cualquier otro queda `ASC`. |
| `structuredFilters` | `WorkflowStructuredFilterDto[]` | Sí estructuralmente | `[]` | Nunca `null`. Filtros no permitidos se ignoran. |
| `includeConfig` | `boolean` | No | `true` | `true`: tabla completa. `false`: filas y paginación solamente. |
| `enableColumnFilters` | `boolean \| null` | No | `null` | `null` equivale a `true`; configura columnas. |
| `viewMode` | `string` | No | `flatDocuments` | `flatDocuments` o `hierarchical`; otro produce 400. |
| `parentRowId` | `string \| null` | No | `null` | Navegación jerárquica; no concede acceso. |
| `parentNodeType` | `string \| null` | No | `null` | Navegación jerárquica. |
| `level` | `number` | No | `1` | Nivel de vista jerárquica. |
| `tableId` | `string` | No | `InboxListaDocumentosRadicado` | Identificador visual estable. |
| `columnMode` | `number` | No | `2` | Compatibilidad de tabla dinámica; no autoriza. |
| `estadoTramite` | `string` | No | `""` | Compatibilidad legacy; no participa en esta política. |
| `searchType` | `number` | No | `1` | Compatibilidad legacy. |
| `search` | `string` | No | `""` | No sustituye filtros estructurados. |
| `aplicaTrd` | `number` | No | `0` | Compatibilidad legacy; no concede capacidades. |

### 4.1 Filtros estructurados

```ts
type WorkflowStructuredFilterDto = {
  field: string;
  operator: string;
  value: unknown;
  valueFrom?: unknown;
  valueTo?: unknown;
};
```

Solo se aplican campos `ID`, `DBT`, `PAG`, `TIPODOCUMENTO`, `ESTADO_FIRMA_DIGITAL`, `ENLASE` y `RADICADO`, con operadores `=`, `eq` o `equals`. `valueFrom` y `valueTo` no se usan aquí. Un filtro no permitido se ignora. El backend siempre agrega el filtro canónico `ENLASE = radicado`.

```json
"structuredFilters": [
  { "field": "TIPODOCUMENTO", "operator": "equals", "value": "Radicado" }
]
```

## 5. Ejemplos por contexto

Los valores Workflow provienen de E2E live del 19 de septiembre de 2026. Son evidencia, no fixtures permanentes.

### 5.1 RADICACION

La propiedad se determina desde `IdUsuarioRadicador` del JWT; el body no puede sustituirla.

```json
{
  "radicado": "2600466700064",
  "resolutionSource": "RADICACION",
  "tipo": "entrante",
  "sourceModule": "RADICACION",
  "documentRelationScope": "documentsOnly",
  "page": 1,
  "pageSize": 25,
  "structuredFilters": [],
  "includeConfig": true,
  "viewMode": "flatDocuments"
}
```

No enviar ruta, tarea ni modo Workflow. Omitir gabinete y campo. Se observó HTTP 200 con documento real 10024, fuente pública `RADICACION` y capacidad calculada de forma fail-closed; corridas posteriores pueden quedar vacías porque la base de pruebas cambia.

### 5.2 GESTION_RESPUESTA

Exige estados comunes válidos, `EstadoModuloRadicado == 1`, misma actividad efectiva y asignación directa al usuario autenticado.

```json
{
  "radicado": "2500466700035",
  "resolutionSource": "WORKFLOW",
  "idRutaWorkflow": 9,
  "idTareaWorkflow": 933,
  "workflowAccessMode": "GESTION_RESPUESTA",
  "sourceModule": "WORKFLOW",
  "documentRelationScope": "documentsOnly",
  "page": 1,
  "pageSize": 25,
  "structuredFilters": [],
  "includeConfig": true,
  "viewMode": "flatDocuments"
}
```

Evidencia real: usuario Workflow 139, actividad 116, tarea 933, HTTP 200 y 10 documentos. El historial no concede ni revoca autoridad; se usa la asignación vigente. Una tarea ajena produjo 403.

### 5.3 WORKFLOW_INBOX

Exige estados comunes válidos, misma actividad efectiva, asignación directa y `TipoActividad == "ENLASE"` o `EstadoModuloRadicado == 0`.

```json
{
  "radicado": "2500466700009",
  "resolutionSource": "WORKFLOW",
  "idRutaWorkflow": 9,
  "idTareaWorkflow": 910,
  "workflowAccessMode": "WORKFLOW_INBOX",
  "sourceModule": "WORKFLOW",
  "documentRelationScope": "documentsOnly",
  "page": 1,
  "pageSize": 25,
  "structuredFilters": [],
  "includeConfig": true,
  "viewMode": "flatDocuments"
}
```

Evidencia real: tarea 910 produjo HTTP 200 y documento 15356. Se verificaron 403 para tarea grupal sin asignación, tarea ajena y actividad diferente. El endpoint no asigna tareas.

### 5.4 Consulta Previa

No se simula cambiando `sourceModule`. Debe continuar usando `/ListaDocumentosRadicados/query`. El endpoint operacional no implementa `ResolutionSource=CONSULTA`.

## 6. Contrato de salida

```ts
type AppResponses<T> = {
  success: boolean;
  message: string;
  data: T | null;
  meta: {
    Total: number;
    Page: number;
    PageSize: number;
    Status: string | null;
    RequestId: string | null;
    ResponseVersion: string | null;
    RetryAfterMs: number | null;
    Metadata: Record<string, unknown> | null;
  } | null;
  errors: AppError[];
};
```

Aunque C# declara `object[]`, los errores emitidos tienen forma `AppError`: `Type`, `Code`, `Message`, `UserMessage` y `Field`.

### 6.1 `includeConfig=true`: `DynamicUiTableDto`

| Variable | Tipo | Uso frontend |
|---|---|---|
| `TableId` | `string` | Identidad estable. |
| `Title` | `string` | Título visible. |
| `Columns` | `UiColumnDto[]` | Definición dinámica. |
| `Rows` | `UiRowDto[]` | Filas renderizables. |
| `ToolbarActions` | `UiActionDto[]` | Acciones globales. |
| `BulkActions` | `UiActionDto[]` | Acciones masivas. |
| `RowActions` | `UiActionDto[]` | Acciones directas. |
| `MenuActions` | `UiActionDto[]` | Catálogo, incluido `ver_documento`. |
| `CellActions` | `UiCellActionDto[]` | Acción de la columna `acciones`. |
| `UserClaims` | `string[]` | Información visual; no autoridad. |
| `Pagination` | objeto o `null` | Página, tamaño y total. |
| `Sorting` | objeto o `null` | Orden efectivo. |

Ejemplo reducido de respuesta real de Gestión de Respuesta:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "TableId": "InboxListaDocumentosRadicado",
    "Title": "Documentos relacionados",
    "Columns": [
      { "Key": "TIPODOCUMENTO", "Field": "TIPODOCUMENTO", "HeaderName": "Documento", "DataType": "text", "Visible": true },
      { "Key": "acciones", "Field": "acciones", "DataType": "action", "IsActionColumn": true }
    ],
    "Rows": [
      {
        "Id": "doc-9921",
        "RowId": "doc-9921",
        "Values": {
          "ID": 9921,
          "DBT": -2,
          "PAG": 1,
          "TIPODOCUMENTO": "Radicado",
          "ESTADO_FIRMA_DIGITAL": "0",
          "ENLASE": "2500466700035",
          "NOMBRE_GABINETE": "CORRESPO",
          "ID_ALMACEN": 9921,
          "SOURCE_MODULE": null
        },
        "Meta": {
          "NodeType": "documento",
          "ParentId": null,
          "HasChildren": false,
          "CanAddChild": false,
          "CanDelete": false,
          "DocumentId": 9921,
          "IdAlmacen": 9921,
          "NombreGabinete": "CORRESPO",
          "SourceModule": null
        }
      }
    ],
    "Pagination": null,
    "Sorting": { "SortField": "ID", "SortDir": "ASC" }
  },
  "meta": {
    "Total": 10,
    "Page": 1,
    "PageSize": 25,
    "Status": "success",
    "RequestId": "0HNOMGSLOLQNQ:00000002",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

La respuesta real incluye todas las propiedades de columna y acciones `ver_documento`/`documento_menu`.

### 6.2 Variables de fila

| Campo | Tipo | Semántica |
|---|---|---|
| `Id` / `RowId` | `string` | Aliases, formato `doc-{ID}`. Usar como key visual. |
| `Values` / `Cells` | objeto | Aliases del mismo contenido; elegir uno, no fusionarlos. |
| `ID` | `number` | Identificador documental. |
| `DBT` | `number` | Código heredado; no inferir permisos. |
| `PAG` | `number` | Páginas informadas. |
| `TIPODOCUMENTO` | `string` | Etiqueta; si falta, backend usa `DOC {ID}`. |
| `ESTADO_FIRMA_DIGITAL` | `string` | Estado heredado; no convertir implícitamente a boolean. |
| `ENLASE` | `string \| null` | Relación con el radicado; conserva grafía legacy. |
| `NOMBRE_GABINETE` | `string` | Gabinete canónico. |
| `ID_ALMACEN` | `number` | Identificador para operaciones documentales. |
| `SOURCE_MODULE` | `string \| null` | Fuente pública cuando corresponde; no autoriza por sí sola. |
| `Meta.CanDelete` | `boolean` | Mostrar eliminar solo si es exactamente `true`. |
| `Meta.SourceModule` | `string \| null` | Fuente pública para DELETE especializado. |
| `Meta.NombreGabinete` | `string` | Contexto canónico. |
| `Meta.DocumentId` / `IdAlmacen` | `number` | Identificador canónico. |

En Radicación, si `CanDelete=true`, enviar `sourceModule=RADICACION` al DELETE especializado. El backend traduce internamente a la política `PRODUCCION` y revalida. El frontend nunca envía la política efectiva.

### 6.3 `includeConfig=false`: `DynamicUiRowsOnlyDto`

```json
{
  "TableId": "InboxListaDocumentosRadicado",
  "Rows": [],
  "Pagination": { "Page": 1, "PageSize": 25, "Total": 0 }
}
```

No buscar `data.Config`: esa envoltura no existe.

### 6.4 Resultado vacío

HTTP 200 con `message="Sin resultados"`, `Rows=[]` y `errors=[]` es éxito. Debe renderizarse como estado vacío, no error.

## 7. Errores y reacción UI

| HTTP | Código | Significado | Acción frontend |
|---:|---|---|---|
| 400 | `GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST` | Request o combinación inválida. | Corregir; no reintentar automáticamente. |
| 401 | Middleware | Sesión inválida. | Ejecutar flujo de autenticación. |
| 403 | `GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN` | Sin autoridad. | Mensaje genérico; no revelar existencia. |
| 404 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_NOT_FOUND` | Contexto inexistente. | Mostrar no encontrado. |
| 409 | `GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT` | Contexto aportado contradice el canónico. | Invalidar caché y recargar. |
| 422 | `GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED` | Alcance no soportado. | Corregir configuración. |
| 500 | `GD_OPERATIONAL_DOCUMENT_LIST_UNEXPECTED` | Error inesperado. | Mensaje genérico y conservar `RequestId`. |

Ejemplo real 403:

```json
{
  "success": false,
  "message": "No tiene acceso al contexto documental solicitado.",
  "data": null,
  "meta": { "Status": "rejected", "RequestId": "0HNOMH69EBAGM:00000006", "ResponseVersion": "1.0" },
  "errors": [{
    "Type": "Security",
    "Code": "GD_OPERATIONAL_DOCUMENT_LIST_FORBIDDEN",
    "UserMessage": "No tiene acceso al contexto documental solicitado.",
    "Field": "context"
  }]
}
```

Ejemplo real 409:

```json
{
  "success": false,
  "message": "El contexto documental es ambiguo o inconsistente.",
  "data": null,
  "meta": { "Status": "rejected", "RequestId": "0HNOMH69EBAGM:00000007", "ResponseVersion": "1.0" },
  "errors": [{
    "Type": "Conflict",
    "Code": "GD_OPERATIONAL_DOCUMENT_CONTEXT_CONFLICT",
    "UserMessage": "El contexto documental es ambiguo o inconsistente.",
    "Field": "context"
  }]
}
```

## 8. Flujo recomendado del cliente

1. Obtener el contexto visible de la pantalla.
2. Construir exactamente uno de los tres requests operacionales.
3. Cancelar la solicitud previa al cambiar radicado, ruta, tarea o modo, o descartar respuestas obsoletas.
4. Tratar 200 vacío como `empty`.
5. Renderizar columnas y acciones desde `data` con `includeConfig=true`.
6. Mostrar eliminar únicamente con `row.Meta?.CanDelete === true`.
7. Conservar `meta.RequestId` para soporte sin registrar JWT, aliases ni contenido documental.

```ts
const response = await api.post<AppResponses<DynamicUiTableDto>>(
  "/api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query",
  request,
  { signal }
);

if (!response.data.success) {
  throw new OperationalListError(
    response.data.errors?.[0]?.Code,
    response.data.meta?.RequestId,
    response.data.errors?.[0]?.UserMessage ?? response.data.message
  );
}

const rows = (response.data.data.Rows ?? []).map(row => ({
  ...row,
  canDelete: row.Meta?.CanDelete === true
}));
```

## 9. Checklist frontend

- Endpoint completo y JWT configurados.
- RADICACION y WORKFLOW producen bodies mutuamente exclusivos.
- Los modos Workflow se eligen por pantalla, no por heurística.
- No se envían usuario, alias, actividad ni permisos.
- `PRODUCCION` no se usa en código nuevo.
- Gabinete y campo se omiten salvo compatibilidad controlada.
- `structuredFilters` siempre es un arreglo.
- 200 con `Rows=[]` es vacío válido.
- `Values`/`Cells` e `Id`/`RowId` se tratan como aliases.
- DELETE queda fail-closed con `Meta.CanDelete === true`.
- 409 invalida el contexto cacheado.
- Se preserva `RequestId` sin exponer datos sensibles.
- Hay pruebas de 200 con datos, 200 vacío, 400, 401, 403, 404, 409, 422, 500 y respuesta tardía descartada.

## 10. Límites conocidos

- Refleja backend compilado y evidencia E2E disponible; no certifica una implementación React.
- Los datos E2E son mutables y no deben codificarse como constantes.
- El escenario historial propio sobre tarea actualmente ajena fue omitido por decisión explícita del solicitante el 2026-09-20 al no existir contexto/fixture live. Permanece `blocked/not-run`, no se declara PASS y no altera el contrato frontend.
- La prueba documental valida estructura, no todos los comportamientos en ejecución.

# Documento Tecnico Frontend

## 1. Objetivo Frontend

Documentar la integracion de una consola operativa interna para administrar la indexacion del contexto historico de respuestas. La UI debe permitir a operadores tecnicos ejecutar backfill, reindexacion puntual, reconciliacion, consulta de estado y reintento de fallidos sin leer codigo backend.

Esta API no pertenece a la experiencia normal de redaccion de respuestas, no debe exponerse como tool del agente redactor y no debe ser invocada desde flujos automaticos de asistencia IA.

## 2. Alcance Funcional Para UI

Incluye:

- Panel tecnico de estado de indexacion.
- Formulario de backfill por rango de respuestas, tipo de tramite y tamano de lote.
- Accion de reindexacion por `idRespuestaRadicado`.
- Formulario de reconciliacion por ventana temporal o rango de IDs.
- Accion de reintento de eventos fallidos recuperables.
- Manejo de `dryRun`, `force`, `reason`, `operationId`, `requestId`, checkpoints, advertencias y errores sanitizados.

No incluye:

- Pantalla de redaccion de respuestas.
- Consulta de contexto historico para IA.
- Edicion manual del read model.
- Visualizacion de contenido documental, bytes, rutas fisicas o URLs temporales.
- Ejecucion sin operador tecnico autenticado.
- Herramienta disponible para tool-calling del agente.

## 3. Seguridad Y Permisos

| Elemento | Valor |
|---|---|
| Autenticacion | Bearer token |
| Proteccion controller | `[Authorize]` |
| Claim obligatorio | `defaulalias` |
| Claim obligatorio | `usuarioid` entero mayor que cero |
| Permiso estado | `perm=gcor.ctxhist.index.estado` |
| Permiso reindexacion | `perm=gcor.ctxhist.index.reindexar` |
| Permiso operativo | `perm=gcor.ctxhist.index.operar` |
| Claims evaluados para permiso | Solo `perm` (`DocuArchiClaimTypes.permisos`) |
| Header opcional | `X-Request-Id` |
| Content-Type | `application/json` en POST |
| Feature flag | No definido en esta entrega |

Reglas para frontend:

- Enviar token Bearer por el mecanismo estandar de la aplicacion.
- No enviar `defaulalias` ni `usuarioid` en el body; backend los toma de claims.
- Ocultar acciones mutables si el usuario no tiene `perm=gcor.ctxhist.index.operar`.
- Permitir `GET estado` con `perm=gcor.ctxhist.index.estado` o `perm=gcor.ctxhist.index.operar`.
- Permitir `POST reindexar` con `perm=gcor.ctxhist.index.reindexar` o `perm=gcor.ctxhist.index.operar`.
- No usar `ctx-hist-index-admin`, `permission`, `permissions`, `role`, `rol`, `admin` ni `gd.manager.configuracion` como autorizacion final.
- Despues de activar columnas en `remit_dest_interno_perfil_produccion`, exigir login nuevo para que el JWT contenga los nuevos claims `perm`.
- Mostrar `requestId` solo en detalle tecnico o soporte.
- No loguear headers completos, tokens, cookies, SQL, paths, connection strings ni contenido documental.
- No persistir en local storage/session storage respuestas completas de operaciones administrativas.

## 4. Tabla De Flujo Frontend

| Paso | Accion UI | Endpoint | Entrada | Salida | Alimenta A | Estado UI |
|---|---|---|---|---|---|---|
| 1 | Abrir consola tecnica | `GET .../estado` | Bearer + claims | Estado operativo | Panel inicial | Loading inicial |
| 2 | Preparar backfill | Validacion local | Rango, `batchSize`, `tramiteDocumento`, `dryRun`, `force`, `reason` | Request normalizado | Paso 3 | Formulario editable |
| 3 | Ejecutar backfill | `POST .../backfill` | `RespuestaHistoricalBackfillRequestDto` | Operacion con checkpoint | Tabla de operaciones | Loading por accion |
| 4 | Reindexar respuesta | `POST .../reindexar` | `idRespuestaRadicado`, opciones | Operacion puntual | Historial y estado | Confirmacion previa |
| 5 | Simular reconciliacion | `POST .../reconciliar` | Ventana o rango con `dryRun=true` | Conteos sin persistir | Revision operador | Loading por accion |
| 6 | Ejecutar reconciliacion | `POST .../reconciliar` | Ventana o rango con `dryRun=false` | Operacion efectiva | Checkpoint y tabla | Confirmacion previa |
| 7 | Reintentar fallidos | `POST .../reintentar-fallidos` | `maxRegistros`, `errorCode`, `force`, `reason` | Conteos reprocesados | Fallidos y estado | Loading por accion |
| 8 | Refrescar estado | `GET .../estado` | Bearer + claims | Checkpoint, fallidos, recientes | Panel final | Success, partial o error |

## 5. Contratos Por Endpoint

Base path:

```text
api/GestionCorrespondencia/respuestas/contexto-historico/indexacion
```

### Backfill

| Propiedad | Detalle |
|---|---|
| Metodo | `POST` |
| Ruta | `api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/backfill` |
| Controller | `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs` |
| Accion | `Backfill` |
| Request DTO | `RespuestaHistoricalBackfillRequestDto` |
| Response DTO | `AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>` |
| Auth | Bearer + claims + permiso tecnico |
| HTTP success | `200` |
| HTTP error | `400`, `403`, `500` |

Body:

```json
{
  "desdeIdRespuestaRadicado": 1000,
  "hastaIdRespuestaRadicado": 1500,
  "batchSize": 500,
  "tramiteDocumento": "ACCION_TUTELA",
  "force": false,
  "dryRun": true,
  "reason": null
}
```

### Reindexar

| Propiedad | Detalle |
|---|---|
| Metodo | `POST` |
| Ruta | `api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reindexar` |
| Controller | `RespuestaHistoricalContextIndexacionController.cs` |
| Accion | `Reindexar` |
| Request DTO | `RespuestaHistoricalReindexRequestDto` |
| Response DTO | `AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>` |
| Auth | Bearer + claims + permiso tecnico |
| HTTP success | `200` |
| HTTP error | `400`, `403`, `500` |

Body:

```json
{
  "idRespuestaRadicado": 12345,
  "force": false,
  "includeDocuments": true,
  "includeAttachments": true,
  "reason": null
}
```

### Reconciliar

| Propiedad | Detalle |
|---|---|
| Metodo | `POST` |
| Ruta | `api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reconciliar` |
| Controller | `RespuestaHistoricalContextIndexacionController.cs` |
| Accion | `Reconciliar` |
| Request DTO | `RespuestaHistoricalReconcileRequestDto` |
| Response DTO | `AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>` |
| Auth | Bearer + claims + permiso tecnico |
| HTTP success | `200` |
| HTTP error | `400`, `403`, `500` |

Body por ventana temporal:

```json
{
  "desde": "2026-06-01T00:00:00Z",
  "hasta": "2026-06-24T23:59:59Z",
  "desdeIdRespuestaRadicado": null,
  "hastaIdRespuestaRadicado": null,
  "maxRegistros": 1000,
  "dryRun": true,
  "force": false,
  "reason": null
}
```

Body por rango de IDs:

```json
{
  "desdeIdRespuestaRadicado": 1000,
  "hastaIdRespuestaRadicado": 2000,
  "maxRegistros": 1000,
  "dryRun": false,
  "force": true,
  "reason": "Reconciliacion operativa aprobada por soporte."
}
```

### Estado

| Propiedad | Detalle |
|---|---|
| Metodo | `GET` |
| Ruta | `api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado` |
| Controller | `RespuestaHistoricalContextIndexacionController.cs` |
| Accion | `Estado` |
| Request DTO | No aplica |
| Response DTO | `AppResponses<RespuestaHistoricalIndexacionStatusResponseDto>` |
| Auth | Bearer + claims + permiso tecnico |
| HTTP success | `200` |
| HTTP error | `400`, `403`, `500` |

### Reintentar Fallidos

| Propiedad | Detalle |
|---|---|
| Metodo | `POST` |
| Ruta | `api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/reintentar-fallidos` |
| Controller | `RespuestaHistoricalContextIndexacionController.cs` |
| Accion | `ReintentarFallidos` |
| Request DTO | `RespuestaHistoricalRetryFailedRequestDto` |
| Response DTO | `AppResponses<RespuestaHistoricalIndexacionOperationResponseDto>` |
| Auth | Bearer + claims + permiso tecnico |
| HTTP success | `200` |
| HTTP error | `400`, `403`, `500` |

Body:

```json
{
  "maxRegistros": 100,
  "errorCode": "CTX_HIST_SOURCE_NOT_FOUND",
  "force": false,
  "reason": null
}
```

## 6. Tabla General De Campos

### Request

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| `desdeIdRespuestaRadicado` | `long?` | No | Filtro operador | Si se envia debe ser mayor que cero | Backfill y reconciliacion | Campo numerico |
| `hastaIdRespuestaRadicado` | `long?` | No | Filtro operador | Debe ser mayor o igual al inicio cuando aplique | Backfill y reconciliacion | Campo numerico |
| `batchSize` | `int` | Si en backfill | Formulario | `1..1000`; default backend `500` | Backfill | Stepper limitado |
| `tramiteDocumento` | `string?` | No | Filtro funcional | Clasificador, no identificador unico | Backfill | Selector/autocomplete |
| `idRespuestaRadicado` | `long` | Si en reindexar | Operador o enlace tecnico | Mayor que cero | Reindexacion | Campo obligatorio |
| `includeDocuments` | `bool` | No | Toggle tecnico | Default `true`; informativo para evento | Reindexacion | Toggle avanzado |
| `includeAttachments` | `bool` | No | Toggle tecnico | Default `true`; informativo para evento | Reindexacion | Toggle avanzado |
| `desde` | `datetime?` ISO 8601 | Condicional | Filtro operador | Reconciliacion requiere fecha o rango de IDs | Reconciliacion | Date-time picker |
| `hasta` | `datetime?` ISO 8601 | Condicional | Filtro operador | Debe cerrar ventana temporal | Reconciliacion | Date-time picker |
| `maxRegistros` | `int` | Si en reconciliar/reintentar | Formulario | Reconciliar `1..10000`; reintentar `1..500` | Reconciliacion y retry | Stepper limitado |
| `errorCode` | `string?` | No | Filtro operador | Filtra fallidos por codigo | Retry fallidos | Select desde estado |
| `dryRun` | `bool` | No | Toggle operador | Default `true` en reconciliacion; si es `true` no debe persistir | Backfill/reconciliar | Toggle destacado |
| `force` | `bool` | No | Toggle operador | Si es `true`, `reason` es obligatorio | Mutaciones | Requiere confirmacion |
| `reason` | `string?` | Condicional | Operador | Obligatorio con `force=true` | Auditoria | Textarea obligatorio |

### Response De Operacion

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| `success` | `bool` | Si | `AppResponses` | Exito tecnico/funcional | Control principal | Si `false`, usar `errors[]` |
| `message` | `string` | Si | Backend | Mensaje resumido; puede incluir `Code` y `RequestId` | Debug | No mostrar crudo a usuario final |
| `data.requestId` | `string` | Si | Header o trace backend | Trazabilidad | Soporte | Mostrar en detalle |
| `data.operationId` | `string` | Si | Backend | Generado por service | Historial | Mostrar/copiar |
| `data.status` | `string` | Si | Backend | `accepted`, `completed`, `failed`, `rejected` | Badge | Color semantico |
| `data.mode` | `string` | Si | Backend | `backfill`, `reindex`, `reconciliation`, `retry_failed` | Tabla operaciones | Columna modo |
| `data.dryRun` | `bool` | Si | Backend | Refleja ejecucion | Confirmacion | Badge simulacion |
| `data.force` | `bool` | Si | Backend | Refleja ejecucion forzada | Auditoria | Badge riesgo |
| `data.processed` | `int` | Si | Backend | Conteo procesado | KPI | Mostrar numero |
| `data.skipped` | `int` | Si | Backend | Conteo omitido | KPI | Mostrar numero |
| `data.failed` | `int` | Si | Backend | Conteo fallido | KPI | Si >0, estado partial/failed |
| `data.stale` | `int` | Si | Backend | Conteo stale/reconciliado | KPI | Mostrar en reconciliacion |
| `data.checkpoint.previous` | `string?` | No | Backend | Checkpoint anterior | Trazabilidad | Mostrar bajo detalle |
| `data.checkpoint.current` | `string?` | No | Backend | Checkpoint final | Trazabilidad | Conservar para soporte |
| `data.warnings` | `array<string>` | Si | Backend | Advertencias no bloqueantes | Alertas | Mostrar colapsable |
| `data.errors` | `array<string>` | Si | Backend | Codigos sanitizados | Error tecnico | Mostrar en detalle |
| `meta.status` | `string?` | No | Backend | Estado funcional | Control visual | Complementa HTTP |
| `meta.requestId` | `string?` | No | Backend | Trazabilidad | Soporte | Debe coincidir con request |
| `errors[]` | `array` | Si | Backend | `AppError` funcional | Manejo errores | Preferir `userMessage` |

### Response De Estado

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| `data.requestId` | `string` | Si | Backend | Trazabilidad | Soporte | Mostrar en detalle |
| `data.ultimoCheckpoint.current` | `string?` | No | Checkpoint repository | Ultimo punto conocido | Panel estado | Mostrar valor actual |
| `data.modoActual` | `string` | Si | Operaciones recientes | `by_id`, `by_updated_at`, `reconciliation` | Badge | Estado operativo |
| `data.capacidad` | `string` | Si | Service | `insert_only` o `reconciliation` | Panel | Explicar alcance |
| `data.operacionesRecientes` | `int` | Si | Repository | Conteo ultimas operaciones | KPI | Mostrar numero |
| `data.pendientes` | `int` | Si | Repository | Operaciones accepted/running | KPI | Si >0, mostrar en progreso |
| `data.fallidos` | `int` | Si | Repository/eventos | Conteo fallidos | KPI | Si >0, habilitar retry |
| `data.stale` | `int` | Si | Repository | Conteo stale | KPI | Warning |
| `data.lagIndexacion` | `string?` | No | Checkpoint | Fecha ISO o null | Panel | Mostrar como ultima actualizacion |
| `data.duracionPromedioMsPorLote` | `long` | Si | Operaciones recientes | Milisegundos | Performance | Mostrar formato humano |
| `data.recentOperations[]` | `array` | Si | Repository | Maximo 20 | Tabla | Historial |
| `data.recentSanitizedErrors[]` | `array<string>` | Si | Eventos fallidos | Codigos sanitizados | Select retry | No mostrar detalles sensibles |

## 7. Relacion Entre Pasos

| Dato | Producido En | Debe Conservarse | Consumido En | Riesgo Si Falta |
|---|---|---|---|---|
| `requestId` | Header o backend | Si | Soporte, logs, errores | No hay trazabilidad |
| `operationId` | Operaciones mutables | Si | Tabla de historial y soporte | No se puede identificar ejecucion |
| `checkpoint.current` | Backfill/reconciliacion/status | Si | Comparacion despues de refrescar | Operador no sabe avance real |
| `recentSanitizedErrors[]` | Estado | Si | Filtro de retry | Operador reintenta sin foco |
| Filtros de formulario | UI | Si durante errores | Reintentos manuales | Se pierden datos del operador |
| `force` y `reason` | UI | Si para auditoria visual | Confirmacion | Ejecucion forzada sin explicacion |

## 8. Valores Que Frontend Debe Conservar

- `requestId` de cada llamada.
- `operationId` de cada operacion mutable.
- `status`, `mode`, `dryRun`, `force`, `processed`, `skipped`, `failed`, `stale`.
- `checkpoint.previous` y `checkpoint.current`.
- `warnings[]` y `errors[]` sanitizados.
- `meta.status` y `errors[0].code`.
- Filtros digitados por el operador mientras una operacion falle o este cargando.
- `recentSanitizedErrors[]` para poblar filtros de reintento.

## 9. Reglas De Validacion Y Negocio

- `force=true` requiere `reason` no vacio.
- `batchSize` debe estar entre `1` y `1000`.
- `idRespuestaRadicado` debe ser mayor que cero.
- `maxRegistros` de reconciliacion debe estar entre `1` y `10000`.
- `maxRegistros` de reintento debe estar entre `1` y `500`.
- Reconciliacion requiere al menos una ventana temporal (`desde`/`hasta`) o un rango de IDs.
- `dryRun=true` debe presentarse como simulacion y no como ejecucion efectiva.
- Antes de ejecutar `dryRun=false`, UI debe pedir confirmacion explicita.
- Antes de ejecutar `force=true`, UI debe pedir confirmacion y exigir `reason`.
- `estado` es solo lectura y debe poder refrescarse sin modificar formularios.
- El frontend no debe enviar ni inferir `defaulalias`, `usuarioid`, `operationId`, checkpoints mutados, nombres de tablas, SQL, paths, URLs, tokens ni texto documental.

## 10. Estados De UI Recomendados

| Estado UI | Cuando aplica | Recomendacion |
|---|---|---|
| Loading inicial | Al abrir la consola y cargar `estado` | Skeleton compacto y acciones mutables deshabilitadas |
| Loading por accion | Durante POST mutable | Deshabilitar solo la accion ejecutada y conservar formularios |
| Success | `success=true` y `failed=0` | Mostrar resumen, `operationId` y refrescar estado |
| Partial | `success=true` con `failed>0`, `warnings` o `stale>0` | Mostrar advertencias y habilitar revision/retry |
| Empty | `estado` sin operaciones recientes ni fallidos | Mostrar estado operativo vacio, no error |
| Validation | HTTP 400 o `errors[].field` presente | Resaltar campo y mostrar `userMessage` |
| Forbidden | HTTP 403 o `CTX_HIST_INDEX_FORBIDDEN` | Ocultar acciones mutables y explicar permiso tecnico |
| Technical error | HTTP 500, timeout o payload invalido | Mostrar mensaje generico + `requestId` si existe |
| Retry available | `fallidos>0` o errores sanitizados | Habilitar formulario de reintento |
| Confirmacion requerida | `dryRun=false` o `force=true` | Modal de confirmacion con resumen de impacto |

## 11. Manejo De Errores

| Codigo HTTP | Codigo Funcional | Escenario | Mensaje UI Sugerido | Accion UI |
|---|---|---|---|---|
| 400 | `CTX_HIST_INDEX_INVALID_CLAIM` | `usuarioid` invalido o claim faltante | No fue posible validar la sesion para operar contexto historico. | Solicitar nueva sesion o soporte |
| 400 | `CTX_HIST_INDEX_INVALID_REQUEST` | Body invalido, rango faltante, limite fuera de rango o `force` sin `reason` | Revise los campos de la operacion. | Resaltar campo indicado |
| 403 | `CTX_HIST_INDEX_FORBIDDEN` | Usuario sin permiso tecnico | No tiene permisos para operar la indexacion del contexto historico. | Ocultar acciones mutables |
| 400 | `CTX_HIST_RETRY_FAILED_QUERY` | No se pudieron consultar fallidos recuperables | No fue posible consultar registros fallidos para reintento. | Permitir refrescar estado |
| 400/500 | `CTX_HIST_INDEX_FAILED` | Backfill o reconciliacion fallo | No fue posible ejecutar la operacion administrativa. | Mostrar `requestId` y permitir reintento manual |
| 500 | `CTX_HIST_BACKFILL_FAILED` | Falla interna del backfill | No fue posible indexar el lote solicitado. | Reportar `operationId`/`requestId` |
| 500 | `CTX_HIST_INCREMENTAL_FAILED` | Falla interna de reconciliacion | No fue posible reconciliar la ventana seleccionada. | Reportar `operationId`/`requestId` |
| 0/timeout | Sin payload | Timeout o red | No fue posible contactar el servicio. | Permitir reintento conservando formulario |

Reglas:

- Preferir `errors[0].userMessage` para texto visible.
- Mostrar `message`, `errors[].message` y `data.errors[]` solo en detalle tecnico.
- No mostrar SQL, paths, stack traces ni mensajes con tokens aunque lleguen por error.
- Si HTTP es `200` pero `data.failed > 0`, mostrar estado parcial.
- Si HTTP es `403`, no reintentar automaticamente.

## 12. Ejemplos End To End

### Backfill Dry Run Exitoso

Request:

```json
{
  "desdeIdRespuestaRadicado": 1000,
  "hastaIdRespuestaRadicado": 1010,
  "batchSize": 10,
  "tramiteDocumento": "ACCION_TUTELA",
  "force": false,
  "dryRun": true,
  "reason": null
}
```

Response esperado:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "ctx-293-backfill",
    "operationId": "ctx-hist-index-backfill-20260624120000-abcd",
    "status": "completed",
    "mode": "backfill",
    "dryRun": true,
    "force": false,
    "processed": 10,
    "skipped": 0,
    "failed": 0,
    "stale": 0,
    "checkpoint": {
      "previous": "1000",
      "current": "1010"
    },
    "warnings": [],
    "errors": []
  },
  "meta": {
    "status": "success",
    "requestId": "ctx-293-backfill"
  },
  "errors": []
}
```

### Estado Exitoso

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "ctx-293-status",
    "ultimoCheckpoint": {
      "previous": null,
      "current": "1010"
    },
    "modoActual": "by_id",
    "capacidad": "insert_only",
    "operacionesRecientes": 3,
    "pendientes": 0,
    "fallidos": 1,
    "stale": 0,
    "lagIndexacion": "2026-06-24T12:00:00.0000000Z",
    "duracionPromedioMsPorLote": 125,
    "recentOperations": [
      {
        "operationId": "ctx-hist-index-backfill-20260624120000-abcd",
        "mode": "backfill",
        "status": "completed",
        "dryRun": true,
        "force": false,
        "processed": 10,
        "failed": 0,
        "startedAt": "2026-06-24T12:00:00Z",
        "finishedAt": "2026-06-24T12:00:01Z"
      }
    ],
    "recentSanitizedErrors": ["CTX_HIST_SOURCE_NOT_FOUND"]
  },
  "meta": {
    "status": "success",
    "requestId": "ctx-293-status"
  },
  "errors": []
}
```

### Error Por Force Sin Reason

```json
{
  "success": false,
  "message": "Reason requerido cuando force=true. Code=CTX_HIST_INDEX_INVALID_REQUEST. RequestId=ctx-293-invalid",
  "data": {
    "requestId": "ctx-293-invalid",
    "operationId": "",
    "status": "rejected",
    "mode": "validation",
    "dryRun": false,
    "force": false,
    "processed": 0,
    "skipped": 0,
    "failed": 0,
    "stale": 0,
    "checkpoint": {
      "previous": null,
      "current": null
    },
    "warnings": [],
    "errors": ["CTX_HIST_INDEX_INVALID_REQUEST"]
  },
  "meta": {
    "status": "failed",
    "requestId": "ctx-293-invalid"
  },
  "errors": [
    {
      "type": "Indexacion",
      "code": "CTX_HIST_INDEX_INVALID_REQUEST",
      "field": "reason",
      "message": "Reason requerido cuando force=true",
      "userMessage": "No fue posible ejecutar la operacion administrativa de contexto historico."
    }
  ]
}
```

### Error Sin Permiso Tecnico

```json
{
  "success": false,
  "message": "Permiso tecnico requerido",
  "data": null,
  "meta": {
    "status": "forbidden",
    "requestId": "ctx-293-forbidden"
  },
  "errors": [
    {
      "type": "Authorization",
      "code": "CTX_HIST_INDEX_FORBIDDEN",
      "field": "permission",
      "message": "Permiso tecnico requerido",
      "userMessage": "No tiene permisos para operar la indexacion del contexto historico."
    }
  ]
}
```

### Evidencia E2E Real

El flujo E2E real se valida desde el agente oficial del repo:

```powershell
node D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\test\scrum293ContextHistoryIndexacion.e2e.test.js
```

Cobertura del E2E:

- Backfill.
- Reindexacion.
- Reconciliacion `dryRun`.
- Reconciliacion efectiva.
- Estado.
- Reintento de fallidos.
- HTTP 403 sin permiso tecnico.
- Validacion de no exposicion de datos sensibles en payloads.

Resultado registrado: PASS.

## 13. Tipos/Helpers Frontend

```ts
export type IndexacionMode = "backfill" | "reindex" | "reconciliation" | "retry_failed" | string;
export type IndexacionStatus = "accepted" | "completed" | "failed" | "rejected" | string;

export interface AppResponse<T> {
  success: boolean;
  message: string;
  data: T;
  meta?: {
    status?: string;
    requestId?: string;
  };
  errors?: AppError[];
}

export interface AppError {
  type?: string;
  code?: string;
  field?: string;
  message?: string;
  userMessage?: string;
}

export interface BackfillRequest {
  desdeIdRespuestaRadicado?: number | null;
  hastaIdRespuestaRadicado?: number | null;
  batchSize: number;
  tramiteDocumento?: string | null;
  force: boolean;
  dryRun: boolean;
  reason?: string | null;
}

export interface ReindexRequest {
  idRespuestaRadicado: number;
  force: boolean;
  includeDocuments: boolean;
  includeAttachments: boolean;
  reason?: string | null;
}

export interface ReconcileRequest {
  desde?: string | null;
  hasta?: string | null;
  desdeIdRespuestaRadicado?: number | null;
  hastaIdRespuestaRadicado?: number | null;
  maxRegistros: number;
  dryRun: boolean;
  force: boolean;
  reason?: string | null;
}

export interface RetryFailedRequest {
  maxRegistros: number;
  errorCode?: string | null;
  force: boolean;
  reason?: string | null;
}

export interface IndexacionOperationResponse {
  requestId: string;
  operationId: string;
  status: IndexacionStatus;
  mode: IndexacionMode;
  dryRun: boolean;
  force: boolean;
  processed: number;
  skipped: number;
  failed: number;
  stale: number;
  checkpoint: {
    previous?: string | null;
    current?: string | null;
  };
  warnings: string[];
  errors: string[];
}

export interface IndexacionStatusResponse {
  requestId: string;
  ultimoCheckpoint: {
    previous?: string | null;
    current?: string | null;
  };
  modoActual: string;
  capacidad: string;
  operacionesRecientes: number;
  pendientes: number;
  fallidos: number;
  stale: number;
  lagIndexacion?: string | null;
  duracionPromedioMsPorLote: number;
  recentOperations: IndexacionOperationSummary[];
  recentSanitizedErrors: string[];
}

export interface IndexacionOperationSummary {
  operationId: string;
  mode: string;
  status: string;
  dryRun: boolean;
  force: boolean;
  processed: number;
  failed: number;
  startedAt?: string | null;
  finishedAt?: string | null;
}
```

Helper HTTP sugerido:

```ts
const baseUrl = "/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion";

async function requestJson<T>(
  path: string,
  token: string,
  options: { method?: "GET" | "POST"; body?: unknown; requestId?: string } = {}
): Promise<AppResponse<T>> {
  const response = await fetch(`${baseUrl}${path}`, {
    method: options.method ?? "GET",
    headers: {
      ...(options.body ? { "Content-Type": "application/json" } : {}),
      Authorization: `Bearer ${token}`,
      ...(options.requestId ? { "X-Request-Id": options.requestId } : {})
    },
    body: options.body ? JSON.stringify(options.body) : undefined
  });

  const payload = (await response.json()) as AppResponse<T>;
  if (!response.ok || !payload.success) {
    throw {
      status: response.status,
      requestId: payload.meta?.requestId,
      code: payload.errors?.[0]?.code,
      field: payload.errors?.[0]?.field,
      userMessage:
        payload.errors?.[0]?.userMessage ??
        "No fue posible ejecutar la operacion administrativa de contexto historico.",
      payload
    };
  }

  return payload;
}

export const contextoHistoricoIndexacionApi = {
  estado: (token: string, requestId?: string) =>
    requestJson<IndexacionStatusResponse>("/estado", token, { requestId }),
  backfill: (token: string, body: BackfillRequest, requestId?: string) =>
    requestJson<IndexacionOperationResponse>("/backfill", token, { method: "POST", body, requestId }),
  reindexar: (token: string, body: ReindexRequest, requestId?: string) =>
    requestJson<IndexacionOperationResponse>("/reindexar", token, { method: "POST", body, requestId }),
  reconciliar: (token: string, body: ReconcileRequest, requestId?: string) =>
    requestJson<IndexacionOperationResponse>("/reconciliar", token, { method: "POST", body, requestId }),
  reintentarFallidos: (token: string, body: RetryFailedRequest, requestId?: string) =>
    requestJson<IndexacionOperationResponse>("/reintentar-fallidos", token, { method: "POST", body, requestId })
};
```

## 14. Checklist De Integracion Y Debug

- Verificar Bearer token vigente.
- Verificar claims `defaulalias` y `usuarioid`.
- Verificar permiso tecnico antes de mostrar acciones mutables.
- Cargar `GET estado` al abrir la consola.
- Validar rangos y limites antes de llamar POST.
- Exigir `reason` cuando `force=true`.
- Pedir confirmacion cuando `dryRun=false`.
- Conservar formulario si la API retorna error.
- Mapear `errors[0].field` al campo visual cuando exista.
- Mostrar `operationId` y `requestId` en detalle tecnico.
- Refrescar `estado` despues de cada operacion mutable exitosa.
- No persistir payloads completos de operaciones.
- No mostrar `message` crudo a usuarios no tecnicos.
- No crear enlaces ni descargas desde datos de indexacion.
- No invocar estas rutas desde la experiencia de redaccion ni desde tool-calling del agente.

## 15. Compatibilidad Y Restricciones

- API nueva; no introduce breaking change sobre pantallas existentes.
- Respuestas usan `AppResponses<T>`.
- Los errores funcionales se entregan en `errors[]`.
- `meta.status` complementa el HTTP status y debe usarse para estado funcional.
- `estado` es lectura; los demas endpoints son operaciones administrativas.
- `dryRun` debe ser el modo recomendado para simulacion previa.
- `force` queda reservado para operadores tecnicos y exige `reason`.
- No hay paginacion en esta entrega; `maxRegistros` y `batchSize` son limites operativos, no paginacion UI.
- `includeDocuments` e `includeAttachments` se registran como metadata de reindexacion; no habilitan descarga ni visualizacion documental.
- La UI debe asumir que los detalles de errores estan sanitizados, pero igual debe aplicar politica de no logging sensible.

## Ubicacion Backend Relacionada

| Repo | Archivo | Uso Para Frontend |
|---|---|---|
| `DocuArchi.Api` | `Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs` | Rutas, auth, claims, permisos y HTTP status |
| `DocuArchi.Api` | `Infrastructure/DependencyInjection/RespuestaHistoricalContextServiceCollectionExtensions.cs` | Registro DI de servicios operativos |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion/RespuestaHistoricalIndexacionDtos.cs` | Contratos request/response |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion/IRespuestaHistoricalContextIndexacionAdminService.cs` | Interfaz del caso de uso administrativo |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Indexacion/RespuestaHistoricalContextIndexacionAdminService.cs` | Validaciones, reglas, mapeo de respuestas |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Backfill/RespuestaHistoricalBackfillService.cs` | Ejecucion de backfill/reindexacion |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Incremental/RespuestaHistoricalIncrementalService.cs` | Ejecucion de reconciliacion |
| `MiApp.Repository` | `Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextPersistenceRepository.cs` | Consultas de estado, fallidos, operaciones y checkpoints |
| `DocuArchiCore` | `Tools/e2e-agent/test/scrum293ContextHistoryIndexacion.e2e.test.js` | E2E real de flujo administrativo |

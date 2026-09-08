# Documento Tecnico Frontend

## Objetivo Frontend

Integrar la consulta de contexto historico de respuestas para alimentar asistencia IA, tool-calling o paneles de apoyo al usuario. El frontend debe tratar la respuesta como contexto institucional de referencia, no como fuente unica de verdad del caso actual.

Este documento permite implementar el consumo sin leer codigo backend.

## Alcance Funcional Para UI

Incluye:

- Consulta de contexto historico preparado por filtros de respuesta, radicado, tarea workflow o tipo de tramite.
- Visualizacion o entrega interna de respuestas historicas relacionadas.
- Visualizacion o entrega interna de documentos historicos preparados, sin bytes ni rutas fisicas.
- Manejo de estados `ready`, `partial`, `empty`, `stale` y `failed`.
- Manejo de advertencias sobre clasificacion, limites, datos faltantes y uso responsable del historico.

No incluye:

- Carga o descarga de archivos.
- Visor documental.
- Solicitud de URLs temporales.
- Indexacion, reindexacion o backfill.
- Edicion de contexto historico.
- Escritura sobre tablas fuente.
- Uso del historico como evidencia definitiva del caso actual.

## Seguridad Y Permisos

| Elemento | Valor |
|---|---|
| Autenticacion | Bearer token |
| Endpoint protegido | Si, `[Authorize]` |
| Claim requerido | `defaulalias` |
| Claim requerido | `usuarioid` |
| Header opcional | `X-Request-Id` |
| Content-Type | `application/json` |
| Feature flag | No definido en esta entrega |
| Datos sensibles | No persistir tokens, paths, SQL, connection strings ni contenido documental completo |

Reglas para frontend:

- Enviar token Bearer usando el mecanismo estandar de autenticacion de la aplicacion.
- No enviar `defaulalias` ni `usuarioid` en el body; backend los toma de claims.
- Si existe un request id funcional en el cliente, enviarlo en `X-Request-Id`.
- Si no se envia `X-Request-Id`, backend usa `HttpContext.TraceIdentifier`.
- No loguear token, headers completos, texto documental sensible ni errores tecnicos completos.

## Tabla De Flujo Frontend

| Paso | Accion UI | Endpoint/Funcion | Entrada | Salida | Alimenta A | Estado UI |
|---|---|---|---|---|---|---|
| 1 | Usuario abre asistencia IA o panel de contexto | Resolver filtros locales | `radicado`, `idTareaWf`, `idRespuestaRadicado` o `tramiteDocumento` | Request normalizado | Paso 2 | Loading inicial |
| 2 | Frontend consulta contexto historico | `POST api/GestionCorrespondencia/respuestas/contexto-historico` | Body JSON + Bearer token | `AppResponses<RespuestaHistoricalContextResponseDto>` | Paso 3 | Loading por accion |
| 3 | Frontend interpreta `success`, `meta.status` y `data.contextStatus` | Mapeo local de estado | Response API | Estado visual y datos disponibles | Paso 4 | Ready, partial, empty, stale o failed |
| 4 | Frontend muestra o entrega contexto a IA | Render/agent context builder | `respuestas`, `documentos`, `warnings`, `datosFaltantes`, `limits` | Contexto historico preparado | Usuario o tool-calling | Success o warning |

## Contrato Por Endpoint

### Consultar Contexto Historico

| Propiedad | Detalle |
|---|---|
| Metodo | `POST` |
| Ruta | `api/GestionCorrespondencia/respuestas/contexto-historico` |
| Controller | `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs` |
| Accion | `GetContext` |
| Request DTO | `RespuestaHistoricalContextRequestDto` |
| Response DTO | `AppResponses<RespuestaHistoricalContextResponseDto>` |
| Auth | Bearer token |
| Claims | `defaulalias`, `usuarioid` |
| Header opcional | `X-Request-Id` |
| Content-Type | `application/json` |

### Path Params

No aplica.

### Query Params

No aplica.

### Body

```json
{
  "tramiteDocumento": "ACCION_TUTELA",
  "radicado": "2026-001",
  "idTareaWf": 123,
  "idRespuestaRadicado": 456,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false,
  "modo": "contexto"
}
```

### Reglas De Request

- Debe enviarse al menos uno de estos filtros:
  - `tramiteDocumento`
  - `radicado`
  - `idTareaWf`
  - `idRespuestaRadicado`
- `maxRespuestas`, si se envia, debe ser mayor que cero.
- `maxDocumentos`, si se envia, debe ser mayor que cero.
- `incluirUrlsTemporales` debe omitirse o enviarse en `false`.
- `modo` puede omitirse; backend usa `contexto` por defecto.
- `tramiteDocumento` es clasificador por tipo de tramite, no identificador unico del caso.

### Limites Aplicados Por Backend

| Caso | Max respuestas default | Max documentos default | Tope respuestas | Tope documentos |
|---|---:|---:|---:|---:|
| Filtros especificos | 10 | 20 | 25 | 50 |
| Solo `tramiteDocumento` | 10 | 20 | 5 | 10 |

Si frontend solicita valores mayores, backend aplica los topes y los informa en `data.limits`.

## Tabla General De Campos

### Request

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| `tramiteDocumento` | `string` | Condicional | Tipo de tramite del modulo actual | Clasificador, no ID unico | Filtrar historicos similares | Mostrar warning si es el unico filtro |
| `radicado` | `string` | Condicional | Caso actual o formulario | Identificador funcional del radicado | Filtrar contexto especifico | Preferirlo sobre solo tipo de tramite |
| `idTareaWf` | `long` | Condicional | Workflow actual | Debe ser mayor que cero si se envia | Filtrar por tarea | Enviar cuando el flujo tenga tarea activa |
| `idRespuestaRadicado` | `long` | Condicional | Respuesta actual | Debe ser mayor que cero si se envia | Filtrar por respuesta | Mejor filtro cuando existe respuesta concreta |
| `maxRespuestas` | `int` | No | Configuracion UI | Mayor que cero; backend aplica tope | Limitar resultados | No exponer valores superiores al tope como garantia |
| `maxDocumentos` | `int` | No | Configuracion UI | Mayor que cero; backend aplica tope | Limitar documentos | No usarlo como paginacion |
| `incluirResumen` | `bool` | No | Preferencia UI | Default `true` | Incluir resumen preparado | Mantener `true` para asistencia IA |
| `incluirFragmentos` | `bool` | No | Preferencia UI | Default `true` | Incluir fragmentos preparados | Desactivar si la UI solo muestra resumen |
| `incluirUrlsTemporales` | `bool` | No | Compatibilidad conceptual | Debe ser `false` u omitirse | No devuelve URLs | No habilitar toggle UI |
| `modo` | `string` | No | Cliente | Default `contexto` | Reservado para modo de consulta | No crear selector hasta que haya mas modos |

### Response Principal

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| `success` | `bool` | Si | `AppResponses` | Indica exito tecnico/funcional | Decidir flujo principal | Si `false`, usar matriz de errores |
| `message` | `string` | Si | Backend | Mensaje tecnico resumido | Debug controlado | No mostrar literal si contiene detalle tecnico |
| `data.requestId` | `string` | Si | Header o trace backend | Trazabilidad | Soporte/debug | Mostrar o copiar bajo opcion tecnica |
| `data.contextStatus` | `string` | Si | Service | `ready`, `partial`, `empty`, `stale`, `failed` | Estado visual | Mapear a badges/alerts |
| `data.clasificacion` | `object` | Si | Read model | Senales de clasificacion | Warning IA/UI | Mostrar advertencia si hay mala clasificacion |
| `data.respuestas` | `array` | Si | Read model | Puede venir vacio | Contexto de respuestas | Renderizar listado o alimentar IA |
| `data.documentos` | `array` | Si | Read model documental | No trae bytes, paths ni URLs | Contexto documental preparado | Mostrar solo metadata/resumen/fragmentos |
| `data.datosFaltantes` | `array<string>` | Si | Service | Explica faltantes | Estado empty/failed | Mostrar mensaje accionable |
| `data.warnings` | `array<string>` | Si | Service | Advertencias de uso y seguridad | Alertas no bloqueantes | Mostrar como warnings colapsables |
| `data.limits` | `object` | Si | Service | Solicitado vs aplicado | Debug/transparencia | Mostrar si hay truncamiento |
| `data.sourceCoverage` | `object` | Si | Service | Cobertura de fuentes | Calidad del contexto | Mostrar resumen de cobertura |
| `meta.status` | `string` | Si | Backend | Estado resumido | Control de flujo | Puede diferir de HTTP |
| `meta.requestId` | `string` | Si | Backend | Trazabilidad | Soporte/debug | Igual a `data.requestId` |
| `errors` | `array` | Si | Backend | Lista de errores funcionales | Manejo de error | Usar `errors[0].userMessage` |

### `data.respuestas[]`

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| `sourceId` | `string` | Si | Backend | Formato `respuesta:{id}` | Trazabilidad local | Usar como key UI |
| `idRespuestaRadicado` | `long` | Si | Read model | ID respuesta historica | Enlaces internos si existen | No asumir acceso directo al documento |
| `tramiteDocumento` | `string?` | No | Read model | Tipo de tramite | Agrupar/filtrar | Mostrar como etiqueta |
| `radicado` | `string?` | No | Read model | Radicado historico | Referencia visual | Mostrar si existe |
| `idTareaWf` | `long?` | No | Read model | Tarea historica | Trazabilidad | Ocultar si no existe |
| `fechaRespuesta` | `datetime?` | No | Read model | Fecha historica | Orden/visualizacion | Formatear localmente |
| `destinatario` | `string?` | No | Read model | Metadata historica | Contexto | Mostrar si aporta valor |
| `areaResponsable` | `string?` | No | Read model | Metadata historica | Contexto | Mostrar como area |
| `usuarioResponsable` | `string?` | No | Read model | Metadata historica | Contexto | Evitar destacar como responsable actual |
| `contextStatus` | `string` | Si | Read model | Estado por item | Badges | Usar color semantico |
| `qualityScore` | `decimal?` | No | Read model | Calidad preparada | Confianza | Mostrar como indicador si UI lo soporta |
| `completenessScore` | `decimal?` | No | Read model | Completitud | Confianza | Mostrar como indicador si UI lo soporta |
| `freshnessScore` | `decimal?` | No | Read model | Frescura | Confianza | Mostrar como indicador si UI lo soporta |
| `summaryText` | `string?` | No | Read model | Resumen preparado | IA/UI | No tratarlo como texto oficial completo |

### `data.documentos[]`

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| `sourceId` | `string` | Si | Backend | Formato `documento:{id}` | Key UI | No usar como URL |
| `stableSourceId` | `string` | Si | Read model | Identificador estable | Trazabilidad | Mostrar solo si es util |
| `fragmentId` | `string?` | No | Backend | Reservado | Fragmentos | Puede venir null |
| `idRespuestaRadicado` | `long` | Si | Read model | Relacion con respuesta | Agrupar documentos | Agrupar bajo respuesta |
| `sourceType` | `string` | Si | Read model | Tipo de fuente | Etiqueta | Mostrar como tipo |
| `idDocumento` | `long?` | No | Read model | ID documental | Trazabilidad | No construir URL con este valor |
| `gabinete` | `string?` | No | Read model | Gabinete logico | Metadata | No exponer como ruta fisica |
| `extractionStatus` | `string` | Si | Read model | `ready`, `pending`, `pending_ocr`, `unsupported`, etc. | Estado documental | Si no es ready, mostrar warning |
| `summaryText` | `string?` | No | Read model | Resumen preparado | IA/UI | Mostrar truncado si es largo |
| `fragmentos` | `array<string>` | Si | Read model | Solo si `incluirFragmentos=true` | IA/UI | No mostrar como contenido oficial completo |
| `pageCount` | `int?` | No | Read model | Paginas estimadas | Metadata | Mostrar si existe |
| `fragmentCount` | `int?` | No | Read model | Conteo fragmentos | Metadata | Mostrar si existe |

## Relacion Entre Pasos

| Dato | Producido En | Debe Conservarse | Consumido En | Riesgo Si Falta |
|---|---|---|---|---|
| `requestId` | Backend o header `X-Request-Id` | Si | Logs, soporte, mensajes de error | No se puede trazar una falla |
| `contextStatus` | `data.contextStatus` | Si | Estado UI y decision de uso IA | UI puede presentar contexto incompleto como listo |
| `warnings` | Service | Si | Alertas UI y prompt de IA | Se pierde advertencia de uso responsable |
| `limits.truncated` | Service | Si | Indicador de resultados truncados | Usuario cree que ve todo el historico |
| `sourceCoverage` | Service | Si | Resumen de cobertura | No se explica si faltan documentos |
| `sourceId` | Items de respuesta/documento | Si | Keys UI y trazabilidad | Duplicados o render inestable |

## Valores Que Frontend Debe Conservar

- `requestId` para soporte y trazabilidad.
- `data.contextStatus` para estado visual.
- `meta.status` para diagnostico funcional.
- `errors[].code` y `errors[].userMessage` para manejo de errores.
- `warnings[]` para mostrar advertencias no bloqueantes.
- `limits` para explicar topes aplicados.
- `sourceCoverage` para explicar cobertura de fuentes.
- `sourceId` de respuestas y documentos para render estable.

## Campos Que Frontend No Debe Enviar O No Debe Inferir

- No enviar `defaulalias` ni `usuarioid` en el body.
- No enviar paths fisicos.
- No enviar URLs temporales.
- No inferir una URL de documento desde `idDocumento`, `gabinete`, `sourceId` o `stableSourceId`.
- No tratar `summaryText` o `fragmentos` como documento oficial completo.
- No asumir que `tramiteDocumento` identifica un caso unico.
- No persistir texto historico sensible en local storage/session storage.

## Ejemplo Response Success

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "ctx-287-001",
    "contextStatus": "ready",
    "clasificacion": {
      "posibleMalaClasificacion": false,
      "classificationConfidence": "high",
      "candidateTramites": ["ACCION_TUTELA"]
    },
    "respuestas": [
      {
        "sourceId": "respuesta:456",
        "idRespuestaRadicado": 456,
        "tramiteDocumento": "ACCION_TUTELA",
        "radicado": "2026-001",
        "idTareaWf": 123,
        "fechaRespuesta": "2026-06-01T15:30:00Z",
        "destinatario": "Juzgado Primero",
        "areaResponsable": "Juridica",
        "usuarioResponsable": "usuario.demo",
        "contextStatus": "ready",
        "qualityScore": 0.92,
        "completenessScore": 0.88,
        "freshnessScore": 0.95,
        "summaryText": "Resumen historico preparado para asistencia IA."
      }
    ],
    "documentos": [
      {
        "sourceId": "documento:9001",
        "stableSourceId": "doc-hist-9001",
        "fragmentId": null,
        "idRespuestaRadicado": 456,
        "sourceType": "respuesta_anexo",
        "idDocumento": 789,
        "gabinete": "RESPUESTAS",
        "extractionStatus": "ready",
        "summaryText": "Resumen documental preparado.",
        "fragmentos": ["Fragmento preparado 1", "Fragmento preparado 2"],
        "pageCount": 4,
        "fragmentCount": 2
      }
    ],
    "datosFaltantes": [],
    "warnings": [
      "No se devuelven URLs temporales, bytes ni paths fisicos como evidencia para IA.",
      "El historico es referencia institucional y no prueba los hechos del caso actual."
    ],
    "limits": {
      "maxRespuestasSolicitado": 10,
      "maxRespuestasAplicado": 10,
      "maxDocumentosSolicitado": 20,
      "maxDocumentosAplicado": 20,
      "truncated": false
    },
    "sourceCoverage": {
      "respuestasEncontradas": 1,
      "documentosEncontrados": 1,
      "documentosPendientes": 0,
      "documentosFallidos": 0,
      "usaSoloReadModel": true
    }
  },
  "meta": {
    "status": "ready",
    "requestId": "ctx-287-001"
  },
  "errors": []
}
```

## Ejemplo Response Empty

```json
{
  "success": true,
  "message": "Sin resultados",
  "data": {
    "requestId": "ctx-287-empty",
    "contextStatus": "empty",
    "clasificacion": {
      "posibleMalaClasificacion": false,
      "classificationConfidence": null,
      "candidateTramites": []
    },
    "respuestas": [],
    "documentos": [],
    "datosFaltantes": [
      "No hay contexto historico preparado para los filtros enviados."
    ],
    "warnings": [],
    "limits": {
      "maxRespuestasSolicitado": 10,
      "maxRespuestasAplicado": 10,
      "maxDocumentosSolicitado": 20,
      "maxDocumentosAplicado": 20,
      "truncated": false
    },
    "sourceCoverage": {
      "respuestasEncontradas": 0,
      "documentosEncontrados": 0,
      "documentosPendientes": 0,
      "documentosFallidos": 0,
      "usaSoloReadModel": true
    }
  },
  "meta": {
    "status": "empty",
    "requestId": "ctx-287-empty"
  },
  "errors": []
}
```

## Ejemplo Response Error

```json
{
  "success": false,
  "message": "Debe enviar al menos un filtro. Code=CTX_HIST_FILTER_REQUIRED. RequestId=ctx-287-error",
  "data": {
    "requestId": "ctx-287-error",
    "contextStatus": "failed",
    "clasificacion": {
      "posibleMalaClasificacion": false,
      "classificationConfidence": null,
      "candidateTramites": []
    },
    "respuestas": [],
    "documentos": [],
    "datosFaltantes": [
      "Ingrese radicado, tarea, respuesta o tramite."
    ],
    "warnings": [],
    "limits": {
      "maxRespuestasSolicitado": 0,
      "maxRespuestasAplicado": 0,
      "maxDocumentosSolicitado": 0,
      "maxDocumentosAplicado": 0,
      "truncated": false
    },
    "sourceCoverage": {
      "respuestasEncontradas": 0,
      "documentosEncontrados": 0,
      "documentosPendientes": 0,
      "documentosFallidos": 0,
      "usaSoloReadModel": true
    }
  },
  "meta": {
    "status": "invalid",
    "requestId": "ctx-287-error"
  },
  "errors": [
    {
      "type": "Validation",
      "code": "CTX_HIST_FILTER_REQUIRED",
      "field": "contextoHistorico",
      "message": "Debe enviar al menos un filtro",
      "userMessage": "Ingrese radicado, tarea, respuesta o tramite."
    }
  ]
}
```

## Estados De UI Recomendados

| Estado backend | Condicion | UI recomendada | Accion disponible |
|---|---|---|---|
| `ready` | Hay contexto util y documentos listos | Mostrar contexto disponible | Usar en asistencia IA |
| `partial` | Hay contexto, pero documentos pendientes/no soportados | Mostrar contexto con advertencia | Permitir uso con warning |
| `empty` | No hay historico para filtros | Estado vacio accionable | Permitir continuar sin contexto |
| `stale` | Read model indica atraso | Mostrar advertencia de desactualizacion | Permitir reintento o continuar con warning |
| `failed` | Error funcional/tecnico | Mostrar error con `requestId` | Reintentar o reportar |

Estados transversales:

| Estado UI | Cuando aplica | Recomendacion |
|---|---|---|
| Loading inicial | Al abrir el panel si se consulta automaticamente | Skeleton o spinner compacto |
| Loading por accion | Al refrescar contexto | Deshabilitar boton de refrescar |
| Validacion cliente | Antes de llamar API sin filtros | Mostrar que se requiere al menos un filtro |
| Sin permisos | HTTP 401/403 o error de claims | Mensaje de sesion/permisos |
| Datos vacios | `success=true` y `contextStatus=empty` | No mostrar como error |
| Truncado | `limits.truncated=true` | Indicar que hay mas historico que el limite aplicado |
| Reintento | Error recuperable o timeout | Permitir reintentar conservando filtros |

## Manejo De Errores

| Codigo HTTP | Codigo Funcional | Escenario | Mensaje UI Sugerido | Accion UI |
|---|---|---|---|---|
| 400 | `CTX_HIST_INVALID_REQUEST` | Body nulo o invalido | Revise los datos enviados. | No reintentar automaticamente |
| 400 | `CTX_HIST_DEFAULT_ALIAS_REQUIRED` | Falta claim `defaulalias` | No fue posible identificar la empresa de trabajo. | Solicitar nueva sesion o soporte |
| 400 | `CTX_HIST_FILTER_REQUIRED` | No se envio ningun filtro | Ingrese radicado, tarea, respuesta o tramite. | Pedir filtro antes de consultar |
| 400 | `CTX_HIST_INVALID_LIMIT` | Limite menor o igual a cero | Revise los limites de respuestas y documentos. | Corregir configuracion local |
| 400 | `CTX_HIST_INVALID_CLAIM` | `usuarioid` invalido | No fue posible validar la sesion para consultar contexto historico. | Solicitar nueva sesion |
| 500 | `CTX_HIST_REPOSITORY_FAILED` | Error consultando read model | No fue posible consultar el contexto historico. | Permitir reintento y mostrar requestId |
| 500 | `CTX_HIST_UNEXPECTED` | Error inesperado | No fue posible consultar el contexto historico. | Permitir reintento y reportar requestId |

Reglas:

- Preferir `errors[0].userMessage` para mensajes al usuario.
- Mostrar `requestId` en modo detalle, soporte o debug.
- No mostrar `message` completo si contiene detalle tecnico.
- Si HTTP es 200 pero `contextStatus=empty`, no tratar como error.
- Si HTTP es 200 pero `contextStatus=partial` o `stale`, mostrar warning.

## Tipos Frontend Sugeridos

```ts
export type ContextStatus = "ready" | "partial" | "empty" | "stale" | "failed";

export interface RespuestaHistoricalContextRequest {
  tramiteDocumento?: string;
  radicado?: string;
  idTareaWf?: number;
  idRespuestaRadicado?: number;
  maxRespuestas?: number;
  maxDocumentos?: number;
  incluirResumen?: boolean;
  incluirFragmentos?: boolean;
  incluirUrlsTemporales?: false;
  modo?: "contexto" | string;
}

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

export interface RespuestaHistoricalContextResponse {
  requestId: string;
  contextStatus: ContextStatus;
  clasificacion: RespuestaHistoricalClassification;
  respuestas: RespuestaHistoricalContextItem[];
  documentos: RespuestaHistoricalDocumentContext[];
  datosFaltantes: string[];
  warnings: string[];
  limits: RespuestaHistoricalContextLimits;
  sourceCoverage: RespuestaHistoricalSourceCoverage;
}

export interface RespuestaHistoricalClassification {
  posibleMalaClasificacion: boolean;
  classificationConfidence?: string | null;
  candidateTramites: string[];
}

export interface RespuestaHistoricalContextItem {
  sourceId: string;
  idRespuestaRadicado: number;
  tramiteDocumento?: string | null;
  radicado?: string | null;
  idTareaWf?: number | null;
  fechaRespuesta?: string | null;
  destinatario?: string | null;
  areaResponsable?: string | null;
  usuarioResponsable?: string | null;
  contextStatus: string;
  qualityScore?: number | null;
  completenessScore?: number | null;
  freshnessScore?: number | null;
  summaryText?: string | null;
}

export interface RespuestaHistoricalDocumentContext {
  sourceId: string;
  stableSourceId: string;
  fragmentId?: string | null;
  idRespuestaRadicado: number;
  sourceType: string;
  idDocumento?: number | null;
  gabinete?: string | null;
  extractionStatus: string;
  summaryText?: string | null;
  fragmentos: string[];
  pageCount?: number | null;
  fragmentCount?: number | null;
}

export interface RespuestaHistoricalContextLimits {
  maxRespuestasSolicitado: number;
  maxRespuestasAplicado: number;
  maxDocumentosSolicitado: number;
  maxDocumentosAplicado: number;
  truncated: boolean;
}

export interface RespuestaHistoricalSourceCoverage {
  respuestasEncontradas: number;
  documentosEncontrados: number;
  documentosPendientes: number;
  documentosFallidos: number;
  usaSoloReadModel: boolean;
}
```

## Helper HTTP Sugerido

```ts
export async function fetchRespuestaHistoricalContext(
  request: RespuestaHistoricalContextRequest,
  token: string,
  requestId?: string
): Promise<AppResponse<RespuestaHistoricalContextResponse>> {
  const response = await fetch("/api/GestionCorrespondencia/respuestas/contexto-historico", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${token}`,
      ...(requestId ? { "X-Request-Id": requestId } : {})
    },
    body: JSON.stringify({
      ...request,
      incluirUrlsTemporales: false
    })
  });

  const payload = (await response.json()) as AppResponse<RespuestaHistoricalContextResponse>;

  if (!response.ok || !payload.success) {
    throw {
      status: response.status,
      requestId: payload.meta?.requestId ?? payload.data?.requestId,
      code: payload.errors?.[0]?.code,
      userMessage: payload.errors?.[0]?.userMessage ?? "No fue posible consultar el contexto historico.",
      payload
    };
  }

  return payload;
}
```

## Mapeo Response A UI

| Response | Formulario | Tabla/Listado | Modal/Panel | Botones | Mensajes |
|---|---|---|---|---|---|
| `ready` | Filtros bloqueados durante carga | Mostrar respuestas/documentos | Panel de contexto disponible | Habilitar usar contexto | Mostrar warnings si existen |
| `partial` | Mantener filtros | Mostrar datos disponibles con badges | Alertar documentos pendientes | Habilitar con warning | Mostrar advertencia visible |
| `empty` | Permitir ajustar filtros | Tabla vacia | Estado vacio | Habilitar continuar sin contexto | Mensaje no bloqueante |
| `stale` | Permitir refrescar | Mostrar datos con badge stale | Alertar desactualizacion | Habilitar refrescar | Warning de atraso |
| `failed` | Mantener valores | No reemplazar datos previos sin confirmar | Mostrar error | Habilitar reintento | Mostrar userMessage + requestId |

## Ejemplos End To End

### Consulta Por Respuesta Concreta

Request:

```json
{
  "idRespuestaRadicado": 456,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false,
  "modo": "contexto"
}
```

Uso esperado:

- Mejor escenario cuando la UI tiene una respuesta concreta.
- La UI puede agrupar documentos por `idRespuestaRadicado`.
- Si `contextStatus=ready`, el contexto se puede entregar a IA con warnings incluidos.

### Consulta Por Radicado Y Tarea

Request:

```json
{
  "radicado": "2026-001",
  "idTareaWf": 123,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": false,
  "incluirUrlsTemporales": false
}
```

Uso esperado:

- Escenario recomendado para pantallas donde aun no existe `idRespuestaRadicado`.
- Si `incluirFragmentos=false`, la UI solo debe esperar `summaryText` y metadata.

### Consulta Solo Por Tipo De Tramite

Request:

```json
{
  "tramiteDocumento": "ACCION_TUTELA",
  "maxRespuestas": 25,
  "maxDocumentos": 50,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false
}
```

Uso esperado:

- Backend aplicara limites estrictos: maximo 5 respuestas y 10 documentos.
- UI debe mostrar warning porque `tramiteDocumento` no identifica un caso unico.
- Recomendado solo como fallback cuando no hay radicado, tarea ni respuesta concreta.

## Checklist De Integracion Y Debug

- Verificar que se envia Bearer token.
- Verificar que el usuario autenticado contiene claims `defaulalias` y `usuarioid`.
- Verificar que el request contiene al menos un filtro.
- Verificar que `maxRespuestas` y `maxDocumentos` son mayores que cero cuando se envian.
- Forzar `incluirUrlsTemporales=false`.
- Mapear `success=false` usando `errors[0].userMessage`.
- Mapear `contextStatus=empty` como estado vacio, no como error.
- Mostrar `warnings` cuando existan.
- Mostrar indicador cuando `limits.truncated=true`.
- Mostrar cobertura desde `sourceCoverage`.
- Conservar `requestId` para soporte.
- No construir enlaces de documentos desde `idDocumento`, `gabinete`, `sourceId` o `stableSourceId`.
- No persistir resumenes, fragmentos, tokens ni errores tecnicos en almacenamiento local.

## Compatibilidad Y Restricciones

- El endpoint es de solo lectura.
- La respuesta se entrega dentro de `AppResponses<T>`.
- Los errores funcionales se entregan en `errors[]`.
- `meta.status` debe usarse como estado funcional complementario al HTTP status.
- `incluirUrlsTemporales` se conserva en el contrato por compatibilidad conceptual, pero no habilita URLs.
- `fragmentos` puede venir vacio aunque `incluirFragmentos=true` si el read model no tiene fragmentos preparados.
- `summaryText` puede venir null si el read model no tiene resumen preparado.
- No hay paginacion en esta entrega; los limites son topes de consulta.
- No hay breaking change sobre pantallas existentes porque es un endpoint nuevo.

## Ubicacion Backend Relacionada

| Repo | Archivo | Uso Para Frontend |
|---|---|---|
| `DocuArchi.Api` | `Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs` | Ruta, auth, claims y HTTP status |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextRequestDto.cs` | Body de entrada |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs` | Estructura principal de respuesta |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextItemDto.cs` | Items de respuestas historicas |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalDocumentContextDto.cs` | Items documentales preparados |
| `MiApp.DTOs` | `DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalClassificationDto.cs` | Senales de clasificacion |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs` | Validaciones, limites y estados |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorCatalog.cs` | Codigos funcionales de error |
| `MiApp.Services` | `Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextErrorResponseFactory.cs` | Respuestas de error sanitizadas |


## Actualizacion SCRUM-295 - Impacto Frontend

SCRUM-295 no cambia el contrato HTTP de contexto historico ni las rutas consumidas por frontend. El cambio elimina wrappers internos de compatibilidad en backend y normaliza namespaces C# hacia las rutas `Core` finales.

| Elemento frontend | Impacto |
|---|---|
| Ruta `POST api/GestionCorrespondencia/respuestas/contexto-historico` | Sin cambio |
| Request JSON | Sin cambio |
| Response JSON | Sin cambio |
| Auth Bearer y claims | Sin cambio |
| Estados `ready`, `partial`, `empty`, `stale`, `failed` | Sin cambio |
| Manejo de warnings y limits | Sin cambio |
| Acciones UI/E2E | No requiere ajuste por SCRUM-295 |

### Evidencia Tecnica Para Frontend

| Repo | Cambio | Consecuencia para UI |
|---|---|---|
| `MiApp.DTOs` | Eliminado `DocumentoAdjuntoRespuestaRadicadoDto.Compatibility.cs` | No afecta JSON; el DTO final sigue en `GestionRespuesta.Core`. |
| `MiApp.Models` | Eliminado `CoreCompatibility.cs` | Sin impacto directo en UI. |
| `MiApp.Repository` | Eliminado `CoreCompatibility.cs` | Sin impacto directo en UI. |
| `MiApp.Services` | Eliminado `CoreCompatibility.cs` | Sin cambio de comportamiento esperado para endpoints. |
| `DocuArchi.Api` | Verificado consumo de services finales | Endpoints siguen resolviendo DI con namespaces finales. |

### Validacion Relevante Para Frontend

Se ejecuto `dotnet build` de `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs` y `MiApp.Models` con resultado PASS. Como no se modifican rutas ni contratos JSON, el frontend debe mantener el consumo documentado en las secciones anteriores.

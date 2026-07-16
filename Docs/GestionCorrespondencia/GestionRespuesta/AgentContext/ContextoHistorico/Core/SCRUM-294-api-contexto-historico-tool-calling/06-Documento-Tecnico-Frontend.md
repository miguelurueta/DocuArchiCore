# Documento Tecnico Frontend

## 1. Objetivo Frontend

Integrar la API de consulta de contexto historico de respuestas para que una interfaz, asistente o capa de tool-calling pueda solicitar antecedentes institucionales y mostrarlos con trazabilidad, limites y advertencias claras.

La API no genera borradores, no decide hechos del caso actual y no entrega archivos. Su salida sirve como referencia institucional/precedente operativo para apoyar una respuesta, no como prueba factual autonoma.

## 2. Alcance Funcional Para UI

La UI puede:

- Enviar filtros de busqueda historica.
- Mostrar estado del contexto: `ready`, `partial`, `empty`, `stale`.
- Mostrar advertencias de uso del historico.
- Mostrar respuestas historicas relacionadas.
- Mostrar documentos preparados y fragmentos si se solicitaron.
- Mostrar trazabilidad por `sourceId`, `stableSourceId` y `fragmentId`.
- Mostrar limites aplicados y cobertura de fuentes.

La UI no debe:

- Invocar APIs administrativas de indexacion para resolver una consulta normal.
- Esperar bytes, paths fisicos ni URLs temporales por defecto.
- Tratar `TRAMITE_DOCUMENTO` como identificador unico.
- Presentar el historico como prueba de los hechos del caso actual.
- Persistir fragmentos o contenido sensible en almacenamiento local sin politica aprobada.

## 3. Seguridad Y Permisos

| Aspecto | Regla |
|---|---|
| Autenticacion | Requiere token Bearer valido. |
| Claim empresa | Backend valida `defaulalias`. |
| Claim usuario | Backend valida `usuarioid` numerico y mayor a cero. |
| Header trazabilidad | Frontend puede enviar `X-Request-Id`; si no lo envia, backend usa `HttpContext.TraceIdentifier`. |
| Datos sensibles | Frontend no debe loguear payload completo si incluye fragmentos documentales. |
| URLs temporales | `IncluirUrlsTemporales` debe omitirse o enviarse `false` salvo caso aprobado. |

## 4. Tabla De Flujo Frontend

| Paso | UI/Cliente | Backend | Resultado Esperado | Manejo UI |
|---|---|---|---|---|
| 1 | Usuario selecciona filtros | N/A | Request con al menos un filtro | Habilitar boton consultar solo con filtro valido. |
| 2 | Cliente genera `X-Request-Id` | N/A | Id de correlacion local | Asociar logs UI a requestId. |
| 3 | Cliente llama endpoint | Valida claims y request | `AppResponses<T>` | Mostrar loading mientras responde. |
| 4 | Backend retorna `ready` | Consulta read model preparado | Contexto suficiente | Mostrar respuestas, documentos y fuentes. |
| 5 | Backend retorna `partial` | Detecta cobertura incompleta | Contexto usable con advertencias | Mostrar banner de contexto parcial. |
| 6 | Backend retorna `empty` | Sin resultados preparados | Listas vacias y datos faltantes | Mostrar estado vacio con filtros usados. |
| 7 | Backend retorna `stale` | Read model desactualizado | Contexto con riesgo temporal | Mostrar advertencia de desactualizacion. |
| 8 | Backend retorna error funcional | Factory de errores | `success=false` | Mostrar `errors[].UserMessage`. |

## 5. Contratos Por Endpoint

### Consulta Contexto Historico

| Campo | Valor |
|---|---|
| Metodo | `POST` |
| Ruta | `api/GestionCorrespondencia/respuestas/contexto-historico` |
| Content-Type | `application/json` |
| Auth | Bearer token |
| Header opcional | `X-Request-Id` |
| Request | `RespuestaHistoricalContextRequestDto` |
| Response | `AppResponses<RespuestaHistoricalContextResponseDto>` |

### Request JSON

```json
{
  "tramiteDocumento": "ACCION_TUTELA",
  "radicado": "2026-000001",
  "idTareaWf": 12345,
  "idRespuestaRadicado": 67890,
  "maxRespuestas": 10,
  "maxDocumentos": 20,
  "incluirResumen": true,
  "incluirFragmentos": true,
  "incluirUrlsTemporales": false,
  "modo": "contexto"
}
```

### Response JSON Conceptual

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "ctxhist-20260716-001",
    "contextStatus": "ready",
    "clasificacion": {
      "posibleMalaClasificacion": false,
      "classificationConfidence": "high",
      "candidateTramites": []
    },
    "fuentes": [
      {
        "sourceId": "respuesta:67890",
        "stableSourceId": "respuesta:67890",
        "fragmentId": null,
        "sourceType": "respuesta",
        "idRespuestaRadicado": 67890,
        "idDocumento": null,
        "usage": "reference",
        "truncated": false
      }
    ],
    "respuestas": [],
    "documentos": [],
    "datosFaltantes": [],
    "warnings": [
      "El contexto historico es referencia institucional/precedente operativo; no debe usarse como unica fuente para afirmaciones facticas del borrador."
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
      "documentosEncontrados": 0,
      "documentosPendientes": 0,
      "documentosFallidos": 0,
      "usaSoloReadModel": true,
      "truncated": false,
      "fragmentosOmitidos": false,
      "resumenOmitido": false,
      "afirmacionesSinSoporte": false
    }
  },
  "meta": {
    "Status": "ready",
    "RequestId": "ctxhist-20260716-001"
  },
  "errors": []
}
```

## 6. Tabla General De Campos

### Request

| Campo | Tipo TS | Obligatorio | Fuente UI | Regla | Uso |
|---|---|---|---|---|---|
| `tramiteDocumento` | `string \| null` | No | Selector/tipo tramite | Clasificador, no identificador unico | Buscar antecedentes por tipo. |
| `radicado` | `string \| null` | No | Campo texto | Enviar limpio y sin espacios extremos | Buscar por radicado. |
| `idTareaWf` | `number \| null` | No | Contexto workflow | Mayor a cero | Buscar por tarea. |
| `idRespuestaRadicado` | `number \| null` | No | Contexto respuesta | Mayor a cero | Buscar una respuesta historica especifica. |
| `maxRespuestas` | `number \| null` | No | Config UI | Backend aplica topes | Controlar volumen de respuestas. |
| `maxDocumentos` | `number \| null` | No | Config UI | Backend aplica topes | Controlar volumen documental. |
| `incluirResumen` | `boolean` | No | Toggle | Default `true` | Mostrar/omitir resumenes. |
| `incluirFragmentos` | `boolean` | No | Toggle | Default `true` | Mostrar/omitir fragmentos. |
| `incluirUrlsTemporales` | `boolean` | No | No visible por defecto | Default `false` | No solicitar URLs por defecto. |
| `modo` | `string \| null` | No | Interno | Default `contexto` | Reservado para modo de consulta. |

Regla minima: enviar al menos uno de `tramiteDocumento`, `radicado`, `idTareaWf` o `idRespuestaRadicado`.

### Response Principal

| Campo | Tipo TS | Regla UI |
|---|---|---|
| `requestId` | `string` | Mostrar en detalles/debug y usar en soporte. |
| `contextStatus` | `'ready' \| 'partial' \| 'empty' \| 'stale'` | Controla estado visual. |
| `clasificacion` | `RespuestaHistoricalClassification` | Mostrar advertencia si `posibleMalaClasificacion=true`. |
| `fuentes` | `RespuestaHistoricalSource[]` | Usar para citas y trazabilidad. |
| `respuestas` | `RespuestaHistoricalContextItem[]` | Mostrar antecedentes de respuesta. |
| `documentos` | `RespuestaHistoricalDocumentContext[]` | Mostrar documentos preparados. |
| `datosFaltantes` | `string[]` | Mostrar en estado empty/partial. |
| `warnings` | `string[]` | Mostrar como banners o notas persistentes. |
| `limits` | `RespuestaHistoricalContextLimits` | Mostrar si hubo truncamiento. |
| `sourceCoverage` | `RespuestaHistoricalSourceCoverage` | Mostrar cobertura y omisiones. |

### Fuentes

| Campo | Tipo TS | Regla UI |
|---|---|---|
| `sourceId` | `string` | Identificador visible para soporte/cita tecnica. |
| `stableSourceId` | `string` | Identificador estable entre consultas. |
| `fragmentId` | `string \| null` | Mostrar si se cita un fragmento. |
| `sourceType` | `string` | Etiquetar respuesta/documento/anexo. |
| `idRespuestaRadicado` | `number \| null` | Link interno si la UI tiene permiso. |
| `idDocumento` | `number \| null` | No usar para descargar bytes desde esta API. |
| `usage` | `string` | Actualmente `reference`. |
| `truncated` | `boolean` | Mostrar aviso de truncamiento. |

## 7. Relacion Entre Pasos

La UI debe conservar:

- `requestId` para soporte y trazabilidad.
- Filtros enviados para permitir reintentos.
- `sourceId`/`stableSourceId` de cada fuente citada.
- `fragmentId` cuando el usuario o agente use un fragmento.

La UI no debe conservar:

- Texto documental completo en almacenamiento permanente sin politica.
- Tokens o headers de autorizacion en logs.
- Payload completo de errores tecnicos.

## 8. Valores Que Frontend Debe Conservar

| Valor | Donde conservar | Motivo |
|---|---|---|
| `requestId` | Estado de la consulta y logs UI | Correlacion con backend. |
| Filtros enviados | Estado de pantalla | Reintento y auditoria visual. |
| `sourceId` | Modelo de cita | Referencia rapida. |
| `stableSourceId` | Modelo de cita | Trazabilidad estable. |
| `fragmentId` | Modelo de cita | Cita granular si hay fragmentos. |
| `contextStatus` | Estado UI | Mensajes y colores. |

## 9. Reglas De Validacion Y Negocio

| Regla | Validacion UI Recomendada | Validacion Backend |
|---|---|---|
| Al menos un filtro | Deshabilitar consulta sin filtros | Error `CTX_HIST_FILTER_REQUIRED`. |
| IDs positivos | No permitir cero/negativos | Error funcional. |
| `maxRespuestas` positivo | Minimo 1 si se muestra input | Error `CTX_HIST_INVALID_LIMIT`. |
| `maxDocumentos` positivo | Minimo 1 si se muestra input | Error `CTX_HIST_INVALID_LIMIT`. |
| Solo `tramiteDocumento` | Mostrar nota de clasificador | Backend aplica limites estrictos y warning. |
| URLs temporales | Mantener `false` | Backend no devuelve URLs por defecto. |

## 10. Estados De UI Recomendados

| Estado | Condicion | UI |
|---|---|---|
| Loading | Request pendiente | Spinner o skeleton en panel de contexto. |
| Ready | `contextStatus=ready` | Mostrar antecedentes y fuentes. |
| Partial | `contextStatus=partial` | Mostrar contenido con banner de cobertura incompleta. |
| Empty | `contextStatus=empty` | Mostrar estado vacio y sugerir ajustar filtros. |
| Stale | `contextStatus=stale` | Mostrar advertencia de posible desactualizacion. |
| Validation error | `success=false`, `meta.Status=invalid` | Mostrar `UserMessage` y enfocar filtro. |
| Infrastructure error | `success=false`, `meta.Status=error` | Mostrar mensaje general y requestId. |
| Truncated | `limits.truncated=true` o `sourceCoverage.truncated=true` | Mostrar aviso de resultados limitados. |

## 11. Manejo De Errores

| HTTP | Codigo Funcional | Escenario | Mensaje UI sugerido | Accion UI |
|---|---|---|---|---|
| 400 | `CTX_HIST_INVALID_REQUEST` | Body nulo o invalido | No fue posible interpretar la solicitud. | Revisar request y reintentar. |
| 400 | `CTX_HIST_DEFAULT_ALIAS_REQUIRED` | Falta alias de empresa | No fue posible identificar la empresa de trabajo. | Forzar nuevo login. |
| 400 | `CTX_HIST_INVALID_USER` | Usuario invalido | No fue posible validar la sesion. | Forzar nuevo login. |
| 400 | `CTX_HIST_FILTER_REQUIRED` | Sin filtros | Ingrese al menos un filtro. | Enfocar campo de filtro. |
| 400 | `CTX_HIST_INVALID_LIMIT` | Limites invalidos | Revise los limites de consulta. | Resetear limites a default. |
| 500 | `CTX_HIST_REPOSITORY_FAILED` | Falla read model | No fue posible consultar el contexto historico. | Mostrar requestId y permitir reintento. |
| 500 | `CTX_HIST_UNEXPECTED` | Error inesperado | No fue posible consultar el contexto historico. | Mostrar requestId y escalar soporte. |

La UI debe preferir `errors[0].UserMessage`. Si no existe, usar `message`. No mostrar `errors[].Message` en modales de usuario final si parece tecnico.

## 12. Ejemplos End To End

### Consulta Por Tarea Workflow

```ts
const response = await fetch('/api/GestionCorrespondencia/respuestas/contexto-historico', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`,
    'X-Request-Id': requestId
  },
  body: JSON.stringify({
    idTareaWf: 12345,
    maxRespuestas: 10,
    maxDocumentos: 20,
    incluirResumen: true,
    incluirFragmentos: true,
    incluirUrlsTemporales: false,
    modo: 'contexto'
  })
});
```

### Consulta Solo Por Tramite

```json
{
  "tramiteDocumento": "ACCION_TUTELA",
  "incluirResumen": true,
  "incluirFragmentos": false,
  "incluirUrlsTemporales": false
}
```

La UI debe mostrar la advertencia de que `TRAMITE_DOCUMENTO` es clasificador y que se aplicaron limites estrictos.

## 13. Tipos/Helpers Frontend

```ts
type ContextStatus = 'ready' | 'partial' | 'empty' | 'stale';

interface AppResponses<T> {
  success: boolean;
  message?: string;
  data: T;
  meta?: { Status?: string; RequestId?: string };
  errors?: AppError[];
}

interface AppError {
  Type?: string;
  Code?: string;
  Message?: string;
  UserMessage?: string;
  Field?: string;
}

interface RespuestaHistoricalContextRequest {
  tramiteDocumento?: string | null;
  radicado?: string | null;
  idTareaWf?: number | null;
  idRespuestaRadicado?: number | null;
  maxRespuestas?: number | null;
  maxDocumentos?: number | null;
  incluirResumen?: boolean;
  incluirFragmentos?: boolean;
  incluirUrlsTemporales?: boolean;
  modo?: string | null;
}

interface RespuestaHistoricalContextResponse {
  requestId: string;
  contextStatus: ContextStatus;
  clasificacion: {
    posibleMalaClasificacion: boolean;
    classificationConfidence?: string | null;
    candidateTramites: string[];
  };
  fuentes: RespuestaHistoricalSource[];
  respuestas: RespuestaHistoricalContextItem[];
  documentos: RespuestaHistoricalDocumentContext[];
  datosFaltantes: string[];
  warnings: string[];
  limits: RespuestaHistoricalContextLimits;
  sourceCoverage: RespuestaHistoricalSourceCoverage;
}

interface RespuestaHistoricalSource {
  sourceId: string;
  stableSourceId: string;
  fragmentId?: string | null;
  sourceType: string;
  idRespuestaRadicado?: number | null;
  idDocumento?: number | null;
  usage: string;
  truncated: boolean;
}

interface RespuestaHistoricalContextItem {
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

interface RespuestaHistoricalDocumentContext {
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

interface RespuestaHistoricalContextLimits {
  maxRespuestasSolicitado: number;
  maxRespuestasAplicado: number;
  maxDocumentosSolicitado: number;
  maxDocumentosAplicado: number;
  truncated: boolean;
}

interface RespuestaHistoricalSourceCoverage {
  respuestasEncontradas: number;
  documentosEncontrados: number;
  documentosPendientes: number;
  documentosFallidos: number;
  usaSoloReadModel: boolean;
  truncated: boolean;
  fragmentosOmitidos: boolean;
  resumenOmitido: boolean;
  afirmacionesSinSoporte: boolean;
}
```

### Helper De Estado

```ts
function getContextStatusLabel(status: ContextStatus): string {
  switch (status) {
    case 'ready':
      return 'Contexto listo';
    case 'partial':
      return 'Contexto parcial';
    case 'empty':
      return 'Sin contexto preparado';
    case 'stale':
      return 'Contexto posiblemente desactualizado';
  }
}
```

### Helper De Error

```ts
function getHistoricalContextErrorMessage(response: AppResponses<unknown>): string {
  const first = response.errors?.[0];
  return first?.UserMessage || response.message || 'No fue posible consultar el contexto historico.';
}
```

## 14. Checklist De Integracion Y Debug

| Check | Esperado |
|---|---|
| Token enviado | Header `Authorization: Bearer ...`. |
| RequestId enviado | Header `X-Request-Id` generado por cliente o trazado por backend. |
| Filtros validos | Al menos un filtro de negocio. |
| Flags definidos | `incluirUrlsTemporales=false` por defecto. |
| Empty state | Manejado cuando `contextStatus=empty`. |
| Partial state | Banner visible para cobertura incompleta. |
| Warnings | Renderizados sin ocultarlos. |
| Fuentes | `sourceId` y `stableSourceId` disponibles para citas. |
| Errores | Usar `UserMessage`, no detalle tecnico. |
| Logs UI | No incluir token ni texto documental completo. |

## 15. Compatibilidad Y Restricciones

- El contrato es aditivo: `fuentes` y coverage extendido se agregan sin remover campos previos.
- `fragmentos` permanece como `string[]` por compatibilidad; `fragmentId` se expone a nivel documental cuando aplica.
- `failed` interno no debe manejarse como estado publico de success; la API lo mapea a `partial`.
- El frontend debe prepararse para nuevos campos aditivos sin fallar.
- La API usa read model preparado; si hay desfase operativo, el estado puede ser `stale` o `partial`.

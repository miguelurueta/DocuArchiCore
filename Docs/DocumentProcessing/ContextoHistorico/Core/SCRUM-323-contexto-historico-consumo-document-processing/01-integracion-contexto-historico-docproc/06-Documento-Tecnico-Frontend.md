# Guía técnica frontend — extracción documental de Contexto Histórico

## 1. Objetivo Frontend

Esta guía define cómo una interfaz administrativa debe iniciar y presentar la extracción documental de Contexto Histórico después de la integración con Document Processing realizada en SCRUM-323.

No se creó una API pública nueva ni se obliga a cambiar clientes existentes. El cambio interno centraliza OCR/Office en `IDocumentProcessingService`; sin embargo, el frontend debe manejar correctamente todos los estados, contadores, advertencias y errores que ya expone el endpoint de extracción.

## 2. Alcance para frontend

El frontend puede:

- iniciar extracción para una respuesta, un rango o una lista de fuentes estables;
- ejecutar simulación mediante `dryRun`;
- solicitar reproceso mediante `force` y justificación;
- habilitar OCR con un proveedor permitido;
- presentar el resumen y el detalle por documento;
- correlacionar soporte mediante `requestId` y `operationId`.

El frontend no debe:

- seleccionar directamente OCR u Office fuera de los parámetros públicos permitidos;
- enviar rutas físicas, gabinete, idDocumento, usuario o alias de base de datos;
- consultar tablas o jobs internos de Document Processing;
- interpretar `pending_ocr` como éxito terminado;
- mostrar mensajes técnicos, metadatos internos o contenido documental.

## 3. Seguridad y permisos

- Autenticación JWT Bearer obligatoria.
- Permiso técnico `gcor.ctxhist.index.operar`.
- Claims `defaulalias` y `usuarioid` resueltos únicamente por backend.
- Prohibido enviar o persistir alias, usuario, token, rutas o contenido documental desde la UI.

## 4. Endpoint principal

| Propiedad | Contrato |
|---|---|
| Método | `POST` |
| Ruta | `/api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos` |
| Content-Type | `application/json` |
| Autenticación | `Authorization: Bearer <JWT>` |
| Permiso | `gcor.ctxhist.index.operar` |
| Claims usados por backend | `defaulalias`, `usuarioid`, permisos técnicos |
| Request | `RespuestaHistoricalDocumentExtractionRunRequestDto` |
| Response | `AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>` |
| HTTP | `200`, `400`, `401`, `403`, `500` |

`usuarioid` y `defaulalias` proceden exclusivamente del JWT. Nunca deben enviarse en body ni almacenarse como configuración editable de UI.

## 5. Contrato Request

### 5.1 Campos

| Campo JSON | Tipo | Default backend | Regla | Uso recomendado UI |
|---|---:|---:|---|---|
| `idRespuestaRadicado` | `number \| null` | null | identificador no negativo; alternativa a rango/lista | extracción de una respuesta |
| `desdeIdRespuestaRadicado` | `number \| null` | null | requiere también `hasta...` | inicio de rango |
| `hastaIdRespuestaRadicado` | `number \| null` | null | ≥ desde; ancho máximo 1000 | fin de rango |
| `stableSourceIds` | `string[]` | `[]` | si contiene valores, tiene precedencia | selección técnica precisa |
| `estados` | `string[]` | `[]` | sólo estados permitidos | filtro de elegibilidad |
| `maxDocumentos` | `number` | 20 | entero entre 1 y 20 | límite total síncrono |
| `batchSize` | `number` | 20 | entero entre 1 y 20 | tamaño de lote interno |
| `maxFileBytes` | `number` | 10485760 | límite máximo por archivo | normalmente no editable |
| `maxExtractedChars` | `number` | 120000 | límite de texto extraído | opción avanzada |
| `fragmentMaxChars` | `number` | 2000 | máximo por fragmento | opción avanzada |
| `maxFragments` | `number` | 80 | máximo de fragmentos | opción avanzada |
| `includeOcr` | `boolean` | false | habilita etapa OCR | checkbox administrativo |
| `ocrProvider` | `string \| null` | null | `TesseractLocal` u `OcrMyPdfLocal` | mostrar sólo si includeOcr |
| `dryRun` | `boolean` | false | simula, sin persistir procesamiento | previsualización segura |
| `force` | `boolean` | false | con true exige `reason` | reproceso explícito |
| `reason` | `string \| null` | null | obligatorio con force | auditoría del reproceso |

### 5.2 Reglas de selección

Debe informarse al menos uno de estos modos:

1. `stableSourceIds` con uno o más valores no vacíos.
2. `idRespuestaRadicado` para una respuesta.
3. Rango completo `desdeIdRespuestaRadicado` + `hastaIdRespuestaRadicado`.

Si se envía `stableSourceIds` junto con id o rango, backend prioriza `stableSourceIds` y devuelve una advertencia. La UI debería evitar esa combinación para que la intención sea inequívoca.

Cuando `estados=[]`:

- con `force=false`, backend selecciona `pending` y `failed`;
- con `force=true`, agrega `ready` para permitir reproceso.

Estados aceptados: `pending`, `failed`, `ready`, `pending_ocr`, `unsupported`, `skipped`, `skipped_duplicate`.

### 5.3 Ejemplo mínimo por respuesta

```json
{
  "idRespuestaRadicado": 615,
  "stableSourceIds": [],
  "estados": [],
  "maxDocumentos": 20,
  "batchSize": 20,
  "includeOcr": false,
  "dryRun": false,
  "force": false
}
```

### 5.4 Ejemplo por rango en modo simulación

```json
{
  "desdeIdRespuestaRadicado": 600,
  "hastaIdRespuestaRadicado": 650,
  "stableSourceIds": [],
  "estados": ["pending", "failed"],
  "maxDocumentos": 20,
  "batchSize": 10,
  "includeOcr": false,
  "dryRun": true,
  "force": false,
  "reason": "Validación previa del lote de contexto histórico"
}
```

### 5.5 Ejemplo de reproceso con OCR

```json
{
  "stableSourceIds": [
    "respuesta:615:documento:10019",
    "respuesta:615:documento:10020"
  ],
  "estados": ["failed", "ready", "pending_ocr"],
  "maxDocumentos": 2,
  "batchSize": 2,
  "maxFileBytes": 10485760,
  "maxExtractedChars": 120000,
  "fragmentMaxChars": 2000,
  "maxFragments": 80,
  "includeOcr": true,
  "ocrProvider": "TesseractLocal",
  "dryRun": false,
  "force": true,
  "reason": "Reproceso autorizado por baja calidad de extracción"
}
```

Los `stableSourceIds` anteriores son ilustrativos; la UI debe usar únicamente identificadores entregados previamente por backend.

## 6. Contrato Response

### 6.1 Envelope `AppResponses<T>`

| Campo | Tipo | Uso frontend |
|---|---|---|
| `success` | boolean | criterio funcional principal junto con HTTP |
| `message` | string | resumen; no usar para lógica |
| `data` | object | resultado de la ejecución, incluso en algunos fallos |
| `meta.status` | string | `success`, `partial`, `empty`, `failed`, etc. |
| `meta.requestId` | string | correlación obligatoria para soporte |
| `errors` | array | errores funcionales; usar `code` y `field` |

### 6.2 Datos de ejecución

| Campo | Tipo | Interpretación UI |
|---|---:|---|
| `requestId` | string | correlación de la petición |
| `operationId` | string | identidad de la operación documental |
| `status` | string | estado general: `completed`, `empty`, `rejected` |
| `mode` | string | normalmente `document_extraction` |
| `dryRun` | boolean | confirma simulación |
| `force` | boolean | confirma reproceso |
| `requested` | number | documentos seleccionados |
| `processed` | number | documentos procesados |
| `ready` | number | extracción lista |
| `pendingOcr` | number | requiere/espera OCR |
| `unsupported` | number | tipo no soportado |
| `failed` | number | fallos |
| `skipped` | number | omitidos, incluidos duplicados |
| `fragmentCount` | number | fragmentos persistidos |
| `ocrProcessed` | number | intentos OCR |
| `ocrReady` | number | OCR terminado |
| `ocrPending` | number | OCR pendiente |
| `ocrFailed` | number | OCR fallido |
| `durationMs` | number | duración backend |
| `items` | array | resultado por documento |
| `warnings` | string[] | advertencias no necesariamente fatales |

### 6.3 Detalle por documento

| Campo | Tipo | Presentación sugerida |
|---|---:|---|
| `stableSourceId` | string | oculto por defecto; copiable para soporte |
| `idRespuestaRadicado` | number/null | referencia funcional |
| `idDocumento` | number | identificador del documento |
| `gabinete` | string | dato técnico; mostrar sólo a perfiles administrativos |
| `extension` | string/null | tipo de archivo |
| `extractionStatus` | string | badge de estado |
| `errorCode` | string/null | código técnico/funcional para diagnóstico |
| `fragmentCount` | number | cantidad extraída |
| `ocrAttempted` | boolean | indica intento OCR |
| `ocrProvider` | string/null | proveedor usado |
| `ocrMeanConfidence` | decimal/null | confianza OCR, si existe |

### 6.4 Ejemplo 200 exitoso

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "requestId": "req-7f65153d",
    "operationId": "ctx-hist-index-doc-extract-20260907210000-a1b2c3",
    "status": "completed",
    "mode": "document_extraction",
    "dryRun": false,
    "force": false,
    "requested": 2,
    "processed": 2,
    "ready": 1,
    "pendingOcr": 1,
    "unsupported": 0,
    "failed": 0,
    "skipped": 0,
    "fragmentCount": 8,
    "ocrProcessed": 0,
    "ocrReady": 0,
    "ocrPending": 1,
    "ocrFailed": 0,
    "durationMs": 842,
    "items": [
      {
        "stableSourceId": "respuesta:615:documento:10019",
        "idRespuestaRadicado": 615,
        "idDocumento": 10019,
        "gabinete": "RESPUESTAS",
        "extension": ".pdf",
        "extractionStatus": "ready",
        "errorCode": null,
        "fragmentCount": 8,
        "ocrAttempted": false,
        "ocrProvider": null,
        "ocrMeanConfidence": null
      },
      {
        "stableSourceId": "respuesta:615:documento:10020",
        "idRespuestaRadicado": 615,
        "idDocumento": 10020,
        "gabinete": "RESPUESTAS",
        "extension": ".png",
        "extractionStatus": "pending_ocr",
        "errorCode": null,
        "fragmentCount": 0,
        "ocrAttempted": false,
        "ocrProvider": null,
        "ocrMeanConfidence": null
      }
    ],
    "warnings": []
  },
  "meta": {
    "status": "success",
    "requestId": "req-7f65153d"
  },
  "errors": []
}
```

Los valores son ilustrativos. Los nombres de propiedades deben contrastarse con el OpenAPI publicado del ambiente, pues esta API conserva su configuración histórica de serialización.

### 6.5 Ejemplo 200 sin documentos elegibles

```json
{
  "success": true,
  "message": "Sin documentos para extraer",
  "data": {
    "requestId": "req-empty-01",
    "operationId": "ctx-hist-index-doc-extract-20260907210500-d4e5f6",
    "status": "empty",
    "mode": "document_extraction",
    "requested": 0,
    "processed": 0,
    "items": [],
    "warnings": []
  },
  "meta": {
    "status": "empty",
    "requestId": "req-empty-01"
  },
  "errors": []
}
```

`empty` es un resultado válido, no un error ni una razón para reintentar automáticamente.

### 6.6 Ejemplo 200 parcial

Cuando uno o más documentos fallan, el envelope puede conservar `success=true` con `meta.status=partial`, porque el lote sí terminó y contiene resultados utilizables:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "operationId": "ctx-hist-index-doc-extract-20260907211000-aabbcc",
    "status": "completed",
    "requested": 3,
    "processed": 3,
    "ready": 2,
    "failed": 1,
    "items": [
      {
        "stableSourceId": "respuesta:615:documento:10021",
        "idDocumento": 10021,
        "extractionStatus": "failed",
        "errorCode": "CTX_HIST_DOCPROC_FAILED",
        "fragmentCount": 0,
        "ocrAttempted": false
      }
    ],
    "warnings": []
  },
  "meta": {
    "status": "partial",
    "requestId": "req-partial-01"
  },
  "errors": []
}
```

La UI debe mostrar el resumen exitoso/parcial y permitir inspeccionar sólo los ítems fallidos.

## 7. Manejo De Errores Y Validaciones

### 7.1 HTTP y comportamiento

| HTTP | Condición | Comportamiento UI |
|---:|---|---|
| 200 | success, partial o empty | renderizar resultado según `meta.status` |
| 400 | request inválido o fallo funcional controlado | enfocar `errors[0].field`; no reintentar automáticamente |
| 401 | JWT ausente/expirado | renovar sesión o redirigir a login |
| 403 | falta `gcor.ctxhist.index.operar` | mostrar acceso denegado; ocultar acción |
| 500 | infraestructura inesperada | mensaje genérico y opción de reintento manual |

El controller actual devuelve como 400 los resultados funcionales no exitosos del servicio; 500 está declarado en OpenAPI para fallos no controlados de la frontera. La UI debe decidir por HTTP + `success` + `errors[].code`, nunca por comparar `message`.

### 7.2 Códigos relevantes

| Código | Campo probable | Significado | Acción UI |
|---|---|---|---|
| `CTX_HIST_INDEX_INVALID_CLAIM` | `defaulalias`/`usuarioid` | sesión sin claim válido | renovar sesión |
| `CTX_HIST_INDEX_FORBIDDEN` | `permission` | permiso técnico ausente | acceso denegado |
| `CTX_HIST_DOC_INVALID_REQUEST` | campo validado | request no cumple reglas | corregir formulario |
| `CTX_HIST_DOC_SELECTION_FAILED` | `selection` | no fue posible seleccionar índice | conservar ids y reportar |
| `CTX_HIST_DOC_EXTRACTION_FAILED` | extracción | falló ejecución del lote | mostrar resumen y permitir reintento |
| `CTX_HIST_DOC_DUPLICATE_SOURCE` | documento | fuente física duplicada en lote | mostrar como omitido |
| `CTX_HIST_DOCPROC_REQUEST_INVALID` | request interno | metadatos incompletos | soporte/indexación |
| `CTX_HIST_DOCPROC_STORED_DOCUMENT_INVALID` | documento | gabinete/idDocumento inválido | revisar indexación |
| `CTX_HIST_DOCPROC_PHYSICAL_PATH_INVALID` | documento | origen interno no resoluble | soporte; nunca pedir ruta al usuario |
| `CTX_HIST_DOCPROC_NOT_ACCEPTED` | job | Document Processing rechazó job | reintento manual o soporte |
| `CTX_HIST_DOCPROC_FAILED` | job | excepción sanitizada | reportar correlaciones |
| `DOCPROC_USER_REQUIRED` | sesión | usuario no propagado | renovar sesión/reportar regresión |

### 7.3 Ejemplo de validación 400

```json
{
  "success": false,
  "message": "Reason requerido cuando force=true. Code=CTX_HIST_DOC_INVALID_REQUEST. RequestId=req-invalid-01",
  "data": {
    "requestId": "req-invalid-01",
    "operationId": "",
    "status": "rejected",
    "failed": 1
  },
  "meta": {
    "status": "failed",
    "requestId": "req-invalid-01"
  },
  "errors": [
    {
      "type": "DocumentExtraction",
      "code": "CTX_HIST_DOC_INVALID_REQUEST",
      "field": "reason",
      "message": "Reason requerido cuando force=true",
      "userMessage": "No fue posible ejecutar la extracción documental del contexto histórico."
    }
  ]
}
```

### 7.4 Ejemplo de autorización 403

```json
{
  "success": false,
  "message": "Permiso técnico requerido",
  "data": null,
  "meta": {
    "status": "forbidden",
    "requestId": "req-forbidden-01"
  },
  "errors": [
    {
      "type": "Authorization",
      "code": "CTX_HIST_INDEX_FORBIDDEN",
      "field": "permission",
      "userMessage": "No tiene permisos para operar la indexación del contexto histórico."
    }
  ]
}
```

## 8. Estados UI y presentación

### 8.1 Estado general

| `meta.status` | Nivel visual | Mensaje recomendado |
|---|---|---|
| `success` | éxito | Extracción finalizada |
| `partial` | advertencia | Extracción terminada con documentos fallidos |
| `empty` | informativo | No hay documentos elegibles |
| `failed` | error | No fue posible completar la extracción |

### 8.2 Estado por documento

| `extractionStatus` | Etiqueta UI | ¿Terminal? | Acción disponible |
|---|---|---:|---|
| `ready` | Procesado | sí | ver detalle |
| `pending_ocr` | Pendiente de OCR | no | refrescar/esperar |
| `unsupported` | No soportado | sí | ver razón |
| `failed` | Fallido | sí | seleccionar para reproceso autorizado |
| `skipped` | Omitido | sí | ver advertencia |
| `skipped_duplicate` | Duplicado omitido | sí | identificar fuente conservada |

No mostrar `queued`, `accepted` o estados internos del job como si fueran `ready`. El mapper backend conserva la semántica histórica.

## 9. Tabla De Flujo Frontend

| Paso | Acción | Estado UI | Regla |
|---:|---|---|---|
| 1 | usuario abre extracción | formulario | precargar límites backend |
| 2 | selecciona id/rango/fuentes | validación local | exactamente un modo visible |
| 3 | activa force | confirmación | exigir razón |
| 4 | envía POST | loading bloqueante de acción | impedir doble envío |
| 5 | recibe resultado | success/partial/empty/error | conservar correlaciones |
| 6 | presenta resumen e items | tabla filtrable | warnings visibles sin exponer datos sensibles |
| 7 | opcional: consulta `GET .../estado` | actualización | no sondear tablas/jobs internos |

La operación es síncrona hasta 20 documentos. No implementar polling agresivo del POST. Si la UI refresca el estado global existente, usar intervalos controlados y detenerlos al desmontar el componente.

## 10. Modelo TypeScript sugerido

```ts
type ExtractionStatus =
  | 'ready'
  | 'pending_ocr'
  | 'unsupported'
  | 'failed'
  | 'skipped'
  | 'skipped_duplicate';

interface HistoricalExtractionRequest {
  idRespuestaRadicado?: number | null;
  desdeIdRespuestaRadicado?: number | null;
  hastaIdRespuestaRadicado?: number | null;
  stableSourceIds: string[];
  estados: string[];
  maxDocumentos: number;
  batchSize: number;
  maxFileBytes: number;
  maxExtractedChars: number;
  fragmentMaxChars: number;
  maxFragments: number;
  includeOcr: boolean;
  ocrProvider?: 'TesseractLocal' | 'OcrMyPdfLocal' | null;
  dryRun: boolean;
  force: boolean;
  reason?: string | null;
}

interface HistoricalExtractionItem {
  stableSourceId: string;
  idRespuestaRadicado?: number | null;
  idDocumento: number;
  gabinete: string;
  extension?: string | null;
  extractionStatus: ExtractionStatus;
  errorCode?: string | null;
  fragmentCount: number;
  ocrAttempted: boolean;
  ocrProvider?: string | null;
  ocrMeanConfidence?: number | null;
}
```

Estos tipos son una guía; generar o contrastar el cliente con OpenAPI evita divergencias de casing y nulabilidad.

## 11. Valores Que Frontend Debe Conservar

- `requestId` para correlación transversal.
- `operationId` para identificar la ejecución.
- modo de selección utilizado e identificadores funcionales originales.
- resumen de conteos y códigos funcionales necesarios para soporte.

Estos valores deben conservarse sólo en el estado de la sesión/componente durante la operación; no en almacenamiento persistente del navegador.

## 12. Seguridad y privacidad

- Mantener el JWT sólo en el mecanismo seguro establecido por la aplicación.
- No persistir `gabinete`, stableSourceIds, respuestas completas ni errores en `localStorage`.
- No registrar body, token, rutas, contenido, texto extraído ni metadata documental en consola/telemetría frontend.
- Para soporte conservar únicamente `requestId`, `operationId`, HTTP, code y hora.
- Ocultar/deshabilitar la acción sin permiso, entendiendo que el backend sigue siendo la autoridad.
- `reason` puede quedar auditado: no permitir secretos ni datos personales innecesarios.
- No presentar `message` técnico si existe `errors[].userMessage`.

## 13. Compatibilidad

- No hay nueva ruta, DTO público obligatorio ni breaking change en SCRUM-323.
- Clientes que sólo leen `processed` y `pendingOcr` continúan funcionando.
- Los campos adicionales deben tratarse de manera tolerante.
- El frontend no depende de `DocprocJobId`, processor job, rutas físicas ni artifacts internos.
- Si el adapter no está disponible, backend mantiene compatibilidad operativa y reporta el resultado mediante el contrato existente.

## 14. Checklist De Integracion Y QA

- [ ] Consumir exclusivamente el endpoint documentado.
- [ ] Enviar Bearer y `Content-Type: application/json`.
- [ ] No enviar usuario, alias, gabinete, idDocumento ni rutas.
- [ ] Validar un modo de selección y rango máximo 1000.
- [ ] Limitar `maxDocumentos` y `batchSize` a 1–20.
- [ ] Exigir `reason` cuando `force=true`.
- [ ] Restringir `ocrProvider` a los dos valores soportados.
- [ ] Distinguir success, partial, empty y failed.
- [ ] Renderizar todos los estados por documento.
- [ ] Mostrar `userMessage`; decidir lógica por code.
- [ ] Conservar requestId/operationId para soporte.
- [ ] Evitar doble envío y reintentos automáticos destructivos.
- [ ] No persistir ni telemetrizar datos documentales sensibles.
- [ ] Probar 200 success, 200 partial, 200 empty, 400, 401, 403 y 500.
- [ ] Contrastar casing/nulabilidad con Swagger del ambiente integrado.

## 15. Criterios de aceptación frontend

1. Un usuario autorizado puede ejecutar por id, rango o fuentes estables sin enviar información de infraestructura.
2. La UI impide límites inválidos y exige justificación de reproceso.
3. Un resultado parcial no se presenta como fallo total.
4. `pending_ocr` no se presenta como documento listo.
5. `empty` se presenta como resultado válido.
6. Los errores se resuelven por HTTP/code y muestran UserMessage seguro.
7. Soporte puede correlacionar mediante requestId y operationId.
8. Ningún token, ruta, SQL, contenido o metadata sensible queda en almacenamiento o logs del navegador.

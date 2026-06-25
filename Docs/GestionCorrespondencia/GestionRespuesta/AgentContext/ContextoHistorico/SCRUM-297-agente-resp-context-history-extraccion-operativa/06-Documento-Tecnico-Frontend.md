# Documento Tecnico Frontend

## 1. Objetivo Frontend

Integrar una pantalla o herramienta operativa interna para ejecutar y monitorear la extraccion documental de contexto historico sin exponer contenido documental sensible.

El frontend no debe intentar leer archivos, construir rutas fisicas ni mostrar fragmentos completos. Solo debe consumir contratos administrativos sanitizados.

## 2. Alcance Funcional Para UI

La UI debe permitir:

- Consultar estado documental por respuesta o rango.
- Ejecutar extraccion documental acotada.
- Ver resumen de resultados por estado.
- Reintentar fallidos de extraccion documental.
- Identificar pendientes OCR, no soportados y fallidos.
- Mostrar operationId/requestId para soporte.

No debe permitir:

- Procesamiento masivo sin filtros.
- Edicion de documentos.
- Descarga o previsualizacion de contenido desde esta API.
- Reprocesar con `force=true` sin razon.

## 3. Seguridad Y Permisos

Autenticacion:

```text
Authorization: Bearer <jwt>
```

Claims requeridos:

| Claim | Requerido | Uso |
|---|---|---|
| `defaulalias` | Si | Alias de base de datos operativa. |
| `usuarioid` | Si | Usuario auditor de la operacion. |
| `perm` | Si | Debe contener `gcor.ctxhist.index.operar`. |

Si falta permiso, la UI debe mostrar estado de acceso denegado y no renderizar botones de ejecucion.

## 4. Tabla De Flujo Frontend

| Paso | Accion UI | Endpoint | Guarda Valores | Resultado UI |
|---|---|---|---|---|
| 1 | Cargar estado | `GET /estado` | conteos, documentos | Dashboard operativo. |
| 2 | Validar seleccion | cliente | filtros | Boton ejecutar habilitado/deshabilitado. |
| 3 | Ejecutar extraccion | `POST /extraer-documentos` | `operationId`, conteos | Resumen de corrida. |
| 4 | Refrescar estado | `GET /estado` | conteos posteriores | Verificacion visual. |
| 5 | Reintentar fallidos | `POST /reintentar-fallidos` | `operationId` | Resultado de reintento. |

## 5. Contratos Por Endpoint

### GET Estado

Ruta:

```http
GET /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/estado?idRespuestaRadicado=573&maxDocumentos=20
```

Uso UI:

- Dashboard de conteos.
- Tabla limitada de documentos.
- Alertas por `pending_ocr`, `unsupported` y `failed`.

Campos utiles:

- `documentos`
- `documentosPendientes`
- `documentosListos`
- `documentosFallidos`
- `documentosPendientesOcr`
- `documentosNoSoportados`
- `fragmentos`
- `fragmentosPersistidos`
- `documentosPorEstado`

### POST Extraer Documentos

Ruta:

```http
POST /api/GestionCorrespondencia/respuestas/contexto-historico/indexacion/extraer-documentos
```

Request minimo por respuesta:

```json
{
  "idRespuestaRadicado": 573,
  "estados": ["pending", "failed", "unsupported", "pending_ocr"],
  "maxDocumentos": 20,
  "batchSize": 20,
  "dryRun": false,
  "force": false,
  "reason": "Extraccion operativa controlada"
}
```

Response relevante:

```json
{
  "success": true,
  "data": {
    "operationId": "ctx-hist-index-doc-extract-...",
    "processed": 4,
    "ready": 3,
    "pendingOcr": 0,
    "unsupported": 1,
    "failed": 0,
    "skipped": 1,
    "fragmentCount": 3,
    "warnings": []
  }
}
```

### POST Reintentar Fallidos

Request:

```json
{
  "scope": "document_extraction",
  "desdeIdRespuestaRadicado": 573,
  "hastaIdRespuestaRadicado": 573,
  "maxRegistros": 1,
  "force": false,
  "reason": "Reintento controlado de extraccion documental"
}
```

## 6. Tabla General De Campos

| Campo | Tipo | Obligatorio | Fuente | Regla | Uso UI |
|---|---|---|---|---|---|
| `idRespuestaRadicado` | number | Condicional | usuario/ruta | Mayor que 0 | Filtro puntual. |
| `desdeIdRespuestaRadicado` | number | Condicional | usuario | Mayor que 0 | Inicio rango. |
| `hastaIdRespuestaRadicado` | number | Condicional | usuario | >= desde | Fin rango. |
| `stableSourceIds` | string[] | Condicional | estado/documento | Lista no vacia | Seleccion explicita. |
| `estados` | string[] | No | UI | Estados permitidos | Filtro operativo. |
| `maxDocumentos` | number | Si | UI/default | 1..20 | Limite. |
| `batchSize` | number | Si | UI/default | 1..20 | Lote sincronico. |
| `dryRun` | boolean | Si | UI | true/false | Simulacion. |
| `force` | boolean | Si | UI | true exige reason | Reproceso. |
| `reason` | string | Condicional | usuario | requerido si force | Auditoria. |
| `operationId` | string | No | backend | solo lectura | Soporte. |
| `requestId` | string | No | backend | solo lectura | Trazabilidad. |

## 7. Relacion Entre Pasos

- `GET /estado` define si hay documentos pendientes o fallidos.
- `POST /extraer-documentos` usa los filtros elegidos en estado.
- `operationId` retornado debe mostrarse y conservarse para soporte.
- Despues de extraer, la UI debe refrescar estado.
- Si quedan `failed`, la UI puede ofrecer reintento acotado.
- Si quedan `pending_ocr`, la UI debe mostrar alerta de OCR pendiente y no reintentar indefinidamente.

## 8. Valores Que Frontend Debe Conservar

- `operationId`.
- `requestId`.
- Filtros ejecutados.
- Fecha/hora local de la corrida.
- Conteos devueltos por backend.

Valores que frontend no debe enviar:

- Paths fisicos.
- URLs temporales.
- Texto documental.
- Fragmentos completos.
- Bytes.
- `usuarioid` o `defaulalias`; salen del JWT.

## 9. Reglas De Validacion Y Negocio

- Debe existir una seleccion: respuesta, rango o `stableSourceIds`.
- Si se usa rango, `hasta >= desde`.
- `maxDocumentos` y `batchSize` maximo 20.
- `force=true` requiere `reason`.
- `dryRun=true` debe mostrarse como simulacion.
- Estados validos: `pending`, `failed`, `ready`, `unsupported`, `pending_ocr`, `skipped_duplicate`.

## 10. Estados De UI Recomendados

| Estado UI | Condicion | Comportamiento |
|---|---|---|
| Loading | request en curso | Bloquear botones mutantes. |
| Sin permiso | 403 o permiso ausente | Ocultar ejecucion y mostrar mensaje. |
| Validacion | 400 | Resaltar campo responsable. |
| Success | `success=true` | Mostrar resumen y refrescar estado. |
| Sin documentos | `processed=0` | Mostrar resultado vacio no error. |
| Pendiente OCR | `pendingOcr>0` | Mostrar alerta operacional. |
| Fallidos | `failed>0` | Habilitar reintento si aplica. |
| No soportados | `unsupported>0` | Mostrar como limitacion de formato. |

## 11. Manejo De Errores

| HTTP | Escenario | Mensaje UI Sugerido | Accion UI |
|---|---|---|---|
| 400 | Request invalido | Revise filtros y limites de ejecucion. | Mantener formulario. |
| 401 | Sesion vencida | Debe iniciar sesion nuevamente. | Redirigir login. |
| 403 | Sin permiso | No tiene permiso para operar la indexacion. | Bloquear acciones. |
| 409 | Conflicto funcional | La operacion no puede ejecutarse con los datos actuales. | Mostrar detalle sanitizado. |
| 500 | Error infraestructura | No fue posible completar la operacion. | Mostrar requestId y sugerir soporte. |

No mostrar `ex.Message` crudo si aparece en una respuesta inesperada. Priorizar `errors[].userMessage`, `errors[].message`, `message` y `meta.requestId`.

## 12. Ejemplo End To End

1. Usuario entra a "Contexto historico / Extraccion documental".
2. Ingresa `idRespuestaRadicado=573`.
3. UI llama `GET /estado?idRespuestaRadicado=573&maxDocumentos=20`.
4. Usuario ejecuta `POST /extraer-documentos`.
5. Backend retorna `processed=4`, `ready=3`, `unsupported=1`, `failed=0`.
6. UI muestra tres documentos listos, uno no soportado y cero fallidos.
7. UI refresca estado y muestra `fragmentosPersistidos=3`.

## 13. Tipos/Helpers Frontend

```ts
export type EstadoExtraccion =
  | 'pending'
  | 'ready'
  | 'pending_ocr'
  | 'unsupported'
  | 'failed'
  | 'skipped'
  | 'skipped_duplicate';

export interface ExtraerDocumentosRequest {
  idRespuestaRadicado?: number;
  desdeIdRespuestaRadicado?: number;
  hastaIdRespuestaRadicado?: number;
  stableSourceIds?: string[];
  estados?: EstadoExtraccion[];
  maxDocumentos: number;
  batchSize: number;
  dryRun: boolean;
  force: boolean;
  reason?: string;
}

export interface ExtraerDocumentosResponse {
  requestId: string;
  operationId: string;
  processed: number;
  ready: number;
  pendingOcr: number;
  unsupported: number;
  failed: number;
  skipped: number;
  fragmentCount: number;
  warnings: string[];
}
```

## 14. Checklist De Integracion Y Debug

- Confirmar JWT con `perm=gcor.ctxhist.index.operar`.
- Confirmar que `GET /estado` no muta datos.
- Ejecutar primero con `dryRun=true` si el rango es nuevo.
- Usar `maxDocumentos<=20`.
- Guardar `operationId` en el resumen visual.
- Confirmar `fragmentosPersistidos` despues de una corrida real.
- Si hay `pending_ocr`, no tratarlo como fallo tecnico: requiere OCR posterior.
- Si hay `unsupported`, revisar formato documental.
- Si hay `failed`, usar `reintentar-fallidos` solo con rango/ids acotados.

## 15. Compatibilidad Y Restricciones

- El contrato usa `AppResponses<T>`.
- La API es administrativa, no publica para usuarios finales.
- No hay streaming ni descarga de archivos.
- No hay contenido documental en responses.
- `SCRUM293_EXPECT_PENDING_OCR=0` existe solo para E2E cuando el dataset no contiene documentos digitalizados, no es parametro de API.

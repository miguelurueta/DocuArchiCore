# Documento técnico frontend

El alcance expone `GET /api/instrumentos-archivisticos/{idInstrumento}/retencion`, protegido por JWT. Query: `idSerie` obligatorio, `idSubSerie` opcional y `fechaBase` obligatoria con formato `yyyy-MM-dd`.

El cliente no envía alias, usuario, tipo ni años de retención. Debe admitir fechas nulas y mostrar `warnings`. En creación de expediente, la fecha oficial debe resolverla backend; este alcance no contiene todavía dicho llamador interno.

Véanse [contrato API](05-Contratos-Api.md) y [flujo técnico](03-Flujo-Tecnico-Detallado.md).

## Flujo de UI

| Paso | Acción UI | Endpoint | Entrada | Salida | Estado UI |
|---|---|---|---|---|---|
| 1 | Solicitar cálculo | GET retención | instrumento, serie, subserie opcional, fecha | `AppResponses<Dto>` | loading |
| 2 | Interpretar respuesta | No aplica | `success`, `meta`, `data`, `errors` | fechas o error | success, warning o error |

## Campos que consume frontend

| Campo | Tipo/formato | Requerido | Fuente | Regla | Uso UI |
|---|---|---:|---|---|---|
| `idInstrumento` | entero positivo | Sí | selección previa | route | contexto |
| `idSerie` | entero positivo | Sí | selección previa | query | contexto |
| `idSubSerie` | entero positivo | No | selección previa | query opcional | contexto |
| `fechaBase` | `yyyy-MM-dd` | Sí | fecha de consulta | sin hora | cálculo |
| `fechaRetencionGestion` | fecha/null | No | backend | nula en TVD/warning | resultado |
| `fechaRetencionCentral` | fecha/null | No | backend | según configuración | resultado |
| `warnings` | arreglo | Sí | backend | puede estar vacío | alerta no bloqueante |
| `meta.requestId` | string | Sí | backend | conservar para soporte | diagnóstico |

## Seguridad, headers y compatibilidad

Enviar `Authorization: Bearer ...`; `X-Correlation-ID` es opcional y solo debe contener letras, números, punto, guion o guion bajo (máximo 128). No persistir ni registrar JWT. No hay feature flag ni permiso manager. El endpoint y DTO son nuevos; no rompen payloads anteriores.

## Estados y errores

Mostrar loading durante la llamada; success con fechas; warning cuando ambas fechas sean nulas y existan warnings; validación inline para 400; pantalla sin permisos para 401/403; mensaje recuperable para 404/422; error técnico con reintento para 500. No mostrar `message` técnico distinto del `UserMessage` catalogado ni detalles internos.

| HTTP | Código funcional | Escenario | Acción UI |
|---:|---|---|---|
| 400 | `INSTRUMENTO_ID_INVALID`, `INSTRUMENTO_SERIE_ID_INVALID`, `INSTRUMENTO_SUBSERIE_ID_INVALID`, `INSTRUMENTO_FECHA_BASE_REQUIRED`, `INSTRUMENTO_FECHA_BASE_INVALID` | Entrada inválida | Corregir campo |
| 401 | middleware | JWT ausente/expirado | Reautenticar |
| 403 | `INSTRUMENTO_CONTEXT_UNRESOLVED` | contexto no resoluble | Bloquear y mostrar requestId |
| 404 | `INSTRUMENTO_NOT_FOUND`, `INSTRUMENTO_SERIE_NOT_FOUND`, `INSTRUMENTO_SUBSERIE_NOT_FOUND` | relación ausente | Refrescar selecciones |
| 422 | `INSTRUMENTO_TYPE_UNSUPPORTED` | tipo no soportado | Bloquear cálculo |
| 500 | `INSTRUMENTO_RETENCION_READ_FAILED` | infraestructura | Reintentar/reportar requestId |

## Tipos y ejemplo

```ts
type Retencion = {
  idInstrumento: number; idTipoInstrumento: number; tipoInstrumento: 'TRD' | 'TVD';
  idSerie: number; idSubSerie: number | null; fechaBase: string;
  fechaRetencionGestion: string | null; fechaRetencionCentral: string | null;
  warnings: string[];
};
```

Ejemplo positivo real sanitizado: `GET .../3/retencion?idSerie=1&fechaBase=2024-02-29` devolvió gestión `2025-02-28`, central `2035-02-28` y warnings vacíos. Ejemplo de error: fecha `15/01/2024` devuelve 400, `errors[0].code=INSTRUMENTO_FECHA_BASE_INVALID` y `meta.status=invalid_request`.

Checklist: conservar requestId; no enviar alias/tipo/tiempos; aceptar null; procesar warning aunque HTTP sea 200; no asumir que fecha base de consulta es la fecha oficial de creación de expediente.

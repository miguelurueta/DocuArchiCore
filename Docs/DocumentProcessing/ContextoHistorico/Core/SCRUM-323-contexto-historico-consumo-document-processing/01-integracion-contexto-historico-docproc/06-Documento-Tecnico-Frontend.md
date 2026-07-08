# Documento Tecnico Frontend

## 1. Objetivo Frontend

No aplica implementacion frontend nueva. SCRUM-323 cambia el backend interno de extraccion documental para que Contexto Historico consuma Document Processing.

## 2. Alcance Funcional Para UI

La UI existente que invoca extraccion documental o consulta estado historico conserva el contrato actual. Puede observar estados existentes:

- `ready`
- `pending_ocr`
- `unsupported`
- `failed`
- `skipped_duplicate`

## 3. Seguridad Y Permisos

| Elemento | Valor |
|---|---|
| Autenticacion | JWT Bearer |
| Claim alias | `defaulalias` |
| Claim usuario | `usuarioid` |
| Permiso operativo | `gcor.ctxhist.index.operar` |

## 4. Tabla De Flujo Frontend

| Paso | Endpoint existente | Entrada UI | Salida relevante | UI esperada |
|---|---|---|---|---|
| 1 | `POST /extraer-documentos` | `idRespuestaRadicado`, filtros, `force` | `operationId`, conteos | Mostrar procesamiento iniciado/finalizado. |
| 2 | `GET /estado` | `idRespuestaRadicado` | conteos por estado | Refrescar tabla/indicadores. |

No hay endpoint nuevo.

## 5. Contratos Por Endpoint

Ver `05-Contratos-Api.md`. El contrato HTTP existente no cambia.

## 6. Tabla General De Campos

| Campo | Tipo | Obligatorio | Fuente | Uso UI |
|---|---|---|---|---|
| `idRespuestaRadicado` | number | Si | Fila/respuesta seleccionada | Ejecutar extraccion. |
| `estados` | string[] | No | UI o default backend | Filtrar documentos a procesar. |
| `maxDocumentos` | number | No | UI/admin | Limitar batch. |
| `force` | boolean | No | UI/admin | Reprocesar documentos listos. |
| `operationId` | string | Response | Backend | Seguimiento y soporte. |
| `pendingOcr` | number | Response | Backend | Indicador de pendientes. |
| `failed` | number | Response | Backend | Indicador de fallas. |

## 7. Relacion Entre Pasos

`operationId` solo se debe conservar para trazabilidad/debug. La UI no debe intentar consultar tablas DocProc directamente.

## 8. Valores Que Frontend Debe Conservar

- `operationId`
- `requestId`
- `idRespuestaRadicado`
- conteos retornados

## 9. Reglas De Validacion Y Negocio

- No enviar rutas fisicas.
- No enviar `processorType`.
- No enviar usuario manual; backend usa claim `usuarioid`.
- No asumir que `queued` equivale a `ready`.

## 10. Estados De UI Recomendados

| Estado backend | Estado UI |
|---|---|
| `ready` | Documento procesado. |
| `pending_ocr` | Pendiente de procesamiento/worker. |
| `unsupported` | Tipo no soportado. |
| `failed` | Fallo recuperable o requiere soporte. |
| `skipped_duplicate` | Omitido por duplicado. |

## 11. Manejo De Errores

| Codigo | Mensaje UI sugerido | Accion UI |
|---|---|---|
| `CTX_HIST_DOCPROC_FAILED` | No fue posible enviar el documento a procesamiento. | Reintentar o reportar operationId. |
| `CTX_HIST_DOCPROC_STORED_DOCUMENT_INVALID` | El documento no tiene metadata suficiente. | Revisar indexacion. |
| `DOCPROC_USER_REQUIRED` | Sesion sin usuario valido. | Solicitar nuevo login. |

## 12. Ejemplos End To End

1. Usuario ejecuta extraccion para respuesta `615`.
2. Backend retorna `operationId`.
3. UI muestra conteos.
4. UI refresca estado con endpoint existente.

## 13. Tipos/Helpers Frontend

No se agregan tipos nuevos obligatorios. Los tipos actuales para `AppResponses<RespuestaHistoricalDocumentExtractionRunResponseDto>` siguen vigentes.

## 14. Checklist De Integracion Y Debug

- Confirmar JWT con permiso `gcor.ctxhist.index.operar`.
- Confirmar `operationId` en respuesta.
- Confirmar que `pending_ocr` no se presente como error fatal.
- Reportar `requestId` y `operationId` a soporte.

## 15. Compatibilidad Y Restricciones

- No hay breaking change HTTP.
- No hay contrato nuevo de artefactos DocProc para UI.
- No se debe mostrar contenido documental desde metadata.

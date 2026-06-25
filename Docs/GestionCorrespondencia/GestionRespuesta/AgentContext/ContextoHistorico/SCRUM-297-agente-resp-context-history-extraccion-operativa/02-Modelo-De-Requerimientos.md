# Modelo De Requerimientos

## Objetivo Funcional

Permitir que un operador autorizado ejecute la extraccion documental historica de forma acotada, auditable y segura para documentos ya descubiertos en `ra_context_history_document_index`, dejando fragmentos consumibles por el agente solo cuando el texto extraido sea util.

## Actores

| Actor | Responsabilidad |
|---|---|
| Operador tecnico autorizado | Ejecuta operaciones administrativas de indexacion y extraccion. |
| API DocuArchi | Valida JWT, claims, permisos, limites y delega a servicios. |
| Servicio de extraccion documental | Lee documentos, evalua calidad, fragmenta y persiste estados. |
| Agente de contexto historico | Consume fragmentos listos y trazabilidad por `stableSourceId`. |
| Soporte operativo | Consulta estados, eventos, fallidos y pendientes OCR. |

## Precondiciones

- El usuario debe autenticarse y recibir un JWT real.
- El JWT debe contener `defaulalias`, `usuarioid` y `perm=gcor.ctxhist.index.operar`.
- La respuesta historica debe existir en `ra_respuesta_radicado`.
- Los documentos deben estar descubiertos en `ra_context_history_document_index`.
- La operacion debe venir acotada por `idRespuestaRadicado`, rango o `stableSourceIds`.

## Postcondiciones

- Ningun documento seleccionado queda en `pending` despues de una corrida real `dryRun=false`.
- Los documentos extraibles quedan `ready` y generan filas en `ra_context_history_document_fragment`.
- Los documentos digitalizados o con texto no usable quedan `pending_ocr`.
- Los formatos no soportados quedan `unsupported`.
- Los errores recuperables o de infraestructura quedan `failed` con codigo sanitizado.
- Los duplicados fisicos del lote quedan `skipped_duplicate` o no generan fragmentos duplicados.
- Los eventos operativos quedan asociados a `operation_id`.

## Reglas De Negocio

| Regla | Descripcion |
|---|---|
| Seleccion obligatoria | La API rechaza solicitudes sin `idRespuestaRadicado`, rango o `stableSourceIds`. |
| Limite sincronico | `maxDocumentos` y `batchSize` no pueden superar 20. |
| Force con razon | `force=true` exige `reason`. |
| Deduplicacion fisica | Un mismo `gabinete + id_documento` se extrae una sola vez por lote. |
| Calidad textual | Texto corrupto, vacio o con glyphs no usables no se indexa. |
| Seguridad de contenido | No se retorna texto documental completo, paths, bytes ni URLs. |
| Idempotencia | `force=false` omite documentos ya `ready`; `force=true` reprocesa limpiando fragmentos obsoletos cuando aplica. |

## Casos De Uso

| Caso | Entrada | Resultado Esperado |
|---|---|---|
| Extraer por respuesta | `idRespuestaRadicado=615` | Procesa documentos de una respuesta historica. |
| Extraer por rango | `desdeIdRespuestaRadicado`, `hastaIdRespuestaRadicado` | Procesa un lote acotado de respuestas. |
| Extraer por fuente estable | `stableSourceIds[]` | Procesa documentos explicitos. |
| Consultar estado | Filtros por respuesta/rango | Retorna conteos por estado y fragmentos. |
| Reintentar fallidos | `scope=document_extraction` | Reprocesa documentos fallidos recuperables. |

## Flujo Principal

1. Frontend o herramienta operativa invoca login.
2. API emite JWT con permisos reales.
3. Operador consulta `GET /estado` para identificar pendientes.
4. Operador ejecuta `POST /extraer-documentos` con seleccion acotada.
5. Controller valida claims, permiso y request.
6. Admin service selecciona documentos y aplica deduplicacion.
7. Extractor procesa cada documento.
8. Servicio persiste estado terminal y fragmentos si aplica.
9. API retorna resumen sanitizado.
10. Operador valida `GET /estado` y SQL de evidencia.

## Flujos Alternos

| Flujo | Resultado |
|---|---|
| `dryRun=true` | Valida seleccion y limites sin persistir estados ni eventos. |
| Documento ya `ready` y `force=false` | Se omite como `skipped`. |
| Documento fisico duplicado | Se omite duplicado con `skipped_duplicate`. |
| Documento `.docx` sin soporte Office en SCRUM-297 | Queda `unsupported`. |
| PDF digitalizado o texto ilegible | Queda `pending_ocr` con `CTX_HIST_DOC_LOW_TEXT_QUALITY`. |
| Archivo no disponible | Queda `failed` con error sanitizado. |

## Validaciones

- JWT valido.
- Claim `defaulalias` presente.
- Claim `usuarioid` presente y numerico.
- Claim `perm=gcor.ctxhist.index.operar` presente.
- Seleccion obligatoria.
- Rango valido.
- Limites sincronicos.
- `force=true` con `reason`.
- Estados de extraccion permitidos.
- Sin datos sensibles en responses/logs.

## Restricciones

- No implementar OCR en SCRUM-297.
- No implementar embeddings.
- No crear cola/worker nuevo.
- No hacer scans masivos.
- No exponer contenido documental.
- No usar SQL en controllers.
- No acceder a repositories desde controllers.

## Criterios De Aceptacion

- API `extraer-documentos` ejecuta extraccion documental real.
- API `estado` reporta conteos documentales y fragmentos persistidos.
- API `reintentar-fallidos` soporta `scope=document_extraction`.
- E2E live ejecuta login real, estado, backfill, reindex, reconciliacion, extraccion, estado posterior y reintentos.
- La prueba live falla si documentos seleccionados quedan en `pending`.
- La prueba live falla si documentos `ready` no tienen fragmentos persistidos.
- La documentacion contiene funciones, contratos, tablas, SQL, pruebas, observabilidad, frontend y diagramas.

## Dependencias

- `IRespuestaHistoricalDocumentExtractionService`.
- `IRespuestaHistoricalDocumentExtractionAdminService`.
- `IRespuestaHistoricalContextIndexacionAdminService`.
- `IRespuestaHistoricalContextPersistenceRepository`.
- `ra_context_history_document_index`.
- `ra_context_history_document_fragment`.
- `ra_context_history_context_events`.

## Fuera De Alcance

- OCR real.
- Procesamiento asincrono masivo.
- Motor Office/LibreOffice.
- Vectorizacion o embeddings.
- UI nueva.
- Cambios de seguridad global fuera del permiso tecnico existente.

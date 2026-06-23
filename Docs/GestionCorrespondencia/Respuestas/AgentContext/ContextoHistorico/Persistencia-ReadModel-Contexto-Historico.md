# Persistencia Read Model Contexto Historico

## Proposito

El read model existe para separar la construccion historica de contexto del consumo online. La API de contexto debe leer datos preparados, no recorrer `ra_respuesta_radicado` completa ni extraer documentos masivamente durante una solicitud.

## Tablas

| Tabla | Responsabilidad |
|---|---|
| `ra_context_history_context_index` | Contexto consolidado por respuesta radicada. |
| `ra_context_history_document_index` | Indice documental sin bytes, paths ni texto completo. |
| `ra_context_history_document_fragment` | Fragmentos acotados con `fragment_id` estable para citacion. |
| `ra_context_history_context_events` | Eventos detallados por operacion. |
| `ra_context_history_index_operation` | Ejecucion administrativa: backfill, reindex, reconciliation, retry_failed o status. |
| `ra_context_history_context_checkpoint` | Avance incremental por proceso. |

## Claves

- `stable_source_id` es no nullable y unico en `document_index`.
- `operation_id` es no nullable y unico en `index_operation`.
- `operation_id` es obligatorio en eventos para correlacion operativa.
- `fragment_id` es estable y unico para citacion.

## Restricciones de Datos

No se almacenan:

- bytes documentales;
- paths fisicos;
- secretos;
- URLs temporales;
- texto documental completo en `document_index`;
- respuestas generadas por IA.

## Crecimiento y Retencion

La indexacion debe operar por lotes y checkpoints. Mientras la fuente no tenga `UPDATED_AT`, el avance principal debe usar `ID_RESPUESTA_RADICADO` y reconciliaciones periodicas por ventana.

La retencion debe definirse por estado, fecha de indexacion y necesidad de auditoria. Los fragmentos deben poder purgarse por documento manteniendo eventos operativos.


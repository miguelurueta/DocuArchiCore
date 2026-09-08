# Documento Tecnico Frontend

## Estado

SCRUM-290 no entrega cambios frontend. No hay pantalla, ruta web, componente React, estado global ni contrato UI nuevo.

## Impacto Sobre UI Existente

- No cambia la experiencia de consulta del agente.
- No cambia tool calling.
- No agrega botones ni acciones administrativas.
- No expone progreso incremental en frontend.
- No crea vista de reindexacion, reconciliacion ni reintentos.

## Consideraciones Para Una UI Futura

Si se aprueba una consola administrativa de indexacion, la UI debe consumir una API administrativa separada y mostrar:

| Elemento | Descripcion |
|---|---|
| Estado de lote | `metaStatus`, `batchId`, `operationId`, `durationMs`. |
| Modo real | `mode` y `capability` para diferenciar `insert_only`, `updated_at_incremental` y `reconciliation`. |
| Avance por ID | `fromId`, `toId`, `lastIdRespuestaRadicado`, `detectedCount`, `updatedCount`, `skippedSameHashCount`, `failedCount`. |
| Avance por fecha | `desdeUpdatedAt`, `hastaUpdatedAt`, `lastUpdatedAt`. |
| Seguridad operativa | Confirmacion obligatoria para `force=true` con `reason`. |
| Observabilidad | `requestId`, errores por etapa y enlace a logs, sin paths fisicos ni contenido documental. |
| Modo simulacion | Control explicito para `dryRun`. |

## Restricciones Frontend Futuras

- No mostrar paths fisicos ni URLs temporales.
- No mostrar contenido documental extraido por defecto.
- No permitir `force=true` sin razon visible.
- No ejecutar incremental automaticamente al cargar una pantalla.
- No mezclar la accion administrativa con el flujo normal del agente.
- No presentar `by_id_plus_reconciliation` como deteccion completa de modificaciones.


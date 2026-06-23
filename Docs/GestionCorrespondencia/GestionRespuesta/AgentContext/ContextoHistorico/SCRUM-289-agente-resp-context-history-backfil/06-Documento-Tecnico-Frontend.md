# Documento Tecnico Frontend

## Estado

SCRUM-289 no entrega cambios frontend. No hay pantalla, ruta web, componente React, estado global ni contrato UI nuevo.

## Impacto Sobre UI Existente

- No cambia la experiencia de consulta del agente.
- No cambia tool calling.
- No agrega botones ni acciones administrativas.
- No expone progreso de backfill en frontend.

## Consideraciones Para Una UI Futura

Si se aprueba una consola administrativa de indexacion, la UI debe consumir una API administrativa separada y mostrar:

| Elemento | Descripcion |
|---|---|
| Estado de lote | `metaStatus`, `batchId`, `operationId`, `durationMs`. |
| Avance | `fromId`, `toId`, `lastIdRespuestaRadicado`, `readCount`, `indexedCount`, `skippedCount`, `failedCount`. |
| Seguridad operativa | Confirmacion obligatoria para `force=true` con `reason`. |
| Observabilidad | `requestId`, errores por etapa y enlace a logs, sin paths fisicos ni contenido documental. |
| Modo simulacion | Control explicito para `dryRun`. |

## Restricciones Frontend Futuras

- No mostrar paths fisicos ni URLs temporales.
- No mostrar contenido documental extraido por defecto.
- No permitir `force=true` sin razon visible.
- No ejecutar backfill automaticamente al cargar una pantalla.
- No mezclar la accion administrativa con el flujo normal del agente.


# Cambios Tecnicos

## Politica de estados

| Estado | Regla de entrada | Regla de salida | Impacto en tool calling |
|---|---|---|---|
| `ready` | Contexto compatible, documentos requeridos procesados o no requeridos, sin error bloqueante. | Se detecta atraso, error tecnico o faltante relevante. | Puede usarse como contexto confiable con evidencia. |
| `partial` | Hay contexto util, pero faltan documentos, anexos, extraccion o metadata. | Se completa la evidencia o se vuelve `failed`/`stale`. | Puede usarse con advertencias explicitas. |
| `empty` | No hay historicos compatibles dentro de filtros autorizados. | Aparecen candidatos compatibles. | No debe tratarse como error tecnico. |
| `stale` | Read model atrasado frente a fuente o checkpoint. | Reindexacion/reconciliacion actualiza la fuente. | Usar con cautela o solicitar actualizacion. |
| `failed` | Error tecnico impide confiar en el contexto. | Error corregido y reproceso exitoso. | No usar como evidencia para IA. |

## Scores

| Score | Proposito | Factores |
|---|---|---|
| `qualityScore` | Calidad global del contexto. | Evidencia estable, extraccion exitosa, documentos disponibles, advertencias. |
| `completenessScore` | Cobertura de documentos y metadata. | Documento principal, anexos esperados, fragments, resumenes. |
| `freshnessScore` | Vigencia del read model. | Checkpoint, fecha fuente, version de algoritmo. |
| `classificationConfidence` | Confianza de clasificacion. | Coincidencias por respuesta, tarea, radicado y tramite. |

## Priorizacion

Orden recomendado:

1. Coincidencia exacta por `idRespuestaRadicado`.
2. Coincidencia por `idTareaWf`.
3. Coincidencia por `radicado`.
4. Coincidencia por `TRAMITE_DOCUMENTO`.
5. Fecha de respuesta mas reciente.
6. Existencia de documento principal.
7. Existencia de anexos.
8. Extraccion documental exitosa.

`TRAMITE_DOCUMENTO` no debe usarse como identificador unico.

## Mala clasificacion

Si hay candidatos relevantes en otro `TRAMITE_DOCUMENTO`, el resultado debe incluir:

- `possibleMisclassification = true`
- `candidateTramites`
- evidencia del criterio de coincidencia

El sistema no cambia automaticamente el tramite fuente.

## Retencion, versionado y reconstruccion

- No borrar resumenes, fragments o eventos sin politica aprobada.
- Versionar algoritmo de extraccion, scoring y gobierno.
- Marcar registros para reindexacion cuando cambie la version.
- Permitir reconstruir el read model desde fuente sin perder auditoria.
- Manejar documentos fuente eliminados o no disponibles como `partial`, `stale` o `failed` segun evidencia.

## Observabilidad

Eventos/logs deben incluir:

- `requestId` o `correlationId`
- `usuarioId` si aplica
- `idRespuestaRadicado`
- `contextStatus`
- `qualityScore`, `completenessScore`, `freshnessScore`, `classificationConfidence`
- `possibleMisclassification`
- `stableSourceId` y `fragmentId` cuando aplique
- `durationMs`
- `errorCode`
- `metaStatus`

No registrar tokens, passwords, connection strings, contenido documental, SQL sensible, bytes, paths fisicos ni texto extraido completo.


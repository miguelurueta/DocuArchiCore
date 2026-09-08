# Indexacion Incremental Contexto Respuestas

## Estrategia

La indexacion incremental mantiene el read model de contexto historico despues del backfill inicial. La capacidad real depende de la fuente:

| Condicion | Modo | Capacidad | Cobertura |
|---|---|---|---|
| Sin columna confiable de modificacion | `by_id_plus_reconciliation` | `insert_only` | Detecta nuevas respuestas por `ID_RESPUESTA_RADICADO`; cambios antiguos dependen de reconciliacion. |
| Con `UPDATED_AT` o `FECHA_ACTUALIZACION_CONTEXTO` aprobada | `by_updated_at` | `updated_at_incremental` | Detecta nuevas respuestas y modificaciones por fecha. |
| Ventana programada antigua | `reconciliation` | `reconciliation` | Recalcula hashes por rango para cubrir cambios no observados. |

## Checkpoints

- `id_respuesta_radicado`: usado por modo por ID.
- `updated_at`: usado por modo por fecha.
- La actualizacion del checkpoint ocurre despues del procesamiento del lote.
- `DryRun=true` no actualiza checkpoint.

## Reglas De Seguridad

- `force=true` exige `reason`.
- No se reprocesa documento con el mismo `stable_source_id` y `content_hash`.
- No se guardan bytes ni paths fisicos.
- No se debe ejecutar como parte de la consulta normal del agente.

## Operacion Recomendada

1. Ejecutar backfill inicial hasta completar la base historica.
2. Ejecutar incremental por ID con lotes bajos si no hay `UPDATED_AT`.
3. Programar reconciliacion por ventanas antiguas.
4. Si se aprueba columna confiable, habilitar modo `by_updated_at`.
5. Monitorear `durationMs`, `failed`, `skippedSameHash`, `lastIdRespuestaRadicado` y `lastUpdatedAt`.

## Documentacion Relacionada

- `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-290-agente-resp-context-history-incremental/`
- `Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/SCRUM-289-agente-resp-context-history-backfil/`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Prompts/09-api-operativa-indexacion-contexto-historico.md`

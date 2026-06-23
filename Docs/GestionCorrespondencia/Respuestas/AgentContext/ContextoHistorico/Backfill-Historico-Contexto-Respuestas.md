# Backfill Historico Contexto Respuestas

## Proposito

Documento transversal del proceso de backfill historico para poblar el read model de respuestas usadas por AgentContext.

## Regla Fuente

La fuente es `ra_respuesta_radicado`. Solo son elegibles filas con `FECHA_RESPUESTA IS NOT NULL`.

## Identidad Documental

| Tipo | Formato |
|---|---|
| Principal | `historico:principal:{idRespuestaRadicado}:{gabinete}:{idDocumento}` |
| Anexo | `historico:anexo:{idRespuestaRadicado}:{idAnexoRespuesta}:{gabinete}:{idDocumento}` |

## Documento Principal

El documento principal se resuelve con:

```text
IReemplazoPdfDocumentLocationRepository.GetLocationByIdAsync("IMP03GESTIONTMP", idImagenRespuesta, alias)
```

## Anexos

Los anexos se resuelven con:

```text
ISolicitaDocumentosAdjuntosRespuestaRadicadoRepository.SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(idRespuestaRadicado, alias)
```

## Ejecucion

El proceso debe ejecutarse por worker/job o por API administrativa aprobada en un ticket separado. No debe ejecutarse dentro del flujo normal del agente ni dentro de una request HTTP de consulta.

## Observabilidad

Cada lote debe reportar `batchId`, `operationId`, `requestId`, limites del lote, conteos, `durationMs` y `metaStatus`. Los errores deben tener `idRespuestaRadicado`, etapa y `errorCode`.

## Seguridad

No se deben persistir ni loguear bytes documentales, paths fisicos, URLs temporales, contenido documental, tokens, passwords, connection strings ni SQL sensible.


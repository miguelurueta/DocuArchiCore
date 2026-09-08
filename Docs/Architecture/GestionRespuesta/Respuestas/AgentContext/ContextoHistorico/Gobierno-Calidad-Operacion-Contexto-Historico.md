# Gobierno, Calidad y Operacion del Contexto Historico

## Proposito

Este documento consolida las reglas de gobierno de contexto historico de respuestas para consumo por agentes. El componente prepara evidencia historica confiable; no redacta respuestas, no modifica documentos fuente y no ejecuta acciones transaccionales.

## Estados

| Estado | Definicion |
|---|---|
| `ready` | Contexto suficiente y confiable. |
| `partial` | Contexto util pero incompleto. |
| `empty` | Sin historicos compatibles. |
| `stale` | Read model atrasado frente a fuente o checkpoint. |
| `failed` | Error tecnico impide confiar en el contexto. |

## Calidad

Scores obligatorios:

- `qualityScore`: calidad global.
- `completenessScore`: cobertura documental y metadata.
- `freshnessScore`: vigencia frente a fuente/checkpoint.
- `classificationConfidence`: confianza de clasificacion.

## Priorizacion

La evidencia se prioriza por:

1. `idRespuestaRadicado`.
2. `idTareaWf`.
3. `radicado`.
4. `TRAMITE_DOCUMENTO`.
5. Fecha de respuesta mas reciente.
6. Documento principal.
7. Anexos.
8. Extraccion exitosa.

`TRAMITE_DOCUMENTO` es senal de clasificacion, no identificador unico.

## Mala clasificacion

Cuando existan candidatos relevantes en otro tramite:

- marcar `possibleMisclassification`
- incluir `candidateTramites`
- conservar el tramite fuente sin modificaciones automaticas

## Busqueda semantica

La busqueda semantica queda fuera del MVP obligatorio. Si se habilita, debe funcionar como RAG hibrido gobernado:

- primero filtros estructurados y permisos
- luego ranking semantico sobre fragments autorizados
- versionado explicito de embeddings y algoritmo
- sin recuperacion libre sobre todo el corpus documental

## Retencion y versionado

- No purgar datos sin politica aprobada.
- Versionar extraccion, scoring y gobierno.
- Marcar registros para reindexacion cuando cambie la version.
- Reconstruir read model desde fuentes sin perder auditoria.
- Tratar documentos fuente no disponibles como evidencia de `partial`, `stale` o `failed`.

## Observabilidad

Registrar:

- `requestId` o `correlationId`
- `usuarioId`
- `idRespuestaRadicado`
- `contextStatus`
- scores
- `possibleMisclassification`
- `stableSourceId` y `fragmentId`
- `durationMs`
- `errorCode`
- `metaStatus`

No registrar:

- tokens
- passwords
- connection strings
- contenido documental
- SQL sensible
- bytes
- paths fisicos
- texto extraido completo


# Observabilidad

## Objetivo

Permitir reconstruir como se resolvio el contexto de tipologias sin revisar SQL crudo ni exponer datos sensibles.

## Eventos obligatorios

| Evento | Nivel | Momento |
|---|---|---|
| `tipologias.context.resolve.start` | Information | Inicio de resolucion |
| `tipologias.context.resolve.workflow.route_from_task.start` | Information | Inicio de resolucion de ruta workflow desde `idTareaWf` |
| `tipologias.context.resolve.workflow.route_from_task.result` | Information | Resultado de `INICIO_TAREAS_WORKFLOW.Rutas_Workflow_id_Ruta` |
| `tipologias.context.resolve.workflow.field` | Information | Campo tramite encontrado |
| `tipologias.context.resolve.workflow.value` | Information | Valor de tramite leido |
| `tipologias.context.resolve.external.tramite` | Information | Lookup externo por `tipo_tramite = 2` |
| `tipologias.context.resolve.external.expediente` | Information | Expediente por radicado externo |
| `tipologias.context.resolve.sii.cache` | Information | Expediente por cache SII |
| `tipologias.context.resolve.not_found` | Warning | Contexto no resuelto |
| `tipologias.context.resolve.error` | Error | Excepcion sanitizada |
| `tipologias.query.dispatch` | Information | Dispatch final |
| `tipologias.query.result` | Information | Resultado final |

## Campos obligatorios

- `requestId`
- `usuarioId`
- `alias`
- `contextoSolicitado`
- `contextoFinal`
- `fuenteResolucion`
- `idTareaWf`
- `idRutaWf`
- `nombreRutaWorkflow`
- `idTipoTramite`
- `idExpediente`
- `radicadoExterno`
- `matriculaPresente`
- `durationMs`
- `metaStatus`
- `errorCode`

## Prohibido loguear

- SQL completo.
- Tokens.
- Connection strings.
- Passwords.
- Contenido documental.
- Datos sensibles completos cuando solo se necesita presencia/ausencia.

## Fuentes de resolucion

| Fuente | Significado |
|---|---|
| `explicit-idTipoTramite` | Se recibio tramite directo |
| `workflow-dat-adic-tar` | Se resolvio por tabla dinamica workflow |
| `workflow-route-not-resolved` | La tarea workflow no resolvio ruta efectiva |
| `workflow-route-mismatch` | La ruta enviada no coincide con la ruta real de la tarea |
| `workflow-external-tramite` | Se resolvio por `nombre_tramite` externo |
| `radicado-externo-expediente` | Se resolvio expediente por radicado externo |
| `sii-cache-expediente` | Se resolvio expediente por SII/cache |
| `explicit-idExpediente` | Se recibio expediente directo |
| `explicit-trd-serie` | Se recibio serie directa |
| `explicit-trd-subserie` | Se recibio subserie directa |

# Observabilidad

## Logs Obligatorios

| Evento | Proposito |
|---|---|
| `tipologias.context.resolve.workflow.route_from_task.start` | Inicio de resolucion de ruta por `idTareaWf` |
| `tipologias.context.resolve.workflow.route_from_task.result` | Resultado de consulta en `INICIO_TAREAS_WORKFLOW` |
| `tipologias.context.resolve.workflow.route` | Nombre de ruta workflow resuelto |
| `tipologias.context.resolve.workflow.field` | Campo de tramite configurado |
| `tipologias.context.resolve.workflow.value` | Valor de tramite leido desde tabla dinamica |

## Reglas

- Incluir `requestId`.
- No loguear tokens.
- No loguear SQL completo.
- No loguear datos sensibles del usuario.
- Registrar errores funcionales con codigo y campo.

## Diagnostico Esperado

Cuando `idRutaWf` no llega, el diagnostico debe permitir reconstruir:

1. `idTareaWf` recibido.
2. Ruta efectiva resuelta.
3. Si hubo mismatch contra hint enviado.
4. Fuente final de resolucion.


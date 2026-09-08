# Observabilidad

## Logs y trazabilidad

El evento `orchestration_state_created` escribe un log estructurado con `flowRunId`, `issueKey`, cambio y plantilla. `flowRunId` es el equivalente de requestId para el CLI.

## Fase y error

La fase inicial es `planning`. Ante JSON corrupto, esquema no soportado, dependencia desconocida o conflicto se devuelve un error `OPSXJ_*` con siguiente acción. Los logs no contienen tokens, secretos, payloads Jira ni SQL.

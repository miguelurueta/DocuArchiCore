# Observabilidad

`flow-metrics.json` conserva `flowRunId`, issue y cambio. Cada fase incluye
`state`, `startedAtUtc`, `completedAtUtc`, `durationMs` y `source`.

| Fase | Fuente |
|---|---|
| planning / publication | `orchestration-state.json` |
| dependencyWait | estado de dependencias disponible |
| ci / merge | snapshot de GitHub PR/checks |
| evidence | `validation-evidence.json` |
| archive | OPSXJ worktree archive |
| jira | transición posterior a verificación remota |

Los logs OPSXJ incluyen issue, cambio, PR, SHA, `flowRunId`, `durationMs`,
`errorCode` y `metaStatus` cuando se dispone. No se escriben tokens, secretos,
SQL ni contenido documental.

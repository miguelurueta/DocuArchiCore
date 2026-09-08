# Funciones

## Ruta

`Tools/jira-open/opsxj.ps1`.

## Firma, Responsabilidad, Parametros, Retorno, Observabilidad y Pruebas

| Función | Parámetros principales | Retorno / error |
|---|---|---|
| `Invoke-OrchestratePublishResume` | repo, issue, `Resume`, `AutoMerge`, output | Resultado por repo; `OPSXJ_STATE_*` si el estado no es válido. |
| `Get-OrchestrationPullRequestRemoteSnapshot` | PR, repo | Estado, URL, SHA, fecha y checks; códigos `OPSXJ_GITHUB_*` seguros. |
| `Get-OrchestrationDependencyReadiness` | nodo, lookup | Dependencias listas o lista de pendientes. |
| `Get-OrchestrationDependencyFingerprint` | nodo, lookup | SHA ordenados para evitar reintentos de CI duplicados. |
| `Invoke-OrchestrationValidationRerun` | repo, runId | Relanza Actions o devuelve `OPSXJ_VALIDATION_RERUN_UNAVAILABLE`. |
| `Invoke-OrchestrationAutoMerge` | repo, número, URL | Merge explícito, solo tras checks exitosos. |
| `Save-OrchestrationResumeProjection` | statePath, syncPath, state | Escritura atómica y proyección compatible. |
| `Assert-TasksCompletedForFlow` | change, flujo, `ForceIncompleteTasks` | En publish difiere solo tareas terminales marcadas `opsxj:post-publish`; cualquier otra pendiente bloquea. |

Los mensajes no incluyen tokens, payloads, stack traces ni errores crudos de GitHub.

| Firma | Responsabilidad | Parametros | Retorno | Observabilidad | Pruebas |
|---|---|---|---|---|---|
| `Invoke-OrchestratePublishResume(...)` | Orquesta reanudación. | issue, flags, output. | Resultado por repo. | flowRunId/durationMs. | publish flow. |
| `Get-OrchestrationPullRequestRemoteSnapshot(...)` | Consulta GitHub segura. | PR, repo. | Snapshot/checks. | errorCode/metaStatus. | publish flow. |
| `Save-OrchestrationResumeProjection(...)` | Persiste/proyecta. | paths, state. | bool sync. | flowRunId/SHA. | state test. |
| `Assert-TasksCompletedForFlow(...)` | Evita el gate circular de publicar/entregar. | flujo y tareas. | Continúa o bloquea. | tareas diferidas. | publish flow. |

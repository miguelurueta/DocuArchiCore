# Funciones modificadas y agregadas

| Función | Parámetros | Retorno | Responsabilidad y errores |
|---|---|---|---|
| `Get-PrCompositionStrategyFromText` | texto, origen | Estrategia | Valida el Plan del issue antes de generar artefactos o PR. |
| `Get-OrchestrationStatePath` | repo, cambio | Ruta | Calcula el archivo versionado del cambio. |
| `Read-OrchestrationState` | ruta | Estado o `null` | Deserializa y valida; devuelve `OPSXJ_STATE_INVALID` para JSON corrupto. |
| `Assert-OrchestrationState` | estado, ruta | Sin retorno | Exige esquema `1.0`, nodos y estados permitidos. |
| `Write-OrchestrationStateAtomically` | ruta, estado | Sin retorno | Serializa a temporal y reemplaza de manera atómica. |
| `Update-OrchestrationState` | ruta, mutación | Estado | Aplica mutación validada y actualiza `updatedAtUtc`. |
| `Get-OrchestrationDependenciesFromPlan` | composición, filas, plantilla | Mapa de dependencias | Usa PR Plan; rechaza conflicto o repo inexistente. |
| `New-OrchestrationStateFromPlan` | repo, cambio, Jira, PR, actualizaciones | Estado | Construye la fuente de verdad inicial. |
| `Update-SyncFromOrchestrationState` | ruta `sync`, estado | Booleano | Conserva formato de `sync.md` y proyecta sus columnas actuales. |
| `Invoke-OrchestrateNew` | repo, issue, opciones | Sin retorno | Valida estado previo, crea/reutiliza estado y confirma artefactos del cambio. |

Los mensajes funcionales no incluyen tokens, payloads de Jira ni contenido sensible. Cada bloqueo indica el código OPSXJ y una siguiente acción.

## Detalle transversal

Parametros: las funciones reciben ruta del cambio, `issueKey`, PR Plan o estado según corresponda; no reciben secretos.

Observabilidad: la creación registra `flowRunId`, cambio y plantilla; los errores se emiten con código OPSXJ seguro.

Pruebas: `test-opsxj-orchestration-state.ps1` cubre cada función de flujo mediante el comando real y fixtures aislados.

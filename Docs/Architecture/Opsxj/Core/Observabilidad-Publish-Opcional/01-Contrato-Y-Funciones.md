# Contrato y funciones

## Recorrido

`opsxj.ps1` recibe `-MeasurePublish` exclusivamente para `orchestrate:publish`. El wrapper `Invoke-OrchestratePublish` conserva parámetros y delega a `Invoke-OrchestratePublishCore`, que contiene el recorrido anterior. Con la opción carga `publish-measurement.ps1`, inicia una sesión, observa la misma ejecución y finaliza el reporte incluso si publish lanza una excepción. Luego restablece el contexto anterior.

Hooks de captura:

- `Write-OpsxjLog`: toma campos permitidos de ciertos eventos nativos; no exporta su texto libre.
- Consulta remota ya realizada por Resume/AutoMerge: copia checks/identidades disponibles, sin volver a llamar GitHub.
- Resultado por repositorio: captura la acción que decidió el flujo, con descripción controlada.
- Timing nativo: conserva fases conocidas, sin sumarlas como duración total.

Helper: `Start-OpsxjPublishMeasurement`, `Add-OpsxjPublishLogMeasurement`, `Add-OpsxjPublishSnapshotMeasurement`, `Add-OpsxjPublishDecisionMeasurement`, `Complete-OpsxjPublishMeasurement`. No tiene paquetes nuevos ni operaciones remotas. Sus lecturas Git locales están acotadas por timeout de 5 segundos cada una; no escriben refs/índice. Verifica ignore/no-tracking, HEAD y seguridad del destino. La verificación de salida se repite antes de escribir.

## Reporte JSON v1

| Campo | Significado |
|---|---|
| `issueKey`, `sessionId`, `mode` | Identidad y modo publish/resume/auto_merge |
| `baselineHead` | HEAD local al inicio; no prueba que el worktree estuviera limpio ni es siempre el head remoto validado |
| `startedAtUtc`, `endedAtUtc` | Límites UTC, hasta el fin del cuerpo observado |
| `elapsedMs` | Stopwatch desde inicio de observador hasta fin del cuerpo, incluye setup |
| `publishBodyElapsedMs` | Intervalo del cuerpo de publish, incluyendo hooks; excluye setup |
| `observerSetupMs` | Tiempo inicial de preparación/verificación del observador |
| `observerFinalizeMsBeforeJsonWrite` | Tiempo de finalización medido hasta antes de serializar/escribir el JSON; es parcial |
| `invocationOutcome` | `returned` o `threw`; returned no equivale a merge ni a CI aprobado |
| `workflowErrorCode` | Código OPSXJ extraíble de un error original; null si no está disponible; sin excepción cruda |
| `additionalRemoteRequests` | Cero: el observador no consulta servicios remotos |
| `coverage` | Intervalo, errores auxiliares y truncamientos |
| `events` | Logs sanitizados, snapshots y decisiones ya observados con secuencia y tiempo transcurrido |
| `unavailable` | Métricas/identidades no disponibles; no reemplazarlas por ceros |

Cada snapshot relaciona repo, PR y head válidos cuando existan, estado/conclusión de checks y runId/jobId extraídos únicamente de URLs de Actions reconocidas. No se conservan esas URLs. Nombres de check fuera de la allowlist quedan null; no se atribuye automáticamente una razón al `skipped`.

Cada decisión conserva una acción ya emitida: por ejemplo `waiting_dependencies`, `ci_pending`, `ci_failed`, `blocked`, `ready_to_merge`, `merged`, `pr_created`, `pr_exists`, `no_diff`, `not_required`. Sus descripciones son controladas; no se altera la decisión ni se corrige en este change el rechazo de jobs opcionales omitidos.

## Seguridad y diagnóstico

Destino fijo ignorado, no rastreado y contenido; se rechazan reparse points/junctions en su recorrido. Se usa una sesión única por invocación. Allowlist de datos, máximo 1000 eventos y 100 checks por snapshot, con contadores de truncamiento. No persistir configuración, parámetros de comando, tokens, cabeceras, mensajes, stderr ni excepciones crudos.

| Código | Descripción / acción |
|---|---|
| `OPSXJ_MEASUREMENT_COMMAND_INVALID` | Flag usado en otro comando; usarlo con orchestrate:publish. Es validación de una opción nueva. |
| `OPSXJ_MEASUREMENT_UNAVAILABLE` | No pudo iniciarse el observador; el flujo original continúa. Revisar la razón controlada adjunta. |
| `OPSXJ_MEASUREMENT_MODULE_NOT_FOUND` | Falta el helper; completar la instalación del tooling. |
| `OPSXJ_MEASUREMENT_ISSUE_INVALID` | Identidad no válida para sesión; verificar el issue sin construir rutas desde texto libre. |
| `OPSXJ_MEASUREMENT_GIT_TIMEOUT` | Lectura Git local excedió el plazo; revisar disponibilidad local. |
| `OPSXJ_MEASUREMENT_PATH_INVALID` | Destino fuera del root o con reparse point; usar una ruta local segura sin redirecciones. |
| `OPSXJ_MEASUREMENT_OUTPUT_NOT_IGNORED` | Destino no ignorado, rastreado o verificación Git fallida; revisar política local. El observador no cambia .gitignore. |
| `OPSXJ_MEASUREMENT_HEAD_UNAVAILABLE` | No se obtuvo HEAD verificable; revisar checkout/permiso local. |
| `OPSXJ_MEASUREMENT_SESSION_EXISTS` | Colisión de carpeta de sesión; no se sobrescribe. |
| `OPSXJ_MEASUREMENT_START_FAILED` | Fallo de inicio no clasificado; revisar instalación/acceso local. No se publica el mensaje crudo. |
| `OPSXJ_MEASUREMENT_WRITE_FAILED` | Reporte no disponible o parcial; resultado del workflow conservado. Revisar razón y destino. |
| `OPSXJ_MEASUREMENT_IO_FAILURE` | Fallo de finalización no clasificado; revisar acceso/espacio local sin asumir que el workflow falló. |

Si un evento no puede capturarse se incrementa `captureErrors`. Los avisos del observador usan warning stream con texto controlado, sin sustituir la excepción original. Un fallo de captura nunca se transforma en PASS del flujo. Se prueban por separado fallo original, fallo auxiliar y ambos simultáneos.

# Funciones y contratos internos

| Función | Parámetros | Retorno | Errores / validaciones |
|---|---|---|---|
| `Get-ValidationEvidencePath` | repo, cambio | ruta versionada | calcula ruta activa o archivada |
| `Read-ValidationEvidence` | repo, cambio | `exists`, `source`, `data`, `error` | nunca deja que caché opaque JSON versionado inválido |
| `Invoke-ValidationEvidence` | issue, tipo, scope, estado, origen | evidencia versionada + caché | valida issue y campos requeridos |
| `Invoke-PreparedArchiveResume` | repo, issue, cambio, archive, flags | estado de reintento | no ejecuta gates de cambio activo |
| `Invoke-ArchivePullRequestMerge` | PR, repo, checks | merge remoto | rechaza checks no exitosos |
| `New-ArchiveFlowMetrics` | issue, cambio, estado, inicio | documento de fases | inicializa fases y duraciones |
| `Invoke-OrchestrateStatus` | issue/cambio, output | texto o JSON | consulta sin mutar repositorio/Jira |

Estados de archive: `archive_pr_pending`, `ci_pending`, `ready_to_merge`,
`remote_verification_pending` y `completed`. `prepared` es el estado
persistido antes de la decisión remota.

## Detalle común

Ruta: `Tools/jira-open/opsxj.ps1`.

Firma: las funciones reciben rutas, identificadores de issue/cambio y switches
PowerShell tipados.

Responsabilidad: conservar trazabilidad, evitar duplicados y bloquear mutaciones
remotas no verificadas.

Parametros: repo, issue, change, PR, checks y flags de reintento según función.

Retorno: objetos PowerShell serializables a JSON o rutas deterministas.

Errores: prefijo `OPSXJ_`, mensaje accionable y sin datos sensibles.

Dependencias: Git, GitHub CLI/API, Jira API, OpenSpec y archivos del cambio.

Observabilidad: log OPSXJ con `flowRunId`, estado, PR, SHA y duración.

Pruebas: suites de evidence, archive flow, status y CI validation.

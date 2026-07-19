# Funciones

## Resolve-OpenSpecChangeLocation

- Ruta: `Tools/jira-open/opsxj.ps1`
- Firma: `Resolve-OpenSpecChangeLocation -RepoRoot <string> -ChangeName <string>`
- Responsabilidad: resolver si un change esta activo, archivado o ausente.
- Parametros: `RepoRoot`, `ChangeName`.
- Retorno: objeto con `changeRoot`, `lifecycle`, `archivePath`.
- Errores: no lanza error por ausencia; retorna lifecycle `missing`.
- Dependencias: filesystem OpenSpec.
- Observabilidad: consumido por `orchestrate:status`.
- Pruebas: `test-opsxj-orchestrate-status.ps1`.

## Get-ChangeTasksPathForRead

- Ruta: `Tools/jira-open/opsxj.ps1`
- Firma: `Get-ChangeTasksPathForRead -RepoRoot <string> -ChangeName <string>`
- Responsabilidad: ubicar `tasks.md` en active o archive.
- Parametros: `RepoRoot`, `ChangeName`.
- Retorno: ruta esperada a `tasks.md`.
- Errores: el consumidor lanza si el archivo no existe.
- Dependencias: `Resolve-OpenSpecChangeLocation`.
- Observabilidad: evita fallo `tasks.md not found` para archived changes.
- Pruebas: `test-opsxj-orchestrate-status.ps1`.

## New-OpsxjTimingContext

- Ruta: `Tools/jira-open/opsxj.ps1`
- Firma: `New-OpsxjTimingContext`
- Responsabilidad: crear contexto de medicion por fase.
- Parametros: ninguno.
- Retorno: objeto con `startedUtc` y `phases`.
- Errores: no aplica.
- Dependencias: reloj local.
- Observabilidad: base de `Timing summary`.
- Pruebas: salida verificada en tests de archive/publish.

## Add-OpsxjTimingPhase

- Ruta: `Tools/jira-open/opsxj.ps1`
- Firma: `Add-OpsxjTimingPhase -Timing <object> -Name <string> -StartedUtc <datetime>`
- Responsabilidad: registrar duracion de fase.
- Parametros: `Timing`, `Name`, `StartedUtc`.
- Retorno: no aplica; muta `Timing.phases`.
- Errores: ignora timing nulo.
- Dependencias: reloj local.
- Observabilidad: fases `preflightMs`, `publishMs`, `archiveMs`, `totalMs`.
- Pruebas: salida `Timing summary`.

## Complete-OpsxjTiming

- Ruta: `Tools/jira-open/opsxj.ps1`
- Firma: `Complete-OpsxjTiming -Timing <object> -RepoRoot <string> -IssueKey <string> -FlowName <string> -Mode <string>`
- Responsabilidad: emitir resumen humano y log estructurado.
- Parametros: `Timing`, `RepoRoot`, `IssueKey`, `FlowName`, `Mode`.
- Retorno: no aplica.
- Errores: no aplica para timing nulo.
- Dependencias: `Write-OpsxjLog`.
- Observabilidad: step `timing_summary`.
- Pruebas: `test-opsxj-orchestrate-archive-flow.ps1`.

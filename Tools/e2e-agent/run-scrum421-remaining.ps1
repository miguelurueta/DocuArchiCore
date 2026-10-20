param([int]$Port=5022,[int]$FirstAttempt=23,
  [ValidateSet('managed','cancellation','route-order','filing')][string[]]$Phases=@('managed','cancellation','route-order','filing'))
$ErrorActionPreference='Stop'
$coreRoot=Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$report=Join-Path $PSScriptRoot 'reports/scrum-421-workflow-token-version-live/summary.json'
$docs=Join-Path $coreRoot 'Docs/Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo'
$attempt=$FirstAttempt
foreach($phase in $Phases){
  $previous=if(Test-Path -LiteralPath $report){(Get-Content -LiteralPath $report -Raw | ConvertFrom-Json).executedAtUtc}else{''}
  Write-Output "SCRUM421_PHASE_START:$phase"
  & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'run-scrum419-real.ps1') -Port $Port -CanonicalSelection -Radicado 2600506700066 -Phase $phase
  $phaseExit=$LASTEXITCODE
  $result=Get-Content -LiteralPath $report -Raw | ConvertFrom-Json
  if($result.executedAtUtc -eq $previous){throw "La fase $phase no produjo un reporte nuevo; no se archiva el anterior."}
  if($result.status -notin @('passed','failed') -or -not $result.cleanup){throw "La fase $phase exige recuperación/revisión antes de continuar."}
  $archive="attempt-$attempt-$phase-$($result.status).json"
  & node (Join-Path $PSScriptRoot 'src/recordScrum421Evidence.js') $report $archive
  if($LASTEXITCODE -ne 0){throw 'No se pudo preservar la evidencia.'}
  $document=Join-Path $docs ("{0}-Resultados-E2E-Corrida-{1}.md" -f ($attempt+9),$attempt)
  & node (Join-Path $PSScriptRoot 'src/renderScrum421Results.js') $report $document
  if($LASTEXITCODE -ne 0){throw 'No se pudo generar el resumen por prueba.'}
  $coverage=Get-Content (Join-Path $docs 'evidencias/coverage-status.json') -Raw | ConvertFrom-Json
  Write-Output "SCRUM421_PHASE_END:$phase;passed=$($coverage.passed);pending=$($coverage.pending);cleanup=$($coverage.cleanupPassed)"
  if($phaseExit -ne 0 -or $result.status -ne 'passed' -or -not $coverage.cleanupPassed){throw "La fase $phase requiere diagnóstico; no se inicia otra corrida."}
  $attempt++
}

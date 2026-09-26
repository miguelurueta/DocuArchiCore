param(
  [int]$Port = 5008,
  [string]$ApiRoot = '',
  [string]$User = '',
  [int]$TaskId = 929,
  [switch]$PromptPassword,
  [switch]$NoMutation,
  [switch]$PreflightOnly,
  [switch]$Balanceo,
  [switch]$FlujoTrabajo,
  [switch]$UsuarioResponsableFlujo
)

$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $workspaceRoot 'DocuArchi.Api' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum378-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum378-live-logs'

function Read-Secret([string]$Prompt) {
  $secure = Read-Host $Prompt -AsSecureString
  $ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
  try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr) }
  finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr) }
}

function Normalize-ProcessPathEnvironment() {
  $pathValue = [Environment]::GetEnvironmentVariable('Path', 'Process')
  if ([string]::IsNullOrWhiteSpace($pathValue)) {
    $pathValue = [Environment]::GetEnvironmentVariable('PATH', 'Process')
  }
  if (-not [string]::IsNullOrWhiteSpace($pathValue)) {
    [Environment]::SetEnvironmentVariable('PATH', $null, 'Process')
    [Environment]::SetEnvironmentVariable('Path', $pathValue, 'Process')
  }
}

$envFile = Join-Path $agentRoot '.env'
if (Test-Path -LiteralPath $envFile) {
  foreach ($line in Get-Content -LiteralPath $envFile) {
    if ($line -match '^\s*#' -or $line -notmatch '^\s*([^=]+)=(.*)$') { continue }
    $name = $matches[1].Trim()
    $value = $matches[2].Trim().Trim('"').Trim("'")
    if ($name -match '^E2E_' -and -not [Environment]::GetEnvironmentVariable($name, 'Process')) {
      [Environment]::SetEnvironmentVariable($name, $value, 'Process')
    }
  }
}

$resolvedUser = if (-not [string]::IsNullOrWhiteSpace($User)) { $User } elseif ($env:E2E_USER) { $env:E2E_USER } else { Read-Host 'Usuario E2E Workflow' }
$password = if (-not $PromptPassword -and $env:E2E_PASSWORD) { $env:E2E_PASSWORD } else { Read-Secret 'Password E2E Workflow' }

$env:E2E_USER = $resolvedUser
$env:E2E_PASSWORD = $password
$env:E2E_INSTRUMENTOS_MANAGER_USER = $resolvedUser
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = $password
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = $resolvedUser
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = $password
$env:E2E_ID_EMPRESA = if ($env:E2E_ID_EMPRESA) { $env:E2E_ID_EMPRESA } else { '2' }
$env:E2E_ID_MODULO = if ($env:E2E_ID_MODULO) { $env:E2E_ID_MODULO } else { '12' }
$env:E2E_BASE_URL = "http://localhost:$Port"
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:DOTNET_ENVIRONMENT = 'Development'
$env:Logging__EventLog__LogLevel__Default = 'None'
$env:Logging__EventLog__LogLevel__Microsoft = 'None'
$env:RUN_SCRUM378_EVENTOS_LIVE_E2E = '1'
if ($PreflightOnly) {
  $env:RUN_SCRUM378_PREFLIGHT_ONLY = '1'
} else {
  Remove-Item Env:RUN_SCRUM378_PREFLIGHT_ONLY -ErrorAction SilentlyContinue
}
if ($NoMutation) {
  Remove-Item Env:RUN_SCRUM378_MUTATING_E2E -ErrorAction SilentlyContinue
} else {
  $env:RUN_SCRUM378_MUTATING_E2E = '1'
}
if ($Balanceo) {
  $env:RUN_SCRUM378_BALANCING_E2E = '1'
} else {
  Remove-Item Env:RUN_SCRUM378_BALANCING_E2E -ErrorAction SilentlyContinue
}
if ($FlujoTrabajo -or $UsuarioResponsableFlujo) {
  $env:RUN_SCRUM378_WORKFLOW_FLOW_E2E = '1'
} else {
  Remove-Item Env:RUN_SCRUM378_WORKFLOW_FLOW_E2E -ErrorAction SilentlyContinue
}
if ($UsuarioResponsableFlujo) {
  $env:RUN_SCRUM378_WORKFLOW_RESPONSIBLE_E2E = '1'
} else {
  Remove-Item Env:RUN_SCRUM378_WORKFLOW_RESPONSIBLE_E2E -ErrorAction SilentlyContinue
}
if ($TaskId -gt 0) { $env:E2E_WORKFLOW_TASK_ID = [string]$TaskId }

New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null

try {
  Write-Host "Compilando API desde $ApiRoot..." -ForegroundColor Cyan
  & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore --disable-build-servers -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }

  $stdout = Join-Path $logRoot 'api.stdout.log'
  $stderr = Join-Path $logRoot 'api.stderr.log'
  Write-Host "Iniciando API aislada en http://localhost:$Port ..." -ForegroundColor Cyan
  Normalize-ProcessPathEnvironment
  $apiProcess = Start-Process dotnet `
    -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', "http://localhost:$Port") `
    -WorkingDirectory $ApiRoot `
    -WindowStyle Hidden `
    -PassThru `
    -RedirectStandardOutput $stdout `
    -RedirectStandardError $stderr

  $ready = $false
  foreach ($attempt in 1..60) {
    if ($apiProcess.HasExited) { throw "API terminó; revise $stderr" }
    try {
      if ((Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:$Port/swagger/index.html" -TimeoutSec 2).StatusCode -eq 200) {
        $ready = $true
        break
      }
    } catch {
      Start-Sleep -Milliseconds 500
    }
  }
  if (-not $ready) { throw "API no disponible en http://localhost:$Port después de 30 segundos. Revise $stderr" }

  $mode = if ($PreflightOnly) { 'PREFLIGHT read-only' } elseif ($NoMutation) { 'sin mutación' } elseif ($Balanceo) { 'balanceo diferido' } elseif ($UsuarioResponsableFlujo) { 'flujo usuario responsable' } elseif ($FlujoTrabajo) { 'flujo de trabajo mutante' } else { 'mutante' }
  Write-Host "API lista. Ejecutando SCRUM-378 E2E ($mode) contra $env:E2E_BASE_URL con tarea $env:E2E_WORKFLOW_TASK_ID ..." -ForegroundColor Cyan
  Push-Location $coreRoot
  try {
    $testLog = Join-Path $logRoot 'e2e.stdout.log'
    & node --test Tools/e2e-agent/test/scrum378EventosConfigurablesWorkflow.live.e2e.test.js 2>&1 | Tee-Object -FilePath $testLog
    $testExit = $LASTEXITCODE
  } finally {
    Pop-Location
  }

  $evidence = Join-Path $agentRoot 'reports\scrum-378-eventos-configurables-workflow-live\summary.json'
  if ($testExit -ne 0) { throw "E2E no aprobada: proceso=$testExit. Log: $testLog" }
  if (-not (Test-Path -LiteralPath $evidence)) { throw "No se generó evidencia E2E: $evidence" }

  Write-Host "`nSCRUM-378 E2E evidencia:" -ForegroundColor Cyan
  Get-Content -LiteralPath $evidence
  $summary = Get-Content -LiteralPath $evidence -Raw | ConvertFrom-Json
  if ($summary.status -in @('passed', 'preflight_passed', 'passed_without_mutation')) {
    Write-Host "`nResultado SCRUM-378: APROBADO ($($summary.status))`nEvidencia: $evidence" -ForegroundColor Green
  } elseif ($summary.status -eq 'blocked') {
    Write-Host "`nResultado SCRUM-378: BLOQUEADO POR DATOS DE PRUEBA`nEvidencia: $evidence" -ForegroundColor Yellow
  } else {
    throw "Resultado SCRUM-378 no aprobado: status=$($summary.status). Evidencia: $evidence"
  }
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) {
    Stop-Process -Id $apiProcess.Id -Force
  }
  $password = $null
  Remove-Item Env:E2E_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD -ErrorAction SilentlyContinue
  Write-Host 'API aislada detenida y credenciales retiradas.'
  Read-Host 'Presiona Enter para cerrar'
}

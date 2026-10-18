param(
  [int]$Port = 5019,
  [string]$ApiRoot = '',
  [string]$EnvFile = '',
  [int]$TimeoutSeconds = 240
)

$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path (Split-Path -Parent $coreRoot) 'DocuArchi.Api' }
if ([string]::IsNullOrWhiteSpace($EnvFile)) { $EnvFile = Join-Path $agentRoot '.env' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum419-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum419-live-logs'

if (Test-Path -LiteralPath $EnvFile) {
  foreach ($line in Get-Content -LiteralPath $EnvFile) {
    if ($line -match '^\s*#' -or $line -notmatch '^\s*([^=]+)=(.*)$') { continue }
    $name = $matches[1].Trim()
    $value = $matches[2].Trim().Trim('"').Trim("'")
    if (($name -match '^E2E_' -or $name -match '^SCRUM419_') -and
      -not [Environment]::GetEnvironmentVariable($name, 'Process')) {
      [Environment]::SetEnvironmentVariable($name, $value, 'Process')
    }
  }
}

$required = @('E2E_USER', 'E2E_PASSWORD', 'SCRUM419_RADICADO')
$missing = @($required | Where-Object { -not [Environment]::GetEnvironmentVariable($_, 'Process') })
if ($missing.Count -gt 0) { throw "Parámetros obligatorios ausentes: $($missing -join ', ')" }

$env:E2E_INSTRUMENTOS_MANAGER_USER = if ($env:E2E_INSTRUMENTOS_MANAGER_USER) { $env:E2E_INSTRUMENTOS_MANAGER_USER } else { $env:E2E_USER }
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = if ($env:E2E_INSTRUMENTOS_MANAGER_PASSWORD) { $env:E2E_INSTRUMENTOS_MANAGER_PASSWORD } else { $env:E2E_PASSWORD }
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = if ($env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER } else { $env:E2E_USER }
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = if ($env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD } else { $env:E2E_PASSWORD }
$env:E2E_BASE_URL = "http://localhost:$Port"
$env:RUN_SCRUM419_LIVE_E2E = '1'
$env:SCRUM419_API_REPO = $ApiRoot
$env:SCRUM419_EMAIL_DISPATCH_DISABLED = '1'
$env:EmailDispatch__EnableDispatchService = 'false'
$env:Logging__EventLog__LogLevel__Default = 'None'
New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null

try {
  & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }
  $stdout = Join-Path $logRoot 'api.stdout.log'
  $stderr = Join-Path $logRoot 'api.stderr.log'
  $apiProcess = Start-Process dotnet -ArgumentList @(
    (Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', $env:E2E_BASE_URL, '--environment', 'Development'
  ) -WorkingDirectory $ApiRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
  $ready = $false
  $attempts = [Math]::Max(1, $TimeoutSeconds * 2)
  foreach ($attempt in 1..$attempts) {
    if ($apiProcess.HasExited) { throw "API terminó antes de tiempo; revise $stderr" }
    try {
      if ((Invoke-WebRequest -UseBasicParsing -Uri "$($env:E2E_BASE_URL)/swagger/index.html" -TimeoutSec 2).StatusCode -eq 200) {
        $ready = $true
        break
      }
    } catch { Start-Sleep -Milliseconds 500 }
  }
  if (-not $ready) { throw "API no disponible en $TimeoutSeconds segundos" }
  Push-Location $coreRoot
  try {
    & node --test --test-force-exit Tools/e2e-agent/test/scrum419WorkflowTokenVersion.live.e2e.test.js
    if ($LASTEXITCODE -ne 0) { throw "E2E SCRUM-419 falló: $LASTEXITCODE" }
  } finally { Pop-Location }
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  Remove-Item Env:E2E_PASSWORD, Env:E2E_USER,
    Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_USER,
    Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER,
    Env:E2E_BASE_URL, Env:RUN_SCRUM419_LIVE_E2E, Env:SCRUM419_API_REPO,
    Env:SCRUM419_WORKFLOW_CONNECTION_STRING, Env:SCRUM419_EMAIL_DISPATCH_DISABLED,
    Env:EmailDispatch__EnableDispatchService, Env:Logging__EventLog__LogLevel__Default -ErrorAction SilentlyContinue
}

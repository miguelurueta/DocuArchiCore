param(
  [int]$Port = 5009,
  [string]$ApiRoot = '',
  [string]$User = '',
  [int]$TaskId = 0,
  [switch]$PromptPassword,
  [switch]$PreflightOnly
)

$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $workspaceRoot 'DocuArchi.Api' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum379-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum379-live-logs'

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

$resolvedUser = if ($User) { $User } elseif ($env:E2E_USER) { $env:E2E_USER } else { Read-Host 'Usuario E2E Workflow' }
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
$env:RUN_SCRUM379_LIVE_E2E = '1'
if ($PreflightOnly) { $env:RUN_SCRUM379_PREFLIGHT_ONLY = '1' }
else { Remove-Item Env:RUN_SCRUM379_PREFLIGHT_ONLY -ErrorAction SilentlyContinue }
if ($TaskId -gt 0) { $env:E2E_WORKFLOW_TASK_ID = [string]$TaskId }
else { Remove-Item Env:E2E_WORKFLOW_TASK_ID -ErrorAction SilentlyContinue }

New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null
try {
  & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore --disable-build-servers -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }

  $stdout = Join-Path $logRoot 'api.stdout.log'
  $stderr = Join-Path $logRoot 'api.stderr.log'
  Normalize-ProcessPathEnvironment
  $apiProcess = Start-Process dotnet `
    -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', "http://localhost:$Port") `
    -WorkingDirectory $ApiRoot -WindowStyle Hidden -PassThru `
    -RedirectStandardOutput $stdout -RedirectStandardError $stderr

  $ready = $false
  foreach ($attempt in 1..60) {
    if ($apiProcess.HasExited) { throw "API terminó; revise $stderr" }
    try {
      if ((Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:$Port/swagger/index.html" -TimeoutSec 2).StatusCode -eq 200) {
        $ready = $true
        break
      }
    } catch { Start-Sleep -Milliseconds 500 }
  }
  if (-not $ready) { throw "API no disponible en http://localhost:$Port. Revise $stderr" }

  Push-Location $coreRoot
  try {
    & node --test Tools/e2e-agent/test/scrum379ConectoresFinales.live.e2e.test.js
    $testExit = $LASTEXITCODE
  } finally { Pop-Location }

  $evidence = Join-Path $agentRoot 'reports\scrum-379-conectores-finales-live\summary.json'
  if ($testExit -ne 0) { throw "E2E SCRUM-379 no aprobada: proceso=$testExit. API log: $stderr" }
  if (-not (Test-Path -LiteralPath $evidence)) { throw "No se generó evidencia E2E: $evidence" }
  Get-Content -LiteralPath $evidence
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  $password = $null
  Remove-Item Env:E2E_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD -ErrorAction SilentlyContinue
}

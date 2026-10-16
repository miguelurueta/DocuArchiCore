param([int]$Port = 5024, [string]$ApiRoot = '', [string]$EnvFile = '', [int]$TimeoutSeconds = 240)
$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $coreRoot '.tmp\opsxj\scrum-424\DocuArchi.Api' }
if ([string]::IsNullOrWhiteSpace($EnvFile)) { $EnvFile = Join-Path $agentRoot '.env' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum424-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum424-live-logs'
if (Test-Path -LiteralPath $EnvFile) {
  foreach ($line in Get-Content -LiteralPath $EnvFile) {
    if ($line -match '^\s*#' -or $line -notmatch '^\s*([^=]+)=(.*)$') { continue }
    $name = $matches[1].Trim()
    $value = $matches[2].Trim().Trim('"').Trim("'")
    if ($name -match '^E2E_' -and -not [Environment]::GetEnvironmentVariable($name, 'Process')) {
      [Environment]::SetEnvironmentVariable($name, $value, 'Process')
    }
  }
}
if (-not $env:E2E_USER -or -not $env:E2E_PASSWORD) { throw 'E2E_USER y E2E_PASSWORD son obligatorios en el proceso o EnvFile.' }
if (-not $env:E2E_INSTRUMENTOS_MANAGER_USER) { $env:E2E_INSTRUMENTOS_MANAGER_USER = $env:E2E_USER }
if (-not $env:E2E_INSTRUMENTOS_MANAGER_PASSWORD) { $env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = $env:E2E_PASSWORD }
if (-not $env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = $env:E2E_USER }
if (-not $env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = $env:E2E_PASSWORD }
$env:E2E_BASE_URL = "http://localhost:$Port"
$env:SCRUM424_API_ROOT = $ApiRoot
New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null
try {
  & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }
  $stdout = Join-Path $logRoot 'api.stdout.log'
  $stderr = Join-Path $logRoot 'api.stderr.log'
  $apiProcess = Start-Process dotnet -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', $env:E2E_BASE_URL, '--environment', 'Development') -WorkingDirectory $ApiRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
  $ready = $false
  foreach ($attempt in 1..80) {
    if ($apiProcess.HasExited) { throw "API terminó; revise $stderr" }
    try { if ((Invoke-WebRequest -UseBasicParsing -Uri "$($env:E2E_BASE_URL)/swagger/index.html" -TimeoutSec 2).StatusCode -eq 200) { $ready = $true; break } } catch { Start-Sleep -Milliseconds 500 }
  }
  if (-not $ready) { throw 'API no disponible en 40 segundos.' }
  Push-Location $coreRoot
  try {
    & node --test Tools/e2e-agent/test/scrum424ExpedienteCreationDependencies.live.e2e.test.js
    if ($LASTEXITCODE -ne 0) { throw "E2E falló: $LASTEXITCODE" }
  } finally { Pop-Location }
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  Remove-Item Env:E2E_PASSWORD, Env:E2E_USER, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_USER, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER, Env:E2E_BASE_URL, Env:SCRUM424_API_ROOT -ErrorAction SilentlyContinue
}

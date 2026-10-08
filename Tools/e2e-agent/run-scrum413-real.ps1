param(
  [int]$Port = 5013,
  [string]$ApiRoot = '',
  [string]$ConfigPath = '',
  [string]$EnvFile = ''
)

$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $workspaceRoot 'DocuArchi.Api' }
if ([string]::IsNullOrWhiteSpace($ConfigPath)) { $ConfigPath = Join-Path $agentRoot 'config.local.json' }
if ([string]::IsNullOrWhiteSpace($EnvFile)) { $EnvFile = Join-Path $agentRoot '.env' }

$publishRoot = Join-Path $coreRoot '.tmp\scrum413-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum413-live-logs'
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
if (-not $env:E2E_USER -or -not $env:E2E_PASSWORD) {
  throw 'E2E_USER y E2E_PASSWORD son obligatorios en el proceso o EnvFile.'
}
if (-not (Test-Path -LiteralPath $ConfigPath)) { throw "Config E2E no encontrada: $ConfigPath" }
$env:E2E_INSTRUMENTOS_MANAGER_USER = if ($env:E2E_INSTRUMENTOS_MANAGER_USER) { $env:E2E_INSTRUMENTOS_MANAGER_USER } else { $env:E2E_USER }
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = if ($env:E2E_INSTRUMENTOS_MANAGER_PASSWORD) { $env:E2E_INSTRUMENTOS_MANAGER_PASSWORD } else { $env:E2E_PASSWORD }
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = if ($env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER } else { $env:E2E_USER }
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = if ($env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD } else { $env:E2E_PASSWORD }

$env:E2E_BASE_URL = "http://localhost:$Port"
$env:E2E_CONFIG = [IO.Path]::GetFullPath($ConfigPath)
$env:RUN_SCRUM413_LIVE_E2E = '1'
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:Logging__EventLog__LogLevel__Default = 'None'
New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null

try {
  & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore --disable-build-servers -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }

  $dotnet = (Get-Command dotnet -ErrorAction Stop).Source
  $apiDll = Join-Path $publishRoot 'DocuArchi.Api.dll'
  $startInfo = New-Object System.Diagnostics.ProcessStartInfo
  $startInfo.FileName = $dotnet
  $startInfo.Arguments = "`"$apiDll`" --urls `"$($env:E2E_BASE_URL)`" --environment Development"
  $startInfo.WorkingDirectory = $ApiRoot
  $startInfo.UseShellExecute = $false
  $startInfo.CreateNoWindow = $true
  $apiProcess = [System.Diagnostics.Process]::Start($startInfo)

  $ready = $false
  foreach ($attempt in 1..90) {
    if ($apiProcess.HasExited) { throw "API terminó antes del E2E; exitCode=$($apiProcess.ExitCode)" }
    try {
      $response = Invoke-WebRequest -UseBasicParsing -Uri "$($env:E2E_BASE_URL)/swagger/index.html" -TimeoutSec 2
      if ($response.StatusCode -eq 200) { $ready = $true; break }
    } catch {
      Start-Sleep -Milliseconds 500
    }
  }
  if (-not $ready) { throw 'API no disponible después de 45 segundos.' }

  Push-Location $coreRoot
  try {
    $testLog = Join-Path $logRoot 'e2e.stdout.log'
    & npm.cmd --prefix Tools/e2e-agent run e2e:scrum413 2>&1 | Tee-Object -FilePath $testLog
    $testExit = $LASTEXITCODE
  } finally {
    Pop-Location
  }

  $evidence = Join-Path $agentRoot 'reports\scrum-413-editor-document-lifecycle-live\summary.json'
  if ($testExit -ne 0) { throw "E2E SCRUM-413 no aprobada: proceso=$testExit; revise $testLog" }
  if (-not (Test-Path -LiteralPath $evidence)) { throw 'No se generó evidencia E2E SCRUM-413.' }
  Write-Host "Resultado SCRUM-413: APROBADO`nEvidencia: $evidence" -ForegroundColor Green
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  Remove-Item Env:E2E_PASSWORD, Env:E2E_CONFIG, Env:RUN_SCRUM413_LIVE_E2E, `
    Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD, `
    Env:Logging__EventLog__LogLevel__Default -ErrorAction SilentlyContinue
  Write-Host 'API aislada detenida y credencial retirada del proceso.'
}

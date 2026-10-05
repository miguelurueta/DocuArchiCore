param(
  [int]$Port = 5011,
  [string]$ApiRoot = '',
  [int]$Concurrency = 20
)

$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $workspaceRoot 'DocuArchi.Api' }

$publishRoot = Join-Path $coreRoot '.tmp\scrum411-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum411-live-logs'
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

if (-not $env:E2E_USER -or -not $env:E2E_PASSWORD) {
  throw 'E2E_USER y E2E_PASSWORD son obligatorios; defínalos en el proceso o en Tools/e2e-agent/.env.'
}
if ($Concurrency -lt 2 -or $Concurrency -gt 50) {
  throw 'Concurrency debe estar entre 2 y 50.'
}

$env:E2E_BASE_URL = "http://localhost:$Port"
$env:E2E_CONCURRENCY = [string]$Concurrency
$env:E2E_INSTRUMENTOS_MANAGER_USER = if ($env:E2E_INSTRUMENTOS_MANAGER_USER) { $env:E2E_INSTRUMENTOS_MANAGER_USER } else { $env:E2E_USER }
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = if ($env:E2E_INSTRUMENTOS_MANAGER_PASSWORD) { $env:E2E_INSTRUMENTOS_MANAGER_PASSWORD } else { $env:E2E_PASSWORD }
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = if ($env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER } else { $env:E2E_USER }
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = if ($env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD) { $env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD } else { $env:E2E_PASSWORD }
New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null

try {
  & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore --disable-build-servers -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }

  $stdout = Join-Path $logRoot 'api.stdout.log'
  $stderr = Join-Path $logRoot 'api.stderr.log'
  $apiProcess = Start-Process dotnet `
    -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', $env:E2E_BASE_URL) `
    -WorkingDirectory $ApiRoot `
    -WindowStyle Hidden `
    -PassThru `
    -RedirectStandardOutput $stdout `
    -RedirectStandardError $stderr

  $ready = $false
  foreach ($attempt in 1..90) {
    if ($apiProcess.HasExited) { throw "API terminó antes del E2E; revise $stderr" }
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
    & npm.cmd --prefix Tools/e2e-agent run e2e:scrum411 2>&1 | Tee-Object -FilePath $testLog
    $testExit = $LASTEXITCODE
  } finally {
    Pop-Location
  }

  $evidence = Join-Path $agentRoot 'reports\scrum-411-editor-image-content-live\summary.json'
  if ($testExit -ne 0) { throw "E2E SCRUM-411 no aprobada: proceso=$testExit; revise $testLog" }
  if (-not (Test-Path -LiteralPath $evidence)) { throw 'No se generó evidencia E2E SCRUM-411.' }
  Write-Host "Resultado SCRUM-411: APROBADO`nEvidencia: $evidence" -ForegroundColor Green
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  Remove-Item Env:E2E_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD -ErrorAction SilentlyContinue
  Write-Host 'API aislada detenida y credencial retirada del proceso.'
}

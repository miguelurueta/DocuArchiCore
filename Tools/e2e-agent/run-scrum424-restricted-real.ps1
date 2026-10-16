param([int]$Port = 5025, [string]$ApiRoot = '', [string]$EnvFile = '', [int]$TimeoutSeconds = 240)
$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $coreRoot '.tmp\opsxj\scrum-424\DocuArchi.Api' }
if ([string]::IsNullOrWhiteSpace($EnvFile)) { $EnvFile = Join-Path $agentRoot '.env' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum424-restricted-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum424-restricted-live-logs'
$resultFile = Join-Path $coreRoot '.tmp\scrum424-restricted-tty-result.json'

function Read-Secret([string]$Prompt) {
  $secure = Read-Host $Prompt -AsSecureString
  $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
  try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer) }
  finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer) }
}

if (Test-Path -LiteralPath $EnvFile) {
  foreach ($line in Get-Content -LiteralPath $EnvFile) {
    if ($line -match '^\s*#' -or $line -notmatch '^\s*([^=]+)=(.*)$') { continue }
    $name = $matches[1].Trim(); $value = $matches[2].Trim().Trim('"').Trim("'")
    if ($name -match '^E2E_' -and -not [Environment]::GetEnvironmentVariable($name, 'Process')) { [Environment]::SetEnvironmentVariable($name, $value, 'Process') }
  }
}
if (-not $env:E2E_USER -or -not $env:E2E_PASSWORD) { throw 'E2E_USER y E2E_PASSWORD manager son obligatorios en EnvFile.' }
$restrictedUser = Read-Host 'Usuario real restringido/sin permiso de creación (documentado: carolina.cruz)'
if ([string]::IsNullOrWhiteSpace($restrictedUser)) { throw 'El usuario restringido es obligatorio; no se aplican valores supuestos.' }
if ($restrictedUser.Trim().Equals($env:E2E_USER.Trim(), [StringComparison]::OrdinalIgnoreCase)) {
  throw 'El usuario restringido debe ser distinto del usuario manager configurado en .env.'
}
$restrictedPassword = Read-Secret 'Password del usuario restringido (entrada oculta)'
if ([string]::IsNullOrWhiteSpace($restrictedPassword)) { throw 'El password restringido es obligatorio.' }

$env:E2E_INSTRUMENTOS_MANAGER_USER = $env:E2E_USER
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = $env:E2E_PASSWORD
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = $restrictedUser
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = $restrictedPassword
$env:E2E_BASE_URL = "http://localhost:$Port"
$env:SCRUM424_API_ROOT = $ApiRoot
New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null
$result = [ordered]@{ completedAtUtc = $null; status = 'failed'; evidence = 'Tools/e2e-agent/reports/scrum-424-restricted-scope-live/summary.json'; error = $null }
try {
  & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }
  $stdout = Join-Path $logRoot 'api.stdout.log'; $stderr = Join-Path $logRoot 'api.stderr.log'
  $apiProcess = Start-Process dotnet -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', $env:E2E_BASE_URL, '--environment', 'Development') -WorkingDirectory $ApiRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
  $ready = $false
  foreach ($attempt in 1..80) {
    if ($apiProcess.HasExited) { throw "API terminó; revise $stderr" }
    try { if ((Invoke-WebRequest -UseBasicParsing -Uri "$($env:E2E_BASE_URL)/swagger/index.html" -TimeoutSec 2).StatusCode -eq 200) { $ready = $true; break } } catch { Start-Sleep -Milliseconds 500 }
  }
  if (-not $ready) { throw 'API no disponible en 40 segundos.' }
  Push-Location $coreRoot
  try {
    & node --test Tools/e2e-agent/test/scrum424RestrictedScope.live.e2e.test.js
    if ($LASTEXITCODE -ne 0) { throw "E2E restringida falló: $LASTEXITCODE" }
  } finally { Pop-Location }
  $evidenceFile = Join-Path $agentRoot 'reports\scrum-424-restricted-scope-live\summary.json'
  if (-not (Test-Path -LiteralPath $evidenceFile)) { throw 'No se generó evidencia E2E restringida.' }
  $evidence = Get-Content -LiteralPath $evidenceFile -Raw | ConvertFrom-Json
  if ($evidence.status -ne 'passed') { throw "Evidencia E2E no aprobada: $($evidence.status)" }
  $result.status = 'passed'
  Write-Host "`nSCRUM-424 alcance restringido: APROBADO" -ForegroundColor Green
  Get-Content -LiteralPath $evidenceFile
} catch {
  $result.error = $_.Exception.Message
  Write-Host "`nSCRUM-424 alcance restringido: FALLÓ - $($result.error)" -ForegroundColor Red
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  $result.completedAtUtc = [DateTime]::UtcNow.ToString('o')
  $result | ConvertTo-Json | Set-Content -LiteralPath $resultFile -Encoding UTF8
  $restrictedPassword = $null
  Remove-Item Env:E2E_PASSWORD, Env:E2E_USER, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_USER, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER, Env:E2E_BASE_URL, Env:SCRUM424_API_ROOT -ErrorAction SilentlyContinue
  Write-Host "API detenida; credenciales retiradas del proceso. Resultado: $resultFile"
  Read-Host 'Presiona Enter para cerrar esta ventana'
}

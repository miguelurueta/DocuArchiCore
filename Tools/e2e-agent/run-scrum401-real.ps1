param([int]$Port = 5005, [string]$ApiRoot = '', [int]$TimeoutSeconds = 180)
$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $workspaceRoot 'DocuArchi.Api' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum401-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum401-live-logs'
function Read-Secret([string]$Prompt) { $s = Read-Host $Prompt -AsSecureString; $p = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($s); try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($p) } finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($p) } }
$managerUser = if ($env:E2E_INSTRUMENTOS_MANAGER_USER) { $env:E2E_INSTRUMENTOS_MANAGER_USER } else { Read-Host 'Usuario autorizado (LUZ.AGUILERA)' }
if ([string]::IsNullOrWhiteSpace($managerUser)) { $managerUser = 'LUZ.AGUILERA' }
$managerPassword = if ($env:E2E_INSTRUMENTOS_MANAGER_PASSWORD) { $env:E2E_INSTRUMENTOS_MANAGER_PASSWORD } else { Read-Secret 'Password usuario autorizado' }
$env:E2E_USER = $managerUser; $env:E2E_PASSWORD = $managerPassword
$env:E2E_INSTRUMENTOS_MANAGER_USER = $managerUser; $env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = $managerPassword
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = $managerUser; $env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = $managerPassword
$env:E2E_BASE_URL = "http://localhost:$Port"
New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null
try {
  & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore --disable-build-servers -p:OutDir="$publishRoot\"
  if ($LASTEXITCODE -ne 0) { throw "Build API falló: $LASTEXITCODE" }
  $stdout = Join-Path $logRoot 'api.stdout.log'; $stderr = Join-Path $logRoot 'api.stderr.log'
  $apiProcess = Start-Process dotnet -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', "http://localhost:$Port") -WorkingDirectory $ApiRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
  $ready = $false
  foreach ($attempt in 1..60) { if ($apiProcess.HasExited) { throw "API terminó; revise $stderr" }; try { if ((Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:$Port/swagger/index.html" -TimeoutSec 2).StatusCode -eq 200) { $ready = $true; break } } catch { Start-Sleep -Milliseconds 500 } }
  if (-not $ready) { throw 'API no disponible en 30 segundos.' }
  Push-Location $coreRoot
  try {
    $testLog = Join-Path $logRoot 'e2e.stdout.log'
    & node --test Tools/e2e-agent/test/scrum401CrearExpediente.live.e2e.test.js 2>&1 | Tee-Object -FilePath $testLog
    $testExit = $LASTEXITCODE
  } finally { Pop-Location }
  $evidence = Join-Path $agentRoot 'reports\scrum-401-crear-expediente-live\summary.json'
  if ($testExit -ne 0) { throw "E2E no aprobada: proceso=$testExit" }
  if (-not (Test-Path $evidence)) { throw 'No se generó evidencia E2E.' }
  Write-Host "`nContrato de salida real validado:" -ForegroundColor Cyan
  Get-Content $evidence
  Write-Host "`nResultado SCRUM-401: APROBADO`nEvidencia: $evidence" -ForegroundColor Green
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  $managerPassword = $null
  Remove-Item Env:E2E_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD -ErrorAction SilentlyContinue
  Write-Host 'API aislada detenida y credenciales retiradas.'
  Read-Host 'Presiona Enter para cerrar'
}

param([int]$Port = 5007, [string]$ApiRoot = '', [string]$User = '', [int]$TaskId = 0, [switch]$PromptPassword)
$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $workspaceRoot 'DocuArchi.Api' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum407-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum407-live-logs'
function Read-Secret([string]$Prompt) { $s = Read-Host $Prompt -AsSecureString; $p = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($s); try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($p) } finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($p) } }
$envFile = Join-Path $agentRoot '.env'
if (Test-Path -LiteralPath $envFile) {
  foreach ($line in Get-Content -LiteralPath $envFile) {
    if ($line -match '^\s*#' -or $line -notmatch '^\s*([^=]+)=(.*)$') { continue }
    $name = $matches[1].Trim(); $value = $matches[2].Trim().Trim('"').Trim("'")
    if ($name -match '^E2E_' -and -not [Environment]::GetEnvironmentVariable($name, 'Process')) {
      [Environment]::SetEnvironmentVariable($name, $value, 'Process')
    }
  }
}
$user = if (-not [string]::IsNullOrWhiteSpace($User)) { $User } elseif ($env:E2E_USER) { $env:E2E_USER } else { Read-Host 'Usuario autorizado Workflow' }
if ([string]::IsNullOrWhiteSpace($user)) { $user = 'LUZ.AGUILERA' }
$password = if (-not $PromptPassword -and $env:E2E_PASSWORD) { $env:E2E_PASSWORD } else { Read-Secret 'Password usuario autorizado' }
$env:E2E_USER = $user
$env:E2E_PASSWORD = $password
$env:E2E_INSTRUMENTOS_MANAGER_USER = $user
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = $password
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = $user
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = $password
$env:E2E_BASE_URL = "http://localhost:$Port"
if ($TaskId -gt 0) { $env:E2E_WORKFLOW_TASK_ID = [string]$TaskId }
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
    & node --test Tools/e2e-agent/test/scrum407ListaDocumentosWorkflow.live.e2e.test.js 2>&1 | Tee-Object -FilePath $testLog
    $testExit = $LASTEXITCODE
  } finally { Pop-Location }
  $evidence = Join-Path $agentRoot 'reports\scrum-407-lista-documentos-workflow-live\summary.json'
  if ($testExit -ne 0) { throw "E2E no aprobada: proceso=$testExit" }
  if (-not (Test-Path $evidence)) { throw 'No se generó evidencia E2E.' }
  Write-Host "`nContrato real validado:" -ForegroundColor Cyan
  Get-Content $evidence
  Write-Host "`nResultado SCRUM-407: APROBADO`nEvidencia: $evidence" -ForegroundColor Green
} finally {
  if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
  $password = $null
  Remove-Item Env:E2E_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD -ErrorAction SilentlyContinue
  Write-Host 'API aislada detenida y credenciales retiradas.'
  Read-Host 'Presiona Enter para cerrar'
}

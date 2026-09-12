param([int]$Port = 5003, [string]$ApiRoot = '')

$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $workspaceRoot 'DocuArchi.Api' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum397-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum397-live-logs'

function Read-Secret([string]$Prompt) {
    $secure = Read-Host $Prompt -AsSecureString
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer) }
}

$managerUser = Read-Host 'Usuario manager (LUZ.AGUILERA)'
if ([string]::IsNullOrWhiteSpace($managerUser)) { $managerUser = 'LUZ.AGUILERA' }
$managerPassword = Read-Secret 'Password manager'
$env:E2E_USER = $managerUser
$env:E2E_PASSWORD = $managerPassword
$env:E2E_INSTRUMENTOS_MANAGER_USER = $managerUser
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = $managerPassword
# config.local.json se resuelve completo antes de seleccionar el perfil manager.
# Estos placeholders satisfacen el perfil no usado sin solicitar otra credencial.
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = $managerUser
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = $managerPassword
$env:E2E_BASE_URL = "http://localhost:$Port"
$env:RUN_SCRUM397_LIVE_E2E = '1'
$env:SCRUM397_API_ROOT = $ApiRoot

New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null
try {
    Write-Host 'Compilando API integrada aislada para SCRUM-397...'
    & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore -p:OutDir="$publishRoot\"
    if ($LASTEXITCODE -ne 0) { throw "Build API falló con código $LASTEXITCODE" }
    $stdout = Join-Path $logRoot 'api.stdout.log'
    $stderr = Join-Path $logRoot 'api.stderr.log'
    Write-Host "Iniciando API integrada en localhost:$Port..."
    $apiProcess = Start-Process dotnet -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', "http://localhost:$Port") -WorkingDirectory $ApiRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr
    $ready = $false
    foreach ($attempt in 1..60) {
        if ($apiProcess.HasExited) { throw "La API terminó antes de estar disponible. Revise $stderr" }
        try {
            $response = Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:$Port/swagger/index.html" -TimeoutSec 2
            if ($response.StatusCode -eq 200) { $ready = $true; break }
        } catch { Start-Sleep -Milliseconds 500 }
    }
    if (-not $ready) { throw 'La API no estuvo disponible dentro de 30 segundos.' }
    Write-Host 'Ejecutando E2E real TRD/TVD, colección vacía, errores y comparación con MySQL...'
    Push-Location $coreRoot
    try { & node --test Tools/e2e-agent/test/scrum397Ciclos.live.e2e.test.js; $testExit = $LASTEXITCODE }
    finally { Pop-Location }
    $evidence = Join-Path $agentRoot 'reports\scrum-397-ciclos-live\summary.json'
    if (Test-Path $evidence) { Write-Host "`nContrato de salida real:"; Get-Content $evidence; Write-Host "`nEvidencia: $evidence" }
    if ($testExit -ne 0) { throw "E2E SCRUM-397 falló con código de salida $testExit" }
    Write-Host "`nResultado SCRUM-397: APROBADO"
}
catch { Write-Host "`nResultado SCRUM-397: NO APROBADO" -ForegroundColor Red; Write-Host $_.Exception.Message -ForegroundColor Red }
finally {
    if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
    $managerPassword = $null
    Remove-Item Env:E2E_USER, Env:E2E_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_USER, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER, Env:E2E_BASE_URL, Env:RUN_SCRUM397_LIVE_E2E, Env:SCRUM397_API_ROOT -ErrorAction SilentlyContinue
    Write-Host 'API aislada detenida y credenciales retiradas del proceso.'
    Read-Host 'Presiona Enter para cerrar'
}

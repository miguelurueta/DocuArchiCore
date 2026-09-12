param([int]$Port = 5002)

$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
$apiRoot = Join-Path $workspaceRoot 'DocuArchi.Api'
$publishRoot = Join-Path $coreRoot '.tmp\scrum396-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum396-live-logs'

function Read-Secret([string]$Prompt) {
    $secure = Read-Host $Prompt -AsSecureString
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer) }
}

$managerUser = Read-Host 'Usuario manager (LUZ.AGUILERA)'
if ([string]::IsNullOrWhiteSpace($managerUser)) { $managerUser = 'LUZ.AGUILERA' }
$managerPassword = Read-Secret 'Password manager'
$restrictedUser = Read-Host 'Usuario restringido (carolina.cruz)'
if ([string]::IsNullOrWhiteSpace($restrictedUser)) { $restrictedUser = 'carolina.cruz' }
$restrictedPassword = Read-Secret 'Password usuario restringido'

$env:E2E_USER = $managerUser
$env:E2E_PASSWORD = $managerPassword
$env:E2E_INSTRUMENTOS_MANAGER_USER = $managerUser
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = $managerPassword
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = $restrictedUser
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = $restrictedPassword
$env:E2E_BASE_URL = "http://localhost:$Port"
$env:RUN_SCRUM396_LIVE_E2E = '1'
$env:SCRUM396_TEMP_ADDITIONAL_AREA = '44'

New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null
try {
    Write-Host "Compilando API integrada aislada para SCRUM-396..."
    & dotnet build (Join-Path $apiRoot 'DocuArchi.Api.csproj') --no-restore -p:OutDir="$publishRoot\"
    if ($LASTEXITCODE -ne 0) { throw "Build API falló con código $LASTEXITCODE" }

    $stdout = Join-Path $logRoot 'api.stdout.log'
    $stderr = Join-Path $logRoot 'api.stderr.log'
    Write-Host "Iniciando API integrada en localhost:$Port..."
    $apiProcess = Start-Process dotnet -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', "http://localhost:$Port") `
        -WorkingDirectory $apiRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdout -RedirectStandardError $stderr

    $ready = $false
    foreach ($attempt in 1..60) {
        if ($apiProcess.HasExited) { throw "La API terminó antes de estar disponible. Revise $stderr" }
        try {
            $response = Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:$Port/swagger/index.html" -TimeoutSec 2
            if ($response.StatusCode -eq 200) { $ready = $true; break }
        } catch { Start-Sleep -Milliseconds 500 }
    }
    if (-not $ready) { throw 'La API no estuvo disponible dentro de 30 segundos.' }

    Write-Host 'Ejecutando E2E real manager/restringido, TRD/TVD y comparación con MySQL...'
    Push-Location $coreRoot
    try {
        $testProcess = Start-Process node -ArgumentList @('--test', 'Tools/e2e-agent/test/scrum396Series.live.e2e.test.js') -NoNewWindow -PassThru
        if (-not $testProcess.WaitForExit(180000)) {
            Stop-Process -Id $testProcess.Id -Force
            throw 'E2E excedió el timeout global de 180 segundos.'
        }
        $testProcess.Refresh()
        $testExit = $testProcess.ExitCode
    }
    finally { Pop-Location }

    $evidence = Join-Path $agentRoot 'reports\scrum-396-series-live\summary.json'
    if (Test-Path $evidence) {
        Write-Host "`nContrato de salida real:"
        Get-Content $evidence
        Write-Host "`nEvidencia: $evidence"
        if ($null -eq $testExit) {
            $evidenceStatus = (Get-Content $evidence -Raw | ConvertFrom-Json).status
            $testExit = if ($evidenceStatus -eq 'passed') { 0 } else { 1 }
        }
    }
    if ($testExit -ne 0) { throw "E2E SCRUM-396 falló con código de salida $testExit" }
    Write-Host "`nResultado SCRUM-396: APROBADO"
}
catch {
    Write-Host "`nResultado SCRUM-396: NO APROBADO" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
}
finally {
    if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
    $managerPassword = $null
    $restrictedPassword = $null
    Remove-Item Env:E2E_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD, Env:SCRUM396_TEMP_ADDITIONAL_AREA -ErrorAction SilentlyContinue
    Write-Host 'API aislada detenida y credenciales retiradas del proceso.'
    Read-Host 'Presiona Enter para cerrar'
}

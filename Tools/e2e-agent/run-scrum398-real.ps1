param([int]$Port = 5004, [string]$ApiRoot = '')

$ErrorActionPreference = 'Stop'
$agentRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$coreRoot = Split-Path -Parent (Split-Path -Parent $agentRoot)
$workspaceRoot = Split-Path -Parent $coreRoot
if ([string]::IsNullOrWhiteSpace($ApiRoot)) { $ApiRoot = Join-Path $workspaceRoot 'DocuArchi.Api' }
$publishRoot = Join-Path $coreRoot '.tmp\scrum398-live-api'
$logRoot = Join-Path $coreRoot '.tmp\scrum398-live-logs'

function Read-Secret([string]$Prompt) {
    $secure = Read-Host $Prompt -AsSecureString
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
    try { [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer) }
}

$user = Read-Host 'Usuario E2E autorizado'
$password = Read-Secret 'Password E2E'
$env:E2E_USER = $user
$env:E2E_PASSWORD = $password
$env:E2E_INSTRUMENTOS_MANAGER_USER = $user
$env:E2E_INSTRUMENTOS_MANAGER_PASSWORD = $password
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER = $user
$env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD = $password
$env:E2E_BASE_URL = "http://localhost:$Port"
$env:SCRUM398_API_ROOT = $ApiRoot
New-Item -ItemType Directory -Force -Path $publishRoot, $logRoot | Out-Null
$apiProcess = $null
try {
    & dotnet build (Join-Path $ApiRoot 'DocuArchi.Api.csproj') --no-restore -p:OutDir="$publishRoot\"
    if ($LASTEXITCODE -ne 0) { throw "Build API falló con código $LASTEXITCODE" }
    $apiProcess = Start-Process dotnet -ArgumentList @((Join-Path $publishRoot 'DocuArchi.Api.dll'), '--urls', "http://localhost:$Port") -WorkingDirectory $ApiRoot -WindowStyle Hidden -PassThru -RedirectStandardOutput (Join-Path $logRoot 'api.stdout.log') -RedirectStandardError (Join-Path $logRoot 'api.stderr.log')
    $ready = $false
    foreach ($attempt in 1..60) {
        if ($apiProcess.HasExited) { throw 'La API terminó antes de estar disponible.' }
        try { if ((Invoke-WebRequest -UseBasicParsing -Uri "http://localhost:$Port/swagger/index.html" -TimeoutSec 2).StatusCode -eq 200) { $ready = $true; break } }
        catch { Start-Sleep -Milliseconds 500 }
    }
    if (-not $ready) { throw 'La API no estuvo disponible dentro de 30 segundos.' }
    Push-Location $coreRoot
    try { & npm.cmd --prefix Tools/e2e-agent test -- test/scrum398RetencionInstrumentos.live.e2e.test.js; if ($LASTEXITCODE -ne 0) { throw "E2E falló con código $LASTEXITCODE" } }
    finally { Pop-Location }
    Write-Host 'Resultado SCRUM-398 E2E: APROBADO'
}
finally {
    if ($apiProcess -and -not $apiProcess.HasExited) { Stop-Process -Id $apiProcess.Id -Force }
    $password = $null
    Remove-Item Env:E2E_USER, Env:E2E_PASSWORD, Env:E2E_INSTRUMENTOS_MANAGER_USER, Env:E2E_INSTRUMENTOS_MANAGER_PASSWORD, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_USER, Env:E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD, Env:E2E_BASE_URL, Env:SCRUM398_API_ROOT -ErrorAction SilentlyContinue
}

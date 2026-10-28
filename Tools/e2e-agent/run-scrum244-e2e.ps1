param([string]$BaseUrl = "http://localhost:5022", [string]$UserName)
$ErrorActionPreference = 'Stop'
$secretNames = @('E2E_USER','E2E_PASSWORD','E2E_OTHER_USER','E2E_OTHER_PASSWORD','E2E_OTHER_COMPANY','RUN_SCRUM244_LIVE_E2E','E2E_BASE_URL','E2E_ID_EMPRESA','E2E_ID_MODULO','E2E_ID_ENTIDAD_NEGOCIO')
$original = @{}
foreach ($name in $secretNames) { $original[$name] = [Environment]::GetEnvironmentVariable($name) }
function Read-PasswordValue([string]$label) {
    $secureValue = Read-Host $label -AsSecureString
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureValue)
    try { return [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer); $secureValue.Dispose() }
}
try {
    Write-Host 'Prueba FROM_EMAIL: crea un correo sintetico en la base de pruebas, verifica replay y rechazos.'
    $env:E2E_ID_EMPRESA = '2'
    $moduleValue = Read-Host 'Modulo [12]'
    $env:E2E_ID_MODULO = if ($moduleValue) { $moduleValue } else { '12' }
    if ([string]::IsNullOrWhiteSpace($UserName)) {
        $env:E2E_USER = Read-Host 'Usuario de la empresa 2'
    } else {
        $env:E2E_USER = $UserName
        Write-Host "Usuario de la prueba: $UserName"
    }
    $env:E2E_PASSWORD = Read-PasswordValue 'Contrasena (oculta)'
    $Host.UI.RawUI.WindowTitle = "SCRUM-245 HTTP | $env:E2E_USER | empresa 2 | modulo $env:E2E_ID_MODULO"
    $env:E2E_ID_ENTIDAD_NEGOCIO = Read-Host 'Identificador del usuario de prueba [automatico]'
    $otherCompany = Read-Host 'ID de otra empresa para aislamiento [Enter si no tienes otra cuenta]'
    if ($otherCompany) {
        $env:E2E_OTHER_COMPANY = $otherCompany
        $env:E2E_OTHER_USER = Read-Host 'Usuario de la otra empresa'
        $env:E2E_OTHER_PASSWORD = Read-PasswordValue 'Contrasena de la otra empresa (oculta)'
    } else {
        $env:E2E_OTHER_COMPANY = $null; $env:E2E_OTHER_USER = $null; $env:E2E_OTHER_PASSWORD = $null
    }
    $env:RUN_SCRUM244_LIVE_E2E = '1'
    $env:E2E_BASE_URL = $BaseUrl
    do {
        Write-Host "Ejecutando HTTP: usuario=$env:E2E_USER; empresa=2; modulo=$env:E2E_ID_MODULO."
        Push-Location $PSScriptRoot
        try { node --test test/scrum244CorreoDispatch.live.e2e.test.js; $runExit = $LASTEXITCODE }
        finally { Pop-Location }
        Write-Host "Resultado: $runExit. Reporte sanitizado en Tools/e2e-agent/reports/scrum245-live-latest.json"
        if ($runExit -eq 0) { break }
        $retry = Read-Host 'R=repetir con los mismos datos, C=corregir modulo/usuario/clave, Enter=terminar y borrar credenciales'
        if ($retry -eq 'C') {
            $moduleValue = Read-Host "Modulo [$env:E2E_ID_MODULO]"
            if ($moduleValue) { $env:E2E_ID_MODULO = $moduleValue }
            $env:E2E_USER = Read-Host 'Usuario de la empresa 2 (respetar mayusculas/minusculas)'
            $env:E2E_PASSWORD = Read-PasswordValue 'Contrasena (oculta)'
        }
    } while ($retry -in @('R','C'))
} finally {
    foreach ($name in $secretNames) { [Environment]::SetEnvironmentVariable($name, $original[$name]) }
}

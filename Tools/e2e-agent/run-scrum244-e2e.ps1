param(
    [string]$BaseUrl = "http://localhost:5022"
)

$ErrorActionPreference = 'Stop'
$user = Read-Host 'Usuario E2E'
$securePassword = Read-Host 'Contraseña E2E' -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
try {
    $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)
    $env:RUN_SCRUM244_LIVE_E2E = '1'
    $env:E2E_BASE_URL = $BaseUrl
    $env:E2E_USER = $user
    $env:E2E_PASSWORD = $password
    npm.cmd test -- test/scrum244CorreoDispatch.live.e2e.test.js
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
    Remove-Item Env:RUN_SCRUM244_LIVE_E2E, Env:E2E_BASE_URL, Env:E2E_USER, Env:E2E_PASSWORD -ErrorAction SilentlyContinue
}

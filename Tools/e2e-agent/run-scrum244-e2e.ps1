param(
    [string]$BaseUrl = "http://localhost:5022"
)

$ErrorActionPreference = 'Stop'
$user = Read-Host 'Usuario E2E'
$securePassword = Read-Host 'Contraseña E2E' -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)
$codigo = Read-Host 'CodigoProceso [LOGIN_OTP]'
$entidad = Read-Host 'EntidadNegocio [usuarios]'
$idEntidad = Read-Host 'IdEntidadNegocio (id_Remit_Dest_Int de remit_dest_interno)'
$radicado = Read-Host 'NumeroRadicado [opcional]'
$from = Read-Host 'FromEmail'
$to = Read-Host 'Destinatario(s), separados por coma'
$subject = Read-Host 'Asunto'
$textBody = Read-Host 'Contenido'
try {
    $password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)
    $env:RUN_SCRUM244_LIVE_E2E = '1'
    $env:E2E_BASE_URL = $BaseUrl
    $env:E2E_USER = $user
    $env:E2E_PASSWORD = $password
    $env:E2E_CODIGO_PROCESO = if($codigo){$codigo}else{'LOGIN_OTP'}
    $env:E2E_ENTIDAD_NEGOCIO = if($entidad){$entidad}else{'usuarios'}
    $env:E2E_ID_ENTIDAD_NEGOCIO = $idEntidad
    $env:E2E_NUMERO_RADICADO = $radicado
    $env:E2E_FROM_EMAIL = $from
    $env:E2E_TO_EMAILS = $to
    $env:E2E_SUBJECT = $subject
    $env:E2E_TEXT_BODY = $textBody
    npm.cmd test -- test/scrum244CorreoDispatch.live.e2e.test.js
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
    Remove-Item Env:RUN_SCRUM244_LIVE_E2E, Env:E2E_BASE_URL, Env:E2E_USER, Env:E2E_PASSWORD -ErrorAction SilentlyContinue
}

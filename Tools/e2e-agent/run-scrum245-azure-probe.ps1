param([ValidateSet('publish','lifecycle','consumer','recovery')][string]$Mode = 'publish')
$ErrorActionPreference = 'Stop'
$taskNames = @('SCRUM245_AZURE_CONNECTION','SCRUM245_AZURE_QUEUE','SCRUM245_AZURE_PEEK','SCRUM245_AZURE_ISOLATED','SCRUM245_AZURE_REPORT')
$original = @{}
foreach ($name in $taskNames) { $original[$name] = [Environment]::GetEnvironmentVariable($name) }
try {
    Write-Host 'SCRUM-245: prueba de publicacion en Azure Service Bus, sin API ni envio de correo.'
    Write-Host 'Usa una cola exclusiva de pruebas, con consumidores externos detenidos.'
    if ($Mode -eq 'recovery') {
        if ($env:SCRUM245_MYSQL_ISOLATED -ne '1') { throw 'Inicia con run-scrum245-recovery-e2e.ps1 para usar MySQL desechable.' }
        Write-Host 'Recuperacion real: commit MySQL desechable -> Outbox -> Azure. Sin API, Worker ni proveedor.'
        Write-Host 'Requiere cola y DLQ vacias, permisos Send + Listen. Retira solo el mensaje sintetico propio.'
        Write-Host 'La base temporal se detiene al finalizar; no usa las bases habituales.'
        Write-Host 'Si existe el residuo anterior de esta prueba, solo lo retira si coincide con el reporte y su contenido.'
    } elseif ($Mode -eq 'consumer') {
        Write-Host 'Ejecuta el consumidor real con Azure; repositorio y proveedor simulados, sin envio real.'
        Write-Host 'Requiere cola y DLQ vacias, Send + Listen. Prueba exito, reintento y DLQ tras agotar intentos.'
        Write-Host 'Solo se retiran mensajes de esta ejecucion. Si falla, revisar residuos en el reporte.'
    } elseif ($Mode -eq 'lifecycle') {
        Write-Host 'Prueba ACK, Abandon/reentrega y DLQ explicita con permisos Send + Listen.'
        Write-Host 'Se retiran los mensajes de esta prueba y el mensaje sintetico anterior identificado por su reporte.'
        Write-Host 'Si encuentra mensajes ajenos o DLQ ocupada, se detiene. No activa el Worker.'
    } else {
        Write-Host 'Se publicara un mensaje sintetico sin referencia valida de Outbox. Quedara en la cola.'
    }
    $confirmation = Read-Host 'Es una cola exclusiva de pruebas sin consumidores activos? Escribe SI para continuar'
    if ($confirmation -ne 'SI') { Write-Host 'Prueba no ejecutada.'; return }
    $env:SCRUM245_AZURE_ISOLATED = '1'
    $env:SCRUM245_AZURE_QUEUE = Read-Host 'Nombre exacto de la cola de pruebas'
    if ([string]::IsNullOrWhiteSpace($env:SCRUM245_AZURE_QUEUE)) { throw 'Falta el nombre de la cola.' }
    $secureValue = Read-Host 'Cadena de conexion Service Bus (oculta; permiso Send)' -AsSecureString
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureValue)
    try { $env:SCRUM245_AZURE_CONNECTION = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer); $secureValue.Dispose() }
    $peek = if ($Mode -in @('lifecycle','consumer','recovery')) { 'S' } else { Read-Host 'La conexion tambien tiene permiso Listen para verificar el mensaje con Peek? [S/N]' }
    $env:SCRUM245_AZURE_PEEK = if ($peek -eq 'S') { '1' } else { '0' }
    $reportName = if ($Mode -eq 'recovery') { 'scrum245-azure-recovery-latest.json' } elseif ($Mode -eq 'consumer') { 'scrum245-azure-consumer-latest.json' } elseif ($Mode -eq 'lifecycle') { 'scrum245-azure-lifecycle-latest.json' } else { 'scrum245-azure-probe-latest.json' }
    $env:SCRUM245_AZURE_REPORT = Join-Path $PSScriptRoot "reports/$reportName"
    $project = Join-Path $PSScriptRoot 'azure-servicebus-probe/AzureServiceBusProbe.csproj'
    if ($Mode -eq 'recovery') { & dotnet run --project $project --no-build --no-restore -- --recovery }
    elseif ($Mode -eq 'consumer') { & dotnet run --project $project --no-build --no-restore -- --consumer }
    elseif ($Mode -eq 'lifecycle') { & dotnet run --project $project --no-build --no-restore -- --lifecycle }
    else { & dotnet run --project $project --no-build --no-restore }
    $probeExit = $LASTEXITCODE
    Write-Host "Resultado: $probeExit. Reporte sanitizado: $env:SCRUM245_AZURE_REPORT"
} finally {
    foreach ($name in $taskNames) { [Environment]::SetEnvironmentVariable($name, $original[$name]) }
}

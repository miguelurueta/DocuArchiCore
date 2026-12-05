<# .SYNOPSIS Hospeda solo un fixture de sesion sin base de datos; la expiracion artificial no existe en runtime. #>
param([int]$Puerto,[string]$Salida)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../src/Diagnostico.ps1')
. (Join-Path $PSScriptRoot '../src/PlanRbac.ps1')
. (Join-Path $PSScriptRoot '../src/ServidorLocal.ps1')
function Consultar-CatalogoRbac {
    param($Estado,$Solicitud)
    if ($Solicitud.operation -cne 'vencer-sesion') { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    foreach ($sesionPrueba in $Estado.sessions.Values) { $sesionPrueba.expires = [DateTime]::UtcNow.AddSeconds(-1) }
    return @{ vencida = $true }
}
[void][IO.Directory]::CreateDirectory($Salida)
$estado = @{ authority = '127.0.0.1:' + $Puerto; origin = 'http://127.0.0.1:' + $Puerto; bootstrap = (Obtener-SecretoAsistente); bootstrapUsed = $false; bootstrapExpires = [DateTime]::UtcNow.AddSeconds(120); sessions = @{}; packages = @{}; config = @{ connections = @() }; doctor = @{ aprobado = $false; mensaje = 'Fixture sin conexiones DB' }; logPath = (Join-Path $Salida 'operaciones.jsonl'); htmlPath = (Join-Path $PSScriptRoot '../asistente.html'); openBrowser = $false }
Iniciar-ServidorAsistente $estado

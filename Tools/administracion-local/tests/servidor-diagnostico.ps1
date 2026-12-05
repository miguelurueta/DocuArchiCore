<# .SYNOPSIS Hospeda solo fixtures de errores para probar el transporte real, fuera del iniciador productivo. #>
param([int]$Puerto, [string]$Salida)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../src/Diagnostico.ps1')
. (Join-Path $PSScriptRoot '../src/ServidorLocal.ps1')
function Consultar-CatalogoRbac {
    param($Estado, $Solicitud)
    $sensible = "Password=SECRETO-QA SELECT * FROM personas C:\privado\a.txt correo@persona.test"
    switch ($Solicitud.operation) {
        'conocido' { Lanzar-FalloAsistente 'QUERY_TIMEOUT' 'consulta-rbac' 'leer-catalogo' (New-Object TimeoutException $sensible) }
        'desconocido' { throw (New-Object InvalidOperationException ($sensible + ('x' * 20000))) }
        'sin-excepcion' { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'validar-reserva' }
        'secundario' {
            try { Lanzar-FalloAsistente 'QUERY_TIMEOUT' 'consulta-rbac' 'leer-catalogo' (New-Object TimeoutException $sensible) }
            catch { Agregar-FalloSecundario $_.Exception (New-Object IO.IOException $sensible); throw }
        }
        'vencer-sesion' { foreach ($s in $Estado.sessions.Values) { $s.expires = [DateTime]::UtcNow.AddSeconds(-1) }; return @{ vencida = $true } }
        default { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    }
}
[void][IO.Directory]::CreateDirectory($Salida)
$estado = @{ authority = '127.0.0.1:' + $Puerto; origin = 'http://127.0.0.1:' + $Puerto; bootstrap = (Obtener-SecretoAsistente); bootstrapUsed = $false; bootstrapExpires = [DateTime]::UtcNow.AddSeconds(120); sessions = @{}; packages = @{}; logPath = (Join-Path $Salida 'operaciones.jsonl'); htmlPath = (Join-Path $PSScriptRoot '../asistente.html'); openBrowser = $false }
Iniciar-ServidorAsistente $estado

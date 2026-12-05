<# .SYNOPSIS Inyecta causas solo en un harness aislado para verificar las dos fronteras HTTP reales. #>
param([int]$Puerto,[string]$Salida)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../src/Diagnostico.ps1')
. (Join-Path $PSScriptRoot '../src/ServidorLocal.ps1')
function Resolver-FalloPruebaPortable {
    param($Solicitud)
    $sensible = 'Password=SECRETO-PORTABLE SELECT * FROM personas C:\privado\dato.txt persona@qa.test'
    switch ($Solicitud.caso) {
        'conocido' { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-formato' (New-Object FormatException $sensible) }
        'desconocido' { throw (New-Object InvalidOperationException ($sensible + ('x' * 20000) + $sensible)) }
        'sin-excepcion' { $resultado = @{ success = $false; code = 'CONFLICT' }; if (-not $resultado.success) { Lanzar-FalloAsistente $resultado.code 'planificacion' 'comparar-destino' } }
        'secundario' { try { Lanzar-FalloAsistente 'QUERY_TIMEOUT' 'planificacion' 'leer-destino' (New-Object TimeoutException $sensible) } catch { Agregar-FalloSecundario $_.Exception (New-Object IO.IOException $sensible); throw } }
        default { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    }
}
function Validar-PlantillaRbac { param($Solicitud) return Resolver-FalloPruebaPortable $Solicitud }
function Crear-PlanDespliegueRbac { param($Estado,$Sesion,$Solicitud) return Resolver-FalloPruebaPortable $Solicitud }
function Exportar-PaqueteRbac {
    param($Estado,$Sesion,$Solicitud)
    if($Solicitud.caso -in @('legacy','archivo-error')){
        $id=[Guid]::NewGuid().ToString('N');$files=@()
        if($Solicitud.caso -eq 'archivo-error'){$files=@(@{fileId='aplicacion';nombre='02-aplicacion.sql';mediaType='text/plain';sha256=('0'*64)})}
        $public=@{packageId=$id;files=$files};$Estado.packages[$id]=@{sessionId=$Sesion.id;public=$public;root=(Join-Path $Estado.outputRoot $id)}
        return $public
    }
    return Resolver-FalloPruebaPortable $Solicitud
}
[void][IO.Directory]::CreateDirectory($Salida)
$estado = @{ authority = '127.0.0.1:' + $Puerto; origin = 'http://127.0.0.1:' + $Puerto; bootstrap = (Obtener-SecretoAsistente); bootstrapUsed = $false; bootstrapExpires = [DateTime]::UtcNow.AddSeconds(120); sessions = @{}; packages = @{}; outputRoot=$Salida; logPath = (Join-Path $Salida 'operaciones.jsonl'); htmlPath = (Join-Path $PSScriptRoot '../asistente.html'); openBrowser = $false }
Iniciar-ServidorAsistente $estado

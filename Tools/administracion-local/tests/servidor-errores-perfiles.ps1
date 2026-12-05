<# .SYNOPSIS Inyecta causas en las dos fronteras nuevas unicamente en QA; no se importa en el iniciador. #>
param([int]$Puerto,[string]$Salida)
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../src/Diagnostico.ps1')
. (Join-Path $PSScriptRoot '../src/ServidorLocal.ps1')
function Resolver-FalloPruebaPerfil {
    param($Solicitud)
    $sensible='Password=SECRETO-PORTABLE SELECT * FROM personas C:\privado\dato.txt persona@qa.test'
    switch($Solicitud.caso){
        'conocido'{Lanzar-FalloAsistente 'INVALID_REQUEST' 'perfiles' 'validar-contrato' ([FormatException]::new($sensible))}
        'desconocido'{throw [InvalidOperationException]::new($sensible+('x'*20000)+$sensible)}
        'sin-excepcion'{$resultado=@{success=$false;code='CONFLICT'};if(-not $resultado.success){Lanzar-FalloAsistente $resultado.code 'perfiles' 'comparar-estado'}}
        'secundario'{try{Lanzar-FalloAsistente 'QUERY_TIMEOUT' 'perfiles' 'leer-destino' ([TimeoutException]::new($sensible))}catch{Agregar-FalloSecundario $_.Exception ([IO.IOException]::new($sensible));throw}}
        default{Lanzar-FalloAsistente 'INVALID_REQUEST'}
    }
}
function Consultar-PerfilesRbac {param($Estado,$Solicitud);Resolver-FalloPruebaPerfil $Solicitud}
function Consultar-CatalogoPermisosPerfil {param($Estado,$Solicitud);Resolver-FalloPruebaPerfil $Solicitud}
function Crear-PlanPerfilIndependiente {param($Estado,$Sesion,$Solicitud,$RequestId);Resolver-FalloPruebaPerfil $Solicitud}
[void][IO.Directory]::CreateDirectory($Salida)
$estado=@{authority='127.0.0.1:'+$Puerto;origin='http://127.0.0.1:'+$Puerto;bootstrap=(Obtener-SecretoAsistente);bootstrapUsed=$false;bootstrapExpires=[DateTime]::UtcNow.AddSeconds(120);sessions=@{};packages=@{};logPath=(Join-Path $Salida 'operaciones.jsonl');htmlPath=(Join-Path $PSScriptRoot '../asistente.html');openBrowser=$false}
Iniciar-ServidorAsistente $estado

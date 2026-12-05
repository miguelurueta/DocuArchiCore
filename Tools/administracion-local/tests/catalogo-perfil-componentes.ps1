param([string]$Salida)
$ErrorActionPreference='Stop'
foreach($modulo in @('Diagnostico','ConsultasRbac','PlanRbac','PerfilesRbac')){. (Join-Path $PSScriptRoot ('../src/'+$modulo+'.ps1'))}
$solicitud=@{connectionId='qa';perfilCodigo='';page=1;pageSize=25;buscar='';modulo='';estado='ausente'}
$script:aperturas=0
function Obtener-ConexionConfigurada {param($Estado,$Identificador);return @{database='qa'}}
function Abrir-ConexionLectura {
    param($Estado,$Perfil)
    $script:aperturas++
    $conexion=New-Object PSObject
    $conexion|Add-Member ScriptMethod BeginTransaction {param($Aislamiento);$t=New-Object PSObject;$t|Add-Member ScriptMethod Dispose {throw [IO.IOException]::new('SECRETO-TRANSACCION')};return $t}
    $conexion|Add-Member ScriptMethod Dispose {throw [IO.IOException]::new('SECRETO-CONEXION')}
    return $conexion
}
function Leer-MetadatosLectura {param($Conexion,$Perfil,$Estado,$Transaccion);throw [TimeoutException]::new('SECRETO-PRIMARIO')}
$casos=@()
try{Consultar-CatalogoPermisosPerfil @{} $solicitud|Out-Null;throw 'No rechazo timeout'}catch{
    $f=Obtener-FalloControlado $_.Exception
    if($null -eq $f -or $f.Data['AsistenteCodigo'] -ne 'QUERY_TIMEOUT'){throw}
    $secundarios=0;$actual=$_.Exception
    while($null -ne $actual){if($actual.Data.Contains('AsistenteSecundarios')){$secundarios+=$actual.Data['AsistenteSecundarios'].Count};$actual=$actual.InnerException}
    if($secundarios -ne 2){throw 'Se perdieron fallos secundarios de cierre'}
    $respuesta=Crear-RespuestaAsistente -SolicitudId 'qa-catalogo' -Etapa 'perfiles' -Operacion 'explorar-permisos' -Excepcion $_.Exception
    if((Convertir-AJsonAsistente $respuesta) -match 'SECRETO-'){throw 'Se expuso causa sensible'}
    $casos+=@{nombre='catalogo-preserva-timeout-y-dos-fallos-secundarios-sin-exponerlos';resultado='passed'}
}
$inicial=$script:aperturas
foreach($campo in @('pageSize','estado','extra')){
    $s=$solicitud.Clone();switch($campo){'pageSize'{$s.pageSize=201};'estado'{$s.estado='todos'};'extra'{$s.sql='SELECT SECRETO'}}
    try{Consultar-CatalogoPermisosPerfil @{} $s|Out-Null;throw 'No rechazo entrada'}catch{if((Obtener-FalloControlado $_.Exception).Data['AsistenteCodigo'] -ne 'INVALID_REQUEST'){throw}}
}
if($script:aperturas -ne $inicial){throw 'Entrada invalida abrio DB'}
$casos+=@{nombre='contrato-cerrado-estados-y-pagina-validan-antes-de-conectar';resultado='passed'}
if($Salida){[IO.File]::WriteAllText($Salida,(Convertir-AJsonAsistente @{resultado='passed';fechaUtc=[DateTime]::UtcNow.ToString('o');casos=$casos;alcance='Funcion real de catalogo con fallos de transporte/cierre inyectados solo en QA; sin DB.'}))}
Write-Output ('Catalogo componentes: '+$casos.Count+' PASS')

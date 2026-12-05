<# .SYNOPSIS Comprueba solo el SELECT generado de precondiciones en una conexion configurada; nunca ejecuta DML ni scripts del paquete. #>
param([Parameter(Mandatory=$true)][string]$Configuracion,[Parameter(Mandatory=$true)][int]$OperadorGestionId,[string]$ConexionId='',[Parameter(Mandatory=$true)][string]$Evidencia)
$ErrorActionPreference = 'Stop'
foreach ($modulo in @('Diagnostico','ConsultasRbac','PlanRbac','PlantillasRbac','DesplieguesRbac','PaquetesSql','InformesHtml')) { . (Join-Path $PSScriptRoot ('../src/' + $modulo + '.ps1')) }
$conexion = $null; $comando = $null
try {
    $config = Leer-ConfiguracionAsistente $Configuracion
    [void](Comprobar-ProveedorAsistente $config)
    if (-not $ConexionId) { $ConexionId = $config.connections[0].id }
    $estado = @{ config = $config; providerError = $null; plans = @{} }
    $definicion = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '../catalogo/administracion-ocr.json'))
    $publico = Crear-PlanDespliegueRbac $estado @{id='compatibilidad-solo-select'} @{ connectionId=$ConexionId; plantilla=$definicion; operadorGestionId=$OperadorGestionId; motivo='Comprobar compatibilidad SELECT del generador'; asignacion=$null }
    $plan = $estado.plans[$publico.planId]
    $condiciones = @(Crear-CondicionesSnapshotSql $plan @(Obtener-RegistrosPlan $plan))
    $consulta = 'SELECT IF(' + ($condiciones -join ' AND ') + ',1,0) AS precondiciones_ok'
    # La consulta se construye exclusivamente desde el modelo validado; no lee SQL del operador ni archivos ejecutables.
    if (-not $consulta.StartsWith('SELECT IF(')) { throw 'CONSULTA_NO_ADMITIDA' }
    $perfil = Obtener-ConexionConfigurada $estado $ConexionId
    $conexion = Abrir-ConexionLectura $estado $perfil
    $comando = $conexion.CreateCommand(); $comando.CommandTimeout=15; $comando.CommandText=$consulta
    $valor = $comando.ExecuteScalar()
    $resultado = @{ resultado='passed'; fechaUtc=[DateTime]::UtcNow.ToString('o'); mysql=$plan.snapshot.metadata.version; precondicionesOk=([int]$valor -eq 1); soloSelect=$true; dmlEjecutado=$false; transaccionPaqueteEjecutada=$false; alcance='Lectura real y SELECT de precondiciones; no certifica aplicacion DML de 00+02 en este servidor.' }
    [IO.File]::WriteAllText([IO.Path]::GetFullPath($Evidencia),(Convertir-AJsonAsistente $resultado))
    Write-Output (Convertir-AJsonAsistente $resultado)
} catch {
    $controlado = Obtener-FalloControlado $_.Exception
    $codigo = 'UNEXPECTED_READ_FAILURE'; if ($null -ne $controlado) { $codigo = $controlado.Data['AsistenteCodigo'] }
    [IO.File]::WriteAllText([IO.Path]::GetFullPath($Evidencia),(Convertir-AJsonAsistente @{ resultado='failed'; fechaUtc=[DateTime]::UtcNow.ToString('o'); codigo=$codigo; soloSelect=$true; dmlEjecutado=$false; detalle='No se pudo verificar la consulta de precondiciones; no se publica mensaje crudo de proveedor.' }))
    throw 'La comprobacion SELECT no termino. Consulte la evidencia sanitizada.'
} finally { if ($null -ne $comando) { $comando.Dispose() }; if ($null -ne $conexion) { $conexion.Dispose() } }

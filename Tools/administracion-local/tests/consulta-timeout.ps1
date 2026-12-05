<# .SYNOPSIS Prueba el timeout real con SELECT SLEEP, desde el harness y nunca desde HTTP. #>
param([string]$Configuracion)
$ErrorActionPreference = 'Stop'
foreach ($modulo in @('Diagnostico','ConsultasRbac')) { . (Join-Path $PSScriptRoot ('../src/' + $modulo + '.ps1')) }
$config = Leer-ConfiguracionAsistente $Configuracion
[void](Comprobar-ProveedorAsistente $config)
$estado = @{ config = $config; providerError = $null }
$conexion = Abrir-ConexionLectura $estado (Obtener-ConexionConfigurada $estado 'fixture')
try {
    try { [void](Leer-FilasCatalogo $conexion 'SELECT SLEEP(20)' @{}); throw 'No se aplico timeout' }
    catch { $fallo = Obtener-FalloControlado $_.Exception; if ($null -eq $fallo -or $fallo.Data['AsistenteCodigo'] -ne 'QUERY_TIMEOUT') { throw } }
} finally { $conexion.Dispose() }
$otra = Abrir-ConexionLectura $estado (Obtener-ConexionConfigurada $estado 'fixture')
try { $fila = @(Leer-FilasCatalogo $otra 'SELECT 1 AS disponible'); if ($fila[0].disponible -ne 1) { throw 'Recursos no disponibles' } } finally { $otra.Dispose() }
Write-Output 'Timeout real y reapertura SELECT: PASS'

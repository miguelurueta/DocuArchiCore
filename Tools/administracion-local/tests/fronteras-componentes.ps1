<# .SYNOPSIS Comprueba aislamiento, destino DSN y propiedad/vigencia de planes antes de acceder a datos. #>
param([string]$Configuracion)
$ErrorActionPreference = 'Stop'
foreach ($modulo in @('Diagnostico','ConsultasRbac','PlanRbac')) { . (Join-Path $PSScriptRoot ('../src/' + $modulo + '.ps1')) }
function Exigir-Fallo {
    param([scriptblock]$Accion,[string]$Codigo)
    try { [void](& $Accion); throw 'Se acepto una operacion prohibida' }
    catch { $fallo = Obtener-FalloControlado $_.Exception; if ($null -eq $fallo -or $fallo.Data['AsistenteCodigo'] -cne $Codigo) { throw } }
}
$config = Leer-ConfiguracionAsistente $Configuracion
[void](Comprobar-ProveedorAsistente $config)
$estado = @{ config = $config; providerError = $null }
$perfil = $config.connections[0]
$perfil.organizationIsolation = 'shared-database'
Exigir-Fallo { Obtener-ConexionConfigurada $estado 'fixture' } 'SCOPE_INVALID'
$perfil.organizationIsolation = 'dedicated-database'; $base = $perfil.database; $perfil.database = 'base_ajena'
Exigir-Fallo { Abrir-ConexionLectura $estado $perfil } 'SCOPE_INVALID'
$perfil.database = $base
$plan = @{ id = 'a' * 32; sessionId = 'propietario'; revision = 1; expires = [DateTime]::UtcNow.AddSeconds(-1) }
$planes = @{}; $planes[$plan.id] = $plan
Exigir-Fallo { Obtener-PlanSesion @{ plans = $planes } @{ id = 'ajeno' } $plan.id 1 } 'ACCESS_DENIED'
Exigir-Fallo { Obtener-PlanSesion @{ plans = $planes } @{ id = 'propietario' } $plan.id 1 } 'CONFLICT'
Exigir-Fallo { Obtener-PlanSesion @{ plans = $planes } @{ id = 'propietario' } '../archivo' 1 } 'NOT_FOUND'
Write-Output 'Aislamiento, destino DSN, plan ajeno/vencido y traversal: PASS'

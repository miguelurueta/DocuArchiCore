<# .SYNOPSIS Fuerza un fallo despues del primer archivo y comprueba staging, replay y confinamiento local. #>
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../src/Diagnostico.ps1')
. (Join-Path $PSScriptRoot '../src/PaquetesSql.ps1')
$raiz = Join-Path ([IO.Path]::GetTempPath()) ('asistente-exportacion-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($raiz)
$testigo = Join-Path $raiz 'archivo-ajeno.txt'; [IO.File]::WriteAllText($testigo, 'conservar')
$script:planPrueba = @{ id = 'a' * 32; sessionId = 'qa'; revision = 1; fingerprint = 'huella'; snapshot = @{}; model = @{ recorrido = 'nuevo-menu'; applicable = $true }; packageId = $null }
function Obtener-PlanSesion { param($Estado,$Sesion,$PlanId,$Revision) return $script:planPrueba }
function Obtener-PlanPublico { param($Plan) return @{ confirmacionesRequeridas = @{ revisionRevisada = $true } } }
function Obtener-SnapshotAlcancePlanRbac { param($Plan,$Snapshot) return @{} }
function Releer-SnapshotPlan { param($Estado,$Plan) return @{} }
function Crear-InformeHtmlRbac { param($Plan) return '<!doctype html><title>Fixture</title>' }
function Crear-SqlPrevalidacionRbac { param($Plan) return 'START TRANSACTION;' }
function Crear-SqlVerificacionRbac { param($Plan) return 'SELECT 1;' }
function Crear-SqlEnsayoRbac { param($Plan) return ('x' * (11MB)) }
$estado = @{ outputRoot = $raiz; packages = @{} }; $sesion = @{ id = 'qa' }
$solicitud = @{ planId = 'a' * 32; revision = 1; fingerprint = 'huella'; confirmaciones = @{ revisionRevisada = $true } }
try {
    try { [void](Exportar-PaqueteRbac $estado $sesion $solicitud); throw 'Se admitio paquete sobredimensionado' }
    catch { $fallo = Obtener-FalloControlado $_.Exception; if ($null -eq $fallo -or $fallo.Data['AsistenteCodigo'] -ne 'PACKAGE_LIMIT') { throw } }
    if (@(Get-ChildItem -LiteralPath $raiz -Directory).Count -ne 0 -or $estado.packages.Count -ne 0 -or [IO.File]::ReadAllText($testigo) -ne 'conservar') { throw 'Quedo un paquete parcial o se altero un archivo ajeno' }
    function Crear-SqlEnsayoRbac { param($Plan) return "START TRANSACTION;`nROLLBACK;" }
    $primero = Exportar-PaqueteRbac $estado $sesion $solicitud
    $reintento = Exportar-PaqueteRbac $estado $sesion $solicitud
    if ($primero.packageId -cne $reintento.packageId -or $primero.files.Count -ne 5) { throw 'Replay incorrecto' }
    Write-Output 'Staging parcial, limite, conservacion de archivos y replay: PASS'
} finally {
    $resuelta = [IO.Path]::GetFullPath($raiz)
    $temporal = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
    if (-not $resuelta.StartsWith($temporal, [StringComparison]::OrdinalIgnoreCase) -or [IO.Path]::GetFileName($resuelta) -notmatch '^asistente-exportacion-[a-f0-9]{32}$') { throw 'Limpieza fuera del fixture' }
    Remove-Item -LiteralPath $resuelta -Recurse -Force
}

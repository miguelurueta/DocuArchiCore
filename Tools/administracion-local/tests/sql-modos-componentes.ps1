param([string]$Salida)
$ErrorActionPreference='Stop'
foreach($modulo in @('Diagnostico','ConsultasRbac','PlanRbac','PaquetesSql')){. (Join-Path $PSScriptRoot ('../src/'+$modulo+'.ps1'))}
$repoQa=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
$script:raizModosQa=Join-Path $repoQa ('.tmp/sql-modos-componentes-'+[Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($script:raizModosQa)
$script:bloquearCierreQa=$false;$script:recursoBloqueoQa=$null
$script:planModosQa=@{id=('a'*32);revision=1;connectionId='qa';fingerprint=('b'*64);packageId=$null;snapshot=@{qa=1};model=@{recorrido='perfiles';assignment=$null;applicable=$true}}
function Obtener-PlanSesion {param($Estado,$Sesion,$PlanId,$Revision);return $script:planModosQa}
function Obtener-PlanPublico {param($Plan);return @{confirmacionesRequeridas=@{revisionRevisada=$true}}}
function Releer-SnapshotPlan {param($Estado,$Plan);return $Plan.snapshot}
function Obtener-SnapshotAlcancePlanRbac {param($Plan,$Snapshot);return $Snapshot}
function Crear-SqlPrevalidacionRbac {param($Plan);return 'SELECT 1;'}
function Crear-InformeHtmlRbac {param($Plan);return '<html>QA</html>'}
function Crear-SqlEnsayoRbac {param($Plan);return 'ROLLBACK;'}
function Crear-SqlAplicacionRbac {
    param($Plan)
    if($script:bloquearCierreQa){
        $staging=@([IO.Directory]::GetDirectories($script:raizModosQa,'*.staging'))[0]
        $script:recursoBloqueoQa=[IO.File]::Open((Join-Path $staging 'qa-bloqueo'),[IO.FileMode]::Create,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
    }
    Lanzar-FalloAsistente 'QUERY_TIMEOUT' 'exportacion' 'generar-aplicacion' ([TimeoutException]::new('SECRETO-PRIMARIO-QA'))
}
$estado=@{outputRoot=$script:raizModosQa;packages=@{}};$sesion=@{id=('c'*64)};$solicitud=@{planId=$script:planModosQa.id;revision=1;fingerprint=$script:planModosQa.fingerprint;confirmaciones=@{revisionRevisada=$true}};$casos=@()
try{
    foreach($secundario in @($false,$true)){
        $script:bloquearCierreQa=$secundario
        try{Exportar-PaqueteRbac $estado $sesion $solicitud|Out-Null;throw 'Se esperaba fallo de generacion'}catch{
            $excepcion=$_.Exception;$controlado=Obtener-FalloControlado $excepcion
            if($null -eq $controlado -or $controlado.Data['AsistenteCodigo'] -ne 'QUERY_TIMEOUT'){throw}
            $cantidad=0;$actual=$excepcion
            while($null -ne $actual){if($actual.Data.Contains('AsistenteSecundarios')){$cantidad+=$actual.Data['AsistenteSecundarios'].Count};$actual=$actual.InnerException}
            if($cantidad -ne [int]$secundario){throw 'No se preservo la distincion entre causa primaria y limpieza'}
            $respuesta=Crear-RespuestaAsistente $null 'qa-exportacion' 'exportacion' 'generar-aplicacion' $excepcion
            if($respuesta.status -ne 504 -or (Convertir-AJsonAsistente $respuesta).Contains('SECRETO-')){throw 'Diagnostico publico incorrecto'}
            if($estado.packages.Count -ne 0 -or $null -ne $script:planModosQa.packageId){throw 'Se publico paquete parcial'}
            if(-not $secundario -and [IO.Directory]::GetDirectories($script:raizModosQa).Count -ne 0){throw 'No se limpio staging fallido'}
            $casos+=@{nombre=$(if($secundario){'fallo-aplicacion-preserva-primaria-y-secundaria-real-de-limpieza'}else{'fallo-aplicacion-no-publica-parcial-y-limpia-staging'});resultado='passed'}
        }finally{if($null -ne $script:recursoBloqueoQa){$script:recursoBloqueoQa.Dispose();$script:recursoBloqueoQa=$null}}
    }
    if($Salida){[IO.File]::WriteAllText($Salida,(Convertir-AJsonAsistente @{resultado='passed';fechaUtc=[DateTime]::UtcNow.ToString('o');casos=$casos;alcance='Exportar-PaqueteRbac real; generadores/contexto sustituidos solo en QA. Falla la alternativa de aplicacion y, en el segundo caso, limpieza IO real con archivo bloqueado. Sin DB.'}))}
    Write-Output ('Modos SQL componentes: '+$casos.Count+' PASS')
}finally{
    if($null -ne $script:recursoBloqueoQa){$script:recursoBloqueoQa.Dispose()}
    $resuelta=[IO.Path]::GetFullPath($script:raizModosQa);$raizTemporal=[IO.Path]::GetFullPath((Join-Path $repoQa '.tmp'))+[IO.Path]::DirectorySeparatorChar
    if(-not $resuelta.StartsWith($raizTemporal,[StringComparison]::OrdinalIgnoreCase)){throw 'Limpieza fuera del directorio QA'}
    if(Test-Path -LiteralPath $resuelta){Remove-Item -LiteralPath $resuelta -Recurse -Force}
}

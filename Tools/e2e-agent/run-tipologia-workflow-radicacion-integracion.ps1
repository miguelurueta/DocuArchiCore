param(
    [ValidateSet('WORKFLOW','RADICACION','AMBOS')][string]$Contexto='AMBOS',
    [string]$ApiProjectPath,
    [string]$AfterCommonTargets,
    [string]$ResultsDirectory,
    [switch]$SinCompilar
)
$ErrorActionPreference='Stop'
$repoRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$project=Join-Path $repoRoot 'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'
if(-not $ResultsDirectory){$ResultsDirectory=Join-Path $repoRoot ('.tmp/scrum500-integracion-'+[Guid]::NewGuid().ToString('N'))}
$arguments=@('test',$project,'--filter')
$filter='FullyQualifiedName~TipologiasDocumentalesActualizacionHttpTests.E2E_'
if($Contexto -eq 'WORKFLOW'){$filter+='Workflow'}elseif($Contexto -eq 'RADICACION'){$filter+='Radicacion'}
$arguments+=@($filter,'--logger','trx','--results-directory',$ResultsDirectory,'--verbosity','quiet')
if($ApiProjectPath){
    if([IO.Path]::GetFileName($ApiProjectPath) -ne 'DocuArchi.Api.csproj' -or -not(Test-Path -LiteralPath $ApiProjectPath)){throw 'API_PROJECT_INVALID'}
    $arguments+=('-p:DocuArchiApiProject='+[IO.Path]::GetFullPath($ApiProjectPath))
}
if($AfterCommonTargets){
    if(-not(Test-Path -LiteralPath $AfterCommonTargets) -or [IO.Path]::GetExtension($AfterCommonTargets) -ne '.targets'){throw 'REFERENCE_TARGETS_INVALID'}
    $arguments+=('-p:CustomAfterMicrosoftCommonTargets='+[IO.Path]::GetFullPath($AfterCommonTargets))
}
if($SinCompilar){$arguments+='--no-build'}
# Integración automatizada, NO E2E real supervisado. Conserva los nombres históricos E2E_ de los tests para trazar sus TRX.
# Siempre crea MySQL desechable y Kestrel local con JWT de prueba; no lee configuración ni credenciales de negocio.
& dotnet @arguments
if($LASTEXITCODE -ne 0){exit $LASTEXITCODE}
$results=Get-ChildItem -LiteralPath $ResultsDirectory -Filter '*.trx'
if(@($results).Count -ne 1){throw 'INTEGRATION_RESULT_NOT_UNIQUE'}
[xml]$trx=Get-Content -LiteralPath $results.FullName
$expected=if($Contexto -eq 'AMBOS'){2}else{1}
$counts=$trx.TestRun.ResultSummary.Counters
if([int]$counts.total -ne $expected -or [int]$counts.passed -ne $expected -or [int]$counts.notExecuted -ne 0){throw 'INTEGRATION_NOT_EXECUTED_OR_INCOMPLETE'}
Write-Output "SCRUM-500 INTEGRACION $Contexto PASS ($expected/$expected); fixture desechable, modo Production aislado. NO acredita E2E real supervisado."

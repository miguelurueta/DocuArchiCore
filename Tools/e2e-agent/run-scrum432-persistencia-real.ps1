param([string]$ConfigurationPath, [string]$EvidenceDirectory, [switch]$NoBuild)
$ErrorActionPreference = 'Stop'
$raizCoordinador = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
if (-not $ConfigurationPath) { $ConfigurationPath = Join-Path $raizCoordinador '../DocuArchi.Api/appsettings.Production.json' }
if (-not $EvidenceDirectory) {
    $EvidenceDirectory = Join-Path $raizCoordinador ('Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-432-persistencia-contexto-documental-solicitud/Evidencias/E2E-Persistencia/' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssZ'))
}
$proyectoPruebas = Join-Path $raizCoordinador 'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'
$artefactosPruebas = Join-Path $raizCoordinador '.tmp/scrum432-tests'
$resultadosPruebas = Join-Path $raizCoordinador '.tmp/scrum432-resultados'
$nombresVariables = @('SCRUM432_BASE_REAL','SCRUM432_CONFIGURACION','SCRUM432_EVIDENCIAS')
$valoresAnteriores = @{}
foreach ($nombreVariable in $nombresVariables) { $valoresAnteriores[$nombreVariable] = [Environment]::GetEnvironmentVariable($nombreVariable,'Process') }
try {
    if (-not $NoBuild) {
        & dotnet build $proyectoPruebas --artifacts-path $artefactosPruebas --verbosity quiet -clp:ErrorsOnly
        if ($LASTEXITCODE -ne 0) { throw 'SCRUM432_BUILD_FAILED' }
    }
    $env:SCRUM432_BASE_REAL = '1'
    $env:SCRUM432_CONFIGURACION = [IO.Path]::GetFullPath($ConfigurationPath)
    $env:SCRUM432_EVIDENCIAS = [IO.Path]::GetFullPath($EvidenceDirectory)
    & dotnet test $proyectoPruebas --artifacts-path $artefactosPruebas --no-build --no-restore --filter 'FullyQualifiedName~SolicitudContextoPersistenciaMySqlTests' --verbosity normal --logger 'trx;LogFileName=scrum432-base-real.trx' --results-directory $resultadosPruebas
    $codigoPruebas = $LASTEXITCODE
    Write-Output "EVIDENCIAS=$env:SCRUM432_EVIDENCIAS"
    exit $codigoPruebas
}
finally {
    foreach ($nombreVariable in $nombresVariables) { [Environment]::SetEnvironmentVariable($nombreVariable,$valoresAnteriores[$nombreVariable],'Process') }
}

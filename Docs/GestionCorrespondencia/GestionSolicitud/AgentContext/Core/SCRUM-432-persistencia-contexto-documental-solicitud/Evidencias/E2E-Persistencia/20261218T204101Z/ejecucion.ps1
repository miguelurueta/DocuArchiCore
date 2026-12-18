$ErrorActionPreference = 'Stop'
$env:SCRUM432_BASE_REAL = '1'
$env:SCRUM432_CONFIGURACION = [IO.Path]::GetFullPath('../DocuArchi.Api/appsettings.Production.json')
$env:SCRUM432_EVIDENCIAS = [IO.Path]::GetFullPath('Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-432-persistencia-contexto-documental-solicitud/Evidencias/E2E-Persistencia/' + (Get-Date).ToUniversalTime().ToString('yyyyMMddTHHmmssZ'))
try {
    & dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --artifacts-path .tmp/scrum432-tests --no-build --no-restore --filter 'FullyQualifiedName~SolicitudContextoPersistenciaMySqlTests' --verbosity normal --logger 'trx;LogFileName=scrum432-base-real.trx' --results-directory .tmp/scrum432-resultados
    $codigoPruebas = $LASTEXITCODE
    Write-Output "EVIDENCIAS=$env:SCRUM432_EVIDENCIAS"
    exit $codigoPruebas
} finally {
    Remove-Item Env:SCRUM432_BASE_REAL,Env:SCRUM432_CONFIGURACION,Env:SCRUM432_EVIDENCIAS
}

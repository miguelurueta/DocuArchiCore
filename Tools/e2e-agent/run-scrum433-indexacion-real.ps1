param([string]$ConfigurationPath, [string]$Source431Report, [string]$EvidenceDirectory, [switch]$NoBuild)
$ErrorActionPreference='Stop'
$raiz433=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
if(-not $ConfigurationPath){$ConfigurationPath=Join-Path $raiz433 '../DocuArchi.Api/appsettings.Production.json'}
if(-not $Source431Report){$Source431Report=Join-Path $raiz433 'Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-431-base-contratos-contexto-documental/Evidencias/E2E-Datos-Existentes/2026-12-18T04-38-35.689Z-2ddcdb/resultado.json'}
if(-not $EvidenceDirectory){$EvidenceDirectory=Join-Path $raiz433 ('Docs/GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-433-indexacion-contexto-documental-solicitud/Evidencias/Integracion-MySql/'+[DateTime]::UtcNow.ToString('yyyyMMddTHHmmssZ'))}
$variables433=@('SCRUM433_BASE_REAL','SCRUM433_CONFIGURACION','SCRUM433_FUENTE431','SCRUM433_EVIDENCIAS')
$anteriores433=@{}
foreach($variable433 in $variables433){$anteriores433[$variable433]=[Environment]::GetEnvironmentVariable($variable433,'Process')}
try{
    $env:SCRUM433_BASE_REAL='1'
    $env:SCRUM433_CONFIGURACION=[IO.Path]::GetFullPath($ConfigurationPath)
    $env:SCRUM433_FUENTE431=[IO.Path]::GetFullPath($Source431Report)
    $env:SCRUM433_EVIDENCIAS=[IO.Path]::GetFullPath($EvidenceDirectory)
    $argumentos433=@('test',(Join-Path $raiz433 'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj'),'--no-restore','--configuration','Debug','--filter','FullyQualifiedName~SolicitudIndexacionMySqlRealTests','--logger','trx;LogFileName=scrum433-indexacion-real.trx','--results-directory',(Join-Path $raiz433 '.tmp/scrum433-pruebas'))
    if($NoBuild){$argumentos433+='--no-build'}
    & dotnet @argumentos433
    $resultado433=$LASTEXITCODE
    Write-Output "EVIDENCIAS=$env:SCRUM433_EVIDENCIAS"
    exit $resultado433
}finally{
    foreach($variable433 in $variables433){[Environment]::SetEnvironmentVariable($variable433,$anteriores433[$variable433],'Process')}
}

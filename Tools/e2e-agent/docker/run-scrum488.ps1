param([string]$ArtifactsPath='', [string]$TestFilter='FullyQualifiedName~RadicationCompletionPolicyDockerTests')
$ErrorActionPreference='Stop'
$coreRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
$runRoot=Join-Path $coreRoot ('.tmp\s488docker-'+[guid]::NewGuid().ToString('N'))
$sources=Join-Path $runRoot 'src'
$statePath=Join-Path $coreRoot '.tmp\scrum488-docker-run.json'
if([string]::IsNullOrWhiteSpace($ArtifactsPath)){$ArtifactsPath=Join-Path $coreRoot '.tmp\scrum488-docker-artifacts'}
$ArtifactsPath=[IO.Path]::GetFullPath($ArtifactsPath)
if(-not $ArtifactsPath.StartsWith((Join-Path $coreRoot '.tmp\'),[StringComparison]::OrdinalIgnoreCase)){throw 'DOCKER_ARTIFACTS_OUTSIDE_WORKSPACE'}
$project='scrum488matrix-'+[guid]::NewGuid().ToString('N').Substring(0,12)
$results=Join-Path $coreRoot ('Docs\Radicacion\Terminar\Core\SCRUM-488-diagnostico-errores-politica\evidencias\docker-runs\'+$project)
$compose=Join-Path $PSScriptRoot 'scrum488.compose.yml'
New-Item -ItemType Directory -Path $sources,$ArtifactsPath,$results -Force|Out-Null
$commits=@()
foreach($name in @('DocuArchiCore','DocuArchi.Api','DocuArchiCore.Abstractions','MiApp.DTOs','MiApp.Models','MiApp.Repository','MiApp.Services')){
    $root=if($name -eq 'DocuArchiCore'){$coreRoot}else{[IO.Path]::GetFullPath((Join-Path $coreRoot ('..\'+$name)))}
    $archive=Join-Path $runRoot ($name+'.tar')
    $destination=Join-Path $sources $name
    New-Item -ItemType Directory -Path $destination -Force|Out-Null
    & git -C $root archive --format=tar --output=$archive HEAD
    if($LASTEXITCODE -ne 0){throw 'DOCKER_SOURCE_ARCHIVE_FAILED'}
    & tar -xf $archive -C $destination
    if($LASTEXITCODE -ne 0){throw 'DOCKER_SOURCE_EXTRACTION_FAILED'}
    $commits+=@{repo=$name;head=(& git -C $root rev-parse HEAD).Trim()}
}
$relative='tests\TramiteDiasVencimiento.Tests\Radicacion\Terminar\RadicationCompletionPolicyDockerTests.cs'
New-Item -ItemType Directory -Path (Join-Path $sources 'DocuArchiCore\.tmp\docker-artifacts') -Force|Out-Null
Copy-Item -LiteralPath (Join-Path $coreRoot $relative) -Destination (Join-Path (Join-Path $sources 'DocuArchiCore') $relative)
if(Test-Path -LiteralPath (Join-Path $sources 'DocuArchi.Api\appsettings.Production.json')){throw 'PRIVATE_PROFILE_IN_DOCKER_EXPORT'}
if(Test-Path -LiteralPath (Join-Path $sources 'DocuArchiCore\Tools\e2e-agent\.env')){throw 'PRIVATE_ENV_IN_DOCKER_EXPORT'}
$run=[ordered]@{project=$project;sources=$sources;artifacts=$ArtifactsPath;results=$results;commits=$commits;testHash=(Get-FileHash -LiteralPath (Join-Path $coreRoot $relative)).Hash.ToLowerInvariant();preparedAtUtc=[DateTime]::UtcNow.ToString('o');exportKind='git archive plus explicit test overlay; no Git worktrees or clones';testExit=$null;cleanup=$null;images=@()}
function Save-Run { [IO.File]::WriteAllText($statePath,($run|ConvertTo-Json -Depth 20),(New-Object Text.UTF8Encoding($false))) }
Save-Run
$names=@('SCRUM488_DOCKER_SOURCES','SCRUM488_DOCKER_ARTIFACTS','SCRUM488_DOCKER_RESULTS','SCRUM488_NUGET_CACHE','SCRUM488_DOCKER_FILTER')
$prior=@{}
foreach($name in $names){$prior[$name]=[Environment]::GetEnvironmentVariable($name,'Process')}
try{
    $env:SCRUM488_DOCKER_SOURCES=$sources
    $env:SCRUM488_DOCKER_ARTIFACTS=$ArtifactsPath
    $env:SCRUM488_DOCKER_RESULTS=$results
    $env:SCRUM488_NUGET_CACHE=Join-Path $env:USERPROFILE '.nuget\packages'
    $env:SCRUM488_DOCKER_FILTER=$TestFilter
    foreach($image in @('mysql:8.0.36','mcr.microsoft.com/dotnet/sdk:10.0.401')){
        $imageId=& docker image inspect --format '{{.Id}}' $image
        if($LASTEXITCODE -ne 0){throw 'DOCKER_IMAGE_UNAVAILABLE'}
        $run.images+=@{tag=$image;id=($imageId -join '').Trim()}
    }
    Save-Run
    $previousPreference=$ErrorActionPreference
    $ErrorActionPreference='Continue'
    & docker compose -f $compose -p $project up --abort-on-container-exit --exit-code-from tests *> (Join-Path $runRoot 'console-private.log')
    $run.testExit=$LASTEXITCODE
    $ErrorActionPreference=$previousPreference
}
finally{
    $previousPreference=$ErrorActionPreference
    $ErrorActionPreference='Continue'
    & docker compose -f $compose -p $project down --volumes --remove-orphans *> (Join-Path $runRoot 'cleanup.log')
    $cleanupExit=$LASTEXITCODE
    $remaining=@(& docker ps -a -q --filter "label=com.docker.compose.project=$project")
    $run.cleanup=@{exitCode=$cleanupExit;remainingContainers=$remaining.Count;requestedVolumeRemoval=$true;project=$project}
    $ErrorActionPreference=$previousPreference
    Save-Run
    foreach($name in $names){[Environment]::SetEnvironmentVariable($name,$prior[$name],'Process')}
}
& node (Join-Path $PSScriptRoot 'collect-scrum488-results.cjs') $statePath
if($LASTEXITCODE -ne 0 -or $run.testExit -ne 0 -or $run.cleanup.exitCode -ne 0 -or $run.cleanup.remainingContainers -ne 0){exit 1}

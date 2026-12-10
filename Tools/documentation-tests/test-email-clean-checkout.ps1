param(
    [Parameter(Mandatory=$true)][string]$ManifestPath,
    [string]$WorkspaceRoot = (Join-Path ([IO.Path]::GetPathRoot([IO.Path]::GetTempPath())) ('ev\'+[Guid]::NewGuid().ToString('N').Substring(0,8))),
    [string]$ExpectedPreparationReportPath = ''
)
$ErrorActionPreference='Stop'
$toolCore=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$manifestFile=[IO.Path]::GetFullPath($ManifestPath)
if($ExpectedPreparationReportPath){$ExpectedPreparationReportPath=[IO.Path]::GetFullPath($ExpectedPreparationReportPath)}
$destination=[IO.Path]::GetFullPath($WorkspaceRoot)
if(Test-Path -LiteralPath $destination){throw 'EMAIL_CLEAN_DESTINATION_MUST_NOT_EXIST'}
$development=Split-Path $toolCore -Parent
if($destination.Equals($development,[StringComparison]::OrdinalIgnoreCase) -or $destination.StartsWith($development+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){
    throw 'EMAIL_CLEAN_DESTINATION_OVERLAPS_DEVELOPMENT'
}
$manifest=Get-Content -LiteralPath $manifestFile -Raw | ConvertFrom-Json
$ErrorActionPreference='Continue'
$validation=& powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $toolCore 'Tools/jira-open/multirepo-manifest.ps1') -Command validate -ManifestPath $manifestFile -CoordinatorPath $toolCore -Output json 2>&1
$code=$LASTEXITCODE
$ErrorActionPreference='Stop'
if($code -ne 0){throw 'EMAIL_CLEAN_MANIFEST_INVALID'}
if((($validation -join "`n") | ConvertFrom-Json).status -ne 'PASS'){throw 'EMAIL_CLEAN_MANIFEST_INVALID'}
New-Item -ItemType Directory -Path $destination -Force | Out-Null
$logs=Join-Path $destination 'validation-logs'
New-Item -ItemType Directory -Path $logs -Force | Out-Null
function Ejecutar-PasoEmail {
    param([string]$Program,[string[]]$Arguments,[string]$Log)
    $saved=$ErrorActionPreference
    $ErrorActionPreference='Continue'
    & $Program @Arguments *> (Join-Path $logs $Log)
    $result=$LASTEXITCODE
    $ErrorActionPreference=$saved
    if($result -ne 0){throw ('EMAIL_CLEAN_STEP_FAILED: '+$Log)}
}
$heads=@()
foreach($entry in @($manifest.coordinator)+@($manifest.repositories)){
    $repo=Join-Path $destination $entry.repo
    Ejecutar-PasoEmail git @('-c','core.longpaths=true','init',$repo) ($entry.repo+'-init.log')
    Ejecutar-PasoEmail git @('-C',$repo,'config','core.longpaths','true') ($entry.repo+'-longpaths.log')
    Ejecutar-PasoEmail git @('-C',$repo,'config','core.autocrlf','false') ($entry.repo+'-line-endings.log')
    Ejecutar-PasoEmail git @('-C',$repo,'config','core.eol','lf') ($entry.repo+'-eol.log')
    Ejecutar-PasoEmail git @('-C',$repo,'remote','add','origin',$entry.remote) ($entry.repo+'-remote.log')
    Ejecutar-PasoEmail git @('-C',$repo,'fetch','--depth=1','origin',$entry.sha) ($entry.repo+'-fetch.log')
    Ejecutar-PasoEmail git @('-c','core.longpaths=true','-C',$repo,'checkout','--detach','FETCH_HEAD') ($entry.repo+'-checkout.log')
    $head=(& git -C $repo rev-parse HEAD).Trim()
    if($head -ne $entry.sha){throw 'EMAIL_CLEAN_HEAD_MISMATCH'}
    # Git handles long Windows paths that Windows PowerShell 5's recursive walker cannot traverse.
    $tracked=@(& git -C $repo ls-files)
    $forbidden=@($tracked | Where-Object {($_ -split '/') | Where-Object {$_ -in @('bin','obj','.local','node_modules')}})
    if($forbidden.Count){throw 'EMAIL_CLEAN_PREEXISTING_BUILD_OR_PRIVATE_ARTIFACTS'}
    if((& git -C $repo status --porcelain --untracked-files=all)){throw 'EMAIL_CLEAN_UNTRACKED_OR_CHANGED_ARTIFACTS'}
    $heads+=@{repo=$entry.repo;sha=$head}
}
$core=Join-Path $destination 'DocuArchiCore'
$oldLocation=Get-Location
try {
    Set-Location -LiteralPath $core
    Ejecutar-PasoEmail powershell @('-NoProfile','-ExecutionPolicy','Bypass','-File','Tools/documentation-tests/prepare-email-references.ps1') 'prepare.log'
    $prepared=Get-Content .local/documentation-email/preparation.json -Raw | ConvertFrom-Json
    if($ExpectedPreparationReportPath){
        $expected=Get-Content ([IO.Path]::GetFullPath($ExpectedPreparationReportPath)) -Raw | ConvertFrom-Json
        $left=@($expected.references | ForEach-Object {$_.scope+'|'+$_.repo+'|'+$_.file+'|'+$_.sha256} | Sort-Object)
        $right=@($prepared.references | ForEach-Object {$_.scope+'|'+$_.repo+'|'+$_.file+'|'+$_.sha256} | Sort-Object)
        if(@(Compare-Object $left $right).Count){throw 'EMAIL_CLEAN_REFERENCE_HASHES_NOT_REPRODUCED'}
    }
    Ejecutar-PasoEmail npm.cmd @('ci','--prefix','Tools/documentation-tests','--ignore-scripts','--no-audit','--no-fund') 'npm.log'
    Ejecutar-PasoEmail dotnet @('restore','DocuArchiCore.sln','--locked-mode','--configfile','NuGet.config','-p:NuGetAudit=false') 'solution-restore.log'
    Ejecutar-PasoEmail dotnet @('build','DocuArchiCore.sln','--no-restore','-v','quiet') 'solution-build.log'
    Ejecutar-PasoEmail dotnet @('restore','tests/EmailRepository.Tests/EmailRepository.Tests.csproj','--locked-mode','--configfile','NuGet.config','-p:NuGetAudit=false') 'test-restore.log'
    foreach($name in @('EMAIL_TEST_MYSQL_CONNECTION','SCRUM_245_LIVE_REPORT','SCRUM245_AZURE_REPORT','SCRUM245_MYSQL_ISOLATED','EMAIL_DOCS_EXPORT','SCRUM244_EXPORT_SYMBOLS','SCRUM245_EXPORT_SYMBOLS','SCRUM246_EXPORT_SYMBOLS')){
        [Environment]::SetEnvironmentVariable($name,$null,'Process')
    }
    $env:SCRUM_244_E2E_RUN='0'
    $env:EMAIL_TEST_DISABLE_DOCKER='1'
    Ejecutar-PasoEmail dotnet @('test','tests/EmailRepository.Tests/EmailRepository.Tests.csproj','--no-restore','-v','quiet','--logger','trx;LogFileName=email-clean.trx','--results-directory',(Join-Path $logs 'results')) 'tests.log'
    foreach($scope in @('SCRUM-247-proveedor-azure-acs','SCRUM-248-proveedor-certimail')){
        Ejecutar-PasoEmail node @('Tools/documentation-tests/validate-local.mjs','--config',('Docs/Email/Despacho/Core/'+$scope+'/documentation-local.json'),'--report',(Join-Path $logs ($scope+'.json')),'--refresh') ($scope+'.log')
    }
    [xml]$trx=Get-Content (Join-Path $logs 'results/email-clean.trx') -Raw
    $cases=@($trx.TestRun.Results.UnitTestResult)
    $result=@{status='passed';source='fresh_shallow_fetches_from_manifest_remotes';heads=$heads;preexistingBuildOrPrivateArtifacts=0;
        referenceHashesCompared=[bool]$ExpectedPreparationReportPath;preparedReferenceBindings=$prepared.references.Count;
        tests=@{total=$cases.Count;passed=@($cases | Where-Object outcome -eq 'Passed').Count;failed=@($cases | Where-Object outcome -eq 'Failed').Count;skipped=@($cases | Where-Object outcome -eq 'NotExecuted').Count};
        applicationStarted=$false;databaseAccessed=$false;emailsSent=$false;workspace=$destination}
    [IO.File]::WriteAllText((Join-Path $logs 'result.json'),($result | ConvertTo-Json -Depth 8),[Text.UTF8Encoding]::new($false))
    Write-Output ('Clean Email validation passed. Evidence: '+(Join-Path $logs 'result.json'))
}
finally {Set-Location -LiteralPath $oldLocation}

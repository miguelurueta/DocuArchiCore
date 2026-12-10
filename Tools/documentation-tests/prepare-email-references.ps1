param(
    [string]$CoordinatorPath = (Join-Path $PSScriptRoot '../..'),
    [string]$ReportPath = ''
)
$ErrorActionPreference='Stop'
$core=[IO.Path]::GetFullPath($CoordinatorPath)
$workspace=Split-Path $core -Parent
$privateFolder=Join-Path $core '.local/documentation-email'
New-Item -ItemType Directory -Path $privateFolder -Force | Out-Null
if(!$ReportPath){$ReportPath=Join-Path $privateFolder 'preparation.json'}
$ReportPath=[IO.Path]::GetFullPath($ReportPath)
$expectedSdk=(Get-Content (Join-Path $core 'global.json') -Raw | ConvertFrom-Json).sdk.version
$oldLocation=Get-Location
try {
    Set-Location -LiteralPath $core
    if((& dotnet --version).Trim() -ne $expectedSdk){throw 'EMAIL_DOC_SDK_MISMATCH'}
    # Compile tracked Git inputs with canonical LF in a new directory. This does not
    # rewrite working sources or copy ignored profiles/build outputs from any checkout.
    $buildWorkspace=Join-Path ([IO.Path]::GetTempPath()) ('email-ref-'+[Guid]::NewGuid().ToString('N').Substring(0,8))
    New-Item -ItemType Directory -Path $buildWorkspace -Force | Out-Null
    $sourceHeads=@()
    foreach($name in @('DocuArchi.Api','DocuArchiCore.Abstractions','MiApp.DTOs','MiApp.Models','MiApp.Repository','MiApp.Services')){
        $source=Join-Path $workspace $name
        if((& git -C $source status --porcelain)){throw ('EMAIL_DOC_SOURCE_NOT_COMMITTED: '+$name)}
        $sha=(& git -C $source rev-parse HEAD).Trim()
        if($LASTEXITCODE -ne 0 -or $sha -notmatch '^[0-9a-f]{40}$'){throw 'EMAIL_DOC_SOURCE_HEAD_INVALID'}
        $target=Join-Path $buildWorkspace $name
        New-Item -ItemType Directory -Path $target -Force | Out-Null
        $prefix=$target.Replace('\','/')+'/'
        $ErrorActionPreference='Continue'
        & git -c core.autocrlf=false -c core.eol=lf -c core.longpaths=true -C $source checkout-index --all ('--prefix='+$prefix) *> (Join-Path $privateFolder ($name+'-sources.log'))
        $copyExit=$LASTEXITCODE
        $ErrorActionPreference='Stop'
        if($copyExit -ne 0){throw ('EMAIL_DOC_SOURCE_MATERIALIZATION_FAILED: '+$name)}
        $sourceHeads+=@{repo=$name;sha=$sha}
    }
    $buildCore=Join-Path $buildWorkspace 'DocuArchiCore'
    New-Item -ItemType Directory -Path $buildCore -Force | Out-Null
    foreach($name in @('global.json','NuGet.config')){Copy-Item -LiteralPath (Join-Path $core $name) -Destination (Join-Path $buildCore $name)}
    Set-Location -LiteralPath $buildCore
    $api=Join-Path $buildWorkspace 'DocuArchi.Api/DocuArchi.Api.csproj'
    $properties=@('-p:Configuration=Release','-p:Deterministic=true','-p:DebugType=none','-p:DebugSymbols=false','-p:EnableSourceControlManagerQueries=false',
        '-p:EnableSourceLink=false','-p:IncludeSourceRevisionInInformationalVersion=false',
        ('-p:PathMap='+$buildWorkspace.Replace('\','/')+'=/_/docuarchi'))
    $ErrorActionPreference='Continue'
    & dotnet restore $api --locked-mode --configfile (Join-Path $core 'NuGet.config') -p:NuGetAudit=false *> (Join-Path $privateFolder 'restore.log')
    $restoreExit=$LASTEXITCODE
    if($restoreExit -eq 0){& dotnet build $api --no-restore --no-incremental -v quiet @properties *> (Join-Path $privateFolder 'build.log');$buildExit=$LASTEXITCODE}
    $ErrorActionPreference='Stop'
    if($restoreExit -ne 0 -or $buildExit -ne 0){throw 'EMAIL_DOC_BUILD_FAILED: inspect private restore/build logs'}
    $ErrorActionPreference='Continue'
    $output=& dotnet msbuild $api -nologo -t:ResolveReferences @properties '-getItem:ReferencePath' '-consoleloggerparameters:ErrorsOnly' 2>&1
    $resolveExit=$LASTEXITCODE
    $ErrorActionPreference='Stop'
    if($resolveExit -ne 0){throw 'EMAIL_DOC_REFERENCE_RESOLUTION_FAILED'}
    $text=$output -join "`n"
    $start=[regex]::Match($text,'(?m)^\{\s*$')
    if(!$start.Success){throw 'EMAIL_DOC_REFERENCE_JSON_MISSING'}
    $resolved=$text.Substring($start.Index) | ConvertFrom-Json
    $assemblies=@{}
    foreach($reference in $resolved.Items.ReferencePath){
        $source=[string]$reference.FullPath
        if($source -match '[\\/]Microsoft.AspNetCore.App.Ref[\\/]'){$assemblies[[IO.Path]::GetFileName($source)]=$source}
    }
    if($assemblies.Count -lt 20){throw 'EMAIL_DOC_ASPNET_REFERENCE_PACK_MISSING'}
    foreach($dll in Get-ChildItem (Join-Path $buildWorkspace 'DocuArchi.Api/bin/Release/net10.0') -Filter '*.dll'){
        $assemblies[$dll.Name]=$dll.FullName
    }
    $reports=@()
    foreach($scope in @('SCRUM-247-proveedor-azure-acs','SCRUM-248-proveedor-certimail')){
        $config=Get-Content (Join-Path $core ('Docs/Email/Despacho/Core/'+$scope+'/documentation-local.json')) -Raw | ConvertFrom-Json
        foreach($repo in $config.repositories){
            $destinationRoot=if($repo.name -eq 'DocuArchiCore'){$core}else{Join-Path $workspace $repo.name}
            foreach($relative in $repo.references){
                if(!$relative.StartsWith('.local/documentation-email/')){throw 'EMAIL_DOC_REFERENCE_PATH_UNSUPPORTED'}
                $name=[IO.Path]::GetFileName($relative)
                if(!$assemblies.ContainsKey($name)){throw ('EMAIL_DOC_REFERENCE_MISSING: '+$name)}
                $destination=Join-Path $destinationRoot $relative
                New-Item -ItemType Directory -Path (Split-Path $destination -Parent) -Force | Out-Null
                Copy-Item -LiteralPath $assemblies[$name] -Destination $destination -Force
                $reports+=@{scope=$scope;repo=$repo.name;file=$relative;sha256=(Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash.ToLowerInvariant()}
            }
        }
    }
    $report=@{status='prepared';sdk=$expectedSdk;configuration='Release';sourceMode='tracked_git_inputs_canonical_lf';sourceHeads=$sourceHeads;buildWorkspace=$buildWorkspace;applicationStarted=$false;privateConfigurationRead=$false;references=$reports}
    $parent=Split-Path ([IO.Path]::GetFullPath($ReportPath)) -Parent
    New-Item -ItemType Directory -Path $parent -Force | Out-Null
    [IO.File]::WriteAllText([IO.Path]::GetFullPath($ReportPath),($report | ConvertTo-Json -Depth 8),[Text.UTF8Encoding]::new($false))
    Write-Output ('Email references prepared: '+$reports.Count+' bindings; SDK '+$expectedSdk+'. No application started.')
}
finally {Set-Location -LiteralPath $oldLocation}

$ErrorActionPreference='Stop'
function Invoke-CheckoutGit {
    param([string[]]$GitArguments)
    $previousPreference=$ErrorActionPreference
    try{
        $ErrorActionPreference='Continue'
        & git @GitArguments
        $checkoutGitExit=$LASTEXITCODE
    }finally{$ErrorActionPreference=$previousPreference}
    if($checkoutGitExit -ne 0){throw ('CI_CORE_CHECKOUT_GIT_FAILED: '+$GitArguments[0])}
}
if([string]::IsNullOrWhiteSpace($env:CORE_CHECKOUT_TOKEN)){throw 'CI_CORE_CHECKOUT_TOKEN_MISSING'}
if($env:CORE_CHECKOUT_REF -notmatch '^(main|[a-fA-F0-9]{40})$'){throw 'CI_CORE_CHECKOUT_REF_INVALID'}
if([string]::IsNullOrWhiteSpace($env:GITHUB_WORKSPACE)){throw 'CI_CORE_CHECKOUT_WORKSPACE_MISSING'}
$checkoutRoot=[IO.Path]::GetFullPath($env:GITHUB_WORKSPACE).TrimEnd([char[]]@([IO.Path]::DirectorySeparatorChar,[IO.Path]::AltDirectorySeparatorChar))
$checkoutDestination=[IO.Path]::GetFullPath((Join-Path $checkoutRoot $env:CORE_CHECKOUT_PATH))
if($checkoutDestination -ne $checkoutRoot -and -not $checkoutDestination.StartsWith($checkoutRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){
    throw 'CI_CORE_CHECKOUT_DESTINATION_UNSAFE'
}
if(Test-Path -LiteralPath $checkoutDestination){
    if(@(Get-ChildItem -LiteralPath $checkoutDestination -Force).Count -ne 0){throw 'CI_CORE_CHECKOUT_DESTINATION_NOT_EMPTY'}
}else{New-Item -ItemType Directory -Path $checkoutDestination -Force|Out-Null}
$checkoutEnvironment=@('GIT_CONFIG_COUNT','GIT_CONFIG_KEY_0','GIT_CONFIG_VALUE_0','GIT_TERMINAL_PROMPT','GCM_INTERACTIVE')
$previousEnvironment=@{}
foreach($name in $checkoutEnvironment){$previousEnvironment[$name]=[Environment]::GetEnvironmentVariable($name,'Process')}
try{
    $env:GIT_CONFIG_COUNT='1'
    $env:GIT_CONFIG_KEY_0='http.https://github.com/.extraheader'
    $encodedCredential=[Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes('x-access-token:'+$env:CORE_CHECKOUT_TOKEN))
    Write-Output ('::add-mask::'+$encodedCredential)
    $env:GIT_CONFIG_VALUE_0='AUTHORIZATION: basic '+$encodedCredential
    $env:GIT_TERMINAL_PROMPT='0'
    $env:GCM_INTERACTIVE='never'
    Invoke-CheckoutGit -GitArguments @('config','--global','--add','safe.directory',$checkoutDestination)
    Invoke-CheckoutGit -GitArguments @('init',$checkoutDestination)
    Invoke-CheckoutGit -GitArguments @('-C',$checkoutDestination,'config','core.longpaths','true')
    Invoke-CheckoutGit -GitArguments @('-C',$checkoutDestination,'remote','add','origin','https://github.com/miguelurueta/DocuArchiCore.git')
    Invoke-CheckoutGit -GitArguments @('-C',$checkoutDestination,'-c','credential.helper=','fetch','--no-recurse-submodules','--no-tags','origin','+refs/heads/*:refs/remotes/origin/*')
    if($env:CORE_CHECKOUT_REF -eq 'main'){
        $commitRef='refs/remotes/origin/main'
    }else{
        Invoke-CheckoutGit -GitArguments @('-C',$checkoutDestination,'-c','credential.helper=','fetch','--no-recurse-submodules','--no-tags','origin',$env:CORE_CHECKOUT_REF)
        $commitRef=$env:CORE_CHECKOUT_REF
    }
    $expectedCommit=(& git -C $checkoutDestination rev-parse --verify ($commitRef+'^{commit}')).Trim()
    if($LASTEXITCODE -ne 0 -or $expectedCommit -notmatch '^[a-fA-F0-9]{40}$'){throw 'CI_CORE_CHECKOUT_COMMIT_UNRESOLVED'}
    Invoke-CheckoutGit -GitArguments @('-C',$checkoutDestination,'checkout','--detach',$expectedCommit)
    $actualCommit=(& git -C $checkoutDestination rev-parse HEAD).Trim()
    if($LASTEXITCODE -ne 0 -or $actualCommit -ne $expectedCommit){throw 'CI_CORE_CHECKOUT_COMMIT_MISMATCH'}
    $localConfiguration=[IO.File]::ReadAllText((Join-Path $checkoutDestination '.git/config'))
    if($localConfiguration -match 'extraheader|AUTHORIZATION:|x-access-token:'){throw 'CI_CORE_CHECKOUT_CREDENTIAL_PERSISTED'}
    Write-Output ('Core checkout verified: '+$actualCommit)
}finally{
    foreach($name in $checkoutEnvironment){[Environment]::SetEnvironmentVariable($name,$previousEnvironment[$name],'Process')}
    $encodedCredential=$null
}

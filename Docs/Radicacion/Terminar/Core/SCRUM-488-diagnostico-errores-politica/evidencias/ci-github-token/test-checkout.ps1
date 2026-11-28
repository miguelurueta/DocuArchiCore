param([string]$CoreRoot='',[string]$SourceMirrorRoot='')
$ErrorActionPreference='Stop'
if([string]::IsNullOrWhiteSpace($CoreRoot)){$CoreRoot=(& git -C $PSScriptRoot rev-parse --show-toplevel).Trim()}
$coreRoot=[IO.Path]::GetFullPath($CoreRoot)
$sourceRoot=if([string]::IsNullOrWhiteSpace($SourceMirrorRoot)){(Get-Content (Join-Path $coreRoot '.tmp/scrum488-ci-token/reconstruct-root.txt') -Raw).Trim()}else{$SourceMirrorRoot}
if(-not $sourceRoot.StartsWith([IO.Path]::GetTempPath(),[StringComparison]::OrdinalIgnoreCase)){throw 'CHECKOUT_TEST_SOURCE_UNSAFE'}
$source=Join-Path $sourceRoot 'DocuArchiCore'
$fixtureRoot=Join-Path ([IO.Path]::GetTempPath()) ('scrum488-checkout-'+[guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $fixtureRoot|Out-Null
$config=Join-Path $fixtureRoot 'gitconfig'
$sourceUri=([Uri]([IO.Path]::GetFullPath($source)+[IO.Path]::DirectorySeparatorChar)).AbsoluteUri
git config --file $config ('url.'+$sourceUri+'.insteadOf') 'https://github.com/miguelurueta/DocuArchiCore.git'
if($LASTEXITCODE -ne 0){throw 'CHECKOUT_TEST_CONFIG_FAILED'}
git config --file $config protocol.file.allow always
$names=@('GIT_CONFIG_GLOBAL','GITHUB_WORKSPACE','CORE_CHECKOUT_TOKEN','CORE_CHECKOUT_REF','CORE_CHECKOUT_PATH','GIT_CONFIG_COUNT','GIT_CONFIG_KEY_0','GIT_CONFIG_VALUE_0')
$prior=@{};foreach($name in $names){$prior[$name]=[Environment]::GetEnvironmentVariable($name,'Process')}
$results=@()
try{
    $env:GIT_CONFIG_GLOBAL=$config
    $env:CORE_CHECKOUT_TOKEN='synthetic-job-token'
    $env:CORE_CHECKOUT_REF='715045c905ec34d1f24b97d611fb31981cd53956'
    foreach($destination in @('DocuArchiCore','.')){
        $workspace=Join-Path $fixtureRoot ([guid]::NewGuid().ToString('N'));New-Item -ItemType Directory -Path $workspace|Out-Null
        $env:GITHUB_WORKSPACE=$workspace;$env:CORE_CHECKOUT_PATH=$destination
        & (Join-Path $coreRoot '.github/actions/checkout-core/checkout.ps1') *> (Join-Path $fixtureRoot ('checkout-'+$results.Count+'.log'))
        $repo=[IO.Path]::GetFullPath((Join-Path $workspace $destination))
        $actual=(& git -C $repo rev-parse HEAD).Trim()
        if($actual -ne $env:CORE_CHECKOUT_REF){throw 'CHECKOUT_TEST_WRONG_COMMIT'}
        $link=(& git -C $repo ls-tree HEAD .tmp/DocuArchiCore.Front) -join ''
        if($link -notmatch '^160000 '){throw 'CHECKOUT_TEST_DID_NOT_COVER_BROKEN_GITLINK'}
        if((& git -C $repo status --porcelain|Out-String).Trim()){throw 'CHECKOUT_TEST_DIRTY_TREE'}
        if([IO.File]::ReadAllText((Join-Path $repo '.git/config')) -match 'synthetic-job-token|AUTHORIZATION:|extraheader'){throw 'CHECKOUT_TEST_PERSISTED_TOKEN'}
        foreach($name in @('GIT_CONFIG_COUNT','GIT_CONFIG_KEY_0','GIT_CONFIG_VALUE_0')){if([Environment]::GetEnvironmentVariable($name,'Process') -ne $prior[$name]){throw 'CHECKOUT_TEST_ENVIRONMENT_NOT_RESTORED'}}
        $results+=@{scenario='real_git_historical_broken_gitlink';destination=$destination;status='passed';head=$actual;treeUnchanged=$true;credentialsPersisted=$false}
    }
    foreach($case in @('missing-token','invalid-ref','unsafe-path','nonempty-destination')){
        $workspace=Join-Path $fixtureRoot ([guid]::NewGuid().ToString('N'));New-Item -ItemType Directory -Path $workspace|Out-Null
        $env:GITHUB_WORKSPACE=$workspace;$env:CORE_CHECKOUT_PATH='DocuArchiCore';$env:CORE_CHECKOUT_TOKEN='synthetic-job-token';$env:CORE_CHECKOUT_REF='715045c905ec34d1f24b97d611fb31981cd53956'
        $expected=switch($case){
            'missing-token'{$env:CORE_CHECKOUT_TOKEN='';'CI_CORE_CHECKOUT_TOKEN_MISSING'}
            'invalid-ref'{$env:CORE_CHECKOUT_REF='main; unexpected-command';'CI_CORE_CHECKOUT_REF_INVALID'}
            'unsafe-path'{$env:CORE_CHECKOUT_PATH='../outside';'CI_CORE_CHECKOUT_DESTINATION_UNSAFE'}
            'nonempty-destination'{$folder=Join-Path $workspace 'DocuArchiCore';New-Item -ItemType Directory -Path $folder|Out-Null;[IO.File]::WriteAllText((Join-Path $folder 'preserve.txt'),'keep');'CI_CORE_CHECKOUT_DESTINATION_NOT_EMPTY'}
        }
        $errorMessage='';try{& (Join-Path $coreRoot '.github/actions/checkout-core/checkout.ps1')|Out-Null}catch{$errorMessage=$_.Exception.Message}
        if($errorMessage -ne $expected){throw ('CHECKOUT_TEST_EXPECTED_GUARD '+$case)}
        $results+=@{scenario=$case;status='passed';error=$expected}
    }
}finally{foreach($name in $names){[Environment]::SetEnvironmentVariable($name,$prior[$name],'Process')}}
$report=@{status='passed';passed=$results.Count;scope='Actual Git against a local mirror, with synthetic job token; validates checkout and credential cleanup, not GitHub authorization.';cases=$results;fixtureRoot=$fixtureRoot}
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'checkout-results.json'),($report|ConvertTo-Json -Depth 6),(New-Object Text.UTF8Encoding($false)))
Write-Output ('CHECKOUT_REGRESSION_PASS '+$results.Count)

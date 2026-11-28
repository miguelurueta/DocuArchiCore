$ErrorActionPreference='Stop'
$blocks=Get-Content (Join-Path $PSScriptRoot 'access-blocks.json') -Raw|ConvertFrom-Json
$results=@()
$priorToken=$env:MULTIREPO_READ_TOKEN
$priorPrompt=$env:GIT_TERMINAL_PROMPT
$priorInteractive=$env:GCM_INTERACTIVE
function Get-Content {
    param([string]$LiteralPath,[switch]$Raw)
    return (@{repos=@(
        @{name='DocuArchiCore';remoteUrl='https://github.com/miguelurueta/DocuArchiCore.git';requiredForBackendBuild=$true},
        @{name='MiApp.DTOs';remoteUrl='https://github.com/miguelurueta/MiApp.DTOs.git';requiredForBackendBuild=$true}
    )}|ConvertTo-Json -Depth 5)
}
function git {
    param([Parameter(ValueFromRemainingArguments=$true)][object[]]$Arguments)
    $line=$Arguments -join ' '
    $script:commands.Add($line)
    $global:LASTEXITCODE=0
    if($line -match 'config --global --unset-all'){$global:LASTEXITCODE=5;return}
    if($line -match 'config --global .*AUTHORIZATION: basic'){
        $script:authorized=$true
        if($line -notmatch 'http\.https://github\.com/miguelurueta/MiApp\.DTOs\.git\.extraheader') {throw 'CREDENTIAL_SCOPE_NOT_PRIVATE_REPO'}
    }
    if($line -match 'ls-remote .*MiApp.DTOs' -and $script:scenario -like 'private-*'){
        if(-not $script:authorized -or $script:scenario -eq 'private-invalid'){$global:LASTEXITCODE=128}
    }
}
try{
    foreach($block in $blocks){
        $code=[string]$block.run
        $boundary=$code.IndexOf('$workspace = Join-Path')
        if($boundary -ge 0){$code=$code.Substring(0,$boundary)}
        $parseErrors=$null;$tokens=$null
        [Management.Automation.Language.Parser]::ParseInput($code,[ref]$tokens,[ref]$parseErrors)|Out-Null
        if($parseErrors.Count){throw 'POWERSHELL_PARSE_FAILED'}
        foreach($script:scenario in @('public-no-secret','public-stale-secret','private-no-secret','private-valid','private-invalid')){
            $script:commands=New-Object 'Collections.Generic.List[string]'
            $script:authorized=$false
            $env:MULTIREPO_READ_TOKEN=if($script:scenario -like '*no-secret'){''}else{'synthetic-read-token'}
            $observedError='';$output=@()
            try{$output=@(& ([scriptblock]::Create($code)) 6>&1)}catch{$observedError=$_.Exception.Message}
            $expected= switch($script:scenario){'private-no-secret'{'CI_PRIVATE_REPOSITORY_TOKEN_REQUIRED'}'private-invalid'{'CI_PRIVATE_REPOSITORY_ACCESS_DENIED'}default{''}}
            if(($expected -eq '' -and $observedError) -or ($expected -and $observedError -notlike ($expected+'*'))){throw ('UNEXPECTED_ACCESS_RESULT '+$script:scenario+' '+$observedError)}
            if($script:scenario -like 'public-*' -and $script:authorized){throw 'PUBLIC_DEPENDENCY_USED_PAT'}
            if(($output -join "`n") -match 'synthetic-read-token'){throw 'RAW_TOKEN_EXPOSED'}
            $results+=@{file=$block.file;scenario=$script:scenario;status='passed';nativeGitCommands=$script:commands.Count}
        }
    }
}finally{
    $env:MULTIREPO_READ_TOKEN=$priorToken;$env:GIT_TERMINAL_PROMPT=$priorPrompt;$env:GCM_INTERACTIVE=$priorInteractive
}
$report=@{status='passed';passed=$results.Count;scope='Focal execution of actual workflow PowerShell blocks with explicit Git/catalog doubles; not remote CI.';cases=$results}
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'access-results.json'),($report|ConvertTo-Json -Depth 6),(New-Object Text.UTF8Encoding($false)))
Write-Output ('ACCESS_FOCAL_PASS '+$results.Count)

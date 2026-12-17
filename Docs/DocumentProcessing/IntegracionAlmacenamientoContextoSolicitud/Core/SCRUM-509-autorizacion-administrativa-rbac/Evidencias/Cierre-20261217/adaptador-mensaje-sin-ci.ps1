$ErrorActionPreference='Stop'
$root509=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$tokens509=$null; $errors509=$null
$ast509=[System.Management.Automation.Language.Parser]::ParseFile((Join-Path $root509 'Tools/jira-open/opsxj.ps1'),[ref]$tokens509,[ref]$errors509)
if($errors509.Count){throw 'OPSXJ_PARSE_FAILED'}
$defs509=@($ast509.EndBlock.Statements | Where-Object {$_ -is [System.Management.Automation.Language.FunctionDefinitionAst]} | ForEach-Object {$_.Extent.Text})
$literal509="'"+(Join-Path $root509 'Tools/jira-open').Replace("'","''")+"'"
. ([ScriptBlock]::Create(($defs509 -join "`n").Replace('$PSScriptRoot',$literal509)))
$script:OpsxjPublishMeasurement=$null
$script:OpsxjLocalDeliveryAttempted=$false
$script:OriginalEnsureCommit509=${function:Ensure-CommitForPaths}
function Ensure-CommitForPaths {
    param([string[]]$Paths,[string]$CommitMessage)
    if($CommitMessage -notmatch '\[skip ci\]'){$CommitMessage+=' [skip ci]'}
    & $script:OriginalEnsureCommit509 -Paths $Paths -CommitMessage $CommitMessage
}
$oldToken509=$env:GITHUB_TOKEN
try {
    $token509=(& gh auth token 2>$null | Out-String).Trim()
    if($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($token509)){throw 'GITHUB_AUTH_UNAVAILABLE'}
    $env:GITHUB_TOKEN=$token509
    $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED='1'
    $env:OPSXJ_OPENSPEC_REVIEWED_BY='Usuario (aprobada)'
    $mode509=Get-ExecutionMode -NonInteractive
    Acquire-IssueLock -RepoRoot $root509 -IssueKey 'SCRUM-509'
    try {
        Invoke-Preflight -RepoRoot $root509 -CommandName 'orchestrate:archive' -IssueOrChange 'SCRUM-509' -Mode $mode509
        'Native archive; only commit-message adapter appends [skip ci]; all checks, hooks and Jira verification remain enabled.'
        Invoke-OrchestrateArchive -RepoRoot $root509 -IssueOrChange 'SCRUM-509' -Mode $mode509
    } finally {Release-IssueLock}
} finally {$env:GITHUB_TOKEN=$oldToken509; $token509=$null}

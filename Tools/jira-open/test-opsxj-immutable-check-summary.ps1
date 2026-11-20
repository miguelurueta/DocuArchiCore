$ErrorActionPreference = 'Stop'
$tokens = $null
$errors = $null
$syntax = [Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot 'opsxj.ps1'), [ref]$tokens, [ref]$errors)
if ($errors.Count) { throw 'OPSXJ_SYNTAX_INVALID' }
foreach ($name in @('Get-OrchestrationCheckSummary', 'Get-OrchestrationCheckRunId', 'Get-OrchestrationPullRequestRemoteSnapshot')) {
    $function = $syntax.Find({ param($node) $node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq $name }.GetNewClosure(), $true)
    if ($null -eq $function) { throw "FUNCTION_NOT_FOUND: $name" }
    Invoke-Expression $function.Extent.Text
}
$assertions = 0
function Assert-Equal($Actual, $Expected, [string]$Case) {
    if ($Actual -ne $Expected) { throw "ASSERTION_FAILED: $Case ($Actual / $Expected)" }
    $script:assertions++
}
function Check([string]$Name, [string]$Conclusion = 'success', [string]$Status = 'completed') {
    [pscustomobject]@{ name = $Name; status = $Status; conclusion = $Conclusion }
}
$detector = Check 'Detect immutable validation plan'
$gate = Check 'Immutable validation gate'
$heavy = Check 'Validate immutable unit / Validate immutable multi-repo unit'
$docs = Check 'Validate submitted Email diagrams and semantic source references' 'skipped'
Assert-Equal (Get-OrchestrationCheckSummary @($detector, $gate, $heavy, $docs)).outcome 'passed' 'new immutable unit with conditional docs'
Assert-Equal (Get-OrchestrationCheckSummary @($detector, $gate, (Check 'Validate immutable unit' 'skipped'), $docs)).outcome 'passed' 'attestation reuse with successful gate'
Assert-Equal (Get-OrchestrationCheckSummary @($detector, $heavy)).outcome 'missing' 'immutable gate must be reported'
Assert-Equal (Get-OrchestrationCheckSummary @($detector, (Check 'Immutable validation gate' 'failure'), $docs)).outcome 'failed' 'failed gate blocks'
Assert-Equal (Get-OrchestrationCheckSummary @($detector, (Check 'Immutable validation gate' '' 'in_progress'), $docs)).outcome 'pending' 'pending gate blocks'
Assert-Equal (Get-OrchestrationCheckSummary @($detector, $gate, (Check 'unknown security job' 'skipped'))).outcome 'failed' 'unknown skipped check blocks'
Assert-Equal (Get-OrchestrationCheckSummary @($gate, (Check 'Validate immutable unit / unknown job' 'skipped'))).outcome 'failed' 'unknown reusable child blocks'
Assert-Equal (Get-OrchestrationCheckSummary @($gate, (Check $heavy.name 'failure'))).outcome 'failed' 'failed heavy check blocks despite gate'
Assert-Equal (Get-OrchestrationCheckSummary @($docs)).outcome 'failed' 'conditional docs require gate'
Assert-Equal (Get-OrchestrationCheckSummary @()).outcome 'missing' 'no checks blocks'
Assert-Equal (Get-OrchestrationCheckSummary @((Check 'Multi Repo Backend Build'))).outcome 'passed' 'legacy satellite success'
Assert-Equal (Get-OrchestrationCheckSummary @((Check 'Multi Repo Backend Build' 'failure'))).outcome 'failed' 'legacy satellite failure'
function Parse-GitHubPullRequestReference { param($PrReference) [pscustomobject]@{ repo = 'example/repo'; number = 1 } }
function Get-ToolConfig { [pscustomobject]@{ githubToken = 'fixture-only' } }
$script:restChecks = @()
$script:cliChecks = @([pscustomobject]@{name='Multi Repo Backend Build';status='COMPLETED';conclusion='SUCCESS';detailsUrl='https://github.com/example/repo/actions/runs/12345/job/678'})
$script:cliCalls = 0
function Invoke-GitHubApi {
    param($Method, $Uri, $Token, $Body)
    if ($Uri -like '*/check-runs*') { return [pscustomobject]@{check_runs=$script:restChecks} }
    return [pscustomobject]@{state='open';merged=$false;merged_at=$null;head=@{sha=('a'*40)};html_url='https://github.com/example/repo/pull/1';merge_commit_sha=$null}
}
function Invoke-Gh {
    param($CliArgs, [switch]$UseStoredCredentials)
    $script:cliCalls++
    return ([pscustomobject]@{state='OPEN';mergedAt=$null;mergeCommit=@{oid=$null};headRefOid=('a'*40);url='https://github.com/example/repo/pull/1';statusCheckRollup=$script:cliChecks}|ConvertTo-Json -Depth 6)
}
$snapshot = Get-OrchestrationPullRequestRemoteSnapshot 'https://github.com/example/repo/pull/1' 'example/repo'
Assert-Equal $script:cliCalls 1 'empty REST checks use authenticated CLI'
Assert-Equal (Get-OrchestrationCheckRunId $snapshot.checks) '12345' 'CLI run id recovered'
Assert-Equal (Get-OrchestrationCheckSummary $snapshot.checks).outcome 'passed' 'actual CLI checks retained'
$script:cliChecks = @()
$snapshot = Get-OrchestrationPullRequestRemoteSnapshot 'https://github.com/example/repo/pull/1' 'example/repo'
Assert-Equal (Get-OrchestrationCheckSummary $snapshot.checks).outcome 'missing' 'both empty transports still block'
$script:restChecks = @([pscustomobject]@{name='Multi Repo Backend Build';status='completed';conclusion='failure';details_url='https://github.com/example/repo/actions/runs/999/job/1'})
$callsBefore = $script:cliCalls
$snapshot = Get-OrchestrationPullRequestRemoteSnapshot 'https://github.com/example/repo/pull/1' 'example/repo'
Assert-Equal $script:cliCalls $callsBefore 'REST failure is authoritative'
Assert-Equal (Get-OrchestrationCheckSummary $snapshot.checks).outcome 'failed' 'REST failure never replaced with success'
[pscustomobject]@{status='passed';assertions=$assertions;scope='immutable_checks_and_empty_rest_rollup';networkUsed=$false}|ConvertTo-Json

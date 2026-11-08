$ErrorActionPreference = 'Stop'
$tokens = $null
$parseErrors = $null
$ast = [Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot 'opsxj.ps1'), [ref]$tokens, [ref]$parseErrors)
if ($parseErrors.Count -gt 0) { throw 'Orchestrator parse failed.' }
foreach ($name in @('Complete-OrchestratedArchiveAfterRemoteVerification', 'Invoke-JiraDone', 'Invoke-Archive')) {
    $definition = $ast.Find({ param($node) $node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq $name }, $true)
    . ([scriptblock]::Create($definition.Extent.Text))
}
$script:calls = New-Object 'System.Collections.Generic.List[string]'
$script:deliveryPending = $true
$script:cleanupPending = $false
function Invoke-LocalDeliveryCheckpoint {
    param($RepoRoot, $IssueKey, $ChangeRoot, $Stage, $Operation)
    $script:calls.Add("delivery:$Operation")
    if ($Stage -ne 'final') { throw 'Final closure requires final stage.' }
    if ($script:deliveryPending) { throw 'OPSXJ_LOCAL_DELIVERY_PENDING: local_delivery_pending' }
    return [pscustomobject]@{ state = 'verified' }
}
function Invoke-OrchestratedArchiveLocalReconciliation {
    param($RepoRoot, $IssueKey, $ChangeName, $ArchiveState, $RemoteName, $BaseBranch, [switch]$PrimaryDeliveryVerified)
    if (-not $PrimaryDeliveryVerified) { throw 'Reconciliation must receive a verified primary checkout.' }
    $script:calls.Add('reconcile')
    return [pscustomobject]@{ state = if ($script:cleanupPending) { 'pending' } else { 'completed' }; actions = @(); pending = @('fixture_pending') }
}
function Complete-JiraIssueAfterArchiveVerification { param($IssueKey) $script:calls.Add('jira-done'); return 'Done' }
function Get-JiraIssueData { param($IssueKey) return [pscustomobject]@{ key = $IssueKey } }
function Assert-IssueHasText { param($Issue) }
function Get-RepoRoot { return (Split-Path -Parent (Split-Path -Parent $PSScriptRoot)) }
function Set-JiraIssueToDone { param($IssueKey) $script:calls.Add('direct-jira-done'); return 'Done' }
function Assert-FailsPending { param([scriptblock]$Action)
    $failed = $false
    try { & $Action | Out-Null } catch { $failed = $_.Exception.Message -like '*local_delivery_pending*' }
    if (-not $failed) { throw 'Expected pending local delivery failure.' }
}
$arguments = @{ RepoRoot = 'fixture'; IssueKey = 'SCRUM-999'; ChangeName = 'fixture'; ArchivePath = 'fixture'; RemoteName = 'origin'; BaseBranch = 'main'; PrUrl = 'https://example.invalid/pr/1' }
Assert-FailsPending { Complete-OrchestratedArchiveAfterRemoteVerification @arguments }
if (($script:calls -join ',') -ne 'delivery:deliver') { throw 'A failed delivery must not reconcile resources or finalize Jira.' }
Write-Output 'PASS: failed delivery preserves resources and does not close Jira.'
$script:calls.Clear(); $script:deliveryPending = $false; $script:cleanupPending = $true
Assert-FailsPending { Complete-OrchestratedArchiveAfterRemoteVerification @arguments }
if (($script:calls -join ',') -ne 'delivery:deliver,reconcile') { throw 'Pending reconciliation must not finalize Jira.' }
Write-Output 'PASS: pending reconciliation does not close Jira.'
$script:calls.Clear(); $script:cleanupPending = $false
$result = @(Complete-OrchestratedArchiveAfterRemoteVerification @arguments)[-1]
if ($result.state -ne 'completed' -or ($script:calls -join ',') -ne 'delivery:deliver,reconcile,jira-done') { throw 'Required closure order was not preserved.' }
Write-Output 'PASS: verified delivery precedes reconciliation and Jira closure.'
$script:calls.Clear(); $script:deliveryPending = $true
Assert-FailsPending { Invoke-JiraDone -IssueKey 'SCRUM-999' }
if (($script:calls -join ',') -ne 'delivery:close-check') { throw 'Direct jira-done bypassed the final delivery guard.' }
Write-Output 'PASS: direct jira-done cannot bypass local delivery.'
$script:legacyArchiveFixture = Join-Path ([IO.Path]::GetTempPath()) ('opsxj-local-delivery-legacy-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $script:legacyArchiveFixture -Force | Out-Null
try {
    Set-Content -LiteralPath (Join-Path $script:legacyArchiveFixture 'orchestration-state.json') -Value '{}'
    function Resolve-ChangeNameFromIssueKey { param($RepoRoot, $IssueKey) return 'fixture' }
    function Get-OrchestrationStatePath { param($RepoRoot, $ChangeName) return (Join-Path $RepoRoot 'absent-active-state.json') }
    function Get-ArchivedChangeDirectory { param($RepoRoot, $ChangeName) return $script:legacyArchiveFixture }
    $blocked = $false
    try { Invoke-Archive -RepoRoot $script:legacyArchiveFixture -IssueOrChange 'SCRUM-999' | Out-Null }
    catch { $blocked = $_.Exception.Message -like '*OPSXJ_ORCHESTRATED_ARCHIVE_REQUIRED*' }
    if (-not $blocked) { throw 'Legacy archive bypassed the orchestrated closure guard.' }
    Write-Output 'PASS: legacy archive cannot bypass delivery through an archived orchestration state.'
}
finally {
    $resolvedFixture = [IO.Path]::GetFullPath($script:legacyArchiveFixture)
    if (-not $resolvedFixture.StartsWith((Join-Path ([IO.Path]::GetTempPath()) 'opsxj-local-delivery-legacy-'))) { throw 'Unsafe fixture cleanup path.' }
    Remove-Item -LiteralPath $resolvedFixture -Recurse -Force
}

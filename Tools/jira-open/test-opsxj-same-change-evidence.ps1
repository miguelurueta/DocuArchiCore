$ErrorActionPreference = 'Stop'
$sourcePath = Join-Path $PSScriptRoot 'opsxj.ps1'
$parseTokens = $null
$parseErrors = $null
$syntax = [Management.Automation.Language.Parser]::ParseFile($sourcePath, [ref]$parseTokens, [ref]$parseErrors)
if ($parseErrors.Count -gt 0) { throw 'OPSXJ_SYNTAX_INVALID' }
$functionNames = @('Test-ValidationEvidenceCommitCurrent', 'Test-ArchitectureReviewCoordinatorMetadataCommits')
foreach ($name in $functionNames) {
    $declaration = $syntax.Find({ param($node) $node -is [Management.Automation.Language.FunctionDefinitionAst] -and $node.Name -eq $name }.GetNewClosure(), $true)
    if ($null -eq $declaration) { throw "FUNCTION_NOT_FOUND: $name" }
    Invoke-Expression $declaration.Extent.Text
}
function Invoke-GitAtRepoRoot {
    param([string]$RepoRoot, [string[]]$CliArgs, [switch]$IgnoreExitCode)
    $output = & git -C $RepoRoot @CliArgs 2>&1
    $code = $LASTEXITCODE
    if ($code -ne 0 -and -not $IgnoreExitCode) { throw "GIT_FAILED: $($CliArgs[0])" }
    $global:LASTEXITCODE = $code
    return (($output | ForEach-Object { [string]$_ }) -join "`n").Trim()
}
$temporaryRoot = Join-Path ([IO.Path]::GetTempPath()) ('opsxj-evidence-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $temporaryRoot | Out-Null
$change = 'scrum-495-evidence-fixture'
$changeRoot = Join-Path $temporaryRoot "openspec/changes/$change"
New-Item -ItemType Directory -Path $changeRoot -Force | Out-Null
Invoke-GitAtRepoRoot $temporaryRoot @('init', '-q') | Out-Null
Invoke-GitAtRepoRoot $temporaryRoot @('config', 'user.email', 'fixture@example.invalid') | Out-Null
Invoke-GitAtRepoRoot $temporaryRoot @('config', 'user.name', 'Evidence fixture') | Out-Null
Set-Content (Join-Path $temporaryRoot 'source.cs') 'class ActualSource {}'
Set-Content (Join-Path $changeRoot 'architecture-review.json') '{}'
Set-Content (Join-Path $changeRoot 'validation-evidence.json') '{}'
Invoke-GitAtRepoRoot $temporaryRoot @('add', '.') | Out-Null
Invoke-GitAtRepoRoot $temporaryRoot @('commit', '-qm', 'validated source') | Out-Null
$validated = Invoke-GitAtRepoRoot $temporaryRoot @('rev-parse', 'HEAD')
$cases = 0
function Assert-Result {
    param([bool]$Actual, [bool]$Expected, [string]$Case)
    if ($Actual -ne $Expected) { throw "ASSERTION_FAILED: $Case" }
    $script:cases++
}
function Commit-File {
    param([string]$RelativePath, [string]$Content)
    $target = Join-Path $temporaryRoot $RelativePath
    New-Item -ItemType Directory -Path (Split-Path $target -Parent) -Force | Out-Null
    Set-Content -LiteralPath $target -Value $Content
    Invoke-GitAtRepoRoot $temporaryRoot @('add', '--', $RelativePath) | Out-Null
    Invoke-GitAtRepoRoot $temporaryRoot @('commit', '-qm', 'fixture transition') | Out-Null
    return (Invoke-GitAtRepoRoot $temporaryRoot @('rev-parse', 'HEAD'))
}
Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $validated $validated $change) $true 'exact validated commit'
$recorded = Commit-File "openspec/changes/$change/validation-evidence.json" '{"result":"PASS"}'
Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $validated $recorded $change) $true 'versioned validation record'
Assert-Result (Test-ArchitectureReviewCoordinatorMetadataCommits $temporaryRoot $change $validated $recorded) $true 'recording validation preserves architecture review'
$reviewed = Commit-File "openspec/changes/$change/architecture-review.json" '{"status":"passed"}'
Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $validated $reviewed $change) $true 'recording review preserves validation'
Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $validated $reviewed) $false 'no same-change declaration is strict'
Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $validated $reviewed '../invalid') $false 'invalid same-change declaration is strict'
$sync = Commit-File "openspec/changes/$change/sync.md" 'PR merged'
$state = Commit-File "openspec/changes/$change/orchestration-state.json" '{"phase":"published"}'
Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $validated $state $change) $true 'publish reconciliation preserves validation'
Assert-Result (Test-ArchitectureReviewCoordinatorMetadataCommits $temporaryRoot $change $validated $state) $true 'publish reconciliation preserves review'
$foreign = Commit-File 'openspec/changes/scrum-other/architecture-review.json' '{}'
Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $validated $foreign $change) $false 'another change review invalidates validation'
Assert-Result (Test-ArchitectureReviewCoordinatorMetadataCommits $temporaryRoot $change $validated $foreign) $false 'another change review invalidates review'
Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $foreign $validated $change) $false 'non-ancestor evidence invalidates validation'
foreach ($path in @('source.cs','Docs/contract.md',"openspec/changes/$change/specs/capability/spec.md","openspec/changes/$change/tasks.md","openspec/changes/$change/design.md")) {
    # Restore the valid metadata tree through a new commit, preserving history.
    Invoke-GitAtRepoRoot $temporaryRoot @('read-tree', '--reset', '-u', $state) | Out-Null
    Invoke-GitAtRepoRoot $temporaryRoot @('commit', '-qm', 'restore validated metadata tree') | Out-Null
    $changed = Commit-File $path ('changed ' + $path)
    Assert-Result (Test-ValidationEvidenceCommitCurrent $temporaryRoot $validated $changed $change) $false "changed $path invalidates validation"
    Assert-Result (Test-ArchitectureReviewCoordinatorMetadataCommits $temporaryRoot $change $validated $changed) $false "changed $path invalidates review"
}
[ordered]@{status='passed';assertions=$cases;fixture=$temporaryRoot;scope='real_git_history_same_change_metadata_and_source_rejections'} | ConvertTo-Json -Compress

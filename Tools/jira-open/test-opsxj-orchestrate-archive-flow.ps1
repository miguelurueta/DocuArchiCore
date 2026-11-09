$ErrorActionPreference = "Stop"

function Assert-Contains {
    param(
        [string]$Value,
        [string]$Expected
    )
    if (-not $Value.Contains($Expected)) {
        throw "Expected output to contain '$Expected'. Actual: $Value"
    }
}

function Run-Git {
    param(
        [string]$RepoRoot,
        [string[]]$CliArgs
    )
    Push-Location $RepoRoot
    try {
        $previousEap = $ErrorActionPreference
        $ErrorActionPreference = "Continue"
        $output = & git @CliArgs 2>&1
        $ErrorActionPreference = $previousEap
        if ($LASTEXITCODE -ne 0) {
            $text = ($output | ForEach-Object { "$_" }) -join "`n"
            throw "git $($CliArgs -join ' ') failed. $text"
        }
    }
    finally {
        Pop-Location
    }
}

function Get-ComparableCheckoutStatus {
    param([string]$RepoRoot)

    return ((& git -C $RepoRoot status --porcelain=v1 2>&1) |
        Where-Object { "$_" -notmatch "openspec[\\/]+logs[\\/].+\.jsonl$" } |
        Out-String).Trim()
}

function Invoke-ExpectedFailure {
    param([scriptblock]$ScriptBlock)

    $previousEap = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    try {
        try {
            return (& $ScriptBlock 2>&1 | Out-String)
        }
        catch {
            return ($_.Exception.Message | Out-String)
        }
    }
    finally {
        $ErrorActionPreference = $previousEap
    }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-orchestrate-archive-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $workspaceRoot = Join-Path $tempRoot "workspace"
    $repoGroupRoot = Join-Path $workspaceRoot "DocuArchiCore"
    $orchestratorRoot = Join-Path $repoGroupRoot "DocuArchiCore"
    $satelliteRoot = Join-Path $repoGroupRoot "MiApp.Services"
    $toolDir = Join-Path $orchestratorRoot "Tools/jira-open"
    $fakeBin = Join-Path $tempRoot "fake-bin"
    $issueKey = "OPSXJ-4000"
    $changeName = "opsxj-4000-orchestrated-archive-cleanup"

    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $orchestratorRoot "openspec/changes/$changeName") -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $orchestratorRoot "openspec/changes/$changeName/specs/jira-opsxj-4000") -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $orchestratorRoot "openspec/logs") -Force | Out-Null
    New-Item -ItemType Directory -Path $satelliteRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $fakeBin -Force | Out-Null

    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj.ps1") -Destination (Join-Path $toolDir "opsxj.ps1") -Force
    # This suite exercises remote/archive bookkeeping with explicit local
    # delivery doubles. Real Git delivery/build/recovery is covered by
    # test-local-delivery.cjs; closure ordering also has a focused AST test.
    $deliveryDouble = @'
function Invoke-LocalDeliveryCheckpoint {
    param($RepoRoot, $IssueKey, $ChangeRoot, $Stage, $Operation, [switch]$AllowPending)
    if ($global:localDeliveryFixtureMode -ne 'verified') {
        throw 'OPSXJ_LOCAL_DELIVERY_PENDING: local_delivery_pending fixture'
    }
    $script:OpsxjLocalDeliveryAttempted = $true
    Run-Git -RepoRoot $RepoRoot -CliArgs @('switch', 'main')
    return [pscustomobject]@{ state = 'verified'; stage = 'final' }
}
'@
    $copiedScript = Join-Path $toolDir 'opsxj.ps1'
    $copiedText = Get-Content -LiteralPath $copiedScript -Raw
    $dispatchAnchor = "if (`$Command -eq 'jira-batch') {"
    Set-Content -LiteralPath $copiedScript -Value ($copiedText.Replace($dispatchAnchor, $deliveryDouble + "`n" + $dispatchAnchor)) -NoNewline
    $global:localDeliveryFixtureMode = 'pending'
    Set-Content -Path (Join-Path $fakeBin "openspec.cmd") -Value @'
@echo off
if /I "%1"=="archive" (
  if not exist "openspec\changes\archive" mkdir "openspec\changes\archive"
  xcopy "openspec\changes\%2" "openspec\changes\archive\2026-03-24-%2" /E /I /Q /Y >nul
)
exit /b 0
'@ -NoNewline

    Set-Content -Path (Join-Path $orchestratorRoot "README.md") -Value "orchestrator repo" -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/changes/$changeName/.openspec.yaml") -Value "schema: spec-driven`ncreated: 2026-03-24" -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/changes/$changeName/proposal.md") -Value "proposal" -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/changes/$changeName/design.md") -Value @'
## Context

Archive test design.

## PR Composition Strategy

Strategy: multi_repo_independent

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: https://github.com/example/DocuArchiCore/pull/500

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | compiles against main |
| 2 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services merged | multi-repo build success |
'@ -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/changes/$changeName/specs/jira-opsxj-4000/spec.md") -Value "## ADDED Requirements" -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/changes/$changeName/tasks.md") -Value @'
## 1. Discovery

- [x] 1.1 done
- [ ] 1.2 handoff after archive <!-- opsxj:post-publish -->
'@ -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/changes/$changeName/sync.md") -Value @'
## Repo Impact Plan

| Repo | Impacta? | Tipo impacto | Motivo | opsxj:new | PR | opsxj:archive | Estado |
|---|---|---|---|---|---|---|---|
| `DocuArchiCore` | `yes` | `implementation_required` | `orquestador openspec central` | `done` | `https://github.com/example/DocuArchiCore/pull/500` | `pending` | `in_review` |
| `MiApp.Services` | `yes` | `implementation_required` | `service implementation` | `done` | `https://github.com/example/MiApp.Services/pull/321` | `pending` | `in_review` |
'@ -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/logs/$issueKey.log.jsonl") -Value '{"step":"before-cleanup"}' -NoNewline

    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("init")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.name", "opsxj-test")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", ".")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "init")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("branch", "-M", "main")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("remote", "add", "origin", "https://github.com/example/DocuArchiCore.git")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", "-b", $changeName)
    Set-Content -Path (Join-Path $orchestratorRoot "archive-feature.txt") -Value "archive change" -NoNewline
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", "archive-feature.txt")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-4000 archive feature")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", "main")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("merge", "--no-ff", $changeName, "-m", "merge $changeName")

    Set-Content -Path (Join-Path $satelliteRoot "service.txt") -Value "service repo" -NoNewline
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("init")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("config", "user.name", "opsxj-test")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("add", ".")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("commit", "-m", "init")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("branch", "-M", "main")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("remote", "add", "origin", "https://github.com/example/MiApp.Services.git")

    $worktreePath = Join-Path $workspaceRoot ".tmp/opsxj/opsxj-40-miapp-se-opsxj-4000-o"
    $worktreeParent = Split-Path -Parent $worktreePath
    New-Item -ItemType Directory -Path $worktreeParent -Force | Out-Null
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("worktree", "add", "--detach", $worktreePath, "HEAD")
    Set-Content -Path (Join-Path $worktreePath ".opsxj-marker.txt") -Value "managed worktree" -NoNewline

    $metadataRoot = Join-Path $orchestratorRoot ".opsxj/orchestrator/worktrees/opsxj-4000"
    New-Item -ItemType Directory -Path $metadataRoot -Force | Out-Null
    Set-Content -Path (Join-Path $metadataRoot "miapp-services.json") -Value @"
{
  "issueKey": "$issueKey",
  "repo": "MiApp.Services",
  "repoRoot": "$($satelliteRoot -replace '\\','\\\\')",
  "changeName": "$changeName",
  "worktreePath": "$($worktreePath -replace '\\','\\\\')",
  "createdUtc": "2026-03-24T00:00:00.0000000Z",
  "lastUsedUtc": "2026-03-24T00:00:00.0000000Z",
  "checkoutState": {
    "currentBranch": "main",
    "reasons": [ "branch_in_use" ]
  }
}
"@ -NoNewline

    $previousPath = $env:PATH
    $env:PATH = "$fakeBin;$previousPath"
    $env:JIRA_BASE_URL = "https://example.atlassian.net"
    $env:JIRA_EMAIL = "bot@example.com"
    $env:JIRA_API_TOKEN = "token"
    $env:GIT_BASE_BRANCH = "main"
    $env:GITHUB_TOKEN = "test-token"
    $env:OPSXJ_TEST_SKIP_REMOTE_FETCH = "1"
    $env:OPSXJ_TEST_SKIP_GIT_PUSH = "1"
    $env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE = "0"
    $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED = "1"
    $env:OPSXJ_OPENSPEC_REVIEWED_BY = "opsxj-test"
    $global:archiveFixtureJiraTransitions = 0
    $global:archiveCheckMode = "pending"

    function global:Invoke-RestMethod {
        param(
            [string]$Method,
            [string]$Uri,
            [hashtable]$Headers,
            [string]$Body
        )

        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*/pulls/*") {
            if ($Uri -like "*/pulls/999") {
                return @{
                    merged = $false
                    merged_at = $null
                    state = "open"
                    html_url = "https://github.com/example/DocuArchiCore/pull/999"
                    head = @{ sha = "1111111111111111111111111111111111111111" }
                }
            }
            return @{
                merged = $true
                merged_at = "2026-03-24T00:00:00Z"
                state = "closed"
                html_url = if ($Uri -like "*/500") { "https://github.com/example/DocuArchiCore/pull/500" } else { "https://github.com/example/MiApp.Services/pull/321" }
            }
        }

        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*/commits/*/check-runs?per_page=100") {
            if ($global:archiveCheckMode -eq "missing_gate") {
                return @{
                    check_runs = @(
                        @{ name = "Multi Repo Backend Build"; status = "completed"; conclusion = "success"; details_url = "https://github.com/example/DocuArchiCore/actions/runs/1" }
                    )
                }
            }
            return @{
                check_runs = @(
                    @{ name = "Multi Repo Backend Build"; status = "in_progress"; conclusion = $null; details_url = "https://github.com/example/DocuArchiCore/actions/runs/1" }
                )
            }
        }

        if ($Method -ieq "Get" -and $Uri -like "*/rest/api/3/issue/*?fields=summary,description*") {
            return @{
                fields = @{
                    summary = "Archive orchestration cleanup"
                    description = @{
                        type = "doc"
                        content = @(
                            @{
                                type = "paragraph"
                                content = @(
                                    @{ type = "text"; text = "Test description" }
                                )
                            }
                        )
                    }
                }
            }
        }

        if ($Method -ieq "Get" -and $Uri -like "*/rest/api/3/issue/*/transitions") {
            return @{
                transitions = @(
                    @{
                        id = "31"
                        to = @{ name = "Done" }
                    }
                )
            }
        }

        if ($Method -ieq "Post" -and $Uri -like "*/rest/api/3/issue/*/transitions") {
            $global:archiveFixtureJiraTransitions++
            return @{}
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    Push-Location $orchestratorRoot
    try {
        $scriptPath = Join-Path $toolDir "opsxj.ps1"
        $designPath = Join-Path $orchestratorRoot "openspec/changes/$changeName/design.md"
        $validDesign = Get-Content -Path $designPath -Raw
        $invalidDesign = $validDesign.Replace("| 2 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services merged | multi-repo build success |", "| 2 | DocuArchiCore | final_integration | repo_build | MiApp.Services merged | multi-repo build success |")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", $changeName)
        Set-Content -Path $designPath -Value $invalidDesign -NoNewline
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", "openspec/changes/$changeName/design.md")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-4000 invalid final integration fixture")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", "main")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("merge", "--no-ff", $changeName, "-m", "merge invalid final integration fixture")
        $invalidArchiveOutput = Invoke-ExpectedFailure { & $scriptPath "orchestrate:archive" $issueKey -Yes -SkipSpecs -NonInteractive }
        Assert-Contains -Value $invalidArchiveOutput -Expected "Final integration PR must declare Validation Mode full_reconstruct before archive."
        if (-not (Test-Path (Join-Path $orchestratorRoot "openspec/logs/$issueKey.log.jsonl"))) {
            throw "Issue log should remain when archive preflight fails."
        }
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", "--", "openspec/logs/$issueKey.log.jsonl")

        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", $changeName)
        Set-Content -Path $designPath -Value $validDesign -NoNewline
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", "openspec/changes/$changeName/design.md")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-4000 restore final integration evidence")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", "main")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("merge", "--squash", $changeName)
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "squash restored final integration evidence")
        Set-Content -Path (Join-Path $orchestratorRoot "caller-local-untracked.txt") -Value "must survive" -NoNewline
        $beforeStatus = Get-ComparableCheckoutStatus -RepoRoot $orchestratorRoot
        $output = (& $scriptPath "orchestrate:archive" $issueKey -Yes -SkipSpecs -NonInteractive 2>&1 | Out-String)
        Assert-Contains -Value $output -Expected "Archive state: archive_pr_pending"
        Assert-Contains -Value $output -Expected "rerun with -AutoMerge"
        if (-not (Test-Path (Join-Path $orchestratorRoot "openspec/changes/$changeName"))) {
            throw "Original checkout must retain the active change until the archive PR is merged."
        }
        $originalBranch = (& git -C $orchestratorRoot rev-parse --abbrev-ref HEAD).Trim()
        if ($originalBranch -ne "main") { throw "Original checkout branch changed: $originalBranch" }
        $afterStatus = Get-ComparableCheckoutStatus -RepoRoot $orchestratorRoot
        if ($beforeStatus -ne $afterStatus) { throw "Original checkout status changed. Before: '$beforeStatus'; after: '$afterStatus'." }
        $archiveWorktree = Join-Path $repoGroupRoot ".tmp/opsxj-archive/opsxj-4000"
        if (-not (Test-Path $archiveWorktree)) { throw "Archive worktree should remain available for PR review." }
        $preparedArchive = Get-ChildItem -Path (Join-Path $archiveWorktree "openspec") -Recurse -Directory | Where-Object { $_.Name -like "*-$changeName" } | Select-Object -First 1
        if ($null -eq $preparedArchive) { throw "Prepared archive directory should exist in the retained worktree." }
        $preparedStatePath = Join-Path $preparedArchive.FullName "orchestration-state.json"
        if (-not (Test-Path $preparedStatePath)) { throw "Prepared archive must retain orchestration state." }
        $preparedState = Get-Content -Path $preparedStatePath -Raw | ConvertFrom-Json
        if ([string]$preparedState.archive.state -ne "prepared") { throw "Prepared archive state must be persisted before retry." }
        foreach ($property in @("worktreePath", "branch", "prUrl", "prNumber", "archiveCommitSha", "preparedAtUtc", "remoteVerifiedAtUtc")) {
            if ($null -eq $preparedState.archive.PSObject.Properties[$property]) { throw "Prepared archive state is missing '$property'." }
        }
        if ([string]$preparedState.archive.worktreePath -notlike "*$([System.IO.Path]::DirectorySeparatorChar).tmp$([System.IO.Path]::DirectorySeparatorChar)opsxj-archive*") {
            throw "Archive worktree path must be persisted only under the managed local archive root."
        }
        if (-not (Test-Path (Join-Path $preparedArchive.FullName "operationalSnapshot.json"))) { throw "Prepared archive must include operationalSnapshot.json." }
        if (-not (Test-Path (Join-Path $preparedArchive.FullName "flow-metrics.json"))) { throw "Prepared archive must include flow-metrics.json." }
        $archiveCommitCount = [int]((& git -C $archiveWorktree rev-list --count "main..HEAD").Trim())
        if ($archiveCommitCount -ne 1) { throw "Archive evidence must be included in the single archive commit; found $archiveCommitCount commits." }
        $flowMetrics = Get-Content -LiteralPath (Join-Path $preparedArchive.FullName "flow-metrics.json") -Raw | ConvertFrom-Json
        foreach ($phase in @("planning", "publication", "dependencyWait", "ci", "merge", "evidence", "archive", "jira")) {
            if ($null -eq $flowMetrics.phases.PSObject.Properties[$phase]) { throw "flow-metrics.json is missing '$phase'." }
        }
        $resumeOutput = (& $scriptPath "orchestrate:archive" $issueKey -Yes -SkipSpecs -NonInteractive -Resume -AutoMerge 2>&1 | Out-String)
        Assert-Contains -Value $resumeOutput -Expected "Archive state: ci_pending"
        if ($resumeOutput -match "Assert-TasksCompletedForFlow|proposal.md|tasks.md") { throw "Prepared archive retry must not run gates for active artifacts." }
        if ($global:archiveFixtureJiraTransitions -ne 0) { throw "Pending archive CI must not transition Jira." }
        $global:archiveCheckMode = "missing_gate"
        $missingGateOutput = (& $scriptPath "orchestrate:archive" $issueKey -Yes -SkipSpecs -NonInteractive -Resume 2>&1 | Out-String)
        Assert-Contains -Value $missingGateOutput -Expected "Immutable validation gate"

        # Simulate the archive PR reaching the remote base. The test uses a local
        # origin/main tracking ref so remote verification stays hermetic.
        Remove-Item -LiteralPath (Join-Path $orchestratorRoot "caller-local-untracked.txt") -Force
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("merge", "--squash", "archive/$changeName")
        # The fake OpenSpec executable copies the archive but intentionally does
        # not remove the source directory, unlike the real archive command.
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("rm", "-r", "-f", "--", "openspec/changes/$changeName")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "merge archived change")
        $remoteArchiveSha = (& git -C $orchestratorRoot rev-parse HEAD).Trim()
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("update-ref", "refs/remotes/origin/main", $remoteArchiveSha)

        $unrelatedArchiveWorktree = Join-Path $repoGroupRoot ".tmp/opsxj-archive/opsxj-4999"
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("worktree", "add", "-b", "archive/unrelated-change", $unrelatedArchiveWorktree, "main")
        if (-not (Test-Path $unrelatedArchiveWorktree)) { throw "Unrelated archive worktree fixture must exist." }

        # A dirty coordinator checkout must remain untouched even though the
        # remote archive is already confirmed.
        Set-Content -Path (Join-Path $archiveWorktree "archive-local-untracked.txt") -Value "preserve archive worktree" -NoNewline
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", $changeName)
        Set-Content -Path (Join-Path $orchestratorRoot "coordinator-local-untracked.txt") -Value "preserve coordinator checkout" -NoNewline
        $dirtyCoordinatorOutput = Invoke-ExpectedFailure { & $scriptPath "orchestrate:archive" $issueKey -Yes -SkipSpecs -NonInteractive -Resume }
        Assert-Contains -Value $dirtyCoordinatorOutput -Expected "OPSXJ_LOCAL_DELIVERY_PENDING"
        if ($dirtyCoordinatorOutput.Contains('Archive state: completed')) { throw 'Pending delivery cannot report completed.' }
        if ($global:archiveFixtureJiraTransitions -ne 0) { throw 'Pending delivery cannot finalize Jira.' }
        if ((& git -C $orchestratorRoot rev-parse --abbrev-ref HEAD).Trim() -ne $changeName) { throw "Dirty coordinator checkout must not be switched." }
        if (-not (Test-Path $archiveWorktree)) { throw "Dirty archive worktree must not be removed." }
        $activeOnMain = (& git -C $orchestratorRoot ls-tree -r --name-only main -- "openspec/changes/$changeName" | Out-String).Trim()
        if (-not [string]::IsNullOrWhiteSpace($activeOnMain)) { throw "Remote archive merge must remove the active change from the coordinator base." }

        # A local main ahead of origin/main is a non-destructive pending state.
        Remove-Item -LiteralPath (Join-Path $orchestratorRoot "coordinator-local-untracked.txt") -Force
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", "main")
        Set-Content -Path (Join-Path $orchestratorRoot "local-main-divergence.txt") -Value "temporary divergent main" -NoNewline
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", "local-main-divergence.txt")
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "temporary local main divergence")
        $localMainDivergedSha = (& git -C $orchestratorRoot rev-parse HEAD).Trim()
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", $changeName)
        $divergedBaseOutput = Invoke-ExpectedFailure { & $scriptPath "orchestrate:archive" $issueKey -Yes -SkipSpecs -NonInteractive -Resume }
        Assert-Contains -Value $divergedBaseOutput -Expected "OPSXJ_LOCAL_DELIVERY_PENDING"
        if ((& git -C $orchestratorRoot rev-parse --abbrev-ref HEAD).Trim() -ne $changeName) { throw "Divergent coordinator base must not switch the checkout." }

        # Restore the disposable fixture base using a compare-and-swap ref update;
        # the archive worktree remains dirty, so only checkout normalization may run.
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("update-ref", "refs/heads/main", $remoteArchiveSha, $localMainDivergedSha)
        $global:localDeliveryFixtureMode = 'verified'
        $dirtyArchiveOutput = Invoke-ExpectedFailure { & $scriptPath "orchestrate:archive" $issueKey -Yes -SkipSpecs -NonInteractive -Resume }
        Assert-Contains -Value $dirtyArchiveOutput -Expected "archive_worktree_dirty"
        if ($global:archiveFixtureJiraTransitions -ne 0) { throw 'Pending archive reconciliation cannot finalize Jira.' }
        if ((& git -C $orchestratorRoot rev-parse --abbrev-ref HEAD).Trim() -ne "main") { throw "Clean coordinator checkout must return to main even when archive worktree cleanup is pending." }
        if (-not (Test-Path $archiveWorktree)) { throw "Dirty archive worktree must remain for manual recovery." }

        # Once the dedicated worktree is clean, a remote-completed resume removes
        # only this archive's managed resources and leaves other worktrees intact.
        Remove-Item -LiteralPath (Join-Path $archiveWorktree "archive-local-untracked.txt") -Force
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("checkout", $changeName)
        $completedReconciliationOutput = (& $scriptPath "orchestrate:archive" $issueKey -Yes -SkipSpecs -NonInteractive -Resume 2>&1 | Out-String)
        Assert-Contains -Value $completedReconciliationOutput -Expected "Archive local reconciliation: completed"
        Assert-Contains -Value $completedReconciliationOutput -Expected "Archive local reconciliation action: archive_worktree_removed"
        Assert-Contains -Value $completedReconciliationOutput -Expected "Archive local reconciliation action: coordinator_delivery_verified"
        if ($global:archiveFixtureJiraTransitions -ne 1) { throw ("Jira must close once, after verified delivery and reconciliation; actual transitions: {0}." -f $global:archiveFixtureJiraTransitions) }
        if ((& git -C $orchestratorRoot rev-parse --abbrev-ref HEAD).Trim() -ne "main") { throw "Completed reconciliation must leave the coordinator on main." }
        if (Test-Path $archiveWorktree) { throw "Completed reconciliation must remove its dedicated archive worktree." }
        if (Test-Path (Join-Path $repoGroupRoot ".tmp/opsxj-archive/metadata/opsxj-4000.json")) { throw "Completed reconciliation must remove its archive metadata." }
        if (-not (Test-Path $unrelatedArchiveWorktree)) { throw "Reconciliation must not remove unrelated archive worktrees." }
        if (Test-Path (Join-Path $orchestratorRoot "openspec/changes/$changeName")) { throw "Archived change must not remain active after reconciliation." }
    }
    finally {
        Pop-Location
        Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
        $env:PATH = $previousPath
        Remove-Item Env:JIRA_BASE_URL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_EMAIL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_API_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:GIT_BASE_BRANCH -ErrorAction SilentlyContinue
        Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_SKIP_REMOTE_FETCH -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_SKIP_GIT_PUSH -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_OPENSPEC_REVIEWED_BY -ErrorAction SilentlyContinue
        Remove-Item Variable:global:archiveCheckMode -ErrorAction SilentlyContinue
        Remove-Item Variable:global:localDeliveryFixtureMode -ErrorAction SilentlyContinue
        Remove-Item Variable:global:archiveFixtureJiraTransitions -ErrorAction SilentlyContinue
    }

    Write-Output "PASS: opsxj:orchestrate:archive trusts merged PRs and cleans issue artifacts."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

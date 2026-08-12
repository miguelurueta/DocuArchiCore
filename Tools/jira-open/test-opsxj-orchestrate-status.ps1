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

function Assert-Equals {
    param(
        [object]$Actual,
        [object]$Expected,
        [string]$Message
    )
    if ($Actual -ne $Expected) {
        throw "$Message Expected '$Expected'. Actual '$Actual'."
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
        return ($output | ForEach-Object { "$_" }) -join "`n"
    }
    finally {
        Pop-Location
    }
}

function Write-ChangeArtifacts {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [switch]$CompleteTasks,
        [switch]$CompleteStrategy,
        [switch]$RequiredPr
    )

    $changeRoot = Join-Path $RepoRoot ("openspec/changes/{0}" -f $ChangeName)
    $specRoot = Join-Path $changeRoot ("specs/jira-{0}" -f $IssueKey.ToLowerInvariant())
    New-Item -ItemType Directory -Path $specRoot -Force | Out-Null

    Set-Content -Path (Join-Path $changeRoot "proposal.md") -Value "# Proposal`n`n$IssueKey" -NoNewline

    $strategy = if ($CompleteStrategy) {
@"
## PR Composition Strategy

Strategy: single_repo

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | multi-repo build success |
"@
    }
    else {
@"
## PR Composition Strategy

Strategy: pending

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |
"@
    }
    Set-Content -Path (Join-Path $changeRoot "design.md") -Value $strategy -NoNewline

    $taskLine = if ($CompleteTasks) { "- [x] Implement status command" } else { "- [ ] Implement status command" }
    Set-Content -Path (Join-Path $changeRoot "tasks.md") -Value "## Tasks`n`n$taskLine" -NoNewline
    Set-Content -Path (Join-Path $specRoot "spec.md") -Value "## ADDED Requirements`n`n### Requirement: Status`nThe system MUST report status." -NoNewline

    $docuPr = if ($RequiredPr) { "https://github.com/example/DocuArchiCore/pull/10" } else { "n/a" }
    $docuType = if ($RequiredPr) { "implementation_required" } else { "traceability_only" }
    $sync = @"
# Repo Impact Plan Template

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | ``opsxj:new`` | PR | ``opsxj:archive`` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | $docuType | tooling status | done | $docuPr | pending | in_review |
| MiApp.Services | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
"@
    Set-Content -Path (Join-Path $changeRoot "sync.md") -Value $sync -NoNewline
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-orchestrate-status-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $workspaceRoot = Join-Path $tempRoot "workspace"
    $repoGroupRoot = Join-Path $workspaceRoot "DocuArchiCore"
    $orchestratorRoot = Join-Path $repoGroupRoot "DocuArchiCore"
    $toolDir = Join-Path $orchestratorRoot "Tools/jira-open"
    $fakeBin = Join-Path $tempRoot "fake-bin"

    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $orchestratorRoot "openspec/context") -Force | Out-Null
    New-Item -ItemType Directory -Path $fakeBin -Force | Out-Null

    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj.ps1") -Destination (Join-Path $toolDir "opsxj.ps1") -Force
    Set-Content -Path (Join-Path $fakeBin "openspec.cmd") -Value "@echo off`r`nexit /b 0" -NoNewline

    Set-Content -Path (Join-Path $orchestratorRoot "README.md") -Value "orchestrator repo" -NoNewline
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("init") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.email", "opsxj-test@example.com") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.name", "opsxj-test") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", ".") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "init") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("branch", "-M", "main") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("remote", "add", "origin", "https://github.com/example/DocuArchiCore.git") | Out-Null

    $previousPath = $env:PATH
    $previousReview = $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED
    $previousReviewer = $env:OPSXJ_OPENSPEC_REVIEWED_BY
    $previousToken = $env:GITHUB_TOKEN
    $env:PATH = "$fakeBin;$previousPath"
    $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED = "1"
    $env:OPSXJ_OPENSPEC_REVIEWED_BY = "opsxj-test"
    $env:GITHUB_TOKEN = "test-token"

    function global:Invoke-RestMethod {
        param(
            [string]$Method,
            [string]$Uri,
            [hashtable]$Headers,
            [object]$Body,
            [string]$ContentType
        )
        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*/pulls/10") {
            return @{
                state = "open"
                merged = $false
                merged_at = $null
                html_url = "https://github.com/example/DocuArchiCore/pull/10"
            }
        }
        throw "Unexpected REST call: $Method $Uri"
    }

    $scriptPath = Join-Path $toolDir "opsxj.ps1"

    $notStarted = (& $scriptPath "orchestrate:status" "SCRUM-9000" 2>&1 | Out-String)
    Assert-Contains -Value $notStarted -Expected "Status: NOT_STARTED"
    Assert-Contains -Value $notStarted -Expected "opsxj:orchestrate:new -- SCRUM-9000 -NonInteractive"

    Write-ChangeArtifacts -RepoRoot $orchestratorRoot -ChangeName "scrum-9000-status-command" -IssueKey "SCRUM-9000"
    $pendingOutput = (& $scriptPath "orchestrate:status" "SCRUM-9000" 2>&1 | Out-String)
    Assert-Contains -Value $pendingOutput -Expected "Status: BLOCKED"
    Assert-Contains -Value $pendingOutput -Expected "PR Composition Strategy"

    Write-ChangeArtifacts -RepoRoot $orchestratorRoot -ChangeName "scrum-9000-status-command" -IssueKey "SCRUM-9000" -CompleteStrategy
    $tasksOutput = (& $scriptPath "orchestrate:status" "SCRUM-9000" 2>&1 | Out-String)
    Assert-Contains -Value $tasksOutput -Expected "tasks.md has 1 pending task"

    Write-ChangeArtifacts -RepoRoot $orchestratorRoot -ChangeName "scrum-9000-status-command" -IssueKey "SCRUM-9000" -CompleteStrategy -CompleteTasks
    $traceabilityOutput = (& $scriptPath "orchestrate:status" "SCRUM-9000" 2>&1 | Out-String)
    Assert-Contains -Value $traceabilityOutput -Expected "MiApp.Services: traceability_only, PR not_required"

    $jsonText = (& $scriptPath "orchestrate:status" "SCRUM-9000" -Output json 2>&1 | Out-String)
    $json = $jsonText | ConvertFrom-Json
    Assert-Equals -Actual $json.issueKey -Expected "SCRUM-9000" -Message "JSON issueKey mismatch."
    Assert-Equals -Actual $json.changeName -Expected "scrum-9000-status-command" -Message "JSON changeName mismatch."

    $activeChangeRoot = Join-Path $orchestratorRoot "openspec/changes/scrum-9000-status-command"
    $archiveChangeRoot = Join-Path $orchestratorRoot "openspec/changes/archive/2026-07-19-scrum-9000-status-command"
    New-Item -ItemType Directory -Path (Split-Path -Parent $archiveChangeRoot) -Force | Out-Null
    Move-Item -Path $activeChangeRoot -Destination $archiveChangeRoot
    Set-Content -Path (Join-Path $archiveChangeRoot "flow-metrics.json") -Value @'
{
  "schemaVersion": 1,
  "flowRunId": "status-fixture",
  "issueKey": "SCRUM-9000",
  "changeName": "scrum-9000-status-command",
  "phases": {
    "planning": { "state": "observed", "durationMs": 0 },
    "publication": { "state": "observed", "durationMs": 0 },
    "dependencyWait": { "state": "not_measured", "durationMs": 0 },
    "ci": { "state": "success", "durationMs": 1 },
    "merge": { "state": "completed", "durationMs": 1 },
    "evidence": { "state": "completed", "durationMs": 1 },
    "archive": { "state": "completed", "durationMs": 1 },
    "jira": { "state": "completed", "durationMs": 1 }
  }
}
'@ -NoNewline
    $archivedOutput = (& $scriptPath "orchestrate:status" "SCRUM-9000" 2>&1 | Out-String)
    Assert-Contains -Value $archivedOutput -Expected "Lifecycle: archived"
    Assert-Contains -Value $archivedOutput -Expected "Archive path:"
    $archivedJsonText = (& $scriptPath "orchestrate:status" "SCRUM-9000" -Output json 2>&1 | Out-String)
    $archivedJson = $archivedJsonText | ConvertFrom-Json
    Assert-Equals -Actual $archivedJson.lifecycle -Expected "archived" -Message "JSON lifecycle mismatch."
    Assert-Equals -Actual $archivedJson.flowMetrics.flowRunId -Expected "status-fixture" -Message "Archived status must include persisted flow metrics."
    Assert-Equals -Actual $archivedJson.jira.status -Expected "not_configured" -Message "Archived status must report Jira availability without requiring active review variables."
    Move-Item -Path $archiveChangeRoot -Destination $activeChangeRoot

    Write-ChangeArtifacts -RepoRoot $orchestratorRoot -ChangeName "scrum-9000-status-command" -IssueKey "SCRUM-9000" -CompleteStrategy -CompleteTasks -RequiredPr
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", ".") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "status fixture") | Out-Null
    $beforeStatus = Run-Git -RepoRoot $orchestratorRoot -CliArgs @("status", "--short")
    $requiredPrOutput = (& $scriptPath "orchestrate:status" "SCRUM-9000" 2>&1 | Out-String)
    Assert-Contains -Value $requiredPrOutput -Expected "required_prs"
    $afterStatus = Run-Git -RepoRoot $orchestratorRoot -CliArgs @("status", "--short")
    Assert-Equals -Actual $afterStatus -Expected $beforeStatus -Message "orchestrate:status modified repository state."

    Write-Output "PASS: opsxj:orchestrate:status reports checklist state without modifying files."
}
finally {
    if (Test-Path -LiteralPath $tempRoot) {
        Remove-Item -LiteralPath $tempRoot -Recurse -Force
    }
    if (Get-Variable -Name previousPath -Scope Local -ErrorAction SilentlyContinue) {
        $env:PATH = $previousPath
        $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED = $previousReview
        $env:OPSXJ_OPENSPEC_REVIEWED_BY = $previousReviewer
        $env:GITHUB_TOKEN = $previousToken
    }
}

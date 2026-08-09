$ErrorActionPreference = "Stop"

function Assert-Contains {
    param([string]$Value, [string]$Expected)
    if (-not $Value.Contains($Expected)) {
        throw "Expected output to contain '$Expected'. Actual: $Value"
    }
}

function Run-Git {
    param([string]$RepoRoot, [string[]]$CliArgs)
    Push-Location $RepoRoot
    try {
        $previousEap = $ErrorActionPreference
        $ErrorActionPreference = "Continue"
        $output = & git @CliArgs 2>&1
        $exitCode = $LASTEXITCODE
        $ErrorActionPreference = $previousEap
        if ($exitCode -ne 0) { throw "git $($CliArgs -join ' ') failed: $($output -join "`n")" }
        return ($output -join "`n")
    }
    finally { Pop-Location }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-dependencies-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $repoRoot = Join-Path $tempRoot "DocuArchiCore"
    $toolDir = Join-Path $repoRoot "Tools/jira-open"
    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    Copy-Item (Join-Path $PSScriptRoot "opsxj.ps1") (Join-Path $toolDir "opsxj.ps1") -Force

    Set-Content (Join-Path $repoRoot "README.md") "fixture" -NoNewline
    Run-Git $repoRoot @("init") | Out-Null
    Run-Git $repoRoot @("config", "user.email", "opsxj-test@example.com") | Out-Null
    Run-Git $repoRoot @("config", "user.name", "opsxj-test") | Out-Null
    Run-Git $repoRoot @("add", ".") | Out-Null
    Run-Git $repoRoot @("commit", "-m", "init") | Out-Null
    Run-Git $repoRoot @("branch", "-M", "main") | Out-Null
    Run-Git $repoRoot @("remote", "add", "origin", "https://github.com/example/DocuArchiCore.git") | Out-Null

    $changeName = "scrum-366-dependency-fixture"
    $changeRoot = Join-Path $repoRoot "openspec/changes/$changeName"
    $specRoot = Join-Path $changeRoot "specs/jira-scrum-366"
    New-Item -ItemType Directory -Path $specRoot -Force | Out-Null
    Set-Content (Join-Path $changeRoot "proposal.md") "# fixture" -NoNewline
    Set-Content (Join-Path $specRoot "spec.md") "# fixture" -NoNewline
    Set-Content (Join-Path $changeRoot "tasks.md") "- [x] fixture" -NoNewline
    Set-Content (Join-Path $changeRoot "design.md") @'
## PR Composition Strategy

Strategy: multi_repo_compatible_sequence
Final integration PR: coordinator PR
Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | required checks PASS |
| 2 | MiApp.DTOs | implementation | repo_build | none | build PASS |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs | build PASS |
'@ -NoNewline
    Set-Content (Join-Path $changeRoot "sync.md") @'
| Repo | Impacta? | Tipo impacto | Motivo | opsxj:new | PR | opsxj:archive | Estado |
|---|---|---|---|---|---|---|---|
| `DocuArchiCore` | `yes` | `implementation_required` | coordinator | `done` | `https://github.com/example/DocuArchiCore/pull/1` | `pending` | `in_review` |
| `MiApp.DTOs` | `yes` | `implementation_required` | dto | `done` | `https://github.com/example/MiApp.DTOs/pull/2` | `pending` | `in_review` |
| `MiApp.Services` | `yes` | `implementation_required` | services | `pending` | `pending` | `pending` | `todo` |
'@ -NoNewline

    $previousToken = $env:GITHUB_TOKEN
    $env:GITHUB_TOKEN = "fixture-token"
    $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED = "1"
    $global:DependencyMerged = $false
    function global:Invoke-RestMethod {
        param([string]$Method, [string]$Uri, [hashtable]$Headers, [object]$Body, [string]$ContentType)
        if ($Uri -match "/pulls/(?<number>\d+)$") {
            $number = [int]$Matches["number"]
            return @{ state = if ($global:DependencyMerged -and $number -eq 2) { "closed" } else { "open" }; merged = [bool]($global:DependencyMerged -and $number -eq 2); merged_at = if ($global:DependencyMerged -and $number -eq 2) { "2026-08-08T00:00:00Z" } else { $null }; html_url = $Uri }
        }
        throw "Unexpected REST call: $Method $Uri"
    }

    $scriptPath = Join-Path $toolDir "opsxj.ps1"
    $blocked = (& $scriptPath orchestrate:status $changeName -Output json 2>&1 | Out-String) | ConvertFrom-Json
    $dependencyCheck = @($blocked.checks | Where-Object id -eq "pr_dependency_graph")[0]
    Assert-Contains ($dependencyCheck.message) "MiApp.Services waits for MiApp.DTOs"
    Assert-Contains ($blocked.nextAction) "Mergear PRs segun PR Plan"

    $global:DependencyMerged = $true
    $ready = (& $scriptPath orchestrate:status $changeName -Output json 2>&1 | Out-String) | ConvertFrom-Json
    $readyCheck = @($ready.checks | Where-Object id -eq "pr_dependency_graph")[0]
    if ($readyCheck.status -ne "PASS") { throw "Expected dependency graph PASS after merge. Actual: $($readyCheck | ConvertTo-Json -Depth 5)" }

    Write-Output "PASS: opsxj dependency graph blocks pending PRs and unblocks after dependency merge."
}
finally {
    Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
    Remove-Item Env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED -ErrorAction SilentlyContinue
    if ($null -eq $previousToken) { Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue } else { $env:GITHUB_TOKEN = $previousToken }
    Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

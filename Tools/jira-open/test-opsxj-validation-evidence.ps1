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

function Assert-True {
    param(
        [bool]$Condition,
        [string]$Message
    )
    if (-not $Condition) { throw $Message }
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

function Write-ChangeArtifacts {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$Strategy = "single_repo",
        [string]$FullPolicy = "final_pr_only",
        [string]$PlanRows,
        [string]$SyncRows
    )

    $changeRoot = Join-Path $RepoRoot ("openspec/changes/{0}" -f $ChangeName)
    $specRoot = Join-Path $changeRoot ("specs/jira-{0}" -f $IssueKey.ToLowerInvariant())
    New-Item -ItemType Directory -Path $specRoot -Force | Out-Null

    Set-Content -Path (Join-Path $changeRoot "proposal.md") -Value "# Proposal`n`n$IssueKey" -NoNewline
    Set-Content -Path (Join-Path $changeRoot "tasks.md") -Value "## Tasks`n`n- [x] Implement validation evidence" -NoNewline
    Set-Content -Path (Join-Path $specRoot "spec.md") -Value "## ADDED Requirements`n`n### Requirement: Validation evidence`nThe system MUST gate publish when strict evidence is requested." -NoNewline

    $design = @"
## PR Composition Strategy

Strategy: $Strategy

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: $FullPolicy

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
$PlanRows
"@
    Set-Content -Path (Join-Path $changeRoot "design.md") -Value $design -NoNewline

    $sync = @"
# Repo Impact Plan Template

## Impact Matrix

| Repo | Impacta? | Tipo impacto | Motivo | ``opsxj:new`` | PR | ``opsxj:archive`` | Estado |
|---|---|---|---|---|---|---|---|
$SyncRows
"@
    Set-Content -Path (Join-Path $changeRoot "sync.md") -Value $sync -NoNewline

    # Publish authorizes impact against persisted state, including in evidence fixtures.
    $stateRepos = @($SyncRows -split "`r?`n" | ForEach-Object {
        $cells = @($_.Trim().Trim('|').Split('|') | ForEach-Object { $_.Trim() })
        if ($cells.Count -ge 8) {
            [ordered]@{
                name = $cells[0]; impact = $cells[1]; impactType = $cells[2]; dependsOn = @(); branch = $ChangeName
                pr = @{ url = $cells[5]; state = 'pr_created' }; status = $cells[7]
                validation = @{ mode = 'full_reconstruct'; conclusion = 'pending' }; merge = @{ sha = ''; mergedAtUtc = '' }
            }
        }
    })
    $state = [ordered]@{
        schemaVersion = '1.1'; issueKey = $IssueKey; changeName = $ChangeName; phase = 'implementing'; repos = $stateRepos
        updatedAtUtc = [DateTime]::UtcNow.ToString('o'); archive = @{ state = 'not_started'; prUrl = ''; commitSha = '' }
        dependencyResolution = @{ schemaVersion = '1.0'; resolvedAtUtc = ''; source = 'evidence_test_fixture'; entries = @() }
    }
    Set-Content -Path (Join-Path $changeRoot 'orchestration-state.json') -Value ($state | ConvertTo-Json -Depth 6) -NoNewline
}

function Commit-All {
    param(
        [string]$RepoRoot,
        [string]$Message
    )
    Run-Git -RepoRoot $RepoRoot -CliArgs @("add", ".") | Out-Null
    Run-Git -RepoRoot $RepoRoot -CliArgs @("commit", "-m", $Message) | Out-Null
}

function Commit-IfDirty {
    param(
        [string]$RepoRoot,
        [string]$Message
    )
    $dirty = Run-Git -RepoRoot $RepoRoot -CliArgs @("status", "--porcelain")
    if (-not [string]::IsNullOrWhiteSpace($dirty)) {
        Commit-All -RepoRoot $RepoRoot -Message $Message
    }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-validation-evidence-" + [System.Guid]::NewGuid().ToString("N"))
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
    Commit-All -RepoRoot $orchestratorRoot -Message "init"
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("branch", "-M", "main") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("remote", "add", "origin", "https://github.com/example/DocuArchiCore.git") | Out-Null

    $previousPath = $env:PATH
    $env:PATH = "$fakeBin;$previousPath"
    $env:OPSXJ_TEST_SKIP_GIT_PUSH = "1"
    $env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE = "0"
    $env:JIRA_BASE_URL = "https://example.atlassian.net"
    $env:JIRA_EMAIL = "bot@example.com"
    $env:JIRA_API_TOKEN = "token"
    $env:GITHUB_TOKEN = "test-token"
    $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED = "1"
    $env:OPSXJ_OPENSPEC_REVIEWED_BY = "opsxj-test"
    $env:OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE = "off"

    function global:Invoke-RestMethod {
        param(
            [string]$Method,
            [string]$Uri,
            [hashtable]$Headers,
            [object]$Body,
            [string]$ContentType
        )

        if ($Uri -match "/rest/api/3/issue/(?<issue>[A-Z]+-\d+)") {
            $issueKey = $Matches["issue"]
        }

        if ($Method -ieq "Get" -and $Uri -like "*/rest/api/3/issue/*?fields=summary,description,status") {
            return @{
                key = $issueKey
                fields = @{
                    summary = "Validation evidence gate"
                    description = @{ type = "doc"; content = @() }
                    status = @{ name = "En Revision" }
                }
            }
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    $scriptPath = Join-Path $toolDir "opsxj.ps1"
    Push-Location $orchestratorRoot
    try {
        $changeName = "opsxj-8100-validation-evidence-gate"
        Write-ChangeArtifacts `
            -RepoRoot $orchestratorRoot `
            -ChangeName $changeName `
            -IssueKey "OPSXJ-8100" `
            -PlanRows "| 1 | DocuArchiCore | final_integration | full_reconstruct | none | multi-repo build success |" `
            -SyncRows "| DocuArchiCore | yes | implementation_required | tooling gate | done | https://github.com/example/DocuArchiCore/pull/1 | pending | in_review |"
        Commit-All -RepoRoot $orchestratorRoot -Message "OPSXJ-8100 strict fixture"

        $defaultOutput = (& $scriptPath orchestrate:publish OPSXJ-8100 -NonInteractive 2>&1 | Out-String)
        Assert-True ($LASTEXITCODE -eq 0) "Default publish should not require validation evidence. $defaultOutput"
        Commit-IfDirty -RepoRoot $orchestratorRoot -Message "OPSXJ-8100 default publish logs"

        $missingOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-8100 -NonInteractive -RequireValidationEvidence }
        Assert-Contains -Value $missingOutput -Expected "Policy enforced: validation evidence is required before opsxj:orchestrate:publish."
        Assert-Contains -Value $missingOutput -Expected "dotnet_build full_reconstruct PASS"
        Commit-IfDirty -RepoRoot $orchestratorRoot -Message "OPSXJ-8100 missing evidence logs"

        $recordOutput = (& $scriptPath validation:evidence -IssueKey OPSXJ-8100 -Type dotnet_build -Scope full_reconstruct -Status PASS 2>&1 | Out-String)
        Assert-Contains -Value $recordOutput -Expected "Validation evidence recorded: dotnet_build full_reconstruct PASS"
        $versionedEvidencePath = Join-Path $orchestratorRoot "openspec/changes/$changeName/validation-evidence.json"
        $cacheEvidencePath = Join-Path $orchestratorRoot "Tools/jira-open/.opsxj/reports/validation-evidence.json"
        Assert-True (Test-Path -LiteralPath $versionedEvidencePath) "Validation evidence must be written with the active OpenSpec change."
        Assert-True (Test-Path -LiteralPath $cacheEvidencePath) "Validation evidence cache must remain available for compatible CI runners."
        $versionedEvidence = Get-Content -LiteralPath $versionedEvidencePath -Raw | ConvertFrom-Json
        Assert-True ([string]$versionedEvidence.issueKey -eq "OPSXJ-8100") "Versioned evidence issue key mismatch."
        Assert-True ([string]$versionedEvidence.changeName -eq $changeName) "Versioned evidence change name mismatch."
        Assert-True (-not [string]::IsNullOrWhiteSpace([string]$versionedEvidence.createdAtUtc)) "Versioned evidence must include timestamps."
        Assert-True ([string]$versionedEvidence.result -eq "PASS") "Versioned evidence must include aggregate result."
        Commit-All -RepoRoot $orchestratorRoot -Message "OPSXJ-8100 record build evidence"

        $strictOutput = (& $scriptPath orchestrate:publish OPSXJ-8100 -NonInteractive -RequireValidationEvidence 2>&1 | Out-String)
        Assert-True ($LASTEXITCODE -eq 0) "Strict publish should pass with current evidence. $strictOutput"

        $statusJsonText = (& $scriptPath orchestrate:status OPSXJ-8100 -Output json 2>&1 | Out-String)
        $statusJson = $statusJsonText | ConvertFrom-Json
        Assert-True ($statusJson.validationEvidence.exists -eq $true) "Expected status JSON to include validation evidence."
        Assert-True ([string]$statusJson.validationEvidence.source -eq "versioned") "Status must prefer versioned evidence over the local cache."
        Assert-True (@($statusJson.validationEvidence.matched).Count -gt 0) "Expected status JSON to report matched evidence."

        $docsChange = "opsxj-8101-docs-only-validation-evidence"
        Write-ChangeArtifacts `
            -RepoRoot $orchestratorRoot `
            -ChangeName $docsChange `
            -IssueKey "OPSXJ-8101" `
            -Strategy "docs_only" `
            -FullPolicy "not_required" `
            -PlanRows "| 1 | DocuArchiCore | documentation | docs_only | none | docs reviewed |" `
            -SyncRows "| DocuArchiCore | yes | traceability_only | docs only | done | n/a | pending | tracked |"
        Commit-All -RepoRoot $orchestratorRoot -Message "OPSXJ-8101 docs only fixture"
        $docsStrictOutput = (& $scriptPath orchestrate:publish OPSXJ-8101 -NonInteractive -RequireValidationEvidence 2>&1 | Out-String)
        Assert-True ($LASTEXITCODE -eq 0) "docs_only strict publish should not require build/API evidence. $docsStrictOutput"

        $failChange = "opsxj-8102-validation-evidence-fail"
        Write-ChangeArtifacts `
            -RepoRoot $orchestratorRoot `
            -ChangeName $failChange `
            -IssueKey "OPSXJ-8102" `
            -PlanRows "| 1 | DocuArchiCore | final_integration | full_reconstruct | none | multi-repo build success |" `
            -SyncRows "| DocuArchiCore | yes | implementation_required | tooling gate | done | https://github.com/example/DocuArchiCore/pull/2 | pending | in_review |"
        Commit-All -RepoRoot $orchestratorRoot -Message "OPSXJ-8102 fail fixture"
        & $scriptPath validation:evidence -IssueKey OPSXJ-8102 -Type dotnet_build -Scope full_reconstruct -Status FAIL | Out-Null
        Commit-All -RepoRoot $orchestratorRoot -Message "OPSXJ-8102 record fail evidence"
        $failOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-8102 -NonInteractive -RequireValidationEvidence }
        Assert-Contains -Value $failOutput -Expected "Failed:"
        Assert-Contains -Value $failOutput -Expected "dotnet_build full_reconstruct PASS"

        $invalidPath = Join-Path $orchestratorRoot "openspec/changes/$failChange/validation-evidence.json"
        Set-Content -Path $invalidPath -Value "{ invalid json" -NoNewline
        Commit-All -RepoRoot $orchestratorRoot -Message "OPSXJ-8102 invalid evidence json"
        $invalidOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-8102 -NonInteractive -RequireValidationEvidence }
        Assert-Contains -Value $invalidOutput -Expected "Invalid evidence JSON:"
    }
    finally {
        Pop-Location
    }

    Write-Output "PASS: opsxj validation evidence gates strict publish without changing default publish."
}
finally {
    Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
    if (Get-Variable -Name previousPath -Scope Local -ErrorAction SilentlyContinue) {
        $env:PATH = $previousPath
        Remove-Item Env:OPSXJ_TEST_SKIP_GIT_PUSH -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_BASE_URL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_EMAIL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_API_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_OPENSPEC_REVIEWED_BY -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE -ErrorAction SilentlyContinue
    }
    if (Test-Path -LiteralPath $tempRoot) {
        Remove-Item -LiteralPath $tempRoot -Recurse -Force
    }
}

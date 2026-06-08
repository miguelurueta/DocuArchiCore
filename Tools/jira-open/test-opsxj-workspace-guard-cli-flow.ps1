$ErrorActionPreference = "Stop"

function Assert-Contains {
    param([string]$Value, [string]$Expected)
    if (-not $Value.Contains($Expected)) {
        throw "Expected output to contain '$Expected'. Actual: $Value"
    }
}

function Assert-NotContains {
    param([string]$Value, [string]$Unexpected)
    if ($Value.Contains($Unexpected)) {
        throw "Expected output not to contain '$Unexpected'. Actual: $Value"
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
        if ($exitCode -ne 0) {
            $text = ($output | ForEach-Object { "$_" }) -join "`n"
            throw "git $($CliArgs -join ' ') failed. $text"
        }
    }
    finally {
        Pop-Location
    }
}

function Write-MinimalChange {
    param([string]$RepoRoot, [string]$ChangeName)

    $changeRoot = Join-Path $RepoRoot "openspec/changes/$ChangeName"
    New-Item -ItemType Directory -Path (Join-Path $changeRoot "specs/jira-opsxj-5100") -Force | Out-Null
    Set-Content -Path (Join-Path $changeRoot ".openspec.yaml") -Value "schema: spec-driven`ncreated: 2026-06-07" -NoNewline
    Set-Content -Path (Join-Path $changeRoot "proposal.md") -Value "proposal" -NoNewline
    Set-Content -Path (Join-Path $changeRoot "design.md") -Value "design" -NoNewline
    Set-Content -Path (Join-Path $changeRoot "tasks.md") -Value @'
## 1. Done

- [x] 1.1 done
'@ -NoNewline
    Set-Content -Path (Join-Path $changeRoot "sync.md") -Value @'
# Repo Impact Plan

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | yes | implementation_required | coordinator only | done | https://github.com/example/DocuArchiCore/pull/5100 | pending | in_review |
'@ -NoNewline
    Set-Content -Path (Join-Path $changeRoot "specs/jira-opsxj-5100/spec.md") -Value @'
## ADDED Requirements

### Requirement: Test

The system MUST support this test.

#### Scenario: Test

- **WHEN** reviewed
- **THEN** it passes
'@ -NoNewline
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-workspace-guard-cli-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $repoRoot = Join-Path $tempRoot "DocuArchiCore"
    $toolDir = Join-Path $repoRoot "Tools/jira-open"
    $changeName = "opsxj-5100-workspace-guard-cli-test"
    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $repoRoot "openspec/context") -Force | Out-Null
    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj.ps1") -Destination (Join-Path $toolDir "opsxj.ps1") -Force
    Write-MinimalChange -RepoRoot $repoRoot -ChangeName $changeName

    Set-Content -Path (Join-Path $repoRoot "README.md") -Value "workspace guard cli test" -NoNewline
    Run-Git -RepoRoot $repoRoot -CliArgs @("init")
    Run-Git -RepoRoot $repoRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
    Run-Git -RepoRoot $repoRoot -CliArgs @("config", "user.name", "opsxj-test")
    Run-Git -RepoRoot $repoRoot -CliArgs @("add", ".")
    Run-Git -RepoRoot $repoRoot -CliArgs @("commit", "-m", "init")
    Run-Git -RepoRoot $repoRoot -CliArgs @("branch", "-M", "main")
    Run-Git -RepoRoot $repoRoot -CliArgs @("checkout", "-b", $changeName)

    $previousPath = $env:PATH
    $env:JIRA_BASE_URL = "https://example.atlassian.net"
    $env:JIRA_EMAIL = "bot@example.com"
    $env:JIRA_API_TOKEN = "token"
    $env:GITHUB_TOKEN = "test-token"
    $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED = "1"
    $env:OPSXJ_OPENSPEC_REVIEWED_BY = "opsxj-test"

    function global:Invoke-RestMethod {
        param(
            [string]$Method,
            [string]$Uri,
            [hashtable]$Headers,
            [object]$Body,
            [string]$ContentType
        )

        if ($Method -ieq "Get" -and $Uri -like "*/rest/api/3/issue/*?fields=summary,description,status") {
            return @{
                fields = @{
                    summary = "Workspace guard CLI test"
                    description = @{
                        type = "doc"
                        content = @(
                            @{
                                type = "paragraph"
                                content = @(
                                    @{ type = "text"; text = "Test issue" }
                                )
                            }
                        )
                    }
                    status = @{ name = "En Revision" }
                }
            }
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    Push-Location $repoRoot
    try {
        $scriptPath = Join-Path $toolDir "opsxj.ps1"
        try {
            $missingPreconditionOutput = (& $scriptPath orchestrate:publish OPSXJ-5100 -NonInteractive 2>&1 | Out-String)
            throw "Expected orchestrate:publish to fail on missing guard preconditions. Output: $missingPreconditionOutput"
        }
        catch {
            $text = $_.Exception.Message
            Assert-Contains -Value $text -Expected "workspace guard preconditions missing"
        }

        $env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE = "9"
        $publishOutput = (& $scriptPath orchestrate:publish OPSXJ-5100 -NonInteractive 2>&1 | Out-String)
        throw "Expected orchestrate:publish to fail. Output: $publishOutput"
    }
    catch {
        $text = $_.Exception.Message
        Assert-Contains -Value $text -Expected "workspace guard failed for opsxj:orchestrate:publish"
        Assert-Contains -Value $text -Expected "test-workspace-guard"
        Assert-NotContains -Value $text -Unexpected "Satellite PR created"
    }
    finally {
        Pop-Location
        Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
        $env:PATH = $previousPath
        Remove-Item Env:JIRA_BASE_URL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_EMAIL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_API_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_OPENSPEC_REVIEWED_BY -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE -ErrorAction SilentlyContinue
    }

    Write-Output "PASS: opsxj workspace guard CLI gate blocks orchestrate:publish when guard fails."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

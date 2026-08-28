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

function Complete-TasksForChange {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )
    $tasksPath = Join-Path $RepoRoot ("openspec/changes/{0}/tasks.md" -f $ChangeName)
    $tasksText = Get-Content -Path $tasksPath -Raw
    $tasksText = $tasksText -replace "- \[ \]", "- [x]"
    Set-Content -Path $tasksPath -Value $tasksText -NoNewline
}

function Set-PrCompositionStrategy {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$Strategy = "multi_repo_independent",
        [string]$FinalIntegrationPr = "DocuArchiCore coordinator PR",
        [string]$FullReconstructPolicy = "final_pr_only",
        [string]$PlanRows = ""
    )

    if ([string]::IsNullOrWhiteSpace($PlanRows)) {
        $PlanRows = @'
| 1 | DocuArchiCore | final_integration | full_reconstruct | satellite PRs merged | multi-repo build success |
| 2 | MiApp.Services | implementation | repo_build | none | compiles against main |
'@
    }

    $designPath = Join-Path $RepoRoot ("openspec/changes/{0}/design.md" -f $ChangeName)
    $designText = Get-Content -Path $designPath -Raw
    $replacement = @"
## PR Composition Strategy

Strategy: $Strategy

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: $FinalIntegrationPr

Full reconstruct policy: $FullReconstructPolicy

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
$PlanRows
"@
    $designText = [regex]::Replace($designText, '(?s)## PR Composition Strategy.*$', $replacement)
    Set-Content -Path $designPath -Value $designText -NoNewline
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

function New-CompleteIssueDescription {
    return @'
## Implementación por repositorio

| Repositorio | Responsabilidad |
|---|---|
| `MiApp.Services` | caso de uso |
| `DocuArchiCore` | coordinador |

## PR Composition Strategy

Strategy: multi_repo_independent

Topology template: none

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | build PASS |
| 2 | DocuArchiCore | final_integration | full_reconstruct | none | services merged |
'@
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-pr-composition-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $workspaceRoot = Join-Path $tempRoot "workspace"
    $repoGroupRoot = Join-Path $workspaceRoot "DocuArchiCore"
    $orchestratorRoot = Join-Path $repoGroupRoot "DocuArchiCore"
    $satelliteRoot = Join-Path $repoGroupRoot "MiApp.Services"
    $toolDir = Join-Path $orchestratorRoot "Tools/jira-open"
    $fakeBin = Join-Path $tempRoot "fake-bin"

    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $orchestratorRoot "openspec/context") -Force | Out-Null
    New-Item -ItemType Directory -Path $satelliteRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $fakeBin -Force | Out-Null

    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj.ps1") -Destination (Join-Path $toolDir "opsxj.ps1") -Force
    Set-Content -Path (Join-Path $fakeBin "openspec.cmd") -Value "@echo off`r`nexit /b 0" -NoNewline

    Set-Content -Path (Join-Path $orchestratorRoot "README.md") -Value "orchestrator repo" -NoNewline
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("init")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.name", "opsxj-test")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", ".")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "init")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("branch", "-M", "main")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("remote", "add", "origin", "https://github.com/example/DocuArchiCore.git")

    Set-Content -Path (Join-Path $satelliteRoot "service.txt") -Value "base" -NoNewline
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("init")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("config", "user.name", "opsxj-test")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("add", ".")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("commit", "-m", "init")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("branch", "-M", "main")
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("remote", "add", "origin", "https://github.com/example/MiApp.Services.git")

    $previousPath = $env:PATH
    $env:PATH = "$fakeBin;$previousPath"
    $env:OPSXJ_IMPACT_REPOS = "MiApp.Services"
    $env:OPSXJ_TEST_SKIP_GIT_PUSH = "1"
    $env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE = "0"
    $env:JIRA_BASE_URL = "https://example.atlassian.net"
    $env:JIRA_EMAIL = "bot@example.com"
    $env:JIRA_API_TOKEN = "token"
    $env:GITHUB_TOKEN = "test-token"
    $env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED = "1"
    $env:OPSXJ_OPENSPEC_REVIEWED_BY = "opsxj-test"
    $env:OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE = "off"

    $global:IssueStates = @{}
    $global:CreatedPullRequests = @{}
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
            if (-not $global:IssueStates.ContainsKey($issueKey)) {
                $global:IssueStates[$issueKey] = "Por hacer"
            }
            return @{
                fields = @{
                    summary = "PR composition strategy governance"
                    description = @{
                        type = "doc"
                        content = @(
                            @{
                                type = "paragraph"
                                content = @(
                                    @{ type = "text"; text = (New-CompleteIssueDescription) }
                                )
                            }
                        )
                    }
                    status = @{
                        name = $global:IssueStates[$issueKey]
                    }
                }
            }
        }

        if ($Method -ieq "Get" -and $Uri -like "*/rest/api/3/issue/*/transitions") {
            return @{
                transitions = @(
                    @{ id = "11"; to = @{ name = "En curso" } },
                    @{ id = "21"; to = @{ name = "En Revision" } }
                )
            }
        }

        if ($Method -ieq "Post" -and $Uri -like "*/rest/api/3/issue/*/transitions") {
            $bodyText = if ($Body -is [byte[]]) { [System.Text.Encoding]::UTF8.GetString($Body) } else { [string]$Body }
            if ($bodyText -like '*"11"*') { $global:IssueStates[$issueKey] = "En curso" }
            if ($bodyText -like '*"21"*') { $global:IssueStates[$issueKey] = "En Revision" }
            return @{}
        }

        if ($Method -ieq "Post" -and $Uri -like "*/rest/api/3/issue/*/comment") {
            return @{ id = "10001" }
        }

        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*/pulls?state=open*") {
            $headMatch = [regex]::Match($Uri, "head=[^:]+:(?<branch>[^&]+)")
            $branchName = if ($headMatch.Success) { [uri]::UnescapeDataString($headMatch.Groups["branch"].Value) } else { "" }
            if ($global:CreatedPullRequests.ContainsKey($branchName)) {
                return @(
                    @{
                        number = $global:CreatedPullRequests[$branchName].number
                        title = $global:CreatedPullRequests[$branchName].title
                        html_url = $global:CreatedPullRequests[$branchName].url
                    }
                )
            }
            return @()
        }

        if ($Method -ieq "Post" -and $Uri -like "https://api.github.com/repos/*/pulls") {
            $decodedBody = if ($Body -is [byte[]]) { [System.Text.Encoding]::UTF8.GetString($Body) } else { [string]$Body }
            $payload = $decodedBody | ConvertFrom-Json
            $prNumber = 700 + $global:CreatedPullRequests.Count + 1
            $prUrl = "https://github.com/example/repo/pull/$prNumber"
            $global:CreatedPullRequests[$payload.head] = @{
                number = $prNumber
                title = [string]$payload.title
                url = $prUrl
            }
            return @{ html_url = $prUrl }
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    try {
        $scriptPath = Join-Path $toolDir "opsxj.ps1"
        Push-Location $orchestratorRoot
        try {
            $newRun = (& $scriptPath orchestrate:new OPSXJ-6000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $newRun -Expected "Created/updated OpenSpec change"

            $changeName = "opsxj-6000-pr-composition-strategy-governance"
            $designPath = Join-Path $orchestratorRoot "openspec/changes/$changeName/design.md"
            $designText = Get-Content -Path $designPath -Raw
            Assert-Contains -Value $designText -Expected "## PR Composition Strategy"
            Assert-Contains -Value $designText -Expected "Strategy: multi_repo_independent"
            Assert-Contains -Value $designText -Expected "Final integration PR: DocuArchiCore coordinator PR"
            Assert-Contains -Value $designText -Expected "Full reconstruct policy: final_pr_only"

            Complete-TasksForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "tasks.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-6000 complete tasks")

            Set-PrCompositionStrategy -RepoRoot $orchestratorRoot -ChangeName $changeName -Strategy "pending"
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "design.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-6000 pending strategy fixture")
            $pendingOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-6000 -NonInteractive }
            Assert-Contains -Value $pendingOutput -Expected "Policy enforced: PR Composition Strategy must be completed before opsxj:orchestrate:publish."

            Set-PrCompositionStrategy -RepoRoot $orchestratorRoot -ChangeName $changeName -Strategy "wrong_strategy"
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "design.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-6000 invalid strategy fixture")
            $invalidOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-6000 -NonInteractive }
            Assert-Contains -Value $invalidOutput -Expected "Invalid strategy 'wrong_strategy'."

            Set-PrCompositionStrategy -RepoRoot $orchestratorRoot -ChangeName $changeName -FinalIntegrationPr "pending"
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "design.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-6000 missing final integration fixture")
            $missingFinalOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-6000 -NonInteractive }
            Assert-Contains -Value $missingFinalOutput -Expected "Final integration PR remains pending."

            Set-PrCompositionStrategy -RepoRoot $orchestratorRoot -ChangeName $changeName -PlanRows @'
| 1 | DocuArchiCore | final_integration | repo_build | satellite PRs merged | multi-repo build success |
| 2 | MiApp.Services | implementation | repo_build | none | compiles against main |
'@
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "design.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-6000 missing publish full reconstruct fixture")
            $missingFullReconstructOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-6000 -NonInteractive }
            Assert-Contains -Value $missingFullReconstructOutput -Expected "Final integration PR must declare Validation Mode full_reconstruct before publish."

            Set-PrCompositionStrategy -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "design.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-6000 complete PR composition strategy")
            $validOutput = (& $scriptPath orchestrate:publish OPSXJ-6000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $validOutput -Expected "Satellite repo tracked without PR [MiApp.Services]: no diff detected"
        }
        finally {
            Pop-Location
        }
    }
    finally {
        Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
        $env:PATH = $previousPath
        Remove-Item Env:OPSXJ_IMPACT_REPOS -ErrorAction SilentlyContinue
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

    Write-Output "PASS: opsxj PR Composition Strategy is generated and gates publish."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

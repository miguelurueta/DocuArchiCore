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
    if (-not (Test-Path -LiteralPath $tasksPath)) { return }
    $tasksText = Get-Content -Path $tasksPath -Raw
    $tasksText = $tasksText -replace "- \[ \]", "- [x]"
    Set-Content -Path $tasksPath -Value $tasksText -NoNewline
}

function Complete-PrCompositionStrategyForChange {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $designPath = Join-Path $RepoRoot ("openspec/changes/{0}/design.md" -f $ChangeName)
    $designText = Get-Content -Path $designPath -Raw
    $replacement = @'
## PR Composition Strategy

Strategy: multi_repo_independent

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | satellite PRs merged | multi-repo build success |
| 2 | MiApp.Services | implementation | repo_build | none | compiles against main |
'@
    $designText = [regex]::Replace($designText, '(?s)## PR Composition Strategy.*$', $replacement)
    Set-Content -Path $designPath -Value $designText -NoNewline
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

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-orchestrate-worktree-" + [System.Guid]::NewGuid().ToString("N"))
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
    Run-Git -RepoRoot $satelliteRoot -CliArgs @("checkout", "-b", "scrum-86-ocupado")
    Add-Content -Path (Join-Path $satelliteRoot "service.txt") -Value "`nworking tree busy"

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
                    summary = "Implementacion worktree orchestration"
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
            $currentState = [string]$global:IssueStates[$issueKey]
            if ($currentState -eq "En curso") {
                return @{
                    transitions = @(
                        @{
                            id = "21"
                            to = @{ name = "En Revision" }
                        }
                    )
                }
            }

            return @{
                transitions = @(
                    @{
                        id = "11"
                        to = @{ name = "En curso" }
                    }
                    @{
                        id = "21"
                        to = @{ name = "En Revision" }
                    }
                )
            }
        }

        if ($Method -ieq "Post" -and $Uri -like "*/rest/api/3/issue/*/transitions") {
            $bodyText = if ($Body -is [byte[]]) { [System.Text.Encoding]::UTF8.GetString($Body) } else { [string]$Body }
            if ($bodyText -like '*"11"*') {
                $global:IssueStates[$issueKey] = "En curso"
                return @{}
            }
            if ($bodyText -like '*"21"*') {
                $global:IssueStates[$issueKey] = "En Revision"
                return @{}
            }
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
            $prNumber = 100 + $global:CreatedPullRequests.Count + 1
            $prUrl = "https://github.com/example/repo/pull/$prNumber"
            $global:CreatedPullRequests[$payload.head] = @{
                number = $prNumber
                title = [string]$payload.title
                url = $prUrl
            }
            return @{
                html_url = $prUrl
            }
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    try {
        $scriptPath = Join-Path $toolDir "opsxj.ps1"
        Push-Location $orchestratorRoot
        try {
            $firstRun = (& $scriptPath orchestrate:new OPSXJ-2000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $firstRun -Expected "Orchestrated repos: MiApp.Services, DocuArchiCore"
            Assert-Contains -Value $firstRun -Expected "Satellite repo deferred [MiApp.Services]"
            Assert-Contains -Value $firstRun -Expected "opsxj:workspace:reconstruct -- -NonInteractive"

            $changeName = "opsxj-2000-implementacion-worktree-orchestration"
            $metadataPath = Join-Path $orchestratorRoot ".opsxj/orchestrator/worktrees/opsxj-2000/miapp-services.json"
            $satelliteBranchAfterNew = (git -C $satelliteRoot branch --show-current | Out-String).Trim()
            if ($satelliteBranchAfterNew -ne "scrum-86-ocupado") {
                throw "orchestrate:new must not switch a busy satellite branch. Actual: '$satelliteBranchAfterNew'"
            }
            if (Test-Path $metadataPath) {
                throw "orchestrate:new must not create satellite worktree metadata."
            }

            Complete-TasksForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            Complete-PrCompositionStrategyForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            $syncPath = Join-Path $orchestratorRoot "openspec/changes/$changeName/sync.md"
            $syncText = Get-Content -Path $syncPath -Raw
            $syncText = $syncText -replace "(?m)^\|\s*MiApp\.Services\s*\|[^\r\n]*$", "| MiApp.Services | yes | implementation_required | fixture requires worktree publication | pending | pending | pending | todo |"
            if ($syncText -notmatch "(?m)^\|\s*MiApp\.Services\s*\|\s*yes\s*\|\s*implementation_required\s*\|") {
                throw "Fixture could not declare MiApp.Services as implementation_required in sync.md."
            }
            Set-Content -Path $syncPath -Value $syncText -NoNewline

            $statePath = Join-Path $orchestratorRoot "openspec/changes/$changeName/orchestration-state.json"
            $state = Get-Content -Path $statePath -Raw | ConvertFrom-Json
            $serviceState = @($state.repos | Where-Object { [string]$_.name -eq "MiApp.Services" }) | Select-Object -First 1
            $serviceState.impact = "yes"
            $serviceState.impactType = "implementation_required"
            $serviceState.reason = "fixture requires worktree publication"
            $serviceState.pr.url = "n/a"
            $serviceState.pr.number = $null
            $serviceState.pr.state = "planned"
            $serviceState.validation.mode = "repo_build"
            $serviceState.status = "todo"
            $state | ConvertTo-Json -Depth 14 | Set-Content -Path $statePath -NoNewline

            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "tasks.md"), (Join-Path "openspec/changes/$changeName" "design.md"), (Join-Path "openspec/changes/$changeName" "sync.md"), (Join-Path "openspec/changes/$changeName" "orchestration-state.json"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-2000 complete OpenSpec gates before publish")
            $publishWithoutDiff = (& $scriptPath orchestrate:publish OPSXJ-2000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $publishWithoutDiff -Expected "Satellite repo tracked without PR [MiApp.Services]: no diff detected"

            if (-not (Test-Path $metadataPath)) {
                throw "Expected worktree metadata not found: $metadataPath"
            }

            $metadata = Get-Content -Path $metadataPath -Raw | ConvertFrom-Json
            $worktreePath = [string]$metadata.worktreePath
            if (-not (Test-Path $worktreePath)) {
                throw "Expected worktree path not found: $worktreePath"
            }

            $reasons = @($metadata.checkoutState.reasons)
            if ($reasons -notcontains "branch_in_use") {
                throw "Expected branch_in_use reason in metadata. Actual: $($reasons -join ', ')"
            }
            if ($reasons -notcontains "dirty_worktree") {
                throw "Expected dirty_worktree reason in metadata. Actual: $($reasons -join ', ')"
            }

            Add-Content -Path (Join-Path $worktreePath "service.txt") -Value "`npublish-ready"

            # A mutating publication is explicit. -Resume only reports remote
            # state and must not create the satellite PR.
            $publishWithDiff = (& $scriptPath orchestrate:publish OPSXJ-2000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $publishWithDiff -Expected "Satellite PR created [MiApp.Services]"

            $updatedMetadata = Get-Content -Path $metadataPath -Raw | ConvertFrom-Json
            if ([string]$updatedMetadata.worktreePath -ne $worktreePath) {
                throw "Expected orchestrated publish to reuse the same worktree path."
            }

            $firstUsed = [DateTime]::Parse([string]$metadata.lastUsedUtc)
            $secondUsed = [DateTime]::Parse([string]$updatedMetadata.lastUsedUtc)
            if ($secondUsed -le $firstUsed) {
                throw "Expected orchestrated publish to refresh lastUsedUtc."
            }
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

    Write-Output "PASS: orchestrated publish isolates busy repos, reuses managed worktrees, and only opens PRs after real diffs."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

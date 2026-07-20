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

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-orchestrate-publish-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $workspaceRoot = Join-Path $tempRoot "workspace"
    $repoGroupRoot = Join-Path $workspaceRoot "DocuArchiCore"
    $orchestratorRoot = Join-Path $repoGroupRoot "DocuArchiCore"
    $satelliteRoot = Join-Path $repoGroupRoot "MiApp.Services"
    $toolDir = Join-Path $orchestratorRoot "Tools/jira-open"
    $fakeBin = Join-Path $tempRoot "fake-bin"
    $visibilityLogPath = Join-Path $tempRoot "repo-visibility.log"

    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $orchestratorRoot "openspec/context") -Force | Out-Null
    New-Item -ItemType Directory -Path $satelliteRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $fakeBin -Force | Out-Null

    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj.ps1") -Destination (Join-Path $toolDir "opsxj.ps1") -Force
    Set-Content -Path (Join-Path $toolDir "repo-visibility.ps1") -Value @'
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("public", "private")]
    [string]$Visibility,
    [string[]]$Repos,
    [switch]$ConfirmVisibilityChange
)

if (-not $ConfirmVisibilityChange) {
    throw "Expected explicit visibility confirmation."
}

$line = "{0}|{1}" -f $Visibility, ($Repos -join ",")
Add-Content -Path $env:OPSXJ_TEST_REPO_VISIBILITY_LOG -Value $line
'@ -NoNewline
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
    $env:OPSXJ_TEST_REPO_VISIBILITY_LOG = $visibilityLogPath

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
                    summary = "Publish only real satellite diffs"
                    description = @{
                        type = "doc"
                        content = @(
                            @{
                                type = "paragraph"
                                content = @(
                                    @{ type = "text"; text = "Impacts MiApp.Services only after code changes exist." }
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

        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*/pulls?state=all*") {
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
            $prNumber = 200 + $global:CreatedPullRequests.Count + 1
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
            $firstRun = (& $scriptPath orchestrate:new OPSXJ-3000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $firstRun -Expected "Satellite repo deferred [MiApp.Services]"

            $changeName = "opsxj-3000-publish-only-real-satellite-diffs"
            Complete-TasksForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            Complete-PrCompositionStrategyForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "tasks.md"), (Join-Path "openspec/changes/$changeName" "design.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 complete OpenSpec gates before publish")
            $satelliteBranch = (git -C $satelliteRoot branch --show-current | Out-String).Trim()
            if ($satelliteBranch -ne $changeName) {
                throw "Expected orchestrate:new to prepare the primary satellite checkout on '$changeName'. Actual: '$satelliteBranch'"
            }

            $metadataPath = Join-Path $orchestratorRoot ".opsxj/orchestrator/worktrees/opsxj-3000/miapp-services.json"
            if (Test-Path $metadataPath) {
                throw "Did not expect a managed worktree metadata file when the primary checkout is clean."
            }

            Push-Location $satelliteRoot
            try {
                Add-Content -Path "service.txt" -Value "`npublished from diff"
                & git add "service.txt" | Out-Null
                & git commit -m "OPSXJ-3000 service change" | Out-Null
            }
            finally {
                Pop-Location
            }

            $publishRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -TemporaryPublicRepos 2>&1 | Out-String)
            Assert-Contains -Value $publishRun -Expected "Satellite PR created [MiApp.Services]"
            Assert-Contains -Value $publishRun -Expected "Temporary repository visibility [public]"
            Assert-Contains -Value $publishRun -Expected "Temporary repository visibility [private]"
            Assert-Contains -Value $publishRun -Expected "Timing summary"
            Assert-Contains -Value $publishRun -Expected "publishMs"

            $syncPath = Join-Path $orchestratorRoot "openspec/changes/$changeName/sync.md"
            $syncText = Get-Content -Path $syncPath -Raw
            Assert-Contains -Value $syncText -Expected '| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/example/repo/pull/'

            $visibilityLog = Get-Content -Path $visibilityLogPath -Raw
            Assert-Contains -Value $visibilityLog -Expected "public|example/DocuArchiCore,example/MiApp.Services"
            Assert-Contains -Value $visibilityLog -Expected "private|example/DocuArchiCore,example/MiApp.Services"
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
        Remove-Item Env:OPSXJ_TEST_REPO_VISIBILITY_LOG -ErrorAction SilentlyContinue
    }

    Write-Output "PASS: opsxj:orchestrate:publish opens satellite PRs only after real implementation diffs exist and restores temporary public repositories."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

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

function Reopen-PostPublishTasks {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $tasksPath = Join-Path $RepoRoot ("openspec/changes/{0}/tasks.md" -f $ChangeName)
    $tasksText = Get-Content -Path $tasksPath -Raw
    $tasksText = $tasksText -replace '(?m)^- \[x\] (8\.[12].*<!--\s*opsxj:post-publish\s*-->)$', '- [ ] $1'
    Set-Content -Path $tasksPath -Value $tasksText -NoNewline
}

function Complete-PrCompositionStrategyForChange {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $designPath = Join-Path $RepoRoot ("openspec/changes/{0}/design.md" -f $ChangeName)
    $designText = Get-Content -Path $designPath -Raw
    # Fixture historica de publicacion; radiografia obligatoria tiene pruebas de gate dedicadas.
    $designText = $designText.Replace('<!-- documentation-radiography-policy: v1 -->', '')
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

function Mark-ServiceImplementationRequired {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $syncPath = Join-Path $RepoRoot ("openspec/changes/{0}/sync.md" -f $ChangeName)
    $syncText = Get-Content -Path $syncPath -Raw
    $syncText = [regex]::Replace($syncText, '(?m)^\|\s*MiApp\.Services\s*\|.*$', '| MiApp.Services | yes | implementation_required | fixture requires real diff | pending | pending | pending | todo |')
    Set-Content -Path $syncPath -Value $syncText -NoNewline

    $statePath = Join-Path $RepoRoot ("openspec/changes/{0}/orchestration-state.json" -f $ChangeName)
    $state = Get-Content -Path $statePath -Raw | ConvertFrom-Json
    $service = @($state.repos | Where-Object { $_.name -eq "MiApp.Services" })[0]
    $service.impact = "yes"
    $service.impactType = "implementation_required"
    $service.reason = "fixture requires real diff"
    $service.pr.url = "n/a"
    $service.pr.number = $null
    $service.pr.state = "planned"
    $service.validation.mode = "repo_build"
    $service.status = "todo"
    Set-Content -Path $statePath -Value ($state | ConvertTo-Json -Depth 12) -NoNewline
}

function Add-TraceabilityDivergence {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$FileName
    )

    Push-Location $RepoRoot
    try {
        & git switch -c $ChangeName | Out-Null
        Add-Content -Path $FileName -Value "`ntraceability divergence"
        & git add $FileName | Out-Null
        & git commit -m "OPSXJ traceability divergence" | Out-Null
    }
    finally {
        Pop-Location
    }
}

function New-RemoteCheck {
    param(
        [string]$Status,
        [string]$Conclusion,
        [string]$RunId
    )

    return [pscustomobject]@{
        name = "required-check"
        status = $Status
        conclusion = $Conclusion
        details_url = "https://github.com/example/actions/runs/$RunId/job/1"
    }
}

function Set-ResumeFixture {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $statePath = Join-Path $RepoRoot ("openspec/changes/{0}/orchestration-state.json" -f $ChangeName)
    $state = Get-Content -Path $statePath -Raw | ConvertFrom-Json
    foreach ($repo in @($state.repos)) {
        $repo.dependsOn = @()
        $repo.impact = "no"
        $repo.impactType = "no_code_change"
        $repo.reason = "fixture no code"
        $repo.pr.url = "n/a"
        $repo.pr.number = $null
        $repo.pr.state = "not_required"
        $repo.merge.sha = ""
        $repo.merge.mergedAtUtc = ""
        $repo.validation.mode = "not_required"
        $repo.validation.runId = ""
        $repo.validation.conclusion = "pending"
        $repo.status = "n_a"
    }

    $dto = @($state.repos | Where-Object { $_.name -eq "MiApp.DTOs" })[0]
    $dto.impact = "yes"
    $dto.impactType = "implementation_required"
    $dto.reason = "fixture dependency"
    $dto.pr.url = "https://github.com/example/MiApp.DTOs/pull/301"
    $dto.pr.number = 301
    $dto.pr.state = "pr_created"
    $dto.validation.mode = "repo_build"
    $dto.status = "in_review"

    $service = @($state.repos | Where-Object { $_.name -eq "MiApp.Services" })[0]
    $service.impact = "yes"
    $service.impactType = "implementation_required"
    $service.reason = "fixture consumer"
    $service.dependsOn = @("MiApp.DTOs")
    $service.pr.url = "n/a"
    $service.pr.number = $null
    $service.pr.state = "planned"
    $service.validation.mode = "repo_build"
    $service.status = "planned"

    $models = @($state.repos | Where-Object { $_.name -eq "MiApp.Models" })[0]
    $models.impact = "yes"
    $models.impactType = "implementation_required"
    $models.reason = "fixture no diff"
    $models.pr.url = "n/a"
    $models.pr.number = $null
    $models.pr.state = "planned"
    $models.validation.mode = "repo_build"
    $models.status = "planned"

    Set-Content -Path $statePath -Value ($state | ConvertTo-Json -Depth 12) -NoNewline

    $syncPath = Join-Path $RepoRoot ("openspec/changes/{0}/sync.md" -f $ChangeName)
    $sync = @(
        "# Sync",
        "",
        "| Repositorio | Impacta? | Tipo impacto | Razon | opsxj:new | PR | opsxj:archive | Estado |",
        "|---|---|---|---|---|---|---|---|",
        "| DocuArchi.Api | no | no_code_change | fixture no code | n/a | n/a | n/a | n_a |",
        "| DocuArchiCore | no | no_code_change | fixture no code | n/a | n/a | n/a | n_a |",
        "| DocuArchiCore.Abstractions | no | no_code_change | fixture no code | n/a | n/a | n/a | n_a |",
        "| DocuArchiCore.Web | no | no_code_change | fixture no code | n/a | n/a | n/a | n_a |",
        "| MiApp.DTOs | yes | implementation_required | fixture dependency | done | https://github.com/example/MiApp.DTOs/pull/301 | pending | in_review |",
        "| MiApp.Services | yes | implementation_required | fixture consumer | pending | n/a | pending | planned |",
        "| MiApp.Repository | no | no_code_change | fixture no code | n/a | n/a | n/a | n_a |",
        "| MiApp.Models | yes | implementation_required | fixture no diff | pending | n/a | pending | planned |"
    ) -join "`n"
    Set-Content -Path $syncPath -Value $sync -NoNewline
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-orchestrate-publish-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $workspaceRoot = Join-Path $tempRoot "workspace"
    $repoGroupRoot = Join-Path $workspaceRoot "DocuArchiCore"
    $orchestratorRoot = Join-Path $repoGroupRoot "DocuArchiCore"
    $apiRoot = Join-Path $repoGroupRoot "DocuArchi.Api"
    $dtoRoot = Join-Path $repoGroupRoot "MiApp.DTOs"
    $satelliteRoot = Join-Path $repoGroupRoot "MiApp.Services"
    $repositoryRoot = Join-Path $repoGroupRoot "MiApp.Repository"
    $modelsRoot = Join-Path $repoGroupRoot "MiApp.Models"
    $toolDir = Join-Path $orchestratorRoot "Tools/jira-open"
    $fakeBin = Join-Path $tempRoot "fake-bin"
    $visibilityLogPath = Join-Path $tempRoot "repo-visibility.log"

    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $orchestratorRoot "openspec/context") -Force | Out-Null
    New-Item -ItemType Directory -Path $apiRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $dtoRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $satelliteRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $repositoryRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $modelsRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $fakeBin -Force | Out-Null

    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj.ps1") -Destination (Join-Path $toolDir "opsxj.ps1") -Force
    Set-Content -LiteralPath (Join-Path $orchestratorRoot '.gitignore') -Value '.tmp/'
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

    foreach ($repo in @(
            @{ root = $apiRoot; file = "api.txt"; remote = "https://github.com/example/DocuArchi.Api.git" },
            @{ root = $dtoRoot; file = "dto.txt"; remote = "https://github.com/example/MiApp.DTOs.git" },
            @{ root = $satelliteRoot; file = "service.txt"; remote = "https://github.com/example/MiApp.Services.git" },
            @{ root = $repositoryRoot; file = "repository.txt"; remote = "https://github.com/example/MiApp.Repository.git" },
            @{ root = $modelsRoot; file = "model.txt"; remote = "https://github.com/example/MiApp.Models.git" }
        )) {
        Set-Content -Path (Join-Path $repo.root $repo.file) -Value "base" -NoNewline
        Run-Git -RepoRoot $repo.root -CliArgs @("init")
        Run-Git -RepoRoot $repo.root -CliArgs @("config", "user.email", "opsxj-test@example.com")
        Run-Git -RepoRoot $repo.root -CliArgs @("config", "user.name", "opsxj-test")
        Run-Git -RepoRoot $repo.root -CliArgs @("add", ".")
        Run-Git -RepoRoot $repo.root -CliArgs @("commit", "-m", "init")
        Run-Git -RepoRoot $repo.root -CliArgs @("branch", "-M", "main")
        Run-Git -RepoRoot $repo.root -CliArgs @("remote", "add", "origin", $repo.remote)
    }

    $previousPath = $env:PATH
    $env:PATH = "$fakeBin;$previousPath"
    $env:OPSXJ_IMPACT_REPOS = "DocuArchi.Api,MiApp.DTOs,MiApp.Services,MiApp.Repository,MiApp.Models"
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
    $global:RemotePullRequests = @{}
    $global:RerunCount = 0
    $global:MeasurementFixtureRequestCount = 0
    function global:Invoke-RestMethod {
        param(
            [string]$Method,
            [string]$Uri,
            [hashtable]$Headers,
            [object]$Body,
            [string]$ContentType
        )
        $global:MeasurementFixtureRequestCount++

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

        if ($Method -ieq "Get" -and $Uri -match "https://api\.github\.com/repos/(?<repo>[^/]+/[^/]+)/pulls/(?<number>\d+)$") {
            $remote = $global:RemotePullRequests[[string]$Matches["number"]]
            if ($null -eq $remote) { throw "Unknown remote pull request $($Matches['number'])." }
            return @{
                state = [string]$remote.state
                merged = [bool]$remote.merged
                merged_at = [string]$remote.mergedAt
                merge_commit_sha = [string]$remote.mergeSha
                html_url = [string]$remote.url
                head = @{ sha = [string]$remote.headSha }
            }
        }

        if ($Method -ieq "Get" -and $Uri -match "https://api\.github\.com/repos/[^/]+/[^/]+/commits/(?<sha>[^/]+)/check-runs") {
            $remote = @($global:RemotePullRequests.Values | Where-Object { [string]$_.headSha -eq [string]$Matches["sha"] }) | Select-Object -First 1
            return @{ check_runs = @($remote.checks) }
        }

        if ($Method -ieq "Post" -and $Uri -match "https://api\.github\.com/repos/[^/]+/[^/]+/actions/runs/(?<runId>\d+)/rerun$") {
            $global:RerunCount++
            return @{}
        }

        if ($Method -ieq "Put" -and $Uri -match "https://api\.github\.com/repos/[^/]+/[^/]+/pulls/(?<number>\d+)/merge$") {
            $remote = $global:RemotePullRequests[[string]$Matches["number"]]
            $remote.merged = $true
            $remote.state = "MERGED"
            $remote.mergeSha = "merge-$($Matches['number'])"
            $remote.mergedAt = "2026-08-11T00:00:00Z"
            return @{ merged = $true; sha = [string]$remote.mergeSha }
        }

        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*/pulls?state=open*") {
            $headMatch = [regex]::Match($Uri, "head=[^:]+:(?<branch>[^&]+)")
            $branchName = if ($headMatch.Success) { [uri]::UnescapeDataString($headMatch.Groups["branch"].Value) } else { "" }
            $repoMatch = [regex]::Match($Uri, "repos/(?<repo>[^/]+/[^/]+)/pulls")
            $prKey = "{0}|{1}" -f [string]$repoMatch.Groups["repo"].Value, $branchName
            if ($global:CreatedPullRequests.ContainsKey($prKey)) {
                return @(
                    @{
                        number = $global:CreatedPullRequests[$prKey].number
                        title = $global:CreatedPullRequests[$prKey].title
                        html_url = $global:CreatedPullRequests[$prKey].url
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
            $repoMatch = [regex]::Match($Uri, "repos/(?<repo>[^/]+/[^/]+)/pulls$")
            $prKey = "{0}|{1}" -f [string]$repoMatch.Groups["repo"].Value, [string]$payload.head
            $global:CreatedPullRequests[$prKey] = @{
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
            $metadataPath = Join-Path $orchestratorRoot ".opsxj/orchestrator/worktrees/opsxj-3000/miapp-services.json"
            $satelliteBranchAfterNew = (git -C $satelliteRoot branch --show-current | Out-String).Trim()
            if ($satelliteBranchAfterNew -ne "main") {
                throw "orchestrate:new must not change a clean satellite checkout. Actual: '$satelliteBranchAfterNew'"
            }
            if (Test-Path $metadataPath) {
                throw "orchestrate:new must not create satellite worktree metadata."
            }

            $traceabilitySatellites = @(
                @{ root = $apiRoot; file = "api.txt"; repo = "DocuArchi.Api" },
                @{ root = $dtoRoot; file = "dto.txt"; repo = "MiApp.DTOs" },
                @{ root = $satelliteRoot; file = "service.txt"; repo = "MiApp.Services" },
                @{ root = $repositoryRoot; file = "repository.txt"; repo = "MiApp.Repository" },
                @{ root = $modelsRoot; file = "model.txt"; repo = "MiApp.Models" }
            )
            foreach ($traceabilitySatellite in $traceabilitySatellites) {
                Add-TraceabilityDivergence -RepoRoot $traceabilitySatellite.root -ChangeName $changeName -FileName $traceabilitySatellite.file
            }

            Complete-TasksForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            # The two terminal actions remain pending. Publish must proceed
            # without the unsafe ForceIncompleteTasks override while all
            # actual implementation and review tasks have been completed.
            Reopen-PostPublishTasks -RepoRoot $orchestratorRoot -ChangeName $changeName
            Complete-PrCompositionStrategyForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "tasks.md"), (Join-Path "openspec/changes/$changeName" "design.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 complete OpenSpec gates before traceability publish")

            $traceabilityRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -TemporaryPublicRepos 2>&1 | Out-String)
            foreach ($traceabilitySatellite in $traceabilitySatellites) {
                Assert-Contains -Value $traceabilityRun -Expected ("Satellite repo deferred [{0}]: traceability_only (OPSXJ_TRACEABILITY_DIVERGENCE_IGNORED)" -f $traceabilitySatellite.repo)
                $currentBranch = (git -C $traceabilitySatellite.root branch --show-current | Out-String).Trim()
                if ($currentBranch -ne $changeName) {
                    throw "traceability_only satellite '$($traceabilitySatellite.repo)' was changed by publish. Actual branch: '$currentBranch'"
                }
            }
            if ($global:CreatedPullRequests.Count -ne 1) {
                throw "traceability_only divergences must not create satellite PRs. Actual PR count: $($global:CreatedPullRequests.Count)"
            }
            $traceabilityVisibilityLog = Get-Content -Path $visibilityLogPath -Raw
            Assert-Contains -Value $traceabilityVisibilityLog -Expected "public|example/DocuArchiCore"
            Assert-Contains -Value $traceabilityVisibilityLog -Expected "private|example/DocuArchiCore"
            if ($traceabilityVisibilityLog -match "MiApp\.DTOs|MiApp\.Services|MiApp\.Repository|MiApp\.Models|DocuArchi\.Api") {
                throw "traceability_only satellites must not enter the temporary visibility window. Actual: $traceabilityVisibilityLog"
            }

            $statePath = Join-Path $orchestratorRoot "openspec/changes/$changeName/orchestration-state.json"
            $syncPath = Join-Path $orchestratorRoot "openspec/changes/$changeName/sync.md"
            $stateWithTraceabilityPr = Get-Content -Path $statePath -Raw | ConvertFrom-Json
            $apiState = @($stateWithTraceabilityPr.repos | Where-Object { $_.name -eq "DocuArchi.Api" })[0]
            $apiState.pr.url = "https://github.com/example/DocuArchi.Api/pull/451"
            $apiState.pr.number = 451
            $apiState.pr.state = "not_required"
            Set-Content -Path $statePath -Value ($stateWithTraceabilityPr | ConvertTo-Json -Depth 12) -NoNewline
            $syncWithTraceabilityPr = Get-Content -Path $syncPath -Raw
            $syncWithTraceabilityPr = [regex]::Replace($syncWithTraceabilityPr, '(?m)^\|\s*DocuArchi\.Api\s*\|.*$', '| DocuArchi.Api | yes | traceability_only | fixture existing traceability PR | pending | https://github.com/example/DocuArchi.Api/pull/451 | pending | tracked |')
            Set-Content -Path $syncPath -Value $syncWithTraceabilityPr -NoNewline
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"), (Join-Path "openspec/changes/$changeName" "sync.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 traceability PR fixture")
            $existingTraceabilityPrRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $existingTraceabilityPrRun -Expected "Satellite repo deferred [DocuArchi.Api]: traceability_only (OPSXJ_TRACEABILITY_PR_PRESENT)"
            if ($global:CreatedPullRequests.Count -ne 1) {
                throw "An existing traceability-only PR must not be queried or replaced. Actual PR count: $($global:CreatedPullRequests.Count)"
            }

            $restoredTraceabilityState = Get-Content -Path $statePath -Raw | ConvertFrom-Json
            $restoredApiState = @($restoredTraceabilityState.repos | Where-Object { $_.name -eq "DocuArchi.Api" })[0]
            $restoredApiState.pr.url = "n/a"
            $restoredApiState.pr.number = $null
            $restoredApiState.pr.state = "not_required"
            Set-Content -Path $statePath -Value ($restoredTraceabilityState | ConvertTo-Json -Depth 12) -NoNewline
            $restoredSync = Get-Content -Path $syncPath -Raw
            $restoredSync = [regex]::Replace($restoredSync, '(?m)^\|\s*DocuArchi\.Api\s*\|.*$', '| DocuArchi.Api | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |')
            Set-Content -Path $syncPath -Value $restoredSync -NoNewline
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"), (Join-Path "openspec/changes/$changeName" "sync.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 restore traceability PR fixture")

            $promotedSync = Get-Content -Path $syncPath -Raw
            $invalidPromotionSync = [regex]::Replace($promotedSync, '(?m)^\|\s*MiApp\.Models\s*\|.*$', '| MiApp.Models | yes | implementation_required | invalid automatic promotion fixture | pending | pending | pending | todo |')
            Set-Content -Path $syncPath -Value $invalidPromotionSync -NoNewline
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "sync.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 invalid traceability promotion fixture")
            $previousErrorActionPreference = $ErrorActionPreference
            try {
                $ErrorActionPreference = "Continue"
                try {
                    $invalidPromotionRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive 2>&1 | Out-String)
                    if ($LASTEXITCODE -eq 0) {
                        throw "Promoting a traceability_only row must fail."
                    }
                }
                catch {
                    $invalidPromotionRun = $invalidPromotionRun + ($_ | Out-String)
                }
            }
            finally {
                $ErrorActionPreference = $previousErrorActionPreference
            }
            Assert-Contains -Value $invalidPromotionRun -Expected "OPSXJ_PUBLISH_IMPACT_TYPE_MISMATCH"
            if ($global:CreatedPullRequests.Count -ne 1) {
                throw "An invalid impact promotion must not create a PR. Actual PR count: $($global:CreatedPullRequests.Count)"
            }
            Set-Content -Path $syncPath -Value $promotedSync -NoNewline
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "sync.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 restore traceability promotion fixture")

            $stateBeforeTraceabilityAutoMerge = Get-Content -Path $statePath -Raw
            $syncBeforeTraceabilityAutoMerge = Get-Content -Path $syncPath -Raw
            $traceabilityAutoMergeState = $stateBeforeTraceabilityAutoMerge | ConvertFrom-Json
            $coordinatorState = @($traceabilityAutoMergeState.repos | Where-Object { $_.name -eq "DocuArchiCore" })[0]
            $coordinatorState.impact = "no"
            $coordinatorState.impactType = "no_code_change"
            $coordinatorState.reason = "traceability auto-merge fixture"
            $coordinatorState.pr.url = "n/a"
            $coordinatorState.pr.number = $null
            $coordinatorState.pr.state = "not_required"
            $coordinatorState.status = "n_a"
            Set-Content -Path $statePath -Value ($traceabilityAutoMergeState | ConvertTo-Json -Depth 12) -NoNewline
            $traceabilityAutoMergeSync = [regex]::Replace($syncBeforeTraceabilityAutoMerge, '(?m)^\|\s*DocuArchiCore\s*\|.*$', '| DocuArchiCore | no | no_code_change | traceability auto-merge fixture | n/a | n/a | n/a | n_a |')
            Set-Content -Path $syncPath -Value $traceabilityAutoMergeSync -NoNewline
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"), (Join-Path "openspec/changes/$changeName" "sync.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 traceability auto-merge fixture")
            # Earlier default-mode calls ran without the optional helper installed.
            Copy-Item -Path (Join-Path $PSScriptRoot 'publish-measurement.ps1') -Destination (Join-Path $toolDir 'publish-measurement.ps1') -Force
            Copy-Item -Path (Join-Path $PSScriptRoot 'publish-report.cjs') -Destination (Join-Path $toolDir 'publish-report.cjs') -Force
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @('add','Tools/jira-open/publish-measurement.ps1','Tools/jira-open/publish-report.cjs')
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @('commit','-m','fixture install optional measurement helper')
            $traceabilityAutoMergeRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -AutoMerge -MeasurePublish 2>&1 | Out-String)
            Assert-Contains -Value $traceabilityAutoMergeRun -Expected '"autoMerge":  true'
            if ($global:CreatedPullRequests.Count -ne 1) {
                throw "AutoMerge must not create or merge a traceability-only satellite PR. Actual PR count: $($global:CreatedPullRequests.Count)"
            }
            Set-Content -Path $statePath -Value $stateBeforeTraceabilityAutoMerge -NoNewline
            Set-Content -Path $syncPath -Value $syncBeforeTraceabilityAutoMerge -NoNewline
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"), (Join-Path "openspec/changes/$changeName" "sync.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 restore traceability auto-merge fixture")

            Push-Location $satelliteRoot
            try {
                & git reset --hard main | Out-Null
            }
            finally {
                Pop-Location
            }

            Mark-ServiceImplementationRequired -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "sync.md"), (Join-Path "openspec/changes/$changeName" "orchestration-state.json"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 declare service implementation fixture")
            $prepareRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $prepareRun -Expected "Satellite repo tracked without PR [MiApp.Services]: no diff detected"
            $satelliteBranch = (git -C $satelliteRoot branch --show-current | Out-String).Trim()
            if ($satelliteBranch -ne $changeName) {
                throw "Expected explicit orchestrate:publish to prepare the primary satellite checkout on '$changeName'. Actual: '$satelliteBranch'"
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

            $publishRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -TemporaryPublicRepos -MeasurePublish 2>&1 | Out-String)
            Assert-Contains -Value $publishRun -Expected "Satellite PR created [MiApp.Services]"
            Assert-Contains -Value $publishRun -Expected "Temporary repository visibility [public]"
            Assert-Contains -Value $publishRun -Expected "Temporary repository visibility [private]"
            Assert-Contains -Value $publishRun -Expected "Timing summary"
            Assert-Contains -Value $publishRun -Expected "publishMs"

            $syncText = Get-Content -Path $syncPath -Raw
            Assert-Contains -Value $syncText -Expected '| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/example/repo/pull/'

            $visibilityLog = Get-Content -Path $visibilityLogPath -Raw
            Assert-Contains -Value $visibilityLog -Expected "public|example/DocuArchiCore,example/MiApp.Services"
            Assert-Contains -Value $visibilityLog -Expected "private|example/DocuArchiCore,example/MiApp.Services"

            # Resume is a read-only remote reconciliation. It must not turn a
            # retry into a commit, push, CI rerun, PR creation or merge.
            Set-ResumeFixture -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"), (Join-Path "openspec/changes/$changeName" "sync.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 resume fixture")
            $statePath = Join-Path $orchestratorRoot "openspec/changes/$changeName/orchestration-state.json"
            $fixtureState = Get-Content -Path $statePath -Raw | ConvertFrom-Json
            $fixtureService = @($fixtureState.repos | Where-Object { $_.name -eq "MiApp.Services" })[0]
            $fixtureService.pr.url = "https://github.com/example/MiApp.Services/pull/302"
            $fixtureService.pr.number = 302
            $fixtureService.pr.state = "pr_created"
            Set-Content -Path $statePath -Value ($fixtureState | ConvertTo-Json -Depth 12) -NoNewline
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 service PR fixture")
            $global:RemotePullRequests["301"] = [pscustomobject]@{
                state = "OPEN"; merged = $false; mergedAt = ""; mergeSha = "";
                url = "https://github.com/example/MiApp.DTOs/pull/301"; headSha = "dto-head";
                checks = @((New-RemoteCheck -Status "COMPLETED" -Conclusion "SUCCESS" -RunId "701"))
            }
            $global:RemotePullRequests["302"] = [pscustomobject]@{
                state = "OPEN"; merged = $false; mergedAt = ""; mergeSha = "";
                url = "https://github.com/example/MiApp.Services/pull/302"; headSha = "service-head";
                checks = @((New-RemoteCheck -Status "COMPLETED" -Conclusion "SUCCESS" -RunId "702"))
            }

            $headBeforeResume = (& git -C $orchestratorRoot rev-parse HEAD).Trim()
            $statusBeforeResume = (& git -C $orchestratorRoot status --porcelain) -join "`n"
            $stateBeforeResume = Get-Content -Path $statePath -Raw
            $waitingRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume 2>&1 | Out-String)
            Assert-Contains -Value $waitingRun -Expected '"waiting_dependencies"'
            Assert-Contains -Value $waitingRun -Expected '"readOnly":  true'
            if ((& git -C $orchestratorRoot rev-parse HEAD).Trim() -ne $headBeforeResume) { throw "Resume must not change HEAD." }
            if (((& git -C $orchestratorRoot status --porcelain) -join "`n") -ne $statusBeforeResume) { throw "Resume must not change git status." }
            if ((Get-Content -Path $statePath -Raw) -ne $stateBeforeResume) { throw "Resume must not rewrite orchestration-state.json." }
            if ($global:RerunCount -ne 0) { throw "Read-only Resume must not rerun CI." }

            $global:RemotePullRequests["301"].merged = $true
            $global:RemotePullRequests["301"].state = "MERGED"
            $global:RemotePullRequests["301"].mergeSha = "dto-merge-1"
            $global:RemotePullRequests["301"].mergedAt = "2026-08-11T00:00:00Z"
            $requestsBeforeBaseline = $global:MeasurementFixtureRequestCount
            $baselineReadyRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume -Output json 2>&1 | Out-String)
            $baselineRequestCount = $global:MeasurementFixtureRequestCount - $requestsBeforeBaseline
            $requestsBeforeMeasured = $global:MeasurementFixtureRequestCount
            $readyRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume -MeasurePublish -Output json 2>&1 | Out-String)
            if (($global:MeasurementFixtureRequestCount - $requestsBeforeMeasured) -ne $baselineRequestCount) { throw 'Measurement added remote calls.' }
            Assert-Contains -Value $readyRun -Expected '"merged"'
            Assert-Contains -Value $readyRun -Expected '"ready_to_merge"'
            if ($global:RerunCount -ne 0) { throw "Read-only Resume must never rerun CI." }
            if ((Get-Content -Path $statePath -Raw) -ne $stateBeforeResume) { throw "Remote reconciliation must not persist state." }
            if ($readyRun -match 'Publish measurement:|OPSXJ_MEASUREMENT_') { throw 'Measured JSON must not include observer text or errors.' }
            $measurementFiles = @(Get-ChildItem -LiteralPath (Join-Path $orchestratorRoot '.tmp/opsxj-publish-measurements/OPSXJ-3000') -Recurse -Filter report.json)
            if ($measurementFiles.Count -ne 3) { throw 'Three measured native modes must create three local reports.' }
            $measurements = @($measurementFiles | ForEach-Object { Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json })
            foreach ($item in $measurements) { if ($item.additionalRemoteRequests -ne 0 -or $item.coverage.captureErrors -ne 0) { throw 'Measurement must be passive and complete for this fixture.' } }
            $measurement = @($measurements | Where-Object mode -eq resume)[0]
            if (@($measurement.events | Where-Object { $_.kind -eq 'decision' -and $_.action -eq 'ready_to_merge' }).Count -eq 0) { throw 'Native Resume decision was not captured.' }
            if (((& git -C $orchestratorRoot status --porcelain) -join "`n") -ne $statusBeforeResume) { throw 'Measurement must not change Git status.' }

            $global:RemotePullRequests["302"].checks = @((New-RemoteCheck -Status "COMPLETED" -Conclusion "FAILURE" -RunId "702"))
            $failedRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume 2>&1 | Out-String)
            Assert-Contains -Value $failedRun -Expected '"ci_failed"'
            $previousErrorActionPreference = $ErrorActionPreference
            try {
                $ErrorActionPreference = "Continue"
                try {
                    $readOnlyReject = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume -AutoMerge -MeasurePublish 2>&1 | Out-String)
                }
                catch {
                    $readOnlyReject = $_ | Out-String
                }
            }
            finally {
                $ErrorActionPreference = $previousErrorActionPreference
            }
            Assert-Contains -Value $readOnlyReject -Expected 'OPSXJ_RESUME_READ_ONLY'
            if ([bool]$global:RemotePullRequests["302"].merged) { throw "Resume with AutoMerge must not merge a PR." }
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

    Write-Output "PASS: opsxj:orchestrate:publish preserves legacy publication and reconciles resumable dependency, CI and merge states."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

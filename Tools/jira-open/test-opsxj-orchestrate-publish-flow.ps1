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
    $dtoRoot = Join-Path $repoGroupRoot "MiApp.DTOs"
    $satelliteRoot = Join-Path $repoGroupRoot "MiApp.Services"
    $modelsRoot = Join-Path $repoGroupRoot "MiApp.Models"
    $toolDir = Join-Path $orchestratorRoot "Tools/jira-open"
    $fakeBin = Join-Path $tempRoot "fake-bin"
    $visibilityLogPath = Join-Path $tempRoot "repo-visibility.log"

    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $orchestratorRoot "openspec/context") -Force | Out-Null
    New-Item -ItemType Directory -Path $dtoRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $satelliteRoot -Force | Out-Null
    New-Item -ItemType Directory -Path $modelsRoot -Force | Out-Null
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

    foreach ($repo in @(
            @{ root = $dtoRoot; file = "dto.txt"; remote = "https://github.com/example/MiApp.DTOs.git" },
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
    $env:OPSXJ_IMPACT_REPOS = "MiApp.DTOs,MiApp.Services,MiApp.Models"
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

        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*/pulls?state=all*") {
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
            Complete-TasksForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            # The two terminal actions remain pending. Publish must proceed
            # without the unsafe ForceIncompleteTasks override while all
            # actual implementation and review tasks have been completed.
            Reopen-PostPublishTasks -RepoRoot $orchestratorRoot -ChangeName $changeName
            Complete-PrCompositionStrategyForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            Mark-ServiceImplementationRequired -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "tasks.md"), (Join-Path "openspec/changes/$changeName" "design.md"), (Join-Path "openspec/changes/$changeName" "sync.md"))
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
            Assert-Contains -Value $visibilityLog -Expected "public|example/DocuArchiCore,example/MiApp.DTOs,example/MiApp.Services,example/MiApp.Models"
            Assert-Contains -Value $visibilityLog -Expected "private|example/DocuArchiCore,example/MiApp.DTOs,example/MiApp.Services,example/MiApp.Models"

            # Resume must reconcile remote merge history before considering a
            # local diff. The fixture also proves dependency ordering, one
            # CI rerun per new dependency SHA, safe AutoMerge and no-diff
            # traceability classification.
            Set-ResumeFixture -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"), (Join-Path "openspec/changes/$changeName" "sync.md"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 resume fixture")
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

            $waitingRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume 2>&1 | Out-String)
            Assert-Contains -Value $waitingRun -Expected '"waiting_dependencies"'
            $statePath = Join-Path $orchestratorRoot "openspec/changes/$changeName/orchestration-state.json"
            $resumeState = Get-Content -Path $statePath -Raw | ConvertFrom-Json
            $serviceState = @($resumeState.repos | Where-Object { $_.name -eq "MiApp.Services" })[0]
            $modelsState = @($resumeState.repos | Where-Object { $_.name -eq "MiApp.Models" })[0]
            if ($serviceState.pr.state -ne "waiting_dependencies") { throw "Expected Services to wait for DTOs before a PR is opened." }
            if ($modelsState.impactType -ne "traceability_only") { throw "Expected a repo with no PR, no merge and no diff to remain traceability_only." }

            $global:RemotePullRequests["301"].merged = $true
            $global:RemotePullRequests["301"].state = "MERGED"
            $global:RemotePullRequests["301"].mergeSha = "dto-merge-1"
            $global:RemotePullRequests["301"].mergedAt = "2026-08-11T00:00:00Z"
            $resumeState = Get-Content -Path $statePath -Raw | ConvertFrom-Json
            $serviceState = @($resumeState.repos | Where-Object { $_.name -eq "MiApp.Services" })[0]
            $serviceState.pr.url = "https://github.com/example/MiApp.Services/pull/302"
            $serviceState.pr.number = 302
            $serviceState.pr.state = "pr_created"
            $serviceState.status = "in_review"
            Set-Content -Path $statePath -Value ($resumeState | ConvertTo-Json -Depth 12) -NoNewline
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"))
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3000 service PR fixture")

            $rerunRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume 2>&1 | Out-String)
            Assert-Contains -Value $rerunRun -Expected '"ci_rerun"'
            if ($global:RerunCount -ne 1) { throw "Expected exactly one CI rerun for the new DTO merge SHA." }
            $resumeState = Get-Content -Path $statePath -Raw | ConvertFrom-Json
            $dtoState = @($resumeState.repos | Where-Object { $_.name -eq "MiApp.DTOs" })[0]
            $serviceState = @($resumeState.repos | Where-Object { $_.name -eq "MiApp.Services" })[0]
            if ($dtoState.impactType -ne "implementation_required" -or $dtoState.pr.state -ne "merged" -or $dtoState.merge.sha -ne "dto-merge-1") {
                throw "Expected merged DTO PR to preserve implementation_required and merge metadata."
            }
            if ($serviceState.pr.state -ne "ci_pending") { throw "Expected Services CI to be pending immediately after the rerun." }

            $readyRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume 2>&1 | Out-String)
            Assert-Contains -Value $readyRun -Expected '"ready_to_merge"'
            if ($global:RerunCount -ne 1) { throw "A retry with the same dependency SHA must not rerun CI again." }

            $global:RemotePullRequests["302"].checks = @((New-RemoteCheck -Status "COMPLETED" -Conclusion "FAILURE" -RunId "702"))
            $failedRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume 2>&1 | Out-String)
            Assert-Contains -Value $failedRun -Expected '"ci_failed"'
            $global:RemotePullRequests["302"].checks = @((New-RemoteCheck -Status "IN_PROGRESS" -Conclusion "" -RunId "702"))
            $autoRejectedRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume -AutoMerge 2>&1 | Out-String)
            Assert-Contains -Value $autoRejectedRun -Expected 'OPSXJ_AUTOMERGE_CHECKS_NOT_PASSED'
            if ([bool]$global:RemotePullRequests["302"].merged) { throw "AutoMerge must reject pending required checks." }

            $global:RemotePullRequests["302"].checks = @((New-RemoteCheck -Status "COMPLETED" -Conclusion "SUCCESS" -RunId "702"))
            $autoMergeRun = (& $scriptPath orchestrate:publish OPSXJ-3000 -NonInteractive -Resume -AutoMerge 2>&1 | Out-String)
            Assert-Contains -Value $autoMergeRun -Expected '"merged"'
            $resumeState = Get-Content -Path $statePath -Raw | ConvertFrom-Json
            $serviceState = @($resumeState.repos | Where-Object { $_.name -eq "MiApp.Services" })[0]
            if ($serviceState.pr.state -ne "merged" -or $serviceState.impactType -ne "implementation_required") {
                throw "Expected AutoMerge to persist the merged implementation state."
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
        Remove-Item Env:OPSXJ_TEST_REPO_VISIBILITY_LOG -ErrorAction SilentlyContinue
    }

    Write-Output "PASS: opsxj:orchestrate:publish preserves legacy publication and reconciles resumable dependency, CI and merge states."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

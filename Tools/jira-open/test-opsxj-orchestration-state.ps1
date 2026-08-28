$ErrorActionPreference = "Stop"

function Assert-Equal {
    param(
        [object]$Actual,
        [object]$Expected,
        [string]$Message
    )

    if ($Actual -ne $Expected) {
        throw "$Message. Expected '$Expected', actual '$Actual'."
    }
}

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
        $ErrorActionPreference = $previousEap
        if ($LASTEXITCODE -ne 0) {
            throw "git $($CliArgs -join ' ') failed. $($output -join "`n")"
        }
    }
    finally {
        Pop-Location
    }
}

function Get-StateRepo {
    param([object]$State, [string]$Name)

    $repo = @($State.repos | Where-Object { $_.name -eq $Name })
    if ($repo.Count -ne 1) {
        throw "Expected exactly one state node for '$Name'."
    }
    return $repo[0]
}

function New-TopologyIssueDescription {
    param([string]$DependencyResolution = "")

    return @"
## Implementación por repositorio

| Repositorio | Responsabilidad |
|---|---|
| `MiApp.DTOs` | contrato |
| `MiApp.Services` | caso de uso |
| `DocuArchi.Api` | endpoint |
| `DocuArchiCore` | coordinador |

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | build PASS |
| 2 | MiApp.Services | implementation | repo_build | none | DTOs merged |
| 3 | DocuArchi.Api | implementation | repo_build | none | Services merged |
| 4 | DocuArchiCore | final_integration | full_reconstruct | none | API merged |

$DependencyResolution
"@
}

function Assert-ResolutionBlocked {
    param(
        [string]$RepoRoot,
        [string]$ScriptPath,
        [string]$IssueKey,
        [string]$ExpectedCode
    )

    $changeName = "opsxj-$($IssueKey.Split('-')[1])-persisted-orchestration-state"
    $statePath = Join-Path $RepoRoot "openspec/changes/$changeName/orchestration-state.json"
    Push-Location $RepoRoot
    try {
        try {
            $output = (& $ScriptPath orchestrate:new $IssueKey -NonInteractive 2>&1 | Out-String)
            if ($LASTEXITCODE -eq 0) {
                throw "Expected dependency-resolution failure for '$IssueKey'."
            }
        }
        catch {
            $output = $output + ($_ | Out-String)
        }
    }
    finally {
        Pop-Location
    }

    Assert-Contains -Value $output -Expected $ExpectedCode
    if (Test-Path -LiteralPath $statePath) {
        throw "A blocked dependency resolution must not create orchestration-state.json for '$IssueKey'."
    }
    Assert-Equal -Actual $global:CreatedPullRequests.Count -Expected 1 -Message "A blocked dependency resolution must not create a coordinator PR"
    Assert-Equal -Actual $global:IssueStates[$IssueKey] -Expected "Por hacer" -Message "A blocked dependency resolution must not transition Jira"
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

function Commit-TestChanges {
    param(
        [string]$RepoRoot,
        [string]$Message
    )

    $status = (& git -C $RepoRoot status --short | Out-String).Trim()
    if (-not [string]::IsNullOrWhiteSpace($status)) {
        Run-Git -RepoRoot $RepoRoot -CliArgs @("add", ".")
        Run-Git -RepoRoot $RepoRoot -CliArgs @("commit", "-m", $Message)
    }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-orchestration-state-" + [System.Guid]::NewGuid().ToString("N"))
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
    foreach ($satellite in @("MiApp.DTOs", "MiApp.Services", "DocuArchi.Api")) {
        New-Item -ItemType Directory -Path (Join-Path $repoGroupRoot $satellite) -Force | Out-Null
    }

    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj.ps1") -Destination (Join-Path $toolDir "opsxj.ps1") -Force
    Copy-Item -Path (Join-Path $PSScriptRoot "../../openspec/context/repo-catalog.json") -Destination (Join-Path $orchestratorRoot "openspec/context/repo-catalog.json") -Force
    Set-Content -Path (Join-Path $fakeBin "openspec.cmd") -Value "@echo off`r`nexit /b 0" -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "README.md") -Value "orchestrator repo" -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot ".gitignore") -Value "openspec/logs/" -NoNewline

    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("init")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.name", "opsxj-test")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", ".")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "init")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("branch", "-M", "main")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("remote", "add", "origin", "https://github.com/example/DocuArchiCore.git")
    foreach ($satellite in @("MiApp.DTOs", "MiApp.Services", "DocuArchi.Api")) {
        $satelliteRoot = Join-Path $repoGroupRoot $satellite
        Set-Content -Path (Join-Path $satelliteRoot "README.md") -Value $satellite -NoNewline
        Run-Git -RepoRoot $satelliteRoot -CliArgs @("init")
        Run-Git -RepoRoot $satelliteRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
        Run-Git -RepoRoot $satelliteRoot -CliArgs @("config", "user.name", "opsxj-test")
        Run-Git -RepoRoot $satelliteRoot -CliArgs @("add", ".")
        Run-Git -RepoRoot $satelliteRoot -CliArgs @("commit", "-m", "init")
        Run-Git -RepoRoot $satelliteRoot -CliArgs @("branch", "-M", "main")
        Run-Git -RepoRoot $satelliteRoot -CliArgs @("remote", "add", "origin", ("https://github.com/example/{0}.git" -f $satellite))
    }

    $previousPath = $env:PATH
    $env:PATH = "$fakeBin;$previousPath"
    $env:OPSXJ_IMPACT_REPOS = "MiApp.DTOs,MiApp.Services,DocuArchi.Api"
    $env:OPSXJ_TEST_SKIP_GIT_PUSH = "1"
    $env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE = "0"
    $env:JIRA_BASE_URL = "https://example.atlassian.net"
    $env:JIRA_EMAIL = "bot@example.com"
    $env:JIRA_API_TOKEN = "token"
    $env:GITHUB_TOKEN = "test-token"

    $global:IssueStates = @{}
    $global:CreatedPullRequests = @{}
    $global:DependencyResolutionApiMode = "valid"
    $global:ExpectedCoordinatorStatePath = ""
    $global:CoordinatorPrObservedPersistedState = $false
    $global:CoordinatorPrOrderingFailure = ""
    $global:CoordinatorPrShouldFail = $false
    $global:IssueDescription = New-TopologyIssueDescription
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
                    summary = "Persisted orchestration state"
                    description = @{
                        type = "doc"
                        content = @(
                            @{
                                type = "paragraph"
                                content = @(
                                    @{ type = "text"; text = $global:IssueDescription }
                                )
                            }
                        )
                    }
                    status = @{ name = $global:IssueStates[$issueKey] }
                }
            }
        }

        if ($Method -ieq "Get" -and $Uri -like "*/rest/api/3/issue/*/transitions") {
            return @{ transitions = @(@{ id = "11"; to = @{ name = "En curso" } }, @{ id = "21"; to = @{ name = "En Revision" } }) }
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
                return @(@{ number = $global:CreatedPullRequests[$branchName].number; title = $global:CreatedPullRequests[$branchName].title; html_url = $global:CreatedPullRequests[$branchName].url })
            }
            return @()
        }

        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*/commits/main") {
            if ($global:DependencyResolutionApiMode -eq "permission_denied") {
                throw "GitHub returned HTTP 403."
            }
            if ($global:DependencyResolutionApiMode -eq "missing_sha") {
                return @{ sha = "not-a-sha" }
            }
            return @{ sha = ("a" * 40) }
        }

        if ($Method -ieq "Post" -and $Uri -like "https://api.github.com/repos/*/pulls") {
            if ([string]::IsNullOrWhiteSpace($global:ExpectedCoordinatorStatePath) -or -not (Test-Path -LiteralPath $global:ExpectedCoordinatorStatePath)) {
                $global:CoordinatorPrOrderingFailure = "Coordinator PR was attempted before orchestration state persistence."
            }
            else {
                $stateAtPublication = Get-Content -LiteralPath $global:ExpectedCoordinatorStatePath -Raw | ConvertFrom-Json
                if ([string]$stateAtPublication.schemaVersion -ne "1.1" -or $null -eq $stateAtPublication.dependencyResolution) {
                    $global:CoordinatorPrOrderingFailure = "Coordinator PR was attempted before a valid immutable dependency resolution."
                }
                else {
                    $global:CoordinatorPrObservedPersistedState = $true
                }
            }
            if ($global:CoordinatorPrShouldFail) {
                throw "Simulated coordinator PR failure after state persistence."
            }
            $bodyText = if ($Body -is [byte[]]) { [System.Text.Encoding]::UTF8.GetString($Body) } else { [string]$Body }
            $payload = $bodyText | ConvertFrom-Json
            $number = 3690 + $global:CreatedPullRequests.Count
            $url = "https://github.com/example/repo/pull/$number"
            $global:CreatedPullRequests[$payload.head] = @{ number = $number; title = [string]$payload.title; url = $url }
            return @{ html_url = $url }
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    try {
        $scriptPath = Join-Path $toolDir "opsxj.ps1"
        $changeName = "opsxj-3690-persisted-orchestration-state"
        $statePath = Join-Path $orchestratorRoot "openspec/changes/$changeName/orchestration-state.json"
        $syncPath = Join-Path $orchestratorRoot "openspec/changes/$changeName/sync.md"
        $global:ExpectedCoordinatorStatePath = $statePath

        $global:CoordinatorPrShouldFail = $true
        Push-Location $orchestratorRoot
        try {
            $prFailureOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:new OPSXJ-3690 -NonInteractive }
        }
        finally {
            Pop-Location
        }
        Assert-Contains -Value $prFailureOutput -Expected "OPSXJ_GITHUB_TRANSIENT"
        if (-not (Test-Path -LiteralPath $statePath)) {
            throw "A coordinator PR failure must retain orchestration-state.json for retry."
        }
        $stateAfterPrFailure = Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json
        Assert-Equal -Actual $global:CreatedPullRequests.Count -Expected 0 -Message "A failed coordinator PR attempt must not record a PR"
        Assert-Equal -Actual $global:IssueStates["OPSXJ-3690"] -Expected "Por hacer" -Message "A failed coordinator PR attempt must not transition Jira"
        $global:CoordinatorPrShouldFail = $false

        Push-Location $orchestratorRoot
        try {
            & $scriptPath orchestrate:new OPSXJ-3690 -NonInteractive | Out-Null
        }
        finally {
            Pop-Location
        }

        if (-not (Test-Path -LiteralPath $statePath)) {
            throw "orchestration-state.json was not created."
        }
        $state = Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json
        Assert-Equal -Actual $state.flowRunId -Expected $stateAfterPrFailure.flowRunId -Message "A retry must reuse the persisted orchestration state"
        Assert-Equal -Actual $state.schemaVersion -Expected "1.1" -Message "Unexpected state schema"
        Assert-Equal -Actual @($state.dependencyResolution.entries).Count -Expected 3 -Message "Dependency resolution did not persist every topology dependency"
        Assert-Equal -Actual (@($state.dependencyResolution.entries | Where-Object { $_.repo -eq "MiApp.DTOs" })[0].sha) -Expected ("a" * 40) -Message "Dependency SHA was not persisted"
        Assert-Equal -Actual $global:CoordinatorPrObservedPersistedState -Expected $true -Message "Coordinator PR was not ordered after immutable state persistence"
        Assert-Equal -Actual $global:CoordinatorPrOrderingFailure -Expected "" -Message "Coordinator PR ordering assertion failed"
        $syncAfterCreate = Get-Content -LiteralPath $syncPath -Raw
        Assert-Contains -Value $syncAfterCreate -Expected "## Dependency Resolution"
        Assert-Contains -Value $syncAfterCreate -Expected "| MiApp.DTOs | development_dependency | merged_base |"
        Assert-Equal -Actual (Get-StateRepo -State $state -Name "MiApp.Services").dependsOn[0] -Expected "MiApp.DTOs" -Message "Services dependency was not projected from template"
        Assert-Equal -Actual (Get-StateRepo -State $state -Name "DocuArchi.Api").dependsOn[0] -Expected "MiApp.Services" -Message "API dependency was not projected from template"
        Assert-Equal -Actual (Get-StateRepo -State $state -Name "DocuArchiCore").dependsOn[0] -Expected "DocuArchi.Api" -Message "Core dependency was not projected from template"
        $workingTreeAfterCreate = (& git -C $orchestratorRoot status --short | Out-String).Trim()
        Assert-Equal -Actual $workingTreeAfterCreate -Expected "" -Message "orchestrate:new left state artifacts uncommitted"

        $stateBeforeRetry = Get-Content -LiteralPath $statePath -Raw
        $syncBeforeRetry = Get-Content -LiteralPath $syncPath -Raw
        Push-Location $orchestratorRoot
        try {
            & $scriptPath orchestrate:new OPSXJ-3690 -NonInteractive | Out-Null
        }
        finally {
            Pop-Location
        }
        Assert-Equal -Actual $global:CreatedPullRequests.Count -Expected 1 -Message "orchestrate:new created a duplicate PR"
        Assert-Equal -Actual (Get-Content -LiteralPath $statePath -Raw) -Expected $stateBeforeRetry -Message "orchestrate:new rewrote the persisted state on retry"
        Assert-Equal -Actual (Get-Content -LiteralPath $syncPath -Raw) -Expected $syncBeforeRetry -Message "sync.md changed on an idempotent retry"

        $legacyState = Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json
        $legacyState.schemaVersion = "1.0"
        $legacyState.PSObject.Properties.Remove("dependencyResolution")
        $legacyStateRaw = $legacyState | ConvertTo-Json -Depth 20
        Set-Content -LiteralPath $statePath -Value $legacyStateRaw -NoNewline
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", (Join-Path "openspec/changes/$changeName" "orchestration-state.json"))
        Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-3690 legacy state fixture")
        Push-Location $orchestratorRoot
        try {
            & $scriptPath orchestrate:new OPSXJ-3690 -NonInteractive | Out-Null
        }
        finally {
            Pop-Location
        }
        Assert-Equal -Actual (Get-Content -LiteralPath $statePath -Raw) -Expected $legacyStateRaw -Message "A legacy state must be migrated only in memory"
        Assert-Equal -Actual $global:CreatedPullRequests.Count -Expected 1 -Message "A legacy-state retry must reuse the coordinator PR"

        $global:IssueDescription = @'
## Implementación por repositorio

| Repositorio | Responsabilidad |
|---|---|
| `MiApp.DTOs` | contrato |
| `MiApp.Services` | caso de uso |
| `DocuArchi.Api` | endpoint |
| `DocuArchiCore` | coordinador |

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: dto-service-api-core

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | build PASS |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs | DTOs merged |
| 3 | DocuArchi.Api | implementation | repo_build | none | Services merged |
| 4 | DocuArchiCore | final_integration | full_reconstruct | none | API merged |
'@
        $conflictChangeName = "opsxj-3691-persisted-orchestration-state"
        $conflictStatePath = Join-Path $orchestratorRoot "openspec/changes/$conflictChangeName/orchestration-state.json"
        Push-Location $orchestratorRoot
        try {
            try {
                $conflictOutput = (& $scriptPath orchestrate:new OPSXJ-3691 -NonInteractive 2>&1 | Out-String)
                throw "Conflicting PR Plan and topology template should block orchestrate:new."
            }
            catch {
                $conflictOutput = $conflictOutput + ($_ | Out-String)
            }
        }
        finally {
            Pop-Location
        }
        Assert-Contains -Value $conflictOutput -Expected "OPSXJ_TOPOLOGY_PLAN_CONFLICT"
        if (Test-Path -LiteralPath $conflictStatePath) {
            throw "A conflicting plan must not create orchestration-state.json."
        }
        Assert-Equal -Actual $global:CreatedPullRequests.Count -Expected 1 -Message "A conflicting plan must not create a coordinator PR"
        $conflictWorkingTree = (& git -C $orchestratorRoot status --short | Out-String).Trim()
        Assert-Equal -Actual $conflictWorkingTree -Expected "" -Message "A conflicting plan left local changes"

        $global:IssueDescription = New-TopologyIssueDescription -DependencyResolution @'
## Dependency Resolution

| Repo | Selection | PR | SHA |
|---|---|---|---|
| MiApp.DTOs | declared_pr | 41 | aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa |
| MiApp.DTOs | declared_pr | 42 | bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb |
'@
        Assert-ResolutionBlocked -RepoRoot $orchestratorRoot -ScriptPath $scriptPath -IssueKey "OPSXJ-3692" -ExpectedCode "OPSXJ_DEPENDENCY_AMBIGUOUS_PR"
        Commit-TestChanges -RepoRoot $orchestratorRoot -Message "OPSXJ-3692 blocked resolution fixtures"

        $global:IssueDescription = New-TopologyIssueDescription -DependencyResolution @'
## Dependency Resolution

| Repo | Selection | PR | SHA |
|---|---|---|---|
| Unknown.Backend | merged_base | n/a | |
'@
        Assert-ResolutionBlocked -RepoRoot $orchestratorRoot -ScriptPath $scriptPath -IssueKey "OPSXJ-3696" -ExpectedCode "OPSXJ_DEPENDENCY_REPO_INVALID"
        Commit-TestChanges -RepoRoot $orchestratorRoot -Message "OPSXJ-3696 blocked resolution fixtures"

        $catalogPath = Join-Path $orchestratorRoot "openspec/context/repo-catalog.json"
        $catalogBeforeRemoteFailure = Get-Content -LiteralPath $catalogPath -Raw
        $catalog = $catalogBeforeRemoteFailure | ConvertFrom-Json
        (@($catalog.repos | Where-Object { $_.canonicalName -eq "MiApp.DTOs" })[0]).remoteUrl = "https://gitlab.example.invalid/MiApp.DTOs.git"
        $catalog | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $catalogPath -NoNewline
        Commit-TestChanges -RepoRoot $orchestratorRoot -Message "OPSXJ catalog invalid remote fixture"
        $global:IssueDescription = New-TopologyIssueDescription
        Assert-ResolutionBlocked -RepoRoot $orchestratorRoot -ScriptPath $scriptPath -IssueKey "OPSXJ-3693" -ExpectedCode "OPSXJ_DEPENDENCY_REMOTE_INVALID"
        Set-Content -LiteralPath $catalogPath -Value $catalogBeforeRemoteFailure -NoNewline
        Commit-TestChanges -RepoRoot $orchestratorRoot -Message "OPSXJ-3693 blocked resolution fixtures"

        $global:DependencyResolutionApiMode = "missing_sha"
        Assert-ResolutionBlocked -RepoRoot $orchestratorRoot -ScriptPath $scriptPath -IssueKey "OPSXJ-3694" -ExpectedCode "OPSXJ_DEPENDENCY_SHA_INVALID"
        Commit-TestChanges -RepoRoot $orchestratorRoot -Message "OPSXJ-3694 blocked resolution fixtures"

        $global:DependencyResolutionApiMode = "permission_denied"
        Assert-ResolutionBlocked -RepoRoot $orchestratorRoot -ScriptPath $scriptPath -IssueKey "OPSXJ-3695" -ExpectedCode "OPSXJ_DEPENDENCY_READ_FAILED"
        $global:DependencyResolutionApiMode = "valid"
        Commit-TestChanges -RepoRoot $orchestratorRoot -Message "OPSXJ-3695 blocked resolution fixtures"

        $dirtyCoordinatorStatePath = Join-Path $orchestratorRoot "openspec/changes/opsxj-3697-persisted-orchestration-state/orchestration-state.json"
        Add-Content -LiteralPath (Join-Path $orchestratorRoot "README.md") -Value "`ndirty coordinator fixture"
        Push-Location $orchestratorRoot
        try {
            try {
                $dirtyCoordinatorOutput = (& $scriptPath orchestrate:new OPSXJ-3697 -NonInteractive 2>&1 | Out-String)
                if ($LASTEXITCODE -eq 0) {
                    throw "A dirty coordinator must block orchestrate:new."
                }
            }
            catch {
                $dirtyCoordinatorOutput = $dirtyCoordinatorOutput + ($_ | Out-String)
            }
        }
        finally {
            Pop-Location
        }
        Assert-Contains -Value $dirtyCoordinatorOutput -Expected "Working tree must be clean"
        if (Test-Path -LiteralPath $dirtyCoordinatorStatePath) {
            throw "A dirty coordinator must not create orchestration state."
        }
        Assert-Equal -Actual $global:CreatedPullRequests.Count -Expected 1 -Message "A dirty coordinator must not create a PR"
        Set-Content -LiteralPath (Join-Path $orchestratorRoot "README.md") -Value "orchestrator repo" -NoNewline
        Commit-TestChanges -RepoRoot $orchestratorRoot -Message "Restore coordinator fixture"

        Set-Content -LiteralPath $statePath -Value "{" -NoNewline
        $syncBeforeCorruptRun = Get-Content -LiteralPath $syncPath -Raw
        Push-Location $orchestratorRoot
        try {
            try {
                $corruptOutput = (& $scriptPath orchestrate:new OPSXJ-3690 -NonInteractive 2>&1 | Out-String)
                if ($LASTEXITCODE -eq 0) {
                    throw "Corrupt state should block orchestrate:new."
                }
            }
            catch {
                $corruptOutput = $corruptOutput + ($_ | Out-String)
            }
        }
        finally {
            Pop-Location
        }
        Assert-Contains -Value $corruptOutput -Expected "OPSXJ_STATE_INVALID"
        Assert-Equal -Actual (Get-Content -LiteralPath $syncPath -Raw) -Expected $syncBeforeCorruptRun -Message "sync.md changed after corrupt state was detected"
    }
    finally {
        Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
        $env:PATH = $previousPath
        foreach ($name in @("OPSXJ_IMPACT_REPOS", "OPSXJ_TEST_SKIP_GIT_PUSH", "OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE", "JIRA_BASE_URL", "JIRA_EMAIL", "JIRA_API_TOKEN", "GITHUB_TOKEN")) {
            Remove-Item ("Env:$name") -ErrorAction SilentlyContinue
        }
    }

    Write-Output "PASS: persisted orchestration state is valid, projected and idempotent."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

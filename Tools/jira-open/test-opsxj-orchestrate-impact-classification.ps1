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

function Assert-NoCoordinatorMutation {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$ExpectedHead
    )

    $head = (git -C $RepoRoot rev-parse HEAD | Out-String).Trim()
    $branch = (git -C $RepoRoot branch --show-current | Out-String).Trim()
    $changeBranch = (git -C $RepoRoot branch --list $ChangeName | Out-String).Trim()
    if ($head -ne $ExpectedHead -or $branch -ne "main" -or -not [string]::IsNullOrWhiteSpace($changeBranch)) {
        throw "The blocked flow created or switched a coordinator branch/commit. head='$head'; branch='$branch'; changeBranch='$changeBranch'."
    }
}

function New-CompleteExecutionPlanText {
    param([string[]]$ImplementationRepos)

    $lines = New-Object System.Collections.Generic.List[string]
    $planRows = New-Object System.Collections.Generic.List[string]
    [void]$planRows.Add("| 1 | DocuArchiCore | final_integration | full_reconstruct | none | full reconstruct passes |")
    $order = 2
    foreach ($repo in @($ImplementationRepos | Where-Object { $_ -ne "DocuArchiCore" })) {
        [void]$planRows.Add(("| {0} | {1} | implementation | repo_build | none | repository tests pass |" -f $order, $repo))
        $order++
    }

    foreach ($line in @(
            "## Implementación por repositorio",
            "",
            "| Repositorio | Responsabilidad |",
            "|---|---|")) {
        [void]$lines.Add($line)
    }
    foreach ($repo in $ImplementationRepos) {
        [void]$lines.Add("| ``$repo`` | implementación funcional |")
    }
    foreach ($line in @(
            "",
            "## PR Composition Strategy",
            "",
            "Strategy: multi_repo_independent",
            "",
            "Topology template: none",
            "",
            "Final integration PR: DocuArchiCore coordinator PR",
            "",
            "Full reconstruct policy: final_pr_only",
            "",
            "PR Plan:",
            "",
            "| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |",
            "|---|---|---|---|---|---|")) {
        [void]$lines.Add($line)
    }
    foreach ($row in $planRows) {
        [void]$lines.Add($row)
    }

    return ($lines -join "`n")
}

function New-AdfTableRow {
    param([string[]]$Cells)

    return @{
        type = "tableRow"
        content = @($Cells | ForEach-Object {
                @{
                    type = "tableCell"
                    content = @(@{
                            type = "paragraph"
                            content = @(@{ type = "text"; text = [string]$_ })
                        })
                }
            })
    }
}

function New-AdfHeading {
    param([string]$Text)
    return @{ type = "heading"; attrs = @{ level = 2 }; content = @(@{ type = "text"; text = $Text }) }
}

function New-AdfParagraph {
    param([string]$Text)
    return @{ type = "paragraph"; content = @(@{ type = "text"; text = $Text }) }
}

function New-CompleteExecutionPlanAdf {
    return @{
        type = "doc"
        content = @(
            (New-AdfHeading -Text "Implementación por repositorio"),
            @{
                type = "table"
                content = @(
                    (New-AdfTableRow -Cells @("Repositorio", "Responsabilidad")),
                    (New-AdfTableRow -Cells @("MiApp.Services", "caso de uso")),
                    (New-AdfTableRow -Cells @("DocuArchiCore", "coordinador"))
                )
            },
            (New-AdfHeading -Text "PR Composition Strategy"),
            (New-AdfParagraph -Text "Strategy: multi_repo_independent"),
            (New-AdfParagraph -Text "Topology template: none"),
            (New-AdfParagraph -Text "Final integration PR: DocuArchiCore coordinator PR"),
            (New-AdfParagraph -Text "Full reconstruct policy: final_pr_only"),
            (New-AdfParagraph -Text "PR Plan:"),
            @{
                type = "table"
                content = @(
                    (New-AdfTableRow -Cells @("Order", "Repo", "PR Type", "Validation Mode", "Depends On", "Merge Gate")),
                    (New-AdfTableRow -Cells @("1", "MiApp.Services", "implementation", "repo_build", "none", "build PASS")),
                    (New-AdfTableRow -Cells @("2", "DocuArchiCore", "final_integration", "full_reconstruct", "none", "services merged"))
                )
            }
        )
    }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-orchestrate-impact-" + [System.Guid]::NewGuid().ToString("N"))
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
    $initialCoordinatorHead = (git -C $orchestratorRoot rev-parse HEAD | Out-String).Trim()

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
    $env:OPSXJ_TEST_SKIP_GIT_PUSH = "1"
    $env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE = "0"
    $env:JIRA_BASE_URL = "https://example.atlassian.net"
    $env:JIRA_EMAIL = "bot@example.com"
    $env:JIRA_API_TOKEN = "token"
    $env:GITHUB_TOKEN = "test-token"

    $global:IssueStates = @{}
    $global:IssueDescription = "Impacts MiApp.Services only for orchestrated traceability."
    $global:CreatedPullRequests = @{}
    $global:JiraTransitionCount = 0
    $global:JiraCommentCount = 0
    $global:GitHubPushAllowed = $true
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
            $description = if ($global:IssueDescription -is [string]) {
                @{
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
            }
            else {
                $global:IssueDescription
            }
            return @{
                fields = @{
                    summary = "Impact classification validation"
                    description = $description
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
            $global:JiraTransitionCount++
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
            $global:JiraCommentCount++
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

        if ($Method -ieq "Get" -and $Uri -like "https://api.github.com/repos/*") {
            return @{ permissions = @{ push = $global:GitHubPushAllowed } }
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    try {
        $scriptPath = Join-Path $toolDir "opsxj.ps1"
        Push-Location $orchestratorRoot
        try {
            $blockedOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:new OPSXJ-2001 -NonInteractive }
            Assert-Contains -Value $blockedOutput -Expected "OPSXJ_EXECUTION_PLAN_REQUIRED"
            $blockedChangePath = Join-Path $orchestratorRoot "openspec/changes/opsxj-2001-impact-classification-validation"
            if (Test-Path -LiteralPath $blockedChangePath) {
                throw "An incomplete execution plan must not create OpenSpec artifacts."
            }
            Assert-NoCoordinatorMutation -RepoRoot $orchestratorRoot -ChangeName "opsxj-2001-impact-classification-validation" -ExpectedHead $initialCoordinatorHead
            if ($global:CreatedPullRequests.Count -ne 0 -or $global:IssueStates["OPSXJ-2001"] -ne "Por hacer" -or $global:JiraTransitionCount -ne 0 -or $global:JiraCommentCount -ne 0) {
                throw "An incomplete execution plan must not create a PR or mutate Jira."
            }

            $global:IssueDescription = New-CompleteExecutionPlanText -ImplementationRepos @("DocuArchiCore")
            $env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE = "1"
            $guardOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:new OPSXJ-2003 -NonInteractive }
            Assert-Contains -Value $guardOutput -Expected "workspace guard failed for opsxj:orchestrate:new"
            $guardChangePath = Join-Path $orchestratorRoot "openspec/changes/opsxj-2003-impact-classification-validation"
            if ((Test-Path -LiteralPath $guardChangePath) -or $global:CreatedPullRequests.Count -ne 0 -or $global:IssueStates["OPSXJ-2003"] -ne "Por hacer" -or $global:JiraTransitionCount -ne 0 -or $global:JiraCommentCount -ne 0) {
                throw "A failed strict workspace guard must stop before artifacts, PRs or Jira mutations."
            }
            Assert-NoCoordinatorMutation -RepoRoot $orchestratorRoot -ChangeName "opsxj-2003-impact-classification-validation" -ExpectedHead $initialCoordinatorHead
            $env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE = "0"

            Remove-Item Env:OPSXJ_TEST_SKIP_GIT_PUSH -ErrorAction SilentlyContinue
            $global:GitHubPushAllowed = $false
            $accessOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:new OPSXJ-2004 -NonInteractive }
            Assert-Contains -Value $accessOutput -Expected "OPSXJ_GITHUB_WRITE_ACCESS_DENIED"
            $accessChangePath = Join-Path $orchestratorRoot "openspec/changes/opsxj-2004-impact-classification-validation"
            if ((Test-Path -LiteralPath $accessChangePath) -or $global:CreatedPullRequests.Count -ne 0 -or $global:IssueStates["OPSXJ-2004"] -ne "Por hacer" -or $global:JiraTransitionCount -ne 0 -or $global:JiraCommentCount -ne 0) {
                throw "Unverified GitHub write access must stop before artifacts, PRs or Jira mutations."
            }
            Assert-NoCoordinatorMutation -RepoRoot $orchestratorRoot -ChangeName "opsxj-2004-impact-classification-validation" -ExpectedHead $initialCoordinatorHead
            $global:GitHubPushAllowed = $true
            $env:OPSXJ_TEST_SKIP_GIT_PUSH = "1"

            $global:IssueDescription = New-CompleteExecutionPlanText -ImplementationRepos @("DocuArchiCore", "MiApp.Services")
            $outputWithImplementation = (& $scriptPath orchestrate:new OPSXJ-2002 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $outputWithImplementation -Expected "Orchestrated repos: DocuArchiCore, MiApp.Services"
            Assert-Contains -Value $outputWithImplementation -Expected "Satellite repo deferred [MiApp.Services]: implementation_required"

            $changeNameWithImplementation = "opsxj-2002-impact-classification-validation"
            $syncPathWithImplementation = Join-Path $orchestratorRoot "openspec/changes/$changeNameWithImplementation/sync.md"
            $syncTextWithImplementation = Get-Content -Path $syncPathWithImplementation -Raw
            Assert-Contains -Value $syncTextWithImplementation -Expected '| MiApp.Services | yes | implementation_required |'
            Assert-Contains -Value $syncTextWithImplementation -Expected '| DocuArchi.Api | no | no_code_change |'

            $prompt10Path = Join-Path $PSScriptRoot "../../Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/10-implementacion-preview-workflow.md"
            $prompt10Text = if (Test-Path -LiteralPath $prompt10Path) {
                Get-Content -LiteralPath $prompt10Path -Raw
            }
            else {
                @'
## Prompt 10 — Implementación preview workflow

## Implementación por repositorio

| Repositorio | Responsabilidad |
|---|---|
| `DocuArchiCore` | coordinador |
| `MiApp.DTOs` | contratos |
| `MiApp.Models` | modelos |
| `MiApp.Services` | caso de uso |
| `MiApp.Repository` | persistencia |
'@
            }
            $global:IssueDescription = $prompt10Text

            $prompt10BlockedOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:new OPSXJ-2010 -NonInteractive }
            Assert-Contains -Value $prompt10BlockedOutput -Expected "OPSXJ_EXECUTION_PLAN_INVALID"
            $prompt10BlockedChangePath = Join-Path $orchestratorRoot "openspec/changes/opsxj-2010-impact-classification-validation"
            if (Test-Path -LiteralPath $prompt10BlockedChangePath) {
                throw "Prompt 10 without PR Composition Strategy must not create artifacts."
            }

            $global:IssueDescription = ($prompt10Text + "`n`n" + (New-CompleteExecutionPlanText -ImplementationRepos @("DocuArchiCore", "MiApp.DTOs", "MiApp.Models", "MiApp.Services", "MiApp.Repository")))
            $prompt10Output = (& $scriptPath orchestrate:new OPSXJ-2011 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $prompt10Output -Expected "Orchestrated repos: DocuArchiCore, MiApp.DTOs, MiApp.Models, MiApp.Services, MiApp.Repository"

            $prompt10ChangeName = "opsxj-2011-impact-classification-validation"
            $prompt10SyncPath = Join-Path $orchestratorRoot "openspec/changes/$prompt10ChangeName/sync.md"
            $prompt10Sync = Get-Content -LiteralPath $prompt10SyncPath -Raw
            foreach ($repo in @("DocuArchiCore", "MiApp.DTOs", "MiApp.Models", "MiApp.Services", "MiApp.Repository")) {
                Assert-Contains -Value $prompt10Sync -Expected ("| {0} | yes | implementation_required |" -f $repo)
            }
            Assert-Contains -Value $prompt10Sync -Expected "| DocuArchi.Api | no | no_code_change |"

            $global:IssueDescription = New-CompleteExecutionPlanAdf
            $adfOutput = (& $scriptPath orchestrate:new OPSXJ-2012 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $adfOutput -Expected "Orchestrated repos: MiApp.Services, DocuArchiCore"
            $adfSync = Get-Content -LiteralPath (Join-Path $orchestratorRoot "openspec/changes/opsxj-2012-impact-classification-validation/sync.md") -Raw
            Assert-Contains -Value $adfSync -Expected "| MiApp.Services | yes | implementation_required |"
        }
        finally {
            Pop-Location
        }
    }
    finally {
        Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
        $env:PATH = $previousPath
        Remove-Item Env:OPSXJ_IMPACT_REPOS -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TRACEABILITY_REPOS -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_IMPLEMENTATION_REPOS -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_SKIP_GIT_PUSH -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_BASE_URL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_EMAIL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_API_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue
    }

    Write-Output "PASS: opsxj:orchestrate:new blocks incomplete plans and materializes only declared repositories."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

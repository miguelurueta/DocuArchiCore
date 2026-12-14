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
        $exitCode = $LASTEXITCODE
        $ErrorActionPreference = $previousEap
        if ($exitCode -ne 0) {
            $text = ($output | ForEach-Object { "$_" }) -join "`n"
            throw "git $($CliArgs -join ' ') failed. $text"
        }
        return (($output | ForEach-Object { "$_" }) -join "`n").Trim()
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
        [string]$ChangeName
    )

    $designPath = Join-Path $RepoRoot ("openspec/changes/{0}/design.md" -f $ChangeName)
    $designText = Get-Content -Path $designPath -Raw
    # Esta fixture cubre revisiones historicas LEG/ERR; la politica documental tiene pruebas locales dedicadas.
    $designText = $designText.Replace('<!-- documentation-local-policy: v1 -->', '')
    $designText = $designText.Replace('<!-- documentation-radiography-policy: v1 -->', '')
    $replacement = @"
## PR Composition Strategy

Strategy: docs_only

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: not_required

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | documentation | docs_only | none | architecture review |
"@
    $designText = [regex]::Replace($designText, '(?s)## PR Composition Strategy.*$', $replacement)
    Set-Content -Path $designPath -Value $designText -NoNewline
}

function Write-ArchitectureReview {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$CommitSha,
        [string]$Status = "passed",
        [bool]$RequiredE2E = $false,
        [object]$E2EEvidence = $null
    )

    $reviewPath = Join-Path $RepoRoot ("openspec/changes/{0}/architecture-review.json" -f $ChangeName)
    $payload = [ordered]@{
        schemaVersion = "1.0.0"
        changeName = $ChangeName
        issueKey = $IssueKey
        skill = "backend-architecture-review"
        skillSource = "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md"
        reviewedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
        reviewedBy = "opsxj-test"
        commitSha = $CommitSha
        status = $Status
        findings = @()
        apiErrorReview = @{ scope = 'not_applicable'; reason = 'Documentation-only publication fixture; no API changes.' }
        requiredE2E = $RequiredE2E
        e2eEvidence = $E2EEvidence
    }

    $payload | ConvertTo-Json -Depth 8 | Set-Content -Path $reviewPath -NoNewline
}

function Commit-ArchitectureReview {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$Message
    )

    Run-Git -RepoRoot $RepoRoot -CliArgs @("add", "openspec/changes/$ChangeName/architecture-review.json") | Out-Null
    Run-Git -RepoRoot $RepoRoot -CliArgs @("commit", "-m", $Message) | Out-Null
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

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-architecture-gate-" + [System.Guid]::NewGuid().ToString("N"))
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
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'code-readability-review.ps1') -Destination $toolDir
    New-Item -ItemType Directory -Path (Join-Path $toolDir 'code-readability') -Force | Out-Null
    foreach ($source in @('Program.cs', 'CodeReadability.csproj', '.gitignore')) {
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot "code-readability/$source") -Destination (Join-Path $toolDir 'code-readability')
    }
    Set-Content -Path (Join-Path $fakeBin "openspec.cmd") -Value "@echo off`r`nexit /b 0" -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "README.md") -Value "orchestrator repo" -NoNewline
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/context/OPSXJ_BACKEND_RULES.md") -Value "# backend rules" -NoNewline

    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("init") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.email", "opsxj-test@example.com") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.name", "opsxj-test") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", ".") | Out-Null
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "init") | Out-Null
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
    $env:OPSXJ_TEST_FAKE_PR_URL = "https://github.com/example/DocuArchiCore/pull/710"
    $env:OPSXJ_IMPACT_REPOS = "DocuArchiCore"
    Remove-Item Env:OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE -ErrorAction SilentlyContinue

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
                    summary = "Architecture review gate"
                    description = @{
                        type = "doc"
                        content = @(
                            @{
                                type = "paragraph"
                                content = @(
                                    @{ type = "text"; text = "Validate architecture review before publish." }
                                )
                            }
                        )
                    }
                    status = @{ name = $global:IssueStates[$issueKey] }
                }
            }
        }

        if ($Method -ieq "Get" -and $Uri -like "*/rest/api/3/issue/*/transitions") {
            return @{ transitions = @( @{ id = "11"; to = @{ name = "En curso" } }, @{ id = "21"; to = @{ name = "En Revision" } } ) }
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
            return @()
        }

        if ($Method -ieq "Post" -and $Uri -like "https://api.github.com/repos/*/pulls") {
            return @{ html_url = "https://github.com/example/repo/pull/900" }
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    try {
        $scriptPath = Join-Path $toolDir "opsxj.ps1"
        Push-Location $orchestratorRoot
        try {
            $newRun = (& $scriptPath orchestrate:new OPSXJ-7100 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $newRun -Expected "Created/updated OpenSpec change"

            $changeName = "opsxj-7100-architecture-review-gate"
            Complete-TasksForChange -RepoRoot $orchestratorRoot -ChangeName $changeName
            Set-PrCompositionStrategy -RepoRoot $orchestratorRoot -ChangeName $changeName
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", "openspec/changes/$changeName/tasks.md", "openspec/changes/$changeName/design.md") | Out-Null
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-7100 prepare publish fixtures") | Out-Null

            $missingOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive }
            Assert-Contains -Value $missingOutput -Expected "Policy enforced: backend architecture review is required before opsxj:orchestrate:publish."
            Assert-Contains -Value $missingOutput -Expected "architecture-review.json is missing"

            $head = Run-Git -RepoRoot $orchestratorRoot -CliArgs @("rev-parse", "HEAD")
            Write-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -IssueKey "OPSXJ-7100" -CommitSha $head -Status "failed"
            Commit-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -Message "OPSXJ-7100 failed architecture review fixture"
            $failedOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive }
            Assert-Contains -Value $failedOutput -Expected "status must be passed"

            Write-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -IssueKey "OPSXJ-7100" -CommitSha "0000000000000000000000000000000000000000" -Status "passed"
            Commit-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -Message "OPSXJ-7100 stale architecture review fixture"
            $staleOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive }
            Assert-Contains -Value $staleOutput -Expected "commitSha does not match current HEAD, review evidence, or coordinator metadata-only commits"

            $head = Run-Git -RepoRoot $orchestratorRoot -CliArgs @("rev-parse", "HEAD")
            Write-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -IssueKey "OPSXJ-7100" -CommitSha $head -Status "passed" -RequiredE2E $true
            Commit-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -Message "OPSXJ-7100 missing e2e architecture review fixture"
            $e2eOutput = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive }
            Assert-Contains -Value $e2eOutput -Expected "requiredE2E is true but e2eEvidence is empty"

            $head = Run-Git -RepoRoot $orchestratorRoot -CliArgs @("rev-parse", "HEAD")
            Write-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -IssueKey "OPSXJ-7100" -CommitSha $head -Status "passed"
            Commit-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -Message "OPSXJ-7100 valid architecture review fixture"
            $validOutput = (& $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $validOutput -Expected "Codex agent hint [orchestrate:publish] OPSXJ-7100"

            # A publish pass persists only coordinator metadata. It must not
            # invalidate the prior architecture review before the next
            # controlled publish/merge cycle.
            $syncPath = Join-Path $orchestratorRoot ("openspec/changes/{0}/sync.md" -f $changeName)
            Add-Content -Path $syncPath -Value "`n<!-- coordinator metadata-only fixture -->"
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", "openspec/changes/$changeName/sync.md") | Out-Null
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "OPSXJ-7100 reconcile resumable publish state fixture") | Out-Null
            $metadataOnlyOutput = (& $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $metadataOnlyOutput -Expected "Codex agent hint [orchestrate:publish] OPSXJ-7100"

            $reviewedCommit = $head
            $squashTree = Run-Git -RepoRoot $orchestratorRoot -CliArgs @("rev-parse", "HEAD^{tree}")
            $squashParent = Run-Git -RepoRoot $orchestratorRoot -CliArgs @("rev-parse", "$reviewedCommit^")
            $squashCommit = Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit-tree", $squashTree, "-p", $squashParent, "-m", "OPSXJ-7100 squash architecture review fixture")
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @("update-ref", "refs/heads/main", $squashCommit) | Out-Null
            $squashOutput = (& $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $squashOutput -Expected "Codex agent hint [orchestrate:publish] OPSXJ-7100"

            # Ejercitar el control real con codigo nuevo, ausencia, vigencia y aceptacion semantica.
            $sourcePath = Join-Path $orchestratorRoot 'Servicio.cs'
            $utf8 = New-Object Text.UTF8Encoding($false)
            [IO.File]::WriteAllText($sourcePath, @'
class Servicio
{
    /// <summary>Consulta la cantidad de documentos de la bandeja.</summary>
    /// <returns>Total de documentos en la bandeja.</returns>
    public int ConsultarCantidadDocumentos() => 1;
}
'@, $utf8)
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @('add', 'Servicio.cs') | Out-Null
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @('commit', '-m', 'codigo productivo para gate') | Out-Null
            $head = Run-Git -RepoRoot $orchestratorRoot -CliArgs @('rev-parse', 'HEAD')
            Write-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -IssueKey 'OPSXJ-7100' -CommitSha $head
            Commit-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -Message 'revision sin evidencia de legibilidad'
            $missingSemantic = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive }
            Assert-Contains -Value $missingSemantic -Expected 'SEMANTIC_REVIEW'

            $requestPath = Join-Path $tempRoot 'legibilidad-request.json'
            @{ repositories = @(@{ name = 'DocuArchiCore'; root = $orchestratorRoot; baseRef = 'main' }) } | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $requestPath
            $inventoryOutput = & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $toolDir 'code-readability-review.ps1') -RequestPath $requestPath
            if ($LASTEXITCODE -ne 0) { throw "Inventario fallo: $inventoryOutput" }
            $inventory = ($inventoryOutput -join "`n") | ConvertFrom-Json
            if (@($inventory.members).Count -ne 1) { throw 'El gate no inspecciona el metodo agregado.' }
            $reviewPath = Join-Path $orchestratorRoot "openspec/changes/$changeName/architecture-review.json"
            $payload = Get-Content -LiteralPath $reviewPath -Raw | ConvertFrom-Json
            $semantic = @{ reviewedBy = 'Revisor prueba'; reviewedAtUtc = [DateTime]::UtcNow.ToString('o'); members = @(@{
                id = $inventory.members[0].id; sourceHash = $inventory.members[0].sourceHash; status = 'passed'; explanation = 'La consulta y su resultado estan descritos en espanol y corresponden al codigo.'
            }) }
            $payload | Add-Member -NotePropertyName codeReadabilityReview -NotePropertyValue $semantic
            $payload.commitSha = Run-Git -RepoRoot $orchestratorRoot -CliArgs @('rev-parse', 'HEAD')
            $payload | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $reviewPath -NoNewline
            Commit-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -Message 'revision semantica vigente'
            $semanticPassed = (& $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $semanticPassed -Expected 'Codex agent hint [orchestrate:publish] OPSXJ-7100'

            [IO.File]::WriteAllText($sourcePath, ([IO.File]::ReadAllText($sourcePath).Replace('=> 1;', '=> 2;')), $utf8)
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @('add', 'Servicio.cs') | Out-Null
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @('commit', '-m', 'cambio despues de revision') | Out-Null
            $payload.commitSha = Run-Git -RepoRoot $orchestratorRoot -CliArgs @('rev-parse', 'HEAD')
            $payload | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $reviewPath -NoNewline
            Commit-ArchitectureReview -RepoRoot $orchestratorRoot -ChangeName $changeName -Message 'HEAD vigente con hash de metodo obsoleto'
            $staleSemantic = Invoke-ExpectedFailure { & $scriptPath orchestrate:publish OPSXJ-7100 -NonInteractive }
            Assert-Contains -Value $staleSemantic -Expected 'SEMANTIC_REVIEW'
        }
        finally {
            Pop-Location
        }
    }
    finally {
        Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
        $env:PATH = $previousPath
        Remove-Item Env:OPSXJ_TEST_SKIP_GIT_PUSH -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_BASE_URL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_EMAIL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_API_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_OPENSPEC_REVIEWED_BY -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_FAKE_PR_URL -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_IMPACT_REPOS -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE -ErrorAction SilentlyContinue
    }

    Write-Output "PASS: opsxj architecture review gate validates publish evidence."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

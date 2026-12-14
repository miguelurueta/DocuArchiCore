$ErrorActionPreference = "Stop"

function Assert-Contains {
    param(
        [string]$Value,
        [string]$Expected
    )
    if (-not $Value.Contains($Expected)) {
        throw "Expected value to contain '$Expected'."
    }
}

function Assert-NotContains {
    param(
        [string]$Value,
        [string]$Unexpected
    )
    if ($Value.Contains($Unexpected)) {
        throw "Expected value to not contain '$Unexpected'."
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
    }
    finally {
        Pop-Location
    }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-architecture-tasks-" + [System.Guid]::NewGuid().ToString("N"))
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
    Set-Content -Path (Join-Path $orchestratorRoot "openspec/context/OPSXJ_BACKEND_RULES.md") -Value "# backend rules" -NoNewline

    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("init")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("config", "user.name", "opsxj-test")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("add", ".")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("commit", "-m", "init")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("branch", "-M", "main")
    Run-Git -RepoRoot $orchestratorRoot -CliArgs @("remote", "add", "origin", "https://github.com/example/DocuArchiCore.git")

    $previousPath = $env:PATH
    $env:PATH = "$fakeBin;$previousPath"
    $env:JIRA_BASE_URL = "https://example.atlassian.net"
    $env:JIRA_EMAIL = "bot@example.com"
    $env:JIRA_API_TOKEN = "token"
    $env:GITHUB_TOKEN = "test-token"
    $env:OPSXJ_TEST_SKIP_GIT_PUSH = "1"
    $env:OPSXJ_TEST_FAKE_PR_URL = "https://github.com/example/DocuArchiCore/pull/700"
    $env:OPSXJ_IMPACT_REPOS = "DocuArchiCore"

    $global:IssueStates = @{}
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
                    summary = "Validacion OPSX code"
                    description = @{
                        type = "doc"
                        content = @(
                            @{
                                type = "paragraph"
                                content = @(
                                    @{ type = "text"; text = "Integrar backend architecture review al flujo OPSXJ." }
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

        if ($Uri -like "https://api.github.com/repos/*/pulls*") {
            return @()
        }

        throw "Unexpected Invoke-RestMethod call: $Method $Uri"
    }

    try {
        $scriptPath = Join-Path $toolDir "opsxj.ps1"
        Push-Location $orchestratorRoot
        try {
            $run = (& $scriptPath orchestrate:new OPSXJ-7000 -NonInteractive 2>&1 | Out-String)
            Assert-Contains -Value $run -Expected "Created/updated OpenSpec change"

            $changeName = "opsxj-7000-validacion-opsx-code"
            $changeRoot = Join-Path $orchestratorRoot "openspec/changes/$changeName"
            $tasks = Get-Content -Path (Join-Path $changeRoot "tasks.md") -Raw
            $proposal = Get-Content -Path (Join-Path $changeRoot "proposal.md") -Raw
            $design = Get-Content -Path (Join-Path $changeRoot "design.md") -Raw
            $spec = Get-Content -Path (Join-Path $changeRoot "specs/jira-opsxj-7000/spec.md") -Raw

            Assert-Contains -Value $tasks -Expected "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md"
            Assert-Contains -Value $proposal -Expected "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md"
            Assert-Contains -Value $design -Expected "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md"
            Assert-NotContains -Value $tasks -Unexpected "Registrar interfaces en Program.cs"
            Assert-Contains -Value $tasks -Expected "extension method del modulo"
            Assert-Contains -Value $tasks -Expected "DapperCrudEngine + QueryOptions"
            Assert-Contains -Value $tasks -Expected "Code, UserMessage, requestId, sanitizacion"
            Assert-Contains -Value $spec -Expected "Code/UserMessage/requestId error contract"
            Assert-Contains -Value $tasks -Expected "Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/"
            Assert-Contains -Value $tasks -Expected "Tools/e2e-agent/"
            Assert-Contains -Value $tasks -Expected "e2e:inventory"
            Assert-Contains -Value $tasks -Expected "El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local."
            Assert-Contains -Value $tasks -Expected "architecture-review.json"
            Assert-Contains -Value $tasks -Expected "apiErrorReview.scope"
            Assert-Contains -Value $tasks -Expected "ERR-01..08"
            Assert-Contains -Value $design -Expected "REGLA-DIAGNOSTICO-ERRORES-API.md"
            foreach ($artifact in @($proposal, $design, $tasks, $spec, (Get-Content (Join-Path $changeRoot 'sync.md') -Raw))) {
                Assert-Contains -Value $artifact -Expected 'REGLA-LEGIBILIDAD-METODOS.md'
            }
            Assert-Contains -Value $design -Expected 'code-readability-policy: v1'
            Assert-Contains -Value $tasks -Expected 'constructores incluidos primarios'
            Assert-Contains -Value $tasks -Expected 'codeReadabilityReview'
            Assert-Contains -Value $tasks -Expected 'opsxj:code-readability'
            Assert-Contains -Value $tasks -Expected 'repos hermanos'
            Assert-Contains -Value $design -Expected 'documentation-local-policy: v1'
            Assert-Contains -Value $tasks -Expected 'opsxj:docs-validate-local'
            Assert-Contains -Value $tasks -Expected 'Sin tareas nuevas en CI.'
            Assert-Contains -Value $design -Expected 'documentation-radiography-policy: v1'
            foreach ($required in @('04-Funciones-Resumen.md', 'qualityPolicy radiografia-v1', 'qualityReview.endpoints', 'qualityReview.visualReview', 'qualityReview.e2e', 'qualityReview.sql', 'callbacks MVC', 'SVG/PNG', 'entradas/salidas reales')) {
                Assert-Contains -Value $tasks -Expected $required
            }
            # Reejecutar no reemplaza refinamientos humanos ni duplica instrucciones.
            Add-Content -LiteralPath (Join-Path $changeRoot 'design.md') -Value "`nRefinamiento humano conservado."
            $beforeRerun = Get-Content -LiteralPath (Join-Path $changeRoot 'design.md') -Raw
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @('add', '.')
            Run-Git -RepoRoot $orchestratorRoot -CliArgs @('commit', '-m', 'refinamiento de prueba')
            & $scriptPath orchestrate:new OPSXJ-7000 -NonInteractive 2>&1 | Out-Null
            if ((Get-Content -LiteralPath (Join-Path $changeRoot 'design.md') -Raw) -ne $beforeRerun) { throw 'orchestrate:new sobrescribio el refinamiento.' }
        }
        finally {
            Pop-Location
        }
    }
    finally {
        Remove-Item Function:\Invoke-RestMethod -ErrorAction SilentlyContinue
        $env:PATH = $previousPath
        Remove-Item Env:JIRA_BASE_URL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_EMAIL -ErrorAction SilentlyContinue
        Remove-Item Env:JIRA_API_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_SKIP_GIT_PUSH -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_TEST_FAKE_PR_URL -ErrorAction SilentlyContinue
        Remove-Item Env:OPSXJ_IMPACT_REPOS -ErrorAction SilentlyContinue
    }

    Write-Output "PASS: opsxj:orchestrate:new generates backend architecture review aligned tasks."
}
finally {
    Remove-Item -Path $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

$ErrorActionPreference = "Stop"

$HygieneScript = Join-Path $PSScriptRoot "workspace-hygiene.ps1"

function Write-TestStatus {
    param([string]$Name, [string]$Status)
    Write-Host "[$Status] $Name"
}

function Assert-True {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) { throw $Message }
}

function Set-TextFile {
    param([string]$Path, [string]$Content)
    $dir = Split-Path -Parent $Path
    if (-not (Test-Path -LiteralPath $dir)) {
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
    }
    Set-Content -LiteralPath $Path -Value $Content -Encoding UTF8
}

function New-TestWorkspace {
    $root = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-hygiene-" + [guid]::NewGuid().ToString("N"))
    $workspace = Join-Path $root "Workspace"
    $repoRoot = Join-Path $workspace "DocuArchiCore"
    New-Item -ItemType Directory -Path $repoRoot -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $repoRoot "openspec\context") -Force | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $repoRoot "Tools\jira-open") -Force | Out-Null
    $catalog = @{
        schemaVersion = "1.0.0"
        catalogVersion = "test"
        workspace = @{
            name = "Test"
            coordinatorRepo = "DocuArchiCore"
        }
        repos = @(
            @{
                name = "DocuArchiCore"
                relativePath = "."
                remoteUrl = "https://github.com/example/DocuArchiCore.git"
                requiredForBackendBuild = $true
            },
            @{
                name = "DocuArchi.Api"
                relativePath = "../DocuArchi.Api"
                remoteUrl = "https://github.com/example/DocuArchi.Api.git"
                requiredForBackendBuild = $true
            },
            @{
                name = "MiApp.Services"
                relativePath = "../MiApp.Services"
                remoteUrl = "https://github.com/example/MiApp.Services.git"
                requiredForBackendBuild = $false
            }
        )
        allowedProjectReferences = @()
    }
    $policy = @{
        schemaVersion = "1.0"
        policyVersion = "test"
        allowedAuxiliaryPaths = @(".tmp/opsxj", ".opsxj/worktrees", "Tools/jira-open/.opsxj")
        managedWorktreeRoots = @(".opsxj/worktrees", ".tmp/opsxj")
        ambiguousNamePatterns = @("*.scrum*", "*.clean*", "*.local*")
        defaultSeverity = "warning"
    }
    Set-TextFile (Join-Path $repoRoot "openspec\context\repo-catalog.json") ($catalog | ConvertTo-Json -Depth 10)
    Set-TextFile (Join-Path $repoRoot "openspec\context\workspace-layout-policy.json") ($policy | ConvertTo-Json -Depth 10)
    Set-TextFile (Join-Path $repoRoot "Tools\jira-open\placeholder.txt") "placeholder"
    [pscustomobject]@{
        Root = $root
        WorkspaceRoot = $workspace
        RepoRoot = $repoRoot
    }
}

function Initialize-GitRepo {
    param([string]$Path, [string]$Origin)
    New-Item -ItemType Directory -Path $Path -Force | Out-Null
    & git -C $Path init | Out-Null
    & git -C $Path config user.email "workspace-hygiene@example.local" | Out-Null
    & git -C $Path config user.name "Workspace Hygiene Test" | Out-Null
    Set-TextFile (Join-Path $Path "README.md") "test"
    & git -C $Path add . | Out-Null
    & git -C $Path commit -m "init" | Out-Null
    if (-not [string]::IsNullOrWhiteSpace($Origin)) {
        & git -C $Path remote add origin $Origin | Out-Null
    }
}

function Invoke-Hygiene {
    param([string]$RepoRoot, [string]$WorkspaceRoot, [switch]$Json)
    $args = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $HygieneScript, "-RepoRoot", $RepoRoot, "-WorkspaceRoot", $WorkspaceRoot)
    if ($Json) { $args += @("-Output", "json") }
    $outputText = & powershell @args
    $exitCode = $LASTEXITCODE
    $json = $null
    if ($Json) {
        $json = ($outputText -join "`n") | ConvertFrom-Json
    }
    [pscustomobject]@{ ExitCode = $exitCode; Output = ($outputText -join "`n"); Json = $json }
}

function Test-HygieneCase {
    param([string]$Name, [scriptblock]$Body)
    try {
        & $Body
        Write-TestStatus $Name "PASS"
    }
    catch {
        Write-TestStatus $Name "FAIL"
        Write-Host $_.Exception.Message
        exit 1
    }
}

Test-HygieneCase "official repo and JSON report are valid" {
    $ws = New-TestWorkspace
    try {
        Initialize-GitRepo -Path $ws.RepoRoot -Origin "https://github.com/example/DocuArchiCore.git"
        Initialize-GitRepo -Path (Join-Path $ws.WorkspaceRoot "DocuArchi.Api") -Origin "https://github.com/example/DocuArchi.Api.git"
        $result = Invoke-Hygiene -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Json
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. $($result.Output)"
        Assert-True ($result.Output.Contains('"name":  "DocuArchiCore"') -or $result.Output.Contains('"name":"DocuArchiCore"')) "Expected DocuArchiCore in catalogued repos."
        Assert-True ($result.Output.Contains('"name":  "DocuArchi.Api"') -or $result.Output.Contains('"name":"DocuArchi.Api"')) "Expected DocuArchi.Api in catalogued repos."
        Assert-True ($result.Output.Contains('"name":  "MiApp.Services"') -or $result.Output.Contains('"name":"MiApp.Services"')) "Expected MiApp.Services in catalogued repos."
        Assert-True (Test-Path -LiteralPath (Join-Path $PSScriptRoot ".opsxj\reports\workspace-hygiene-report.json")) "Expected report."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-HygieneCase "missing and invalid catalog fail" {
    $ws = New-TestWorkspace
    try {
        Remove-Item -LiteralPath (Join-Path $ws.RepoRoot "openspec\context\repo-catalog.json") -Force
        $result = Invoke-Hygiene -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Json
        Assert-True ($result.ExitCode -ne 0) "Expected failure for missing catalog."
        Set-TextFile (Join-Path $ws.RepoRoot "openspec\context\repo-catalog.json") "{ invalid"
        $result = Invoke-Hygiene -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Json
        Assert-True ($result.ExitCode -ne 0) "Expected failure for invalid catalog."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-HygieneCase "missing and invalid policy fail" {
    $ws = New-TestWorkspace
    try {
        Remove-Item -LiteralPath (Join-Path $ws.RepoRoot "openspec\context\workspace-layout-policy.json") -Force
        $result = Invoke-Hygiene -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Json
        Assert-True ($result.ExitCode -ne 0) "Expected failure for missing policy."
        Set-TextFile (Join-Path $ws.RepoRoot "openspec\context\workspace-layout-policy.json") "{ invalid"
        $result = Invoke-Hygiene -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Json
        Assert-True ($result.ExitCode -ne 0) "Expected failure for invalid policy."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-HygieneCase "ambiguous clone and duplicate origin are warnings" {
    $ws = New-TestWorkspace
    try {
        Initialize-GitRepo -Path $ws.RepoRoot -Origin "https://github.com/example/DocuArchiCore.git"
        Initialize-GitRepo -Path (Join-Path $ws.WorkspaceRoot "DocuArchi.Api") -Origin "https://github.com/example/DocuArchi.Api.git"
        Initialize-GitRepo -Path (Join-Path $ws.WorkspaceRoot "DocuArchi.Api.scrum126-clean") -Origin "https://github.com/example/DocuArchi.Api.git"
        $result = Invoke-Hygiene -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Json
        Assert-True ($result.ExitCode -eq 0) "Expected warnings to exit 0."
        Assert-True (@($result.Json.ambiguousClones).Count -ge 1) "Expected ambiguous clone."
        Assert-True (@($result.Json.duplicateOrigins).Count -ge 1) "Expected duplicate origin."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-HygieneCase "unknown repository is warning" {
    $ws = New-TestWorkspace
    try {
        Initialize-GitRepo -Path $ws.RepoRoot -Origin "https://github.com/example/DocuArchiCore.git"
        Initialize-GitRepo -Path (Join-Path $ws.WorkspaceRoot "Unknown.Repo") -Origin "https://github.com/example/Unknown.Repo.git"
        $result = Invoke-Hygiene -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Json
        Assert-True ($result.ExitCode -eq 0) "Expected warning to exit 0."
        Assert-True (@($result.Json.unknownRepositories).Count -ge 1) "Expected unknown repository."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-HygieneCase "product script avoids destructive commands" {
    $content = Get-Content -LiteralPath $HygieneScript -Raw
    foreach ($pattern in @("git clean", "git reset", "git checkout", "git switch", "worktree prune", "Move-Item", "Rename-Item", "Remove-Item")) {
        Assert-True (-not $content.Contains($pattern)) "Product script must not contain '$pattern'."
    }
}

Test-HygieneCase "default run does not require network" {
    $ws = New-TestWorkspace
    try {
        Initialize-GitRepo -Path $ws.RepoRoot -Origin "https://github.com/example/DocuArchiCore.git"
        $result = Invoke-Hygiene -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Json
        Assert-True ($result.ExitCode -eq 0) "Expected offline default success."
        Assert-True (-not [System.Convert]::ToBoolean($result.Json.checkOnlineRemotes)) "Expected no online check by default."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Write-Host "Workspace hygiene tests completed."

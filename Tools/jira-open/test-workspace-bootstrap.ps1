$ErrorActionPreference = "Stop"

$BootstrapScript = Join-Path $PSScriptRoot "workspace-bootstrap.ps1"

function Write-TestStatus {
    param([string]$Name, [string]$Status)
    Write-Host "[$Status] $Name"
}

function Assert-True {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) {
        throw $Message
    }
}

function Set-TextFile {
    param([string]$Path, [string]$Content)
    $directory = Split-Path -Parent $Path
    if (-not (Test-Path -LiteralPath $directory)) {
        New-Item -ItemType Directory -Path $directory -Force | Out-Null
    }
    Set-Content -LiteralPath $Path -Value $Content -Encoding UTF8
}

function Invoke-Bootstrap {
    param(
        [string]$RepoRoot,
        [string]$WorkspaceRoot,
        [switch]$DryRun,
        [switch]$SkipRestore,
        [string[]]$IncludeOptionalRepos = @()
    )

    $commandArgs = @(
        "-NoProfile",
        "-ExecutionPolicy", "Bypass",
        "-File", $BootstrapScript,
        "-RepoRoot", $RepoRoot,
        "-WorkspaceRoot", $WorkspaceRoot,
        "-Output", "json"
    )
    if ($DryRun) { $commandArgs += "-DryRun" }
    if ($SkipRestore) { $commandArgs += "-SkipRestore" }
    foreach ($repo in @($IncludeOptionalRepos)) {
        $commandArgs += @("-IncludeOptionalRepos", $repo)
    }

    $outputText = & powershell @commandArgs 2>&1
    $exitCode = $LASTEXITCODE
    $json = $null
    if (-not [string]::IsNullOrWhiteSpace(($outputText -join "`n"))) {
        $json = ($outputText -join "`n") | ConvertFrom-Json
    }

    [pscustomobject]@{
        ExitCode = $exitCode
        Output = ($outputText -join "`n")
        Json = $json
    }
}

function New-BareRemote {
    param([string]$Root, [string]$Name)
    $path = Join-Path $Root "remotes\$Name.git"
    New-Item -ItemType Directory -Path $path -Force | Out-Null
    & git init --bare $path | Out-Null
    return $path
}

function New-TestWorkspace {
    $root = Join-Path ([System.IO.Path]::GetTempPath()) ("workspace-bootstrap-" + [guid]::NewGuid().ToString("N"))
    $workspaceRoot = Join-Path $root "workspace"
    $repoRoot = Join-Path $workspaceRoot "DocuArchiCore"
    New-Item -ItemType Directory -Path (Join-Path $repoRoot "openspec\context") -Force | Out-Null

    $remoteRoot = Join-Path $root "remotes"
    New-Item -ItemType Directory -Path $remoteRoot -Force | Out-Null

    $remoteCore = New-BareRemote $root "DocuArchiCore"
    $remoteApi = New-BareRemote $root "DocuArchi.Api"
    $remoteDtos = New-BareRemote $root "MiApp.DTOs"
    $remoteWeb = New-BareRemote $root "DocuArchiCore.Web"

    $catalog = [ordered]@{
        schemaVersion = "1.0.0"
        catalogVersion = "test"
        workspace = [ordered]@{
            name = "Test Workspace"
            solutionRelativePath = "DocuArchiCore.sln"
        }
        repos = @(
            [ordered]@{ name = "DocuArchiCore"; canonicalName = "DocuArchiCore"; role = "coordinator"; relativePath = "."; remoteUrl = $remoteCore; projectFile = "DocuArchiCore.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
            [ordered]@{ name = "DocuArchi.Api"; canonicalName = "DocuArchi.Api"; role = "api"; relativePath = "..\DocuArchi.Api"; remoteUrl = $remoteApi; projectFile = "DocuArchi.Api.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
            [ordered]@{ name = "MiApp.DTOs"; canonicalName = "MiApp.DTOs"; role = "dto"; relativePath = "..\MiApp.DTOs"; remoteUrl = $remoteDtos; projectFile = "MiApp.DTOs.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
            [ordered]@{ name = "DocuArchiCore.Web"; canonicalName = "DocuArchiCore.Web"; role = "web"; relativePath = "..\DocuArchiCore.Web"; remoteUrl = $remoteWeb; projectFile = "DocuArchiCore.Web.csproj"; requiredForBackendBuild = $false; optional = $true; materializeOnlyOnExplicitImpact = $true; allowedBaseBranches = @("main"); validationCommands = @() }
        )
        allowedProjectReferences = @(
            [ordered]@{ from = "DocuArchiCore"; to = @("DocuArchi.Api", "MiApp.DTOs") },
            [ordered]@{ from = "DocuArchi.Api"; to = @("MiApp.DTOs") },
            [ordered]@{ from = "MiApp.DTOs"; to = @() },
            [ordered]@{ from = "DocuArchiCore.Web"; to = @() }
        )
    }

    Set-TextFile (Join-Path $repoRoot "openspec\context\repo-catalog.json") ($catalog | ConvertTo-Json -Depth 10)
    Set-TextFile (Join-Path $repoRoot "DocuArchiCore.sln") "Microsoft Visual Studio Solution File, Format Version 12.00"
    & git -C $repoRoot init | Out-Null
    & git -C $repoRoot remote add origin $remoteCore | Out-Null

    [pscustomobject]@{
        Root = $root
        WorkspaceRoot = $workspaceRoot
        RepoRoot = $repoRoot
        Remotes = @{
            Core = $remoteCore
            Api = $remoteApi
            Dtos = $remoteDtos
            Web = $remoteWeb
        }
    }
}

function Test-BootstrapCase {
    param([string]$Name, [scriptblock]$Body)
    try {
        & $Body
        Write-TestStatus $Name "PASS"
    }
    catch {
        Write-TestStatus $Name "FAIL"
        throw
    }
}

Test-BootstrapCase "dry-run plans required repos and omits Web" {
    $ws = New-TestWorkspace
    try {
        $result = Invoke-Bootstrap -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -DryRun -SkipRestore
        Assert-True ($result.ExitCode -eq 0) "Expected dry-run exit 0. Output: $($result.Output)"
        Assert-True ($result.Json.status -eq "WARN") "Expected WARN for planned repos."
        Assert-True (@($result.Json.repos | Where-Object { $_.name -eq "DocuArchi.Api" -and $_.status -eq "planned" }).Count -eq 1) "Expected API planned."
        Assert-True (@($result.Json.repos | Where-Object { $_.name -eq "DocuArchiCore.Web" -and $_.status -eq "skipped" }).Count -eq 1) "Expected Web skipped."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-BootstrapCase "bootstrap clones required local bare repos without GitHub" {
    $ws = New-TestWorkspace
    try {
        $result = Invoke-Bootstrap -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -SkipRestore
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. Output: $($result.Output)"
        Assert-True ((Test-Path -LiteralPath (Join-Path $ws.WorkspaceRoot "DocuArchi.Api\.git"))) "Expected cloned API repo."
        Assert-True ((Test-Path -LiteralPath (Join-Path $ws.WorkspaceRoot "MiApp.DTOs\.git"))) "Expected cloned DTO repo."
        Assert-True (-not (Test-Path -LiteralPath (Join-Path $ws.WorkspaceRoot "DocuArchiCore.Web"))) "Expected Web not cloned by default."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-BootstrapCase "existing non-Git target fails without overwrite" {
    $ws = New-TestWorkspace
    try {
        New-Item -ItemType Directory -Path (Join-Path $ws.WorkspaceRoot "DocuArchi.Api") -Force | Out-Null
        $result = Invoke-Bootstrap -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -SkipRestore
        Assert-True ($result.ExitCode -ne 0) "Expected non-zero exit code."
        Assert-True (@($result.Json.errors | Where-Object { $_.code -eq "existing_non_git_folder" }).Count -eq 1) "Expected existing_non_git_folder."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-BootstrapCase "origin mismatch is warning and does not modify remote" {
    $ws = New-TestWorkspace
    try {
        $apiPath = Join-Path $ws.WorkspaceRoot "DocuArchi.Api"
        New-Item -ItemType Directory -Path $apiPath -Force | Out-Null
        & git -C $apiPath init | Out-Null
        & git -C $apiPath remote add origin "https://example.invalid/wrong.git" | Out-Null
        $result = Invoke-Bootstrap -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -SkipRestore
        Assert-True ($result.ExitCode -eq 0) "Expected warning exit 0. Output: $($result.Output)"
        Assert-True (@($result.Json.warnings | Where-Object { $_.code -eq "remote_mismatch" }).Count -eq 1) "Expected remote_mismatch."
        $origin = & git -C $apiPath remote get-url origin
        Assert-True ($origin -eq "https://example.invalid/wrong.git") "Expected remote unchanged."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-BootstrapCase "dirty repo is reported and report file is generated" {
    $ws = New-TestWorkspace
    try {
        $apiPath = Join-Path $ws.WorkspaceRoot "DocuArchi.Api"
        New-Item -ItemType Directory -Path $apiPath -Force | Out-Null
        & git -C $apiPath init | Out-Null
        & git -C $apiPath remote add origin $ws.Remotes.Api | Out-Null
        Set-TextFile (Join-Path $apiPath "local.txt") "dirty"
        $result = Invoke-Bootstrap -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -SkipRestore
        Assert-True ($result.ExitCode -eq 0) "Expected warning exit 0. Output: $($result.Output)"
        Assert-True (@($result.Json.warnings | Where-Object { $_.code -eq "dirty_repo" }).Count -ge 1) "Expected dirty_repo. Output: $($result.Output)"
        Assert-True ((Test-Path -LiteralPath (Join-Path $PSScriptRoot ".opsxj\reports\workspace-bootstrap-report.json"))) "Expected bootstrap report."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

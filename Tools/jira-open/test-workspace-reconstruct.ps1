$ErrorActionPreference = "Stop"

$ReconstructScript = Join-Path $PSScriptRoot "workspace-reconstruct.ps1"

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

function New-MockTool {
    param(
        [string]$ToolRoot,
        [string]$Name,
        [string]$Status = "PASS",
        [int]$ExitCode = 0
    )

    $reportName = switch ($Name) {
        "workspace-bootstrap.ps1" { "workspace-bootstrap-report.json" }
        "workspace-hygiene.ps1" { "workspace-hygiene-report.json" }
        "workspace-doctor.ps1" { "workspace-doctor-report.json" }
        "workspace-guard.ps1" { "workspace-guard-report.json" }
        "api-run.ps1" { "api-run-report.json" }
        default { "$Name.json" }
    }

    $content = @"
param(
    [string]`$RepoRoot,
    [string]`$WorkspaceRoot,
    [string]`$Output = "human",
    [string]`$Mode,
    [string]`$Materialization,
    [switch]`$DryRun,
    [switch]`$SkipRestore,
    [switch]`$CheckAmbiguousClones,
    [switch]`$ValidateOnly,
    [switch]`$NoBrowser,
    [string[]]`$IncludeOptionalRepos
)
`$reportDir = Join-Path `$PSScriptRoot ".opsxj\reports"
New-Item -ItemType Directory -Path `$reportDir -Force | Out-Null
`$report = [pscustomobject]@{
    status = "$Status"
    command = "$Name"
    workspaceMode = "FULL"
    catalogVersion = "test"
    repos = @(
        [pscustomobject]@{ name = "DocuArchiCore"; status = "existing" },
        [pscustomobject]@{ name = "DocuArchi.Api"; status = "planned" },
        [pscustomobject]@{ name = "DocuArchiCore.Web"; status = "skipped" }
    )
    warnings = @()
    errors = @()
}
`$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path `$reportDir "$reportName") -Encoding UTF8
if (`$Output -eq "json") {
    `$report | ConvertTo-Json -Depth 10
}
else {
    Write-Output "$Status $Name"
}
exit $ExitCode
"@
    Set-TextFile (Join-Path $ToolRoot $Name) $content
}

function New-TestWorkspace {
    param([switch]$WithMocks)

    $root = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-reconstruct-" + [guid]::NewGuid().ToString("N"))
    $workspace = Join-Path $root "Workspace"
    $repoRoot = Join-Path $workspace "DocuArchiCore"
    $toolRoot = Join-Path $root "MockTools"
    New-Item -ItemType Directory -Path (Join-Path $repoRoot "openspec\context") -Force | Out-Null
    New-Item -ItemType Directory -Path $toolRoot -Force | Out-Null

    $catalog = [ordered]@{
        schemaVersion = "1.0.0"
        catalogVersion = "test"
        workspace = [ordered]@{
            name = "Test Workspace"
            solutionRelativePath = "DocuArchiCore.sln"
            defaultBaseBranch = "main"
        }
        repos = @(
            [ordered]@{ name = "DocuArchiCore"; canonicalName = "DocuArchiCore"; role = "coordinator"; relativePath = "."; remoteUrl = "https://github.com/example/DocuArchiCore.git"; projectFile = "DocuArchiCore.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
            [ordered]@{ name = "DocuArchi.Api"; canonicalName = "DocuArchi.Api"; role = "api"; relativePath = "../DocuArchi.Api"; remoteUrl = "https://github.com/example/DocuArchi.Api.git"; projectFile = "DocuArchi.Api.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
            [ordered]@{ name = "DocuArchiCore.Web"; canonicalName = "DocuArchiCore.Web"; role = "web"; relativePath = "../DocuArchiCore.Web"; remoteUrl = "https://github.com/example/DocuArchiCore.Web.git"; projectFile = "DocuArchiCore.Web.csproj"; requiredForBackendBuild = $false; optional = $true; materializeOnlyOnExplicitImpact = $true; allowedBaseBranches = @("main"); validationCommands = @() }
        )
        allowedProjectReferences = @()
    }

    Set-TextFile (Join-Path $repoRoot "openspec\context\repo-catalog.json") ($catalog | ConvertTo-Json -Depth 10)
    Set-TextFile (Join-Path $repoRoot "DocuArchiCore.sln") "Microsoft Visual Studio Solution File, Format Version 12.00"

    if ($WithMocks) {
        New-MockTool -ToolRoot $toolRoot -Name "workspace-hygiene.ps1"
        New-MockTool -ToolRoot $toolRoot -Name "workspace-bootstrap.ps1"
        New-MockTool -ToolRoot $toolRoot -Name "workspace-guard.ps1"
        New-MockTool -ToolRoot $toolRoot -Name "workspace-doctor.ps1"
        New-MockTool -ToolRoot $toolRoot -Name "api-run.ps1"
    }

    [pscustomobject]@{
        Root = $root
        WorkspaceRoot = $workspace
        RepoRoot = $repoRoot
        ToolRoot = $toolRoot
    }
}

function Initialize-GitRepo {
    param([string]$Path, [string]$Origin)
    New-Item -ItemType Directory -Path $Path -Force | Out-Null
    & git -C $Path init | Out-Null
    & git -C $Path config user.email "workspace-reconstruct@example.local" | Out-Null
    & git -C $Path config user.name "Workspace Reconstruct Test" | Out-Null
    Set-TextFile (Join-Path $Path "README.md") "test"
    & git -C $Path add . | Out-Null
    & git -C $Path commit -m "init" | Out-Null
    if (-not [string]::IsNullOrWhiteSpace($Origin)) {
        & git -C $Path remote add origin $Origin | Out-Null
    }
}

function Invoke-Reconstruct {
    param(
        [string]$RepoRoot,
        [string]$WorkspaceRoot,
        [string]$ToolRoot,
        [string[]]$ExtraArgs = @()
    )

    $args = @(
        "-NoProfile",
        "-ExecutionPolicy", "Bypass",
        "-File", $ReconstructScript,
        "-RepoRoot", $RepoRoot,
        "-WorkspaceRoot", $WorkspaceRoot,
        "-ToolRoot", $ToolRoot,
        "-Output", "json",
        "-SkipBuild"
    ) + $ExtraArgs

    $outputText = & powershell @args 2>&1
    $exitCode = $LASTEXITCODE
    $json = $null
    if (-not [string]::IsNullOrWhiteSpace(($outputText -join "`n"))) {
        $json = ($outputText -join "`n") | ConvertFrom-Json
    }
    [pscustomobject]@{ ExitCode = $exitCode; Output = ($outputText -join "`n"); Json = $json }
}

function Test-ReconstructCase {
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

Test-ReconstructCase "dry-run orchestrates tools and omits Web by default" {
    $ws = New-TestWorkspace -WithMocks
    try {
        $result = Invoke-Reconstruct -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -ToolRoot $ws.ToolRoot -ExtraArgs @("-DryRun", "-SkipRestore")
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. $($result.Output)"
        Assert-True ($result.Json.syncMode -eq "none") "Expected SyncMode none."
        Assert-True ($result.Json.bootstrap.status -eq "PASS") "Expected bootstrap PASS."
        Assert-True ($result.Json.apiValidation.status -eq "SKIPPED") "Expected api validation skipped in DryRun."
        Assert-True (@($result.Json.bootstrap.report.repos | Where-Object { $_.name -eq "DocuArchiCore.Web" -and $_.status -eq "skipped" }).Count -eq 1) "Expected Web skipped."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ReconstructCase "missing api-run is warning without Swagger false positive" {
    $ws = New-TestWorkspace -WithMocks
    try {
        Remove-Item -LiteralPath (Join-Path $ws.ToolRoot "api-run.ps1") -Force
        $result = Invoke-Reconstruct -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -ToolRoot $ws.ToolRoot -ExtraArgs @("-SkipRestore")
        Assert-True ($result.ExitCode -eq 0) "Expected warning exit 0. $($result.Output)"
        Assert-True ($result.Json.status -eq "WARN") "Expected WARN."
        Assert-True ($result.Json.apiValidation.status -eq "SKIPPED") "Expected api validation skipped."
        Assert-True (@($result.Json.warnings | Where-Object { $_.code -eq "api_run_unavailable" }).Count -eq 1) "Expected api_run_unavailable warning."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ReconstructCase "SkipApiValidation records skipped validation" {
    $ws = New-TestWorkspace -WithMocks
    try {
        $result = Invoke-Reconstruct -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -ToolRoot $ws.ToolRoot -ExtraArgs @("-SkipRestore", "-SkipApiValidation")
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. $($result.Output)"
        Assert-True ($result.Json.apiValidation.status -eq "SKIPPED") "Expected api validation skipped."
        Assert-True ($result.Json.apiValidation.message -eq "Skipped by parameter.") "Expected skip reason."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ReconstructCase "NonInteractive origin mismatch fails before bootstrap" {
    $ws = New-TestWorkspace -WithMocks
    try {
        Initialize-GitRepo -Path (Join-Path $ws.WorkspaceRoot "DocuArchi.Api") -Origin "https://github.com/example/Wrong.git"
        $result = Invoke-Reconstruct -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -ToolRoot $ws.ToolRoot -ExtraArgs @("-DryRun", "-SkipRestore", "-NonInteractive")
        Assert-True ($result.ExitCode -ne 0) "Expected nonzero exit. $($result.Output)"
        Assert-True (@($result.Json.errors | Where-Object { $_.code -eq "remote_mismatch" }).Count -eq 1) "Expected remote_mismatch error."
        Assert-True ($result.Json.bootstrap.status -eq "SKIPPED") "Expected bootstrap skipped."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ReconstructCase "pull is explicit and dirty repo is protected" {
    $ws = New-TestWorkspace -WithMocks
    try {
        Initialize-GitRepo -Path (Join-Path $ws.WorkspaceRoot "DocuArchi.Api") -Origin "https://github.com/example/DocuArchi.Api.git"
        Set-TextFile (Join-Path $ws.WorkspaceRoot "DocuArchi.Api\dirty.txt") "dirty"
        $result = Invoke-Reconstruct -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -ToolRoot $ws.ToolRoot -ExtraArgs @("-DryRun", "-SkipRestore", "-SyncMode", "pull")
        Assert-True ($result.ExitCode -eq 0) "Expected warning exit 0. $($result.Output)"
        Assert-True ($result.Json.syncMode -eq "pull") "Expected pull sync mode."
        Assert-True (@($result.Json.warnings | Where-Object { $_.code -eq "dirty_repo" }).Count -eq 1) "Expected dirty repo warning."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ReconstructCase "relative manifest path is resolved from coordinator root" {
    $ws = New-TestWorkspace -WithMocks
    try {
        $manifestRelativePath = "openspec\\changes\\test\\build-manifest.json"
        $expectedManifestPath = Join-Path $ws.RepoRoot $manifestRelativePath
        $integrationRoot = Join-Path $ws.Root "Integration"
        Set-TextFile $expectedManifestPath "{}"
        $manifestMock = @'
param(
    [string]$Command,
    [string]$ManifestPath,
    [string]$CatalogPath,
    [string]$WorkspaceRoot,
    [string]$CoordinatorPath,
    [string]$Output = "human"
)
[pscustomobject]@{ status = "PASS"; command = $Command; manifestPath = $ManifestPath } | ConvertTo-Json -Depth 5
'@
        Set-TextFile (Join-Path $ws.ToolRoot "multirepo-manifest.ps1") $manifestMock

        Push-Location $ws.ToolRoot
        try {
            $result = Invoke-Reconstruct -RepoRoot $ws.RepoRoot -WorkspaceRoot $integrationRoot -ToolRoot $ws.ToolRoot -ExtraArgs @("-DryRun", "-SkipRestore", "-ManifestPath", $manifestRelativePath)
        }
        finally {
            Pop-Location
        }

        Assert-True ($result.ExitCode -eq 0) "Expected relative manifest path to be accepted. $($result.Output)"
        Assert-True ($result.Json.manifest.status -eq "PASS") "Expected manifest plan to pass."
        Assert-True ($result.Json.manifest.report.command -eq "plan") "Expected DryRun to invoke the non-mutating manifest plan."
        Assert-True ($result.Json.manifestPath -eq "provided") "Expected the report to avoid exposing the local manifest path."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-ReconstructCase "report file is generated" {
    $ws = New-TestWorkspace -WithMocks
    try {
        $result = Invoke-Reconstruct -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -ToolRoot $ws.ToolRoot -ExtraArgs @("-DryRun", "-SkipRestore")
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. $($result.Output)"
        $reportPath = Join-Path $PSScriptRoot ".opsxj\reports\workspace-reconstruction-report.json"
        Assert-True (Test-Path -LiteralPath $reportPath) "Expected reconstruction report."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Write-Host "workspace reconstruct tests completed."

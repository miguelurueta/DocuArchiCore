$ErrorActionPreference = "Stop"

$DoctorScript = Join-Path $PSScriptRoot "workspace-doctor.ps1"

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

function Invoke-Doctor {
    param(
        [string]$RepoRoot,
        [string]$WorkspaceRoot,
        [string]$Mode = "local",
        [switch]$ValidateSwagger
    )

    $commandArgs = @(
        "-NoProfile",
        "-ExecutionPolicy", "Bypass",
        "-File", $DoctorScript,
        "-RepoRoot", $RepoRoot,
        "-WorkspaceRoot", $WorkspaceRoot,
        "-Mode", $Mode,
        "-Output", "json",
        "-SkipGuard"
    )
    if ($ValidateSwagger) { $commandArgs += "-ValidateSwagger" }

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

function New-TestWorkspace {
    $root = Join-Path ([System.IO.Path]::GetTempPath()) ("workspace-doctor-" + [guid]::NewGuid().ToString("N"))
    $workspaceRoot = Join-Path $root "workspace"
    $repoRoot = Join-Path $workspaceRoot "DocuArchiCore"
    New-Item -ItemType Directory -Path (Join-Path $repoRoot "openspec\context") -Force | Out-Null

    $repos = @(
        [ordered]@{ name = "DocuArchiCore"; canonicalName = "DocuArchiCore"; role = "coordinator"; relativePath = "."; remoteUrl = "https://example.invalid/DocuArchiCore.git"; projectFile = "DocuArchiCore.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
        [ordered]@{ name = "DocuArchi.Api"; canonicalName = "DocuArchi.Api"; role = "api"; relativePath = "..\DocuArchi.Api"; remoteUrl = "https://example.invalid/DocuArchi.Api.git"; projectFile = "DocuArchi.Api.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
        [ordered]@{ name = "MiApp.DTOs"; canonicalName = "MiApp.DTOs"; role = "dto"; relativePath = "..\MiApp.DTOs"; remoteUrl = "https://example.invalid/MiApp.DTOs.git"; projectFile = "MiApp.DTOs.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
        [ordered]@{ name = "MiApp.Repository"; canonicalName = "MiApp.Repository"; role = "repo"; relativePath = "..\MiApp.Repository"; remoteUrl = "https://example.invalid/MiApp.Repository.git"; projectFile = "MiApp.Repository.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
        [ordered]@{ name = "MiApp.Services"; canonicalName = "MiApp.Services"; role = "services"; relativePath = "..\MiApp.Services"; remoteUrl = "https://example.invalid/MiApp.Services.git"; projectFile = "MiApp.Services.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() },
        [ordered]@{ name = "DocuArchiCore.Web"; canonicalName = "DocuArchiCore.Web"; role = "web"; relativePath = "..\DocuArchiCore.Web"; remoteUrl = "https://example.invalid/DocuArchiCore.Web.git"; projectFile = "DocuArchiCore.Web.csproj"; requiredForBackendBuild = $false; optional = $true; materializeOnlyOnExplicitImpact = $true; allowedBaseBranches = @("main"); validationCommands = @() }
    )

    $catalog = [ordered]@{
        schemaVersion = "1.0.0"
        catalogVersion = "test"
        workspace = [ordered]@{
            name = "Test Workspace"
            solutionRelativePath = "DocuArchiCore.sln"
        }
        repos = $repos
        allowedProjectReferences = @(
            [ordered]@{ from = "DocuArchiCore"; to = @("DocuArchi.Api", "MiApp.DTOs", "MiApp.Services", "MiApp.Repository") },
            [ordered]@{ from = "DocuArchi.Api"; to = @("MiApp.DTOs", "MiApp.Services", "MiApp.Repository") },
            [ordered]@{ from = "MiApp.Services"; to = @("MiApp.Repository", "MiApp.DTOs") },
            [ordered]@{ from = "MiApp.Repository"; to = @("MiApp.DTOs") },
            [ordered]@{ from = "MiApp.DTOs"; to = @() },
            [ordered]@{ from = "DocuArchiCore.Web"; to = @() }
        )
    }
    Set-TextFile (Join-Path $repoRoot "openspec\context\repo-catalog.json") ($catalog | ConvertTo-Json -Depth 10)
    $configCatalog = [ordered]@{
        schemaVersion = "1.0"
        catalogVersion = "test"
        settings = @(
            [ordered]@{
                key = "ConnectionStrings:MySqlConnection_DA"
                required = $true
                secret = $true
                category = "ConnectionString"
                sources = @("user-secrets", "environment")
                environmentVariable = "ConnectionStrings__MySqlConnection_DA"
                exampleValue = "<REQUIRED_SECRET>"
                description = "Test connection."
                owners = @("backend")
            }
        )
    }
    Set-TextFile (Join-Path $repoRoot "openspec\context\config-catalog.json") ($configCatalog | ConvertTo-Json -Depth 8)
    Set-TextFile (Join-Path $repoRoot "openspec\context\workspace-secrets-baseline.json") (@{ schemaVersion = "1.0"; entries = @() } | ConvertTo-Json -Depth 5)
    Set-TextFile (Join-Path $repoRoot "appsettings.Development.example.json") '{ "ConnectionStrings": { "MySqlConnection_DA": "<REQUIRED_SECRET>" } }'
    Set-TextFile (Join-Path $repoRoot "appsettings.Local.example.json") '{ "ConnectionStrings": { "MySqlConnection_DA": "<REQUIRED_SECRET>" } }'
    Set-TextFile (Join-Path $repoRoot ".env.local.template") 'ConnectionStrings__MySqlConnection_DA=<REQUIRED_SECRET>'
    Set-TextFile (Join-Path $repoRoot "DocuArchiCore.sln") "Microsoft Visual Studio Solution File, Format Version 12.00"

    foreach ($repo in $repos) {
        if ([string]$repo.name -eq "DocuArchiCore.Web") { continue }
        $repoPath = [System.IO.Path]::GetFullPath((Join-Path $repoRoot ([string]$repo.relativePath)))
        New-Item -ItemType Directory -Path $repoPath -Force | Out-Null
        Set-TextFile (Join-Path $repoPath ([string]$repo.projectFile)) '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>'
    }

    [pscustomobject]@{
        Root = $root
        WorkspaceRoot = $workspaceRoot
        RepoRoot = $repoRoot
    }
}

function Test-DoctorCase {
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

Test-DoctorCase "full workspace emits JSON and keeps Web optional" {
    $ws = New-TestWorkspace
    try {
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. Output: $($result.Output)"
        Assert-True ($result.Json.workspaceMode -eq "FULL") "Expected FULL workspace."
        Assert-True (@($result.Json.repos | Where-Object { $_.name -eq "DocuArchiCore.Web" -and $_.status -eq "optional_missing" }).Count -eq 1) "Expected Web optional_missing."
        Assert-True ((Test-Path -LiteralPath (Join-Path $PSScriptRoot ".opsxj\reports\workspace-doctor-report.json"))) "Expected doctor report."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-DoctorCase "missing required repo produces partial warning" {
    $ws = New-TestWorkspace
    try {
        Remove-Item -LiteralPath (Join-Path $ws.WorkspaceRoot "MiApp.DTOs") -Recurse -Force
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot
        Assert-True ($result.ExitCode -eq 0) "Expected local warning exit 0. Output: $($result.Output)"
        Assert-True ($result.Json.workspaceMode -eq "PARTIAL") "Expected PARTIAL workspace."
        Assert-True (@($result.Json.warnings | Where-Object code -eq "missing_required_repo").Count -eq 1) "Expected missing_required_repo."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-DoctorCase "ci mode fails when required repo is missing" {
    $ws = New-TestWorkspace
    try {
        Remove-Item -LiteralPath (Join-Path $ws.WorkspaceRoot "MiApp.DTOs") -Recurse -Force
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -Mode "ci"
        Assert-True ($result.ExitCode -ne 0) "Expected CI failure."
        Assert-True ($result.Json.status -eq "FAIL") "Expected FAIL JSON."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-DoctorCase "disallowed backend reference to Web is detected" {
    $ws = New-TestWorkspace
    try {
        New-Item -ItemType Directory -Path (Join-Path $ws.WorkspaceRoot "DocuArchiCore.Web") -Force | Out-Null
        Set-TextFile (Join-Path $ws.WorkspaceRoot "DocuArchiCore.Web\DocuArchiCore.Web.csproj") '<Project Sdk="Microsoft.NET.Sdk"></Project>'
        Set-TextFile (Join-Path $ws.WorkspaceRoot "MiApp.Repository\MiApp.Repository.csproj") @'
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="..\DocuArchiCore.Web\DocuArchiCore.Web.csproj" />
  </ItemGroup>
</Project>
'@
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot
        Assert-True ($result.ExitCode -ne 0) "Expected failure. Output: $($result.Output)"
        Assert-True (@($result.Json.errors | Where-Object code -eq "backend_reference_to_web").Count -eq 1) "Expected backend_reference_to_web."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-DoctorCase "MSBuild properties imports and conditions resolve project references" {
    $ws = New-TestWorkspace
    $previousSatelliteRoot = $env:SatelliteRoot
    try {
        $env:SatelliteRoot = $ws.WorkspaceRoot
        Set-TextFile (Join-Path $ws.RepoRoot "references.props") @'
<Project><PropertyGroup><SatelliteRoot Condition="'$(SatelliteRoot)' == ''">missing-default</SatelliteRoot></PropertyGroup></Project>
'@
        Set-TextFile (Join-Path $ws.RepoRoot "DocuArchiCore.csproj") @'
<Project Sdk="Microsoft.NET.Sdk">
  <Import Project="references.props" />
  <PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="$(SatelliteRoot)\MiApp.DTOs\MiApp.DTOs.csproj" />
    <ProjectReference Include="$(SatelliteRoot)\DocuArchiCore.Web\DocuArchiCore.Web.csproj" Condition="'false' == 'true'" />
  </ItemGroup>
</Project>
'@
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot
        Assert-True ($result.ExitCode -eq 0) "Expected evaluated references to pass: $($result.Output)"
        Assert-True (@($result.Json.warnings | Where-Object code -eq "unknown_project_reference").Count -eq 0) "Expected reference resolved to catalog."
    }
    finally {
        $env:SatelliteRoot = $previousSatelliteRoot
        $resolved = [System.IO.Path]::GetFullPath($ws.Root)
        if (-not $resolved.StartsWith([System.IO.Path]::GetTempPath(), [System.StringComparison]::OrdinalIgnoreCase)) { throw "Unexpected fixture path." }
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}

Test-DoctorCase "property based backend reference to Web remains blocked" {
    $ws = New-TestWorkspace
    try {
        Set-TextFile (Join-Path $ws.RepoRoot "DocuArchiCore.csproj") @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net10.0</TargetFramework><ReferenceRoot>..</ReferenceRoot></PropertyGroup>
  <ItemGroup><ProjectReference Include="$(ReferenceRoot)\DocuArchiCore.Web\DocuArchiCore.Web.csproj" /></ItemGroup>
</Project>
'@
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot
        Assert-True ($result.ExitCode -ne 0) "Expected forbidden reference to fail."
        Assert-True (@($result.Json.errors | Where-Object code -eq "backend_reference_to_web").Count -eq 1) "Expected evaluated Web reference detected: $($result.Output)"
    }
    finally {
        $resolved = [System.IO.Path]::GetFullPath($ws.Root)
        if (-not $resolved.StartsWith([System.IO.Path]::GetTempPath(), [System.StringComparison]::OrdinalIgnoreCase)) { throw "Unexpected fixture path." }
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}

Test-DoctorCase "secret marker is reported without value" {
    $ws = New-TestWorkspace
    try {
        $secretKey = "pass" + "word"
        $connectionKey = "Connection" + "String"
        Set-TextFile (Join-Path $ws.RepoRoot "appsettings.Local.json") "{ `"$connectionKey`": `"Server=hidden;$secretKey=super-secret`" }"
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot
        Assert-True ($result.ExitCode -eq 0) "Expected warning exit 0. Output: $($result.Output)"
        Assert-True (@($result.Json.warnings | Where-Object code -eq "secret_marker").Count -ge 1) "Expected secret marker."
        Assert-True (-not ($result.Output.Contains("super-secret"))) "Expected secret value omitted."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-DoctorCase "ValidateSwagger is lightweight and does not start API" {
    $ws = New-TestWorkspace
    try {
        New-Item -ItemType Directory -Path (Join-Path $ws.WorkspaceRoot "DocuArchi.Api\Properties") -Force | Out-Null
        Set-TextFile (Join-Path $ws.WorkspaceRoot "DocuArchi.Api\Properties\launchSettings.json") '{ "profiles": {} }'
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot -ValidateSwagger
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. Output: $($result.Output)"
        Assert-True ($result.Json.swagger.status -eq "CONFIGURED") "Expected CONFIGURED swagger result."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-DoctorCase "configuration report validates catalog without printing values" {
    $ws = New-TestWorkspace
    try {
        $env:ConnectionStrings__MySqlConnection_DA = "redacted-test-value"
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. Output: $($result.Output)"
        Assert-True ($result.Json.configuration.status -eq "PASS") "Expected configuration PASS."
        Assert-True ((Test-Path -LiteralPath (Join-Path $PSScriptRoot ".opsxj\reports\workspace-config-report.json"))) "Expected config report."
        Assert-True (-not $result.Output.Contains("redacted-test-value")) "Expected secret value omitted."
    }
    finally {
        $env:ConnectionStrings__MySqlConnection_DA = $null
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-DoctorCase "configuration catalog duplicate key fails" {
    $ws = New-TestWorkspace
    try {
        $configCatalog = @{
            schemaVersion = "1.0"
            catalogVersion = "test"
            settings = @(
                @{ key = "A"; required = $true; secret = $true; category = "Password"; sources = @("environment"); environmentVariable = "A"; exampleValue = "<REQUIRED_SECRET>"; owners = @("backend") },
                @{ key = "A"; required = $true; secret = $true; category = "Password"; sources = @("environment"); environmentVariable = "B"; exampleValue = "<REQUIRED_SECRET>"; owners = @("backend") }
            )
        }
        Set-TextFile (Join-Path $ws.RepoRoot "openspec\context\config-catalog.json") ($configCatalog | ConvertTo-Json -Depth 8)
        $result = Invoke-Doctor -RepoRoot $ws.RepoRoot -WorkspaceRoot $ws.WorkspaceRoot
        Assert-True ($result.ExitCode -ne 0) "Expected config failure."
        Assert-True (@($result.Json.errors | Where-Object code -eq "config_catalog_duplicate_key").Count -eq 1) "Expected duplicate key."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

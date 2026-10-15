$ErrorActionPreference = "Stop"

$GuardScript = Join-Path $PSScriptRoot "workspace-guard.ps1"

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

function Invoke-WorkspaceGuard {
    param(
        [string]$RepoRoot,
        [string]$Mode = "strict",
        [string]$Output = "json",
        [switch]$ChangedOnly
    )

    $args = @(
        "-NoProfile",
        "-ExecutionPolicy", "Bypass",
        "-File", $GuardScript,
        "-RepoRoot", $RepoRoot,
        "-Mode", $Mode,
        "-Output", $Output
    )
    if ($ChangedOnly) {
        $args += "-ChangedOnly"
    }

    $outputText = & powershell @args 2>&1
    $exitCode = $LASTEXITCODE
    $json = $null
    if ($Output -eq "json" -and -not [string]::IsNullOrWhiteSpace(($outputText -join "`n"))) {
        $json = ($outputText -join "`n") | ConvertFrom-Json
    }

    [pscustomobject]@{
        ExitCode = $exitCode
        Output = ($outputText -join "`n")
        Json = $json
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

function New-TestWorkspace {
    $root = Join-Path ([System.IO.Path]::GetTempPath()) ("workspace-guard-" + [guid]::NewGuid().ToString("N"))
    $repoRoot = Join-Path $root "DocuArchiCore"
    New-Item -ItemType Directory -Path (Join-Path $repoRoot "openspec\context") -Force | Out-Null

    $repos = @(
        @{ name = "DocuArchiCore"; role = "coordinator"; relativePath = "."; projectFile = "DocuArchiCore.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false },
        @{ name = "DocuArchi.Api"; role = "api"; relativePath = "..\DocuArchi.Api"; projectFile = "DocuArchi.Api.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false },
        @{ name = "DocuArchiCore.Abstractions"; role = "abstractions"; relativePath = "..\DocuArchiCore.Abstractions"; projectFile = "DocuArchiCore.Abstractions.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false },
        @{ name = "MiApp.DTOs"; role = "contracts"; relativePath = "..\MiApp.DTOs"; projectFile = "MiApp.DTOs.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false },
        @{ name = "MiApp.Models"; role = "models"; relativePath = "..\MiApp.Models"; projectFile = "MiApp.Models.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false },
        @{ name = "MiApp.Repository"; role = "repository"; relativePath = "..\MiApp.Repository"; projectFile = "MiApp.Repository.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false },
        @{ name = "MiApp.Services"; role = "services"; relativePath = "..\MiApp.Services"; projectFile = "MiApp.Services.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false },
        @{ name = "DocuArchiCore.Web"; role = "web"; relativePath = "..\DocuArchiCore.Web"; projectFile = "DocuArchiCore.Web.csproj"; requiredForBackendBuild = $false; optional = $true; materializeOnlyOnExplicitImpact = $true }
    )

    $catalog = [ordered]@{
        schemaVersion = "1.0"
        catalogVersion = "test"
        workspace = [ordered]@{
            name = "DocuArchi"
            solutionRelativePath = "DocuArchiCore.sln"
        }
        repos = $repos
        allowedProjectReferences = @(
            @{ from = "DocuArchiCore"; to = @("DocuArchi.Api", "DocuArchiCore.Abstractions") },
            @{ from = "DocuArchi.Api"; to = @("MiApp.Services", "MiApp.DTOs", "DocuArchiCore.Abstractions") },
            @{ from = "MiApp.Services"; to = @("MiApp.Repository", "MiApp.Models", "MiApp.DTOs", "DocuArchiCore.Abstractions") },
            @{ from = "MiApp.Repository"; to = @("MiApp.Models", "MiApp.DTOs", "DocuArchiCore.Abstractions") },
            @{ from = "MiApp.Models"; to = @() },
            @{ from = "MiApp.DTOs"; to = @() },
            @{ from = "DocuArchiCore.Abstractions"; to = @() },
            @{ from = "DocuArchiCore.Web"; to = @("DocuArchiCore") }
        )
    }
    Set-TextFile (Join-Path $repoRoot "openspec\context\repo-catalog.json") ($catalog | ConvertTo-Json -Depth 8)
    Set-TextFile (Join-Path $repoRoot "openspec\context\workspace-guard-baseline.json") (@{ schemaVersion = "1.0"; entries = @() } | ConvertTo-Json -Depth 5)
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

    foreach ($repo in $repos) {
        $repoPath = [System.IO.Path]::GetFullPath((Join-Path $repoRoot $repo.relativePath))
        New-Item -ItemType Directory -Path $repoPath -Force | Out-Null
        Set-TextFile (Join-Path $repoPath $repo.projectFile) '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>'
    }

    Set-TextFile (Join-Path $repoRoot "DocuArchiCore.sln") @'
Microsoft Visual Studio Solution File, Format Version 12.00
# Visual Studio Version 17
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "DocuArchiCore", "DocuArchiCore.csproj", "{11111111-1111-1111-1111-111111111111}"
EndProject
Global
EndGlobal
'@

    [pscustomobject]@{
        Root = $root
        RepoRoot = $repoRoot
    }
}

function Test-GuardCase {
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

Test-GuardCase "valid catalog and baseline produce clean JSON" {
    $ws = New-TestWorkspace
    try {
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -eq 0) "Expected exit 0. Output: $($result.Output)"
        Assert-True ($result.Json.status -eq "PASS") "Expected PASS JSON."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "missing catalog fails runtime validation" {
    $ws = New-TestWorkspace
    try {
        Remove-Item -LiteralPath (Join-Path $ws.RepoRoot "openspec\context\repo-catalog.json") -Force
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -ne 0) "Expected non-zero exit code."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "runtime-validation").Count -eq 1) "Expected runtime-validation."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "invalid and expired baseline fail strict" {
    $ws = New-TestWorkspace
    try {
        $baseline = @{
            schemaVersion = "1.0"
            entries = @(
                @{
                    rule = "no-cross-repo-compile-include"
                    file = "..\MiApp.Repository\MiApp.Repository.csproj"
                    reason = "legacy debt"
                    owner = "architecture"
                    acceptedUntil = "2020-01-01"
                    severity = "error"
                },
                @{
                    rule = "no-obvious-secret-marker"
                    file = "appsettings.json"
                    reason = "invalid severity test"
                    owner = "architecture"
                    acceptedUntil = "2099-01-01"
                    severity = "critical"
                }
            )
        }
        Set-TextFile (Join-Path $ws.RepoRoot "openspec\context\workspace-guard-baseline.json") ($baseline | ConvertTo-Json -Depth 5)
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -ne 0) "Expected non-zero exit code."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "expired-baseline").Count -eq 1) "Expected expired-baseline."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "invalid-baseline").Count -eq 1) "Expected invalid-baseline."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "cross repo includes and links are detected" {
    $ws = New-TestWorkspace
    try {
        Set-TextFile (Join-Path $ws.Root "MiApp.Services\Service.cs") "namespace MiApp.Services { public class ServiceFile {} }"
        Set-TextFile (Join-Path $ws.Root "MiApp.Repository\MiApp.Repository.csproj") @'
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <Compile Include="..\MiApp.Services\Service.cs" Link="Linked\Service.cs" />
    <None Include="..\MiApp.Services\Service.cs" />
    <Content Include="..\MiApp.Services\Service.cs" />
  </ItemGroup>
</Project>
'@
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -ne 0) "Expected non-zero exit code."
        foreach ($rule in @("no-cross-repo-compile-include", "no-cross-repo-none-include", "no-cross-repo-content-include", "no-cross-repo-link")) {
            Assert-True (@($result.Json.violations | Where-Object rule -eq $rule).Count -ge 1) "Expected $rule."
        }
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "disallowed ProjectReference and Web reference are detected" {
    $ws = New-TestWorkspace
    try {
        Set-TextFile (Join-Path $ws.Root "MiApp.Repository\MiApp.Repository.csproj") @'
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="..\MiApp.Services\MiApp.Services.csproj" />
    <ProjectReference Include="..\DocuArchiCore.Web\DocuArchiCore.Web.csproj" />
  </ItemGroup>
</Project>
'@
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -ne 0) "Expected non-zero exit code."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "no-disallowed-project-reference").Count -ge 1) "Expected no-disallowed-project-reference."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "no-backend-reference-to-web").Count -eq 1) "Expected no-backend-reference-to-web."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "ProjectReference MSBuild properties use their declared default path" {
    $ws = New-TestWorkspace
    try {
        Set-TextFile (Join-Path $ws.RepoRoot "DocuArchiCore.csproj") @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <SatelliteRoot Condition="'$(SatelliteRoot)' == ''">..</SatelliteRoot>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="$(SatelliteRoot)\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" />
  </ItemGroup>
</Project>
'@
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -eq 0) "Expected property-based allowed reference to pass. Output: $($result.Output)"
        Assert-True (@($result.Json.violations | Where-Object rule -eq "no-disallowed-project-reference").Count -eq 0) "Expected no disallowed reference violation."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "required repo and solution missing project are detected" {
    $ws = New-TestWorkspace
    try {
        Remove-Item -LiteralPath (Join-Path $ws.Root "MiApp.DTOs") -Recurse -Force
        Set-TextFile (Join-Path $ws.RepoRoot "DocuArchiCore.sln") @'
Microsoft Visual Studio Solution File, Format Version 12.00
Project("{FAE04EC0-301F-11D3-BF4B-00C04F79EFBC}") = "Missing", "Missing.csproj", "{22222222-2222-2222-2222-222222222222}"
EndProject
Global
EndGlobal
'@
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -ne 0) "Expected non-zero exit code."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "no-missing-required-repo").Count -eq 1) "Expected no-missing-required-repo."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "no-missing-sln-project").Count -eq 1) "Expected no-missing-sln-project."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "ChangedOnly uses local HEAD against working tree" {
    $ws = New-TestWorkspace
    try {
        $repoGitRoot = Join-Path $ws.Root "MiApp.Repository"
        & git -C $repoGitRoot init | Out-Null
        & git -C $repoGitRoot config user.email "workspace-guard@example.local" | Out-Null
        & git -C $repoGitRoot config user.name "Workspace Guard Test" | Out-Null
        & git -C $repoGitRoot add . | Out-Null
        & git -C $repoGitRoot commit -m "baseline" | Out-Null
        Set-TextFile (Join-Path $ws.Root "MiApp.Services\Service.cs") "namespace MiApp.Services { public class ServiceFile {} }"
        Set-TextFile (Join-Path $ws.Root "MiApp.Repository\MiApp.Repository.csproj") @'
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <Compile Include="..\MiApp.Services\Service.cs" />
  </ItemGroup>
</Project>
'@
        $previousErrorActionPreference = $ErrorActionPreference
        $ErrorActionPreference = "Continue"
        $diff = @(git -C $repoGitRoot diff --name-only HEAD 2>$null)
        $ErrorActionPreference = $previousErrorActionPreference
        Assert-True ($diff -contains "MiApp.Repository.csproj") "Expected sibling repo git diff to include MiApp.Repository.csproj."
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot -ChangedOnly
        Assert-True ($result.ExitCode -ne 0) "Expected non-zero exit code. Output: $($result.Output)"
        Assert-True ($result.Json.changedOnly -eq $true) "Expected changedOnly true."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "no-cross-repo-compile-include").Count -eq 1) "Expected no-cross-repo-compile-include."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "new changed secret fails and output redacts value" {
    $ws = New-TestWorkspace
    try {
        & git -C $ws.RepoRoot init | Out-Null
        & git -C $ws.RepoRoot config user.email "workspace-guard@example.local" | Out-Null
        & git -C $ws.RepoRoot config user.name "Workspace Guard Test" | Out-Null
        & git -C $ws.RepoRoot add . | Out-Null
        & git -C $ws.RepoRoot commit -m "baseline" | Out-Null
        $secretValue = "abc12345"
        Set-TextFile (Join-Path $ws.RepoRoot "leaky.env") "Password=$secretValue"
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot -ChangedOnly
        Assert-True ($result.ExitCode -ne 0) "Expected secret failure."
        Assert-True (@($result.Json.violations | Where-Object rule -eq "no-versioned-secret").Count -eq 1) "Expected no-versioned-secret."
        Assert-True (-not $result.Output.Contains($secretValue)) "Expected redacted output."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "full strict historical secret is advisory until enterprise baseline" {
    $ws = New-TestWorkspace
    try {
        $secretValue = "abc12345"
        Set-TextFile (Join-Path $ws.RepoRoot "legacy.env") "Password=$secretValue"
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -eq 0) "Expected historical secret to be advisory in full strict. Output: $($result.Output)"
        Assert-True (@($result.Json.violations | Where-Object { $_.rule -eq "no-versioned-secret" -and $_.severity -eq "warning" }).Count -eq 1) "Expected warning no-versioned-secret."
        Assert-True (-not $result.Output.Contains($secretValue)) "Expected redacted output."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Test-GuardCase "secrets baseline suppresses historical finding" {
    $ws = New-TestWorkspace
    try {
        $secretValue = "abc12345"
        Set-TextFile (Join-Path $ws.RepoRoot "legacy.env") "Password=$secretValue"
        $baseline = @{
            schemaVersion = "1.0"
            entries = @(
                @{
                    rule = "no-versioned-secret"
                    file = "legacy.env"
                    owner = "security"
                    reason = "historical test fixture"
                    acceptedUntil = "2099-01-01"
                    severity = "warning"
                }
            )
        }
        Set-TextFile (Join-Path $ws.RepoRoot "openspec\context\workspace-secrets-baseline.json") ($baseline | ConvertTo-Json -Depth 5)
        $result = Invoke-WorkspaceGuard -RepoRoot $ws.RepoRoot
        Assert-True ($result.ExitCode -eq 0) "Expected baseline success. Output: $($result.Output)"
        Assert-True (@($result.Json.violations | Where-Object { $_.rule -eq "no-versioned-secret" -and $_.baseline -eq $true }).Count -eq 1) "Expected baseline hit."
        Assert-True (-not $result.Output.Contains($secretValue)) "Expected redacted output."
    }
    finally {
        Remove-Item -LiteralPath $ws.Root -Recurse -Force
    }
}

Write-Host "Workspace guard tests completed."

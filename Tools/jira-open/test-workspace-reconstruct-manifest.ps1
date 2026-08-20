$ErrorActionPreference = "Stop"

$reconstructScript = Join-Path $PSScriptRoot "workspace-reconstruct.ps1"
$manifestScript = Join-Path $PSScriptRoot "multirepo-manifest.ps1"
$validationPlanFixture = Join-Path $PSScriptRoot "fixtures\multirepo-contracts\validation-plan.valid.json"

function Assert-True {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) { throw $Message }
}

function Invoke-Git {
    param([string]$Path, [string[]]$Arguments)
    $prior = $ErrorActionPreference
    try { $ErrorActionPreference = "Continue"; $output = & git -C $Path @Arguments 2>&1; $exitCode = $LASTEXITCODE }
    finally { $ErrorActionPreference = $prior }
    if ($exitCode -ne 0) { throw "Git setup failed: $($output -join ' ')" }
    return @($output)
}

function Invoke-GitGlobal {
    param([string[]]$Arguments)
    $prior = $ErrorActionPreference
    try { $ErrorActionPreference = "Continue"; $output = & git @Arguments 2>&1; $exitCode = $LASTEXITCODE }
    finally { $ErrorActionPreference = $prior }
    if ($exitCode -ne 0) { throw "Git setup failed: $($output -join ' ')" }
    return @($output)
}

function Set-TestFile {
    param([string]$Path, [string]$Content)
    $parent = Split-Path -Parent $Path
    if (-not (Test-Path -LiteralPath $parent)) { New-Item -ItemType Directory -Path $parent -Force | Out-Null }
    Set-Content -LiteralPath $Path -Value $Content -NoNewline -Encoding utf8
}

function New-LocalRemote {
    param([string]$Root, [string]$Name)
    $bare = Join-Path $Root "$Name.remote.git"
    $seed = Join-Path $Root "$Name.seed"
    Invoke-GitGlobal @("init", "--bare", $bare) | Out-Null
    New-Item -ItemType Directory -Path $seed -Force | Out-Null
    Invoke-Git $seed @("init") | Out-Null
    Invoke-Git $seed @("config", "user.email", "reconstruct-manifest@example.invalid") | Out-Null
    Invoke-Git $seed @("config", "user.name", "Reconstruct Manifest Test") | Out-Null
    Set-TestFile (Join-Path $seed "README.md") $Name
    Invoke-Git $seed @("add", ".") | Out-Null
    Invoke-Git $seed @("commit", "-m", "initial") | Out-Null
    Invoke-Git $seed @("branch", "-M", "main") | Out-Null
    Invoke-Git $seed @("remote", "add", "origin", $bare) | Out-Null
    Invoke-Git $seed @("push", "-u", "origin", "main") | Out-Null
    return [pscustomobject]@{ bare = $bare; seed = $seed }
}

function Invoke-Manifest {
    param([string[]]$Arguments)
    $prior = $ErrorActionPreference
    try { $ErrorActionPreference = "Continue"; $output = & powershell -NoProfile -ExecutionPolicy Bypass -File $manifestScript @Arguments 2>&1; $exitCode = $LASTEXITCODE }
    finally { $ErrorActionPreference = $prior }
    if ($exitCode -ne 0) { throw "Manifest setup failed: $($output -join ' ')" }
    return (($output -join "`n") | ConvertFrom-Json)
}

function Invoke-Reconstruct {
    param([string]$RepoRoot, [string]$WorkspaceRoot, [string]$ManifestPath, [string[]]$ExtraArgs = @())
    $prior = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $output = & powershell -NoProfile -ExecutionPolicy Bypass -File $reconstructScript -RepoRoot $RepoRoot -WorkspaceRoot $WorkspaceRoot -ManifestPath $ManifestPath -ValidationPlanPath $validationPlanFixture -ToolRoot $PSScriptRoot -Output json -SkipApiValidation -NonInteractive @ExtraArgs 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally { $ErrorActionPreference = $prior }
    $text = $output -join "`n"
    return [pscustomobject]@{ exitCode = $exitCode; output = $text; json = if (-not [string]::IsNullOrWhiteSpace($text)) { $text | ConvertFrom-Json } else { $null } }
}

$root = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-reconstruct-manifest-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $root -Force | Out-Null

try {
    $required = @("DocuArchiCore", "DocuArchi.Api", "DocuArchiCore.Abstractions", "MiApp.DTOs", "MiApp.Models", "MiApp.Repository", "MiApp.Services")
    $remotes = @{}
    foreach ($name in $required) { $remotes[$name] = New-LocalRemote -Root $root -Name $name }

    $catalog = [ordered]@{
        schemaVersion = "1.0.0"; catalogVersion = "reconstruct-test"
        workspace = [ordered]@{ coordinatorRepo = "DocuArchiCore"; solutionRelativePath = "DocuArchiCore.sln" }
        repos = @(
            foreach ($name in $required) {
                [ordered]@{ name = $name; canonicalName = $name; relativePath = if ($name -eq "DocuArchiCore") { "." } else { "../$name" }; remoteUrl = $remotes[$name].bare; projectFile = "$name.csproj"; requiredForBackendBuild = $true; optional = $false; materializeOnlyOnExplicitImpact = $false; allowedBaseBranches = @("main"); validationCommands = @() }
            }
        ) + @([ordered]@{ name = "DocuArchiCore.Web"; canonicalName = "DocuArchiCore.Web"; relativePath = "../DocuArchiCore.Web"; remoteUrl = (Join-Path $root "web.remote.git"); projectFile = "DocuArchiCore.Web.csproj"; requiredForBackendBuild = $false; optional = $true; materializeOnlyOnExplicitImpact = $true; allowedBaseBranches = @("main"); validationCommands = @() })
    }
    $coreSeed = $remotes["DocuArchiCore"].seed
    Set-TestFile (Join-Path $coreSeed "openspec\context\repo-catalog.json") ($catalog | ConvertTo-Json -Depth 12)
    Set-TestFile (Join-Path $coreSeed "global.json") '{"sdk":{"version":"10.0.302"}}'
    Set-TestFile (Join-Path $coreSeed "NuGet.config") '<configuration />'
    Set-TestFile (Join-Path $coreSeed "DocuArchiCore.sln") 'Microsoft Visual Studio Solution File, Format Version 12.00'
    Invoke-Git $coreSeed @("add", ".") | Out-Null
    Invoke-Git $coreSeed @("commit", "-m", "add reconstruction fixture") | Out-Null
    Invoke-Git $coreSeed @("push", "origin", "main") | Out-Null

    $developmentRoot = Join-Path $root "development"
    New-Item -ItemType Directory -Path $developmentRoot -Force | Out-Null
    foreach ($name in $required) {
        Invoke-GitGlobal @("clone", $remotes[$name].bare, (Join-Path $developmentRoot $name)) | Out-Null
        Invoke-Git (Join-Path $developmentRoot $name) @("checkout", "main") | Out-Null
    }
    $core = Join-Path $developmentRoot "DocuArchiCore"
    $catalogPath = Join-Path $core "openspec\context\repo-catalog.json"
    $manifestPath = Join-Path $root "build-manifest.json"
    $manifest = Invoke-Manifest @("-Command", "generate", "-ManifestPath", $manifestPath, "-CatalogPath", $catalogPath, "-CoordinatorPath", $core, "-WorkspaceRoot", (Join-Path $root "unused"), "-Output", "json")
    $frozenDtoSha = [string]@((Get-Content $manifestPath -Raw | ConvertFrom-Json).repositories | Where-Object repo -eq "MiApp.DTOs")[0].sha

    Set-TestFile (Join-Path $core "development-only.txt") "do not alter"
    Set-TestFile (Join-Path $remotes["MiApp.DTOs"].seed "README.md") "advanced main"
    Invoke-Git $remotes["MiApp.DTOs"].seed @("add", ".") | Out-Null
    Invoke-Git $remotes["MiApp.DTOs"].seed @("commit", "-m", "advance after manifest") | Out-Null
    Invoke-Git $remotes["MiApp.DTOs"].seed @("push", "origin", "main") | Out-Null

    $dryRoot = Join-Path $root "integration-dry"
    $dry = Invoke-Reconstruct -RepoRoot $core -WorkspaceRoot $dryRoot -ManifestPath $manifestPath -ExtraArgs @("-DryRun")
    Assert-True ($dry.exitCode -eq 0) "Dry-run reconstruction failed: $($dry.output)"
    Assert-True ($dry.json.manifest.report.command -eq "plan") "Dry-run must request a non-mutating manifest plan."
    Assert-True (-not (Test-Path -LiteralPath $dryRoot)) "Dry-run must not create the dedicated integration workspace."

    $fakeBin = Join-Path $root "fake-bin"
    $dotnetLog = Join-Path $root "dotnet-invocations.log"
    $fakeDotnet = @'
@echo off
echo %*>> "%OPSXJ_DOTNET_LOG%"
exit /b 0
'@
    Set-TestFile (Join-Path $fakeBin "dotnet.cmd") $fakeDotnet
    $previousPath = $env:PATH
    $previousDotnetLog = $env:OPSXJ_DOTNET_LOG
    $env:PATH = "$fakeBin;$previousPath"
    $env:OPSXJ_DOTNET_LOG = $dotnetLog
    $integrationRoot = Join-Path $root "integration"
    try {
        $result = Invoke-Reconstruct -RepoRoot $core -WorkspaceRoot $integrationRoot -ManifestPath $manifestPath
    }
    finally {
        $env:PATH = $previousPath
        if ($null -eq $previousDotnetLog) { Remove-Item Env:OPSXJ_DOTNET_LOG -ErrorAction SilentlyContinue } else { $env:OPSXJ_DOTNET_LOG = $previousDotnetLog }
    }
    Assert-True ($result.exitCode -eq 0) "Managed reconstruction failed: $($result.output)"
    Assert-True ($result.json.workspaceMode -eq "MANIFEST_INTEGRATION") "Expected managed manifest workspace mode."
    Assert-True ($result.json.manifestDigest -eq $manifest.manifestDigest) "Report must retain the stable manifest digest."
    Assert-True ($result.json.integrationProfile.profileId -eq "backend-integration-release-v1") "Expected versioned integration validation profile."
    Assert-True ($result.json.validationPlan.status -eq "PASS") "Received validation plan should be accepted but not executed here."
    $dotnetInvocations = Get-Content -LiteralPath $dotnetLog -Raw
    Assert-True ($dotnetInvocations -match "restore DocuArchiCore.sln") "Integration profile must restore the declared solution."
    Assert-True ($dotnetInvocations -match "build DocuArchiCore.sln --configuration Release --no-restore") "Integration profile must build Release without a second restore."
    Assert-True (Test-Path -LiteralPath (Join-Path $integrationRoot ".opsxj-integration-workspace.json")) "Expected managed workspace marker."
    Assert-True (([string](Invoke-Git (Join-Path $integrationRoot "MiApp.DTOs") @("rev-parse", "HEAD") | Select-Object -First 1)).ToLowerInvariant() -eq $frozenDtoSha) "Integrated reconstruction did not preserve the frozen manifest SHA."
    Assert-True (Test-Path -LiteralPath (Join-Path $core "development-only.txt")) "Source development checkout was modified."
    Assert-True ((Invoke-Git $core @("status", "--porcelain")) -join "`n" -match "development-only.txt") "Source development checkout must remain dirty and untouched."
    Assert-True ($result.output -notmatch [regex]::Escape($root)) "Report must not expose temporary local paths."

    $unsafe = Invoke-Reconstruct -RepoRoot $core -WorkspaceRoot $developmentRoot -ManifestPath $manifestPath
    Assert-True ($unsafe.exitCode -ne 0) "Development workspace must be rejected."
    Assert-True (@($unsafe.json.errors | Where-Object { $_.message -match "WORKSPACE_NOT_DEDICATED" }).Count -eq 1) "Unsafe target must return an actionable dedicated-workspace error."

    Write-Output "PASS: managed manifest reconstruction preserves development, freezes heads and keeps DryRun non-mutating."
}
finally {
    Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue
}

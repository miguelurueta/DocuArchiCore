$ErrorActionPreference = "Stop"

$manifestScript = Join-Path $PSScriptRoot "multirepo-manifest.ps1"

function Assert-True {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) { throw $Message }
}

function Invoke-Git {
    param([string]$Path, [string[]]$Arguments)
    $previousPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $output = & git -C $Path @Arguments 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally { $ErrorActionPreference = $previousPreference }
    if ($exitCode -ne 0) { throw "Git test setup failed: $($output -join ' ')" }
    return @($output)
}

function Invoke-GitGlobal {
    param([string[]]$Arguments)
    $previousPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $output = & git @Arguments 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally { $ErrorActionPreference = $previousPreference }
    if ($exitCode -ne 0) { throw "Git test setup failed: $($output -join ' ')" }
    return @($output)
}

function New-RemoteRepository {
    param([string]$Root, [string]$Name)
    $bare = Join-Path $Root "$Name.remote.git"
    $seed = Join-Path $Root "$Name.seed"
    Invoke-GitGlobal -Arguments @("init", "--bare", $bare) | Out-Null
    New-Item -ItemType Directory -Path $seed -Force | Out-Null
    Invoke-Git -Path $seed -Arguments @("init") | Out-Null
    Invoke-Git -Path $seed -Arguments @("config", "user.email", "manifest-test@example.invalid") | Out-Null
    Invoke-Git -Path $seed -Arguments @("config", "user.name", "Manifest Test") | Out-Null
    Set-Content -LiteralPath (Join-Path $seed "README.md") -Value "$Name initial" -NoNewline
    Invoke-Git -Path $seed -Arguments @("add", ".") | Out-Null
    Invoke-Git -Path $seed -Arguments @("commit", "-m", "initial") | Out-Null
    Invoke-Git -Path $seed -Arguments @("branch", "-M", "main") | Out-Null
    Invoke-Git -Path $seed -Arguments @("remote", "add", "origin", $bare) | Out-Null
    Invoke-Git -Path $seed -Arguments @("push", "-u", "origin", "main") | Out-Null
    return [pscustomobject]@{ bare = $bare; seed = $seed }
}

function Invoke-Manifest {
    param([string[]]$Arguments, [switch]$ExpectFailure)
    $previousPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $output = & powershell -NoProfile -ExecutionPolicy Bypass -File $manifestScript @Arguments 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally { $ErrorActionPreference = $previousPreference }
    if (-not $ExpectFailure -and $exitCode -ne 0) { throw "Manifest command failed: $($output -join ' ')" }
    return [pscustomobject]@{ exitCode = $exitCode; output = ($output -join "`n"); json = if ($exitCode -eq 0) { (($output -join "`n") | ConvertFrom-Json) } else { $null } }
}

$root = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-manifest-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $root -Force | Out-Null

try {
    $requiredNames = @("DocuArchiCore", "DocuArchi.Api", "DocuArchiCore.Abstractions", "MiApp.DTOs", "MiApp.Models", "MiApp.Repository", "MiApp.Services")
    $remotes = @{}
    foreach ($name in $requiredNames) { $remotes[$name] = New-RemoteRepository -Root $root -Name $name }

    $developmentRoot = Join-Path $root "development"
    New-Item -ItemType Directory -Path $developmentRoot -Force | Out-Null
    foreach ($name in $requiredNames) {
        Invoke-GitGlobal -Arguments @("clone", $remotes[$name].bare, (Join-Path $developmentRoot $name)) | Out-Null
        Invoke-Git -Path (Join-Path $developmentRoot $name) -Arguments @("checkout", "main") | Out-Null
    }
    $corePath = Join-Path $developmentRoot "DocuArchiCore"
    $catalogPath = Join-Path $root "repo-catalog.json"
    $catalogRepos = foreach ($name in $requiredNames) {
        [ordered]@{
            name = $name; canonicalName = $name
            relativePath = if ($name -eq "DocuArchiCore") { "." } else { "../$name" }
            remoteUrl = $remotes[$name].bare; requiredForBackendBuild = $true; optional = $false
            allowedBaseBranches = @("main")
        }
    }
    $catalog = [ordered]@{
        schemaVersion = "1.0.0"; catalogVersion = "test"
        workspace = [ordered]@{ coordinatorRepo = "DocuArchiCore"; solutionRelativePath = "DocuArchiCore.sln" }
        repos = @($catalogRepos) + @([ordered]@{ name = "DocuArchiCore.Web"; canonicalName = "DocuArchiCore.Web"; relativePath = "../DocuArchiCore.Web"; remoteUrl = (Join-Path $root "web.remote.git"); requiredForBackendBuild = $false; optional = $true; allowedBaseBranches = @("main") })
    }
    $catalog | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $catalogPath -Encoding utf8
    $manifestPath = Join-Path $root "build-manifest.json"
    $integrationRoot = Join-Path $root "integration"

    $planned = Invoke-Manifest -Arguments @("-Command", "plan", "-ManifestPath", (Join-Path $root "does-not-exist.json"), "-CatalogPath", $catalogPath, "-WorkspaceRoot", $integrationRoot, "-CoordinatorPath", $corePath) -ExpectFailure
    Assert-True ($planned.exitCode -ne 0 -and $planned.output.Contains("OPSXJ_MULTIREPO_MANIFEST_NOT_FOUND")) "Missing manifest must fail with an actionable code."

    $generated = Invoke-Manifest -Arguments @("-Command", "generate", "-ManifestPath", $manifestPath, "-CatalogPath", $catalogPath, "-WorkspaceRoot", $integrationRoot, "-CoordinatorPath", $corePath)
    Assert-True ($generated.json.repositoryCount -eq 7) "Expected exactly seven required repositories in the final manifest."
    $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    Assert-True (@($manifest.repositories | Where-Object { $_.repo -eq "DocuArchiCore.Web" }).Count -eq 0) "Optional Web repository must not enter the final manifest."
    $pinnedSatelliteSha = [string]@($manifest.repositories | Where-Object { $_.repo -eq "MiApp.DTOs" })[0].sha

    $dryPlan = Invoke-Manifest -Arguments @("-Command", "plan", "-ManifestPath", $manifestPath, "-CatalogPath", $catalogPath, "-WorkspaceRoot", $integrationRoot, "-CoordinatorPath", $corePath)
    Assert-True ($dryPlan.json.manifestDigest -eq $generated.json.manifestDigest) "Plan must retain the generated manifest digest."
    Assert-True (-not (Test-Path -LiteralPath $integrationRoot)) "Manifest plan must not create the integration workspace."

    Set-Content -LiteralPath (Join-Path $remotes["MiApp.DTOs"].seed "README.md") -Value "MiApp.DTOs advanced" -NoNewline
    Invoke-Git -Path $remotes["MiApp.DTOs"].seed -Arguments @("add", ".") | Out-Null
    Invoke-Git -Path $remotes["MiApp.DTOs"].seed -Arguments @("commit", "-m", "advance main") | Out-Null
    Invoke-Git -Path $remotes["MiApp.DTOs"].seed -Arguments @("push", "origin", "main") | Out-Null

    $materialized = Invoke-Manifest -Arguments @("-Command", "materialize", "-ManifestPath", $manifestPath, "-CatalogPath", $catalogPath, "-WorkspaceRoot", $integrationRoot, "-CoordinatorPath", $corePath)
    $materializedSatellite = @($materialized.json.heads | Where-Object { $_.repo -eq "MiApp.DTOs" })[0]
    Assert-True ([string]$materializedSatellite.sha -eq $pinnedSatelliteSha) "Materialization must checkout the pinned SHA after main advances."
    Assert-True (([string](Invoke-Git -Path (Join-Path $integrationRoot "MiApp.DTOs") -Arguments @("rev-parse", "HEAD") | Select-Object -First 1)).ToLowerInvariant() -eq $pinnedSatelliteSha) "Materialized checkout did not retain the frozen satellite SHA."

    $unsafe = Invoke-Manifest -Arguments @("-Command", "materialize", "-ManifestPath", $manifestPath, "-CatalogPath", $catalogPath, "-WorkspaceRoot", $developmentRoot, "-CoordinatorPath", $corePath) -ExpectFailure
    Assert-True ($unsafe.exitCode -ne 0 -and $unsafe.output.Contains("OPSXJ_MULTIREPO_MANIFEST_WORKSPACE_NOT_DEDICATED")) "Development workspace must be rejected as a materialization target."

    $manifest.repositories[0].sha = ("f" * 40)
    $manifest | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $manifestPath -Encoding utf8
    $invalid = Invoke-Manifest -Arguments @("-Command", "materialize", "-ManifestPath", $manifestPath, "-CatalogPath", $catalogPath, "-WorkspaceRoot", $integrationRoot, "-CoordinatorPath", $corePath) -ExpectFailure
    Assert-True ($invalid.exitCode -ne 0 -and $invalid.output.Contains("OPSXJ_MULTIREPO_MANIFEST_SHA_UNREACHABLE")) "Invalid manifest SHA must fail before a build can run."

    Write-Output "PASS: immutable seven-repository manifest generation, plan and dedicated pinned materialization."
}
finally {
    Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue
}

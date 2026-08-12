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
    finally {
        $ErrorActionPreference = $previousPreference
    }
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
    finally {
        $ErrorActionPreference = $previousPreference
    }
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
    Invoke-Git -Path $seed -Arguments @("config", "user.email", "manifest-test@example.local") | Out-Null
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
    param([string[]]$Arguments)
    $output = & powershell -NoProfile -ExecutionPolicy Bypass -File $manifestScript @Arguments 2>&1
    if ($LASTEXITCODE -ne 0) { throw "Manifest command failed: $($output -join ' ')" }
    return (($output -join "`n") | ConvertFrom-Json)
}

$root = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-manifest-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $root -Force | Out-Null

try {
    $coreRemote = New-RemoteRepository -Root $root -Name "DocuArchiCore"
    $satelliteRemote = New-RemoteRepository -Root $root -Name "MiApp.DTOs"
    $workspace = Join-Path $root "workspace"
    New-Item -ItemType Directory -Path $workspace -Force | Out-Null
    $corePath = Join-Path $workspace "DocuArchiCore"
    $satellitePath = Join-Path $workspace "MiApp.DTOs"
    Invoke-GitGlobal -Arguments @("clone", $coreRemote.bare, $corePath) | Out-Null
    Invoke-GitGlobal -Arguments @("clone", $satelliteRemote.bare, $satellitePath) | Out-Null
    Invoke-Git -Path $corePath -Arguments @("checkout", "main") | Out-Null
    Invoke-Git -Path $satellitePath -Arguments @("checkout", "main") | Out-Null

    $catalogPath = Join-Path $root "repo-catalog.json"
    $catalog = [ordered]@{
        schemaVersion = "1.0.0"
        catalogVersion = "test"
        workspace = [ordered]@{ coordinatorRepo = "DocuArchiCore"; solutionRelativePath = "DocuArchiCore.sln" }
        repos = @(
            [ordered]@{ name = "DocuArchiCore"; canonicalName = "DocuArchiCore"; relativePath = "."; remoteUrl = $coreRemote.bare; requiredForBackendBuild = $true },
            [ordered]@{ name = "MiApp.DTOs"; canonicalName = "MiApp.DTOs"; relativePath = "../MiApp.DTOs"; remoteUrl = $satelliteRemote.bare; requiredForBackendBuild = $true },
            [ordered]@{ name = "DocuArchiCore.Web"; canonicalName = "DocuArchiCore.Web"; relativePath = "../DocuArchiCore.Web"; remoteUrl = (Join-Path $root "web.remote.git"); requiredForBackendBuild = $false }
        )
    }
    $catalog | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $catalogPath -Encoding utf8
    $manifestPath = Join-Path $root "build-manifest.json"

    $generated = Invoke-Manifest -Arguments @("-Command", "generate", "-ManifestPath", $manifestPath, "-CatalogPath", $catalogPath, "-WorkspaceRoot", $workspace, "-CoordinatorPath", $corePath)
    Assert-True ($generated.repositoryCount -eq 2) "Expected only the two required repositories in the manifest."
    $manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
    Assert-True (@($manifest.repositories | Where-Object { $_.repo -eq "DocuArchiCore.Web" }).Count -eq 0) "Optional Web repository must not enter the manifest."
    $pinnedSatelliteSha = [string]@($manifest.repositories | Where-Object { $_.repo -eq "MiApp.DTOs" })[0].sha

    Set-Content -LiteralPath (Join-Path $satelliteRemote.seed "README.md") -Value "MiApp.DTOs advanced" -NoNewline
    Invoke-Git -Path $satelliteRemote.seed -Arguments @("add", ".") | Out-Null
    Invoke-Git -Path $satelliteRemote.seed -Arguments @("commit", "-m", "advance main") | Out-Null
    Invoke-Git -Path $satelliteRemote.seed -Arguments @("push", "origin", "main") | Out-Null

    $materialized = Invoke-Manifest -Arguments @("-Command", "materialize", "-ManifestPath", $manifestPath, "-CatalogPath", $catalogPath, "-WorkspaceRoot", $workspace, "-CoordinatorPath", $corePath)
    $materializedSatellite = @($materialized.heads | Where-Object { $_.repo -eq "MiApp.DTOs" })[0]
    Assert-True ([string]$materializedSatellite.sha -eq $pinnedSatelliteSha) "Materialization must checkout the pinned SHA after main advances."

    $manifest.repositories[0].sha = "not-a-sha"
    $manifest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $manifestPath -Encoding utf8
    $previousPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $invalidOutput = & powershell -NoProfile -ExecutionPolicy Bypass -File $manifestScript -Command validate -ManifestPath $manifestPath -CatalogPath $catalogPath -WorkspaceRoot $workspace -CoordinatorPath $corePath 2>&1 | Out-String
        $invalidExitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousPreference
    }
    Assert-True ($invalidExitCode -ne 0) "Invalid manifest SHA must fail before materialization."
    Assert-True ($invalidOutput.Contains("OPSXJ_MULTIREPO_MANIFEST_INVALID")) "Invalid manifest error must be classified."

    Write-Output "PASS: immutable multi-repo manifest generation, validation and pinned checkout."
}
finally {
    Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue
}

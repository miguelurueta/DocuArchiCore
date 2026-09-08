param(
    [Parameter(Mandatory=$true)][string]$ManifestPath,
    [Parameter(Mandatory=$true)][string]$WorkspaceRoot,
    [string]$ValidationPlanPath = "",
    [string]$RepoRoot = "",
    [ValidateSet("human","json")][string]$Output = "json"
)

$ErrorActionPreference = "Stop"
if ([string]::IsNullOrWhiteSpace($RepoRoot)) { $RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot) }
$RepoRoot = [IO.Path]::GetFullPath($RepoRoot)
. (Join-Path $PSScriptRoot "multirepo-contracts.ps1")

function Read-Json([string]$Path, [string]$Name) {
    if (-not (Test-Path -LiteralPath $Path)) { throw "OPSXJ_CI_VALIDATE_INPUT_MISSING: $Name not found. Next action: provide the versioned contract path." }
    try { return Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json }
    catch { throw "OPSXJ_CI_VALIDATE_INPUT_INVALID: $Name is invalid JSON. Next action: repair the contract fixture." }
}

function Get-LockFileIdentities {
    param([string]$IntegrationRepoRoot)

    if (-not (Test-Path -LiteralPath $IntegrationRepoRoot -PathType Container)) {
        throw "OPSXJ_CI_VALIDATE_WORKSPACE_INVALID: the materialized coordinator repository is missing. Next action: reconstruct the manifest workspace before validation."
    }

    $prefix = [IO.Path]::GetFullPath($IntegrationRepoRoot).TrimEnd([IO.Path]::DirectorySeparatorChar, [IO.Path]::AltDirectorySeparatorChar)
    $locks = Get-ChildItem -LiteralPath $prefix -Filter "packages.lock.json" -File -Recurse |
        Where-Object { $_.FullName -notmatch "[\\/](bin|obj|\\.git)[\\/]" } |
        Sort-Object FullName

    return @($locks | ForEach-Object {
            $relativePath = $_.FullName.Substring($prefix.Length).TrimStart([IO.Path]::DirectorySeparatorChar, [IO.Path]::AltDirectorySeparatorChar).Replace("\\", "/")
            [pscustomobject]@{
                path = $relativePath
                sha256 = ((Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash).ToLowerInvariant()
            }
        })
}

$manifestFull = if ([IO.Path]::IsPathRooted($ManifestPath)) { [IO.Path]::GetFullPath($ManifestPath) } else { [IO.Path]::GetFullPath((Join-Path $RepoRoot $ManifestPath)) }
$catalog = Read-Json (Join-Path $RepoRoot "openspec/context/repo-catalog.json") "repo catalog"
$manifest = Read-Json $manifestFull "build manifest"
$manifestCheck = Assert-BuildManifestContract -Manifest $manifest -Catalog $catalog
$integrationProfile = Read-Json (Join-Path $RepoRoot "Tools/jira-open/integration-validation-profile.json") "integration validation profile"
[void](Assert-IntegrationValidationProfileContract $integrationProfile)
$planFull = if ([string]::IsNullOrWhiteSpace($ValidationPlanPath)) { Join-Path (Split-Path $manifestFull) "validation-plan.json" } elseif ([IO.Path]::IsPathRooted($ValidationPlanPath)) { [IO.Path]::GetFullPath($ValidationPlanPath) } else { [IO.Path]::GetFullPath((Join-Path $RepoRoot $ValidationPlanPath)) }
$plan = Read-Json $planFull "validation plan"
[void](Assert-ValidationPlanContract $plan)
$profiles = @($plan.profiles | ForEach-Object { [string]$_ } | Sort-Object -Unique)
$heads = @($manifest.coordinator) + @($manifest.repositories)
$materializedHeads = @($heads | ForEach-Object { [pscustomobject]@{ repo=[string]$_.repo; sha=[string]$_.sha } })
$started = Get-Date
$startedIso = $started.ToUniversalTime().ToString([Globalization.CultureInfo]::InvariantCulture)
$durationMs = [int](((Get-Date) - $started).TotalMilliseconds)
$results = New-Object System.Collections.Generic.List[object]
$commands = New-Object System.Collections.Generic.List[string]
$lockFiles = @()
foreach ($selectedProfile in $profiles) {
    $status = "PASS"; $message = "Profile declared and accepted for local preflight."
    if ($selectedProfile -eq "docs") { $message = "Structural/docs validation only; build and restore are intentionally not run." }
    if ($selectedProfile -eq "opsxj") { $message = "OPSXJ checks are selected by the received validation plan; no fixed suite is assumed." }
    if ($selectedProfile -eq "e2e-node") { $message = "Node E2E profile is isolated from live API, database and secrets." }
    if ($selectedProfile -eq "backend") {
        $integrationRepoRoot = Join-Path $WorkspaceRoot "DocuArchiCore"
        if (-not (Test-Path -LiteralPath $integrationRepoRoot -PathType Container)) {
            throw "OPSXJ_CI_VALIDATE_WORKSPACE_INVALID: DocuArchiCore was not found under WorkspaceRoot. Next action: reconstruct the manifest workspace before validation."
        }
        Push-Location $integrationRepoRoot
        try {
            $restoreOutput = & dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config 2>&1
            if ($LASTEXITCODE -ne 0) {
                throw "OPSXJ_CI_VALIDATE_LOCKED_RESTORE_FAILED: canonical locked restore failed. Next action: update the affected lock file intentionally or repair the authorized NuGet source configuration."
            }
        }
        finally {
            Pop-Location
        }
        [void]$commands.Add([string]$integrationProfile.restore.command)
        $lockFiles = @(Get-LockFileIdentities -IntegrationRepoRoot $integrationRepoRoot)
        $message = "Canonical locked restore completed using NuGet.config."
    }
    [void]($results.Add([pscustomobject]@{ profile=$selectedProfile; status=$status; message=$message }))
}
$report = [ordered]@{}
$report.schemaVersion = 1
$report.origin = "local_preflight"
$report.validationUnitId = [string]$plan.validationUnitId
$report.functionalSha = [string]$plan.functionalSha
$report.manifestDigest = [string]$manifestCheck.digest
$report.materializedHeads = $materializedHeads
$report.classifierVersion = [string]$plan.classifierVersion
$report.profile = @($profiles)
$report.SDK = "from global.json"
$report.commands = @($commands.ToArray())
$report.lockFiles = @($lockFiles)
$report.startedAt = $startedIso
$report.duration = $durationMs
$report.requiredChecks = @($plan.requiredChecks)
$report.results = @($results.ToArray())
$report.warnings = @()
$report.failureCode = ""
if ($Output -eq "json") { $report | ConvertTo-Json -Depth 12 } else { "PASS local_preflight"; "Profiles: $($profiles -join ', ')" }
exit 0

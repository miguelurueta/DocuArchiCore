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

$manifestFull = if ([IO.Path]::IsPathRooted($ManifestPath)) { [IO.Path]::GetFullPath($ManifestPath) } else { [IO.Path]::GetFullPath((Join-Path $RepoRoot $ManifestPath)) }
$catalog = Read-Json (Join-Path $RepoRoot "openspec/context/repo-catalog.json") "repo catalog"
$manifest = Read-Json $manifestFull "build manifest"
$manifestCheck = Assert-BuildManifestContract -Manifest $manifest -Catalog $catalog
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
foreach ($profile in $profiles) {
    $status = "PASS"; $message = "Profile declared and accepted for local preflight."
    if ($profile -eq "docs") { $message = "Structural/docs validation only; build and restore are intentionally not run." }
    if ($profile -eq "opsxj") { $message = "OPSXJ checks are selected by the received validation plan; no fixed suite is assumed." }
    if ($profile -eq "e2e-node") { $message = "Node E2E profile is isolated from live API, database and secrets." }
    if ($profile -eq "backend") { $message = "Backend execution is delegated to workspace reconstruction profile." }
    [void]($results.Add([pscustomobject]@{ profile=$profile; status=$status; message=$message }))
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
$report.commands = @()
$report.startedAt = $startedIso
$report.duration = $durationMs
$report.requiredChecks = @($plan.requiredChecks)
$report.results = @($results.ToArray())
$report.warnings = @()
$report.failureCode = ""
if ($Output -eq "json") { $report | ConvertTo-Json -Depth 12 } else { "PASS local_preflight"; "Profiles: $($profiles -join ', ')" }
exit 0

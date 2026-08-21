param(
    [Parameter(Mandatory=$true)][string]$ManifestPath,
    [string]$BaseSha = "",
    [string]$HeadSha = "",
    [ValidateSet("pull_request", "push", "workflow_dispatch")][string]$EventName = "pull_request",
    [string[]]$FullChangedFiles = @(),
    [string]$FullChangedFilesPath = "",
    [string[]]$PostSnapshotChangedFiles = @(),
    [string]$PostSnapshotChangedFilesPath = "",
    [string]$AttestationPath = "",
    [string]$RepoRoot = "",
    [ValidateSet("json", "github")][string]$Output = "json",
    [string]$GithubOutputPath = $env:GITHUB_OUTPUT
)

$ErrorActionPreference = "Stop"
$classifierVersion = "2.0"
$postSnapshotAllowlist = @(
    "Docs/**",
    "docs/**",
    "openspec/**/validation-evidence.json",
    "openspec/changes/archive/**"
)

if ([string]::IsNullOrWhiteSpace($RepoRoot)) {
    $RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
}
$RepoRoot = [IO.Path]::GetFullPath($RepoRoot)
. (Join-Path $PSScriptRoot "multirepo-contracts.ps1")

function Read-ChangedPaths {
    param([string[]]$Values, [string]$Path)

    $paths = New-Object System.Collections.Generic.List[string]
    foreach ($raw in @($Values)) {
        # Windows PowerShell may serialize an array passed through a child
        # process as one comma-delimited value. Paths cannot contain commas in
        # this contract, so normalize both invocation forms identically.
        foreach ($piece in @(([string]$raw -split ","))) {
            $value = ([string]$piece).Trim().Replace("\\", "/")
            if (-not [string]::IsNullOrWhiteSpace($value)) { [void]$paths.Add($value) }
        }
    }
    if (-not [string]::IsNullOrWhiteSpace($Path) -and (Test-Path -LiteralPath $Path)) {
        foreach ($raw in @(Get-Content -LiteralPath $Path)) {
            $value = ([string]$raw).Trim().Replace("\\", "/")
            if (-not [string]::IsNullOrWhiteSpace($value)) { [void]$paths.Add($value) }
        }
    }
    return @($paths | Sort-Object -Unique)
}

function Test-Sha {
    param([string]$Value)
    return -not [string]::IsNullOrWhiteSpace($Value) -and $Value -match "^[0-9a-fA-F]{40}$"
}

function Test-PostSnapshotAllowlist {
    param([string[]]$Paths)

    if (@($Paths).Count -eq 0) { return $false }
    foreach ($path in @($Paths)) {
        $normalized = ([string]$path).Replace("\\", "/")
        $allowed = $normalized -like "Docs/*" -or
            $normalized -like "docs/*" -or
            $normalized -like "openspec/changes/archive/*" -or
            $normalized -match "^openspec/.+/validation-evidence\.json$"
        if (-not $allowed) { return $false }
    }
    return $true
}

function Get-RequiredChecks {
    param([string[]]$Profiles)

    $checks = New-Object System.Collections.Generic.List[string]
    foreach ($profile in @($Profiles)) {
        switch ($profile) {
            "backend" { [void]$checks.Add("backend-build") }
            "opsxj" { [void]$checks.Add("opsxj-tests") }
            "e2e-node" { [void]$checks.Add("node-e2e") }
            "docs" { [void]$checks.Add("docs-structure") }
        }
    }
    return @($checks | Sort-Object -Unique)
}

function New-BlockedPlan {
    param(
        [string]$Reason,
        [string]$FailureCode,
        [string[]]$ChangedPaths = @(),
        [string[]]$PostPaths = @()
    )

    return [ordered]@{
        schemaVersion = 1
        status = "blocked"
        decision = "blocked"
        reason = $Reason
        failureCode = $FailureCode
        classifierVersion = $classifierVersion
        eventName = $EventName
        baseSha = $BaseSha.ToLowerInvariant()
        headSha = $HeadSha.ToLowerInvariant()
        functionalSha = ""
        manifestDigest = ""
        validationUnitId = ""
        profiles = @()
        requiredChecks = @()
        postSnapshotAllowlist = @($postSnapshotAllowlist)
        changedPaths = @($ChangedPaths)
        postSnapshotChangedPaths = @($PostPaths)
        requiresHeavyValidation = $false
        reusedRemoteAttestation = $false
    }
}

function Write-Plan {
    param([object]$Plan)

    if ($Output -eq "github") {
        if ([string]::IsNullOrWhiteSpace($GithubOutputPath)) {
            throw "GITHUB_OUTPUT is not available."
        }
        $json = $Plan | ConvertTo-Json -Depth 12 -Compress
        $bytes = [Text.Encoding]::UTF8.GetBytes($json)
        $base64 = [Convert]::ToBase64String($bytes)
        $lines = @(
            "plan_base64=$base64",
            "status=$($Plan.status)",
            "decision=$($Plan.decision)",
            "reason=$($Plan.reason)",
            "failure_code=$($Plan.failureCode)",
            "validation_unit_id=$($Plan.validationUnitId)",
            "requires_heavy_validation=$($Plan.requiresHeavyValidation.ToString().ToLowerInvariant())",
            "reused_remote_attestation=$($Plan.reusedRemoteAttestation.ToString().ToLowerInvariant())",
            "required_checks=$(@($Plan.requiredChecks) -join ',')"
        )
        $utf8NoBom = [Text.UTF8Encoding]::new($false)
        [IO.File]::AppendAllText($GithubOutputPath, (($lines -join [Environment]::NewLine) + [Environment]::NewLine), $utf8NoBom)
        return
    }

    $Plan | ConvertTo-Json -Depth 12
}

$fullPaths = Read-ChangedPaths -Values $FullChangedFiles -Path $FullChangedFilesPath
$postPaths = Read-ChangedPaths -Values $PostSnapshotChangedFiles -Path $PostSnapshotChangedFilesPath
if (-not (Test-Sha $BaseSha) -or -not (Test-Sha $HeadSha)) {
    Write-Plan (New-BlockedPlan -Reason "sha_unverifiable" -FailureCode "OPSXJ_PLAN_SHA_UNVERIFIABLE" -ChangedPaths $fullPaths -PostPaths $postPaths)
    exit 0
}
if ($EventName -eq "workflow_dispatch" -and @($fullPaths).Count -eq 0) {
    Write-Plan (New-BlockedPlan -Reason "workflow_dispatch_requires_explicit_paths" -FailureCode "OPSXJ_PLAN_RANGE_UNAVAILABLE" -ChangedPaths $fullPaths -PostPaths $postPaths)
    exit 0
}
if (@($fullPaths).Count -eq 0) {
    Write-Plan (New-BlockedPlan -Reason "changed_paths_unavailable" -FailureCode "OPSXJ_PLAN_RANGE_UNAVAILABLE" -ChangedPaths $fullPaths -PostPaths $postPaths)
    exit 0
}

try {
    if (-not (Test-Path -LiteralPath $ManifestPath)) { throw "manifest not found" }
    $manifest = Get-Content -LiteralPath $ManifestPath -Raw | ConvertFrom-Json
    $catalog = Get-Content -LiteralPath (Join-Path $RepoRoot "openspec/context/repo-catalog.json") -Raw | ConvertFrom-Json
    $manifestCheck = Assert-BuildManifestContract -Manifest $manifest -Catalog $catalog
}
catch {
    Write-Plan (New-BlockedPlan -Reason "manifest_invalid_or_unavailable" -FailureCode "OPSXJ_PLAN_MANIFEST_INVALID" -ChangedPaths $fullPaths -PostPaths $postPaths)
    exit 0
}

$profiles = @(Get-ContractChangeClassification $fullPaths)
$functionalSha = [string]$manifest.coordinator.sha
$profileIdentity = @($profiles | Sort-Object) -join "+"
$validationUnitId = Get-ValidationUnitId -FunctionalSha $functionalSha -Manifest $manifest -Profile $profileIdentity -ClassifierVersion $classifierVersion
$requiredChecks = Get-RequiredChecks $profiles
$hasFunctionalProfile = @($profiles | Where-Object { $_ -ne "docs" }).Count -gt 0
$attestation = $null
$attestationCompatible = $false

if (-not [string]::IsNullOrWhiteSpace($AttestationPath) -and (Test-Path -LiteralPath $AttestationPath)) {
    try {
        $attestation = Get-Content -LiteralPath $AttestationPath -Raw | ConvertFrom-Json
        [void](Assert-ValidationAttestationContract -Attestation $attestation -ExpectedValidationUnitId $validationUnitId)
        $attestationCompatible = [string]$attestation.conclusion -eq "success" -and
            [string]$attestation.functionalSha -eq $functionalSha -and
            [string]$attestation.manifestDigest -eq [string]$manifestCheck.digest
    }
    catch {
        $attestationCompatible = $false
    }
}

if ($attestationCompatible -and (Test-PostSnapshotAllowlist $postPaths)) {
    $plan = [ordered]@{
        schemaVersion = 1
        status = "ready"
        decision = "reuse_attestation"
        reason = "compatible_remote_attestation_with_allowlisted_evidence"
        failureCode = ""
        classifierVersion = $classifierVersion
        eventName = $EventName
        baseSha = $BaseSha.ToLowerInvariant()
        headSha = $HeadSha.ToLowerInvariant()
        functionalSha = $functionalSha
        manifestDigest = [string]$manifestCheck.digest
        validationUnitId = $validationUnitId
        profiles = @($profiles)
        requiredChecks = @("attestation-gate", "docs-structure")
        attestedRequiredChecks = @(Get-RequiredChecks @($attestation.profiles))
        postSnapshotAllowlist = @($postSnapshotAllowlist)
        changedPaths = @($fullPaths)
        postSnapshotChangedPaths = @($postPaths)
        requiresHeavyValidation = $false
        reusedRemoteAttestation = $true
        attestationRunId = [string]$attestation.runId
    }
    Write-Plan $plan
    exit 0
}

if (-not $hasFunctionalProfile) {
    Write-Plan (New-BlockedPlan -Reason "compatible_remote_attestation_required" -FailureCode "OPSXJ_PLAN_ATTESTATION_REQUIRED" -ChangedPaths $fullPaths -PostPaths $postPaths)
    exit 0
}

$plan = [ordered]@{
    schemaVersion = 1
    status = "ready"
    decision = "validate_new_unit"
    reason = "functional_snapshot_requires_remote_attestation"
    failureCode = ""
    classifierVersion = $classifierVersion
    eventName = $EventName
    baseSha = $BaseSha.ToLowerInvariant()
    headSha = $HeadSha.ToLowerInvariant()
    functionalSha = $functionalSha
    manifestDigest = [string]$manifestCheck.digest
    validationUnitId = $validationUnitId
    profiles = @($profiles)
    requiredChecks = @($requiredChecks)
    postSnapshotAllowlist = @($postSnapshotAllowlist)
    changedPaths = @($fullPaths)
    postSnapshotChangedPaths = @($postPaths)
    requiresHeavyValidation = $true
    reusedRemoteAttestation = $false
}
Write-Plan $plan

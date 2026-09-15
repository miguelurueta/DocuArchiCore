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
    [switch]$ArchiveEvidence,
    [string]$RepoRoot = "",
    [ValidateSet("json", "github")][string]$Output = "json",
    [string]$GithubOutputPath = $env:GITHUB_OUTPUT
)

$ErrorActionPreference = "Stop"
$classifierVersion = "2.1"
$postSnapshotAllowlist = @(
    "Docs/**",
    "docs/**",
    "openspec/**/validation-evidence.json",
    "openspec/**/architecture-review.json",
    "openspec/**/operationalSnapshot.json",
    "openspec/**/flow-metrics.json",
    "openspec/**/orchestration-state.json",
    "openspec/**/sync.md",
    "openspec/changes/archive/**",
    "openspec/specs/*/spec.md (archive sync only)"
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
    param([string[]]$Paths, [switch]$ArchiveEvidence)

    if (@($Paths).Count -eq 0) { return $false }
    foreach ($path in @($Paths)) {
        $normalized = ([string]$path).Replace("\\", "/")
        $allowed = $normalized -like "Docs/*" -or
            $normalized -like "docs/*" -or
            $normalized -like "openspec/changes/archive/*" -or
            ($ArchiveEvidence -and $normalized -match "^openspec/specs/[^/]+/spec\.md$") -or
            $normalized -match "^openspec/.+/(validation-evidence|architecture-review|operationalSnapshot|flow-metrics|orchestration-state)\.json$" -or
            $normalized -match "^openspec/.+/sync\.md$"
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
        [string[]]$PostPaths = @(),
        [string]$FunctionalSha = "",
        [string]$ManifestDigest = "",
        [string]$ValidationUnitId = "",
        [string[]]$Profiles = @(),
        [string[]]$RequiredChecks = @(),
        [array]$MaterializedHeads = @()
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
        functionalSha = $FunctionalSha
        manifestDigest = $ManifestDigest
        validationUnitId = $ValidationUnitId
        profiles = @($Profiles)
        requiredChecks = @($RequiredChecks)
        materializedHeads = @($MaterializedHeads)
        postSnapshotAllowlist = @($postSnapshotAllowlist)
        changedPaths = @($ChangedPaths)
        postSnapshotChangedPaths = @($PostPaths)
        archiveEvidence = [bool]$ArchiveEvidence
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
$archiveProfileValues = if ($null -ne $manifest.PSObject.Properties["validationProfiles"]) { @($manifest.validationProfiles) } else { @() }
$archiveProfiles = @($archiveProfileValues | ForEach-Object { ([string]$_).Trim().ToLowerInvariant() } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Sort-Object -Unique)
$allowedProfiles = @("backend", "docs", "e2e-node", "opsxj")
$invalidArchiveProfiles = @($archiveProfiles | Where-Object { $_ -notin $allowedProfiles })
$referencedAttestation = $null
if ($ArchiveEvidence) {
    if ([string]::IsNullOrWhiteSpace($AttestationPath) -or -not (Test-Path -LiteralPath $AttestationPath)) {
        if ($archiveProfiles.Count -eq 0 -or $invalidArchiveProfiles.Count -gt 0) {
            $failureCode = if ($invalidArchiveProfiles.Count -gt 0) { "OPSXJ_PLAN_ARCHIVE_PROFILE_IDENTITY_INVALID" } else { "OPSXJ_PLAN_ARCHIVE_PROFILE_IDENTITY_MISSING" }
            Write-Plan (New-BlockedPlan -Reason "archive_requires_manifest_profile_identity" -FailureCode $failureCode -ChangedPaths $fullPaths -PostPaths $postPaths -FunctionalSha $functionalSha -ManifestDigest ([string]$manifestCheck.digest))
            exit 0
        }
        # Archive diffs are intentionally documentation-only. The profiles of
        # the functional snapshot therefore come from the immutable manifest,
        # allowing a missing state.runId to locate its attestation by unit ID.
        $profiles = @($archiveProfiles)
    }
    else {
        try {
            $referencedAttestation = Get-Content -LiteralPath $AttestationPath -Raw | ConvertFrom-Json
            [void](Assert-ValidationAttestationContract -Attestation $referencedAttestation -ExpectedValidationUnitId "" -RequireGateSchema)
            if ([string]$referencedAttestation.conclusion -ne "success" -or
                [string]$referencedAttestation.functionalSha -ne $functionalSha -or
                [string]$referencedAttestation.manifestDigest -ne [string]$manifestCheck.digest) {
                throw "OPSXJ_PLAN_ARCHIVE_ATTESTATION_INCOMPATIBLE: archive reference does not match its immutable manifest."
            }
            $profiles = @($referencedAttestation.profiles | ForEach-Object { [string]$_ } | Sort-Object -Unique)
            # validationProfiles is a recovery hint used only when state.runId is
            # unavailable. A referenced schema-2 attestation is authoritative for
            # the profiles actually selected and completed for the immutable unit.
            # Its manifest digest, functional SHA, heads and successful checks are
            # still verified below before reuse is authorized.
        }
        catch {
            $failureCode = if ($_.Exception.Message -match "OPSXJ_[A-Z_]+") { $Matches[0] } else { "OPSXJ_PLAN_ARCHIVE_ATTESTATION_INVALID" }
            Write-Plan (New-BlockedPlan -Reason "archive_referenced_attestation_invalid" -FailureCode $failureCode -ChangedPaths $fullPaths -PostPaths $postPaths -FunctionalSha $functionalSha -ManifestDigest ([string]$manifestCheck.digest))
            exit 0
        }
    }
}
$profileIdentity = @($profiles | Sort-Object) -join "+"
$validationUnitId = Get-ValidationUnitId -FunctionalSha $functionalSha -Manifest $manifest -Profile $profileIdentity -ClassifierVersion $classifierVersion
$requiredChecks = Get-RequiredChecks $profiles
$materializedHeads = @(Get-ManifestMaterializedHeads -Manifest $manifest)
$hasFunctionalProfile = @($profiles | Where-Object { $_ -ne "docs" }).Count -gt 0
$archiveAttestationMissing = $ArchiveEvidence -and ([string]::IsNullOrWhiteSpace($AttestationPath) -or -not (Test-Path -LiteralPath $AttestationPath))
if ($archiveAttestationMissing) {
    Write-Plan (New-BlockedPlan -Reason "archive_requires_referenced_remote_attestation" -FailureCode "OPSXJ_PLAN_ARCHIVE_ATTESTATION_MISSING" -ChangedPaths $fullPaths -PostPaths $postPaths -FunctionalSha $functionalSha -ManifestDigest ([string]$manifestCheck.digest) -ValidationUnitId $validationUnitId -Profiles $profiles -RequiredChecks $requiredChecks -MaterializedHeads $materializedHeads)
    exit 0
}
$attestation = $null
$attestationCompatible = $false

if (-not [string]::IsNullOrWhiteSpace($AttestationPath) -and (Test-Path -LiteralPath $AttestationPath)) {
    try {
        $attestation = if ($null -ne $referencedAttestation) { $referencedAttestation } else { Get-Content -LiteralPath $AttestationPath -Raw | ConvertFrom-Json }
        [void](Assert-ValidationAttestationContract -Attestation $attestation -ExpectedValidationUnitId $validationUnitId -RequireGateSchema)
        $attestationProfiles = @($attestation.profiles | ForEach-Object { [string]$_ } | Sort-Object -Unique)
        $expectedProfiles = @($profiles | ForEach-Object { [string]$_ } | Sort-Object -Unique)
        $attestationHeads = @($attestation.materializedHeads | ForEach-Object { "{0}:{1}" -f ([string]$_.repo).ToLowerInvariant(), ([string]$_.sha).ToLowerInvariant() } | Sort-Object)
        $expectedHeads = @($materializedHeads | ForEach-Object { "{0}:{1}" -f ([string]$_.repo).ToLowerInvariant(), ([string]$_.sha).ToLowerInvariant() } | Sort-Object)
        $attestationCompatible = [string]$attestation.conclusion -eq "success" -and
            [string]$attestation.functionalSha -eq $functionalSha -and
            [string]$attestation.manifestDigest -eq [string]$manifestCheck.digest -and
            @((Compare-Object -ReferenceObject $expectedProfiles -DifferenceObject $attestationProfiles)).Count -eq 0 -and
            @((Compare-Object -ReferenceObject $expectedHeads -DifferenceObject $attestationHeads)).Count -eq 0
    }
    catch {
        $attestationCompatible = $false
    }
}

if (@($postPaths).Count -gt 0 -and -not (Test-PostSnapshotAllowlist -Paths $postPaths -ArchiveEvidence:$ArchiveEvidence)) {
    Write-Plan (New-BlockedPlan -Reason "functional_change_after_attestation_snapshot" -FailureCode "OPSXJ_PLAN_POST_SNAPSHOT_NOT_ALLOWLISTED" -ChangedPaths $fullPaths -PostPaths $postPaths)
    exit 0
}

if ($attestationCompatible -and (Test-PostSnapshotAllowlist -Paths $postPaths -ArchiveEvidence:$ArchiveEvidence)) {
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
        requiredChecks = @($requiredChecks)
        attestedRequiredChecks = @($attestation.requiredChecks)
        materializedHeads = @($materializedHeads)
        postSnapshotAllowlist = @($postSnapshotAllowlist)
        changedPaths = @($fullPaths)
        postSnapshotChangedPaths = @($postPaths)
        archiveEvidence = [bool]$ArchiveEvidence
        requiresHeavyValidation = $false
        reusedRemoteAttestation = $true
        attestationRunId = [string]$attestation.runId
    }
    Write-Plan $plan
    exit 0
}

$plan = [ordered]@{
    schemaVersion = 1
    status = "ready"
    decision = "validate_new_unit"
    reason = if ($hasFunctionalProfile) { "functional_snapshot_requires_remote_attestation" } else { "documentation_snapshot_requires_remote_attestation" }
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
    materializedHeads = @($materializedHeads)
    postSnapshotAllowlist = @($postSnapshotAllowlist)
    changedPaths = @($fullPaths)
    postSnapshotChangedPaths = @($postPaths)
    archiveEvidence = [bool]$ArchiveEvidence
    requiresHeavyValidation = $true
    reusedRemoteAttestation = $false
}
Write-Plan $plan

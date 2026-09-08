param(
    [Parameter(Mandatory=$true)][string]$PlanPath,
    [string]$AttestationPath = "",
    [string]$RemoteRunStatus = "",
    [string]$RemoteRunConclusion = "",
    [ValidateSet("json", "github")][string]$Output = "json",
    [string]$GithubOutputPath = $env:GITHUB_OUTPUT
)

$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot "multirepo-contracts.ps1")

function New-GateResult {
    param(
        [string]$Status,
        [string]$Code,
        [string]$Action,
        [string]$Reason,
        [object]$Plan = $null,
        [bool]$Reused = $false
    )

    return [ordered]@{
        schemaVersion = 1
        status = $Status
        failureCode = $Code
        nextAction = $Action
        reason = $Reason
        validationUnitId = if ($null -ne $Plan) { [string]$Plan.validationUnitId } else { "" }
        functionalSha = if ($null -ne $Plan) { [string]$Plan.functionalSha } else { "" }
        reusedRemoteAttestation = $Reused
    }
}

function Write-GateResult {
    param([object]$Result)

    if ($Output -eq "github") {
        if ([string]::IsNullOrWhiteSpace($GithubOutputPath)) { throw "GITHUB_OUTPUT is not available." }
        $lines = @(
            "status=$($Result.status)",
            "failure_code=$($Result.failureCode)",
            "next_action=$($Result.nextAction)",
            "validation_unit_id=$($Result.validationUnitId)",
            "reused_remote_attestation=$($Result.reusedRemoteAttestation.ToString().ToLowerInvariant())"
        )
        [IO.File]::AppendAllText($GithubOutputPath, (($lines -join [Environment]::NewLine) + [Environment]::NewLine), [Text.UTF8Encoding]::new($false))
    }
    $Result | ConvertTo-Json -Depth 12
}

function Get-SortedValues {
    param([object[]]$Values)
    return @($Values | ForEach-Object { ([string]$_).Trim() } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Sort-Object -Unique)
}

function Get-HeadKeys {
    param([object[]]$Heads)
    return @($Heads | ForEach-Object { "{0}:{1}" -f ([string]$_.repo).ToLowerInvariant(), ([string]$_.sha).ToLowerInvariant() } | Sort-Object -Unique)
}

function Test-AllowedEvidencePaths {
    param([string[]]$Paths, [bool]$ArchiveEvidence = $false)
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

function Get-ContractErrorCode {
    param([System.Exception]$Exception)
    $message = [string]$Exception.Message
    if ($message -match "OPSXJ_[A-Z_]+") { return $Matches[0] }
    return "OPSXJ_GATE_CONTRACT_INVALID"
}

$plan = $null
try {
    if (-not (Test-Path -LiteralPath $PlanPath)) {
        Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_PLAN_MISSING" -Action "Restore the serialized validation plan and rerun the workflow." -Reason "validation_plan_missing")
        exit 0
    }
    $plan = Get-Content -LiteralPath $PlanPath -Raw | ConvertFrom-Json
}
catch {
    Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_PLAN_INVALID" -Action "Regenerate the immutable validation plan from verified event SHAs." -Reason "validation_plan_invalid")
    exit 0
}

if ([string]$plan.status -ne "ready") {
    $planFailureCode = if ([string]::IsNullOrWhiteSpace([string]$plan.failureCode)) {
        "OPSXJ_GATE_PLAN_BLOCKED"
    }
    else {
        [string]$plan.failureCode
    }
    Write-GateResult (New-GateResult -Status "blocked" -Code $planFailureCode -Action "Resolve the plan failure before requesting merge." -Reason ([string]$plan.reason) -Plan $plan)
    exit 0
}

try {
    [void](Assert-ValidationPlanContract -Plan $plan)
}
catch {
    Write-GateResult (New-GateResult -Status "blocked" -Code (Get-ContractErrorCode $_.Exception) -Action "Correct the validation-plan contract and rerun the detector." -Reason "validation_plan_contract_invalid" -Plan $plan)
    exit 0
}

if ([string]$plan.decision -eq "reuse_attestation" -and -not (Test-AllowedEvidencePaths -Paths @($plan.postSnapshotChangedPaths) -ArchiveEvidence ([bool]$plan.archiveEvidence))) {
    Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_POST_SNAPSHOT_NOT_ALLOWLISTED" -Action "Create a new functional manifest and remote validation for the changed paths." -Reason "post_snapshot_paths_not_allowlisted" -Plan $plan)
    exit 0
}

if ([string]::IsNullOrWhiteSpace($AttestationPath) -or -not (Test-Path -LiteralPath $AttestationPath)) {
    Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_ATTESTATION_MISSING" -Action "Wait for or run the immutable validation that publishes a remote schema-2 attestation." -Reason "remote_attestation_missing" -Plan $plan)
    exit 0
}

$attestation = $null
try {
    $attestation = Get-Content -LiteralPath $AttestationPath -Raw | ConvertFrom-Json
    [void](Assert-ValidationAttestationContract -Attestation $attestation -ExpectedValidationUnitId ([string]$plan.validationUnitId) -RequireGateSchema)
}
catch {
    Write-GateResult (New-GateResult -Status "blocked" -Code (Get-ContractErrorCode $_.Exception) -Action "Use a successful schema-2 remote attestation for this exact validation unit." -Reason "remote_attestation_contract_invalid" -Plan $plan)
    exit 0
}

if (([string]$RemoteRunStatus).ToLowerInvariant() -ne "completed" -or ([string]$RemoteRunConclusion).ToLowerInvariant() -ne "success") {
    $remoteCode = if (([string]$RemoteRunStatus).ToLowerInvariant() -eq "completed") { "OPSXJ_GATE_ATTESTATION_REMOTE_FAILED" } else { "OPSXJ_GATE_ATTESTATION_REMOTE_PENDING" }
    Write-GateResult (New-GateResult -Status "blocked" -Code $remoteCode -Action "Wait for the referenced remote run to finish successfully; do not replace it with documentation-only validation." -Reason "remote_attestation_run_not_successful" -Plan $plan)
    exit 0
}

if ([string]$attestation.conclusion -ne "success") {
    Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_ATTESTATION_CONCLUSION_INVALID" -Action "Repair the immutable validation and publish a successful remote attestation." -Reason "attestation_conclusion_not_success" -Plan $plan)
    exit 0
}

if ([string]$attestation.functionalSha -ne [string]$plan.functionalSha -or [string]$attestation.manifestDigest -ne [string]$plan.manifestDigest) {
    Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_ATTESTATION_IDENTITY_MISMATCH" -Action "Generate an attestation for the current functional SHA and manifest digest." -Reason "functional_sha_or_manifest_digest_mismatch" -Plan $plan)
    exit 0
}

$expectedProfiles = Get-SortedValues @($plan.profiles)
$attestedProfiles = Get-SortedValues @($attestation.profiles)
$expectedHeads = Get-HeadKeys @($plan.materializedHeads)
$attestedHeads = Get-HeadKeys @($attestation.materializedHeads)
if (@((Compare-Object -ReferenceObject $expectedProfiles -DifferenceObject $attestedProfiles)).Count -gt 0) {
    Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_ATTESTATION_PROFILE_MISMATCH" -Action "Run the profiles declared by the current immutable plan." -Reason "attestation_profile_mismatch" -Plan $plan)
    exit 0
}
if (@((Compare-Object -ReferenceObject $expectedHeads -DifferenceObject $attestedHeads)).Count -gt 0) {
    Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_ATTESTATION_HEADS_MISMATCH" -Action "Materialize and attest the seven repository heads declared by the manifest." -Reason "materialized_heads_mismatch" -Plan $plan)
    exit 0
}

$requiredChecks = Get-SortedValues @($plan.requiredChecks)
$attestedRequiredChecks = Get-SortedValues @($attestation.requiredChecks)
if (@((Compare-Object -ReferenceObject $requiredChecks -DifferenceObject $attestedRequiredChecks)).Count -gt 0) {
    Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_REQUIRED_CHECKS_MISMATCH" -Action "Publish an attestation with exactly the checks required by the plan." -Reason "required_checks_mismatch" -Plan $plan)
    exit 0
}

$resultsByName = @{}
foreach ($check in @($attestation.checkResults)) {
    $name = ([string]$check.name).Trim()
    if ($resultsByName.ContainsKey($name)) {
        Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_CHECK_RESULT_DUPLICATE" -Action "Publish one result for each required validation check." -Reason "duplicate_check_result" -Plan $plan)
        exit 0
    }
    $resultsByName[$name] = $check
}
foreach ($requiredCheck in $requiredChecks) {
    if (-not $resultsByName.ContainsKey($requiredCheck)) {
        Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_REQUIRED_CHECK_MISSING" -Action "Run and attest the missing required check '$requiredCheck'." -Reason "required_check_missing" -Plan $plan)
        exit 0
    }
    $result = $resultsByName[$requiredCheck]
    if (-not [bool]$result.applicable -or ([string]$result.conclusion).ToLowerInvariant() -ne "success") {
        Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_REQUIRED_CHECK_NOT_SUCCESS" -Action "Run '$requiredCheck' successfully; required checks cannot be skipped." -Reason "required_check_not_success" -Plan $plan)
        exit 0
    }
}
foreach ($result in @($attestation.checkResults)) {
    $conclusion = ([string]$result.conclusion).ToLowerInvariant()
    if ([bool]$result.applicable -and $conclusion -ne "success") {
        Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_CHECK_RESULT_NOT_SUCCESS" -Action "Resolve the applicable check '$([string]$result.name)' before merge." -Reason "applicable_check_not_success" -Plan $plan)
        exit 0
    }
    if ($conclusion -eq "skipped" -and [bool]$result.applicable) {
        Write-GateResult (New-GateResult -Status "blocked" -Code "OPSXJ_GATE_SKIPPED_CHECK_APPLICABLE" -Action "A skipped check must be explicitly non-applicable in the validation plan." -Reason "skipped_check_marked_applicable" -Plan $plan)
        exit 0
    }
}

Write-GateResult (New-GateResult -Status "passed" -Code "" -Action "Validation gate passed; branch-protection policy may evaluate this check." -Reason "compatible_remote_attestation" -Plan $plan -Reused ([bool]$plan.reusedRemoteAttestation))

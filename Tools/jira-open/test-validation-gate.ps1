$ErrorActionPreference = "Stop"
$powerShellExecutable = if (Get-Command pwsh -ErrorAction SilentlyContinue) { "pwsh" } else { "powershell" }

function Assert-Equal {
    param([object]$Actual, [object]$Expected, [string]$Message)
    if ($Actual -ne $Expected) { throw "$Message Expected '$Expected'; actual '$Actual'." }
}

function Invoke-ValidationGate {
    param([string]$PlanPath, [string]$AttestationPath = "", [string]$RemoteRunStatus = "completed", [string]$RemoteRunConclusion = "success")
    $scriptPath = Join-Path $PSScriptRoot "validation-gate.ps1"
    $arguments = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $scriptPath, "-PlanPath", $PlanPath, "-Output", "json")
    if (-not [string]::IsNullOrWhiteSpace($AttestationPath)) { $arguments += @("-AttestationPath", $AttestationPath) }
    if (-not [string]::IsNullOrWhiteSpace($RemoteRunStatus)) { $arguments += @("-RemoteRunStatus", $RemoteRunStatus) }
    if (-not [string]::IsNullOrWhiteSpace($RemoteRunConclusion)) { $arguments += @("-RemoteRunConclusion", $RemoteRunConclusion) }
    $json = & $powerShellExecutable @arguments
    if ($LASTEXITCODE -ne 0) { throw "validation-gate.ps1 failed unexpectedly. $json" }
    return ($json | ConvertFrom-Json)
}

function New-Attestation {
    param([object]$Plan)
    return [ordered]@{
        schemaVersion = 2
        origin = "remote"
        validationUnitId = [string]$Plan.validationUnitId
        functionalSha = [string]$Plan.functionalSha
        manifestDigest = [string]$Plan.manifestDigest
        profiles = @($Plan.profiles)
        requiredChecks = @($Plan.requiredChecks)
        checkResults = @($Plan.requiredChecks | ForEach-Object { [ordered]@{ name = [string]$_; conclusion = "success"; applicable = $true } })
        runId = "fixture-run-387"
        conclusion = "success"
        snapshotHeadSha = "b" * 40
        materializedHeads = @($Plan.materializedHeads)
    }
}

$tempRoot = Join-Path ([IO.Path]::GetTempPath()) ("opsxj-validation-gate-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $manifestPath = Join-Path $tempRoot "build-manifest.json"
    $fixture = Join-Path $PSScriptRoot "fixtures/multirepo-contracts/build-manifest.valid.json"
    ((Get-Content -LiteralPath $fixture -Raw) -replace "https://example.invalid/", "https://github.com/miguelurueta/") | Set-Content -LiteralPath $manifestPath -Encoding utf8
    $planScript = Join-Path $PSScriptRoot "ci-validation-plan.ps1"
    $planJson = & $powerShellExecutable -NoProfile -ExecutionPolicy Bypass -File $planScript -ManifestPath $manifestPath -BaseSha ("a" * 40) -HeadSha ("b" * 40) -FullChangedFiles "Tools/jira-open/validation-gate.ps1" -Output json
    if ($LASTEXITCODE -ne 0) { throw "Could not create gate test plan: $planJson" }
    $plan = $planJson | ConvertFrom-Json
    Assert-Equal ([string]$plan.status) "ready" "Gate fixture plan must be ready."
    $planPath = Join-Path $tempRoot "validation-plan.json"
    $plan | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planPath -Encoding utf8

    $attestationPath = Join-Path $tempRoot "validation-attestation.json"
    $attestation = New-Attestation $plan
    $attestation | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $passed = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$passed.status) "passed" "Matching schema-2 attestation must pass the gate."

    $blockedPlan = $plan | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $blockedPlan.status = "blocked"
    $blockedPlan.failureCode = "OPSXJ_PLAN_FIXTURE_BLOCKED"
    $blockedPlan | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planPath -Encoding utf8
    $blocked = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$blocked.failureCode) "OPSXJ_PLAN_FIXTURE_BLOCKED" "A blocked plan must return its failure code without an interpreter error."
    $plan | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planPath -Encoding utf8

    $missing = Invoke-ValidationGate -PlanPath $planPath
    Assert-Equal ([string]$missing.failureCode) "OPSXJ_GATE_ATTESTATION_MISSING" "Missing attestation must block."

    $digestMismatch = $attestation | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $digestMismatch.manifestDigest = "sha256:" + ("f" * 64)
    $digestMismatch | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $digestBlocked = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$digestBlocked.failureCode) "OPSXJ_GATE_ATTESTATION_IDENTITY_MISMATCH" "Digest mismatch must block."

    $profileMismatch = $attestation | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $profileMismatch.profiles = @("docs")
    $profileMismatch | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $profileBlocked = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$profileBlocked.failureCode) "OPSXJ_GATE_ATTESTATION_PROFILE_MISMATCH" "Profile mismatch must block."

    $headMismatch = $attestation | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $headMismatch.materializedHeads[0].sha = "c" * 40
    $headMismatch | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $headsBlocked = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$headsBlocked.failureCode) "OPSXJ_GATE_ATTESTATION_HEADS_MISMATCH" "Materialized-head mismatch must block."

    $skippedRequired = $attestation | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $skippedRequired.checkResults[0].conclusion = "skipped"
    $skippedRequired.checkResults[0].applicable = $true
    $skippedRequired | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $skippedBlocked = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$skippedBlocked.failureCode) "OPSXJ_GATE_REQUIRED_CHECK_NOT_SUCCESS" "A required skipped check must block."

    $allowedSkipped = New-Attestation $plan
    $allowedSkipped.checkResults += [ordered]@{ name = "backend-build"; conclusion = "skipped"; applicable = $false }
    $allowedSkipped | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $skippedPassed = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$skippedPassed.status) "passed" "An explicitly non-applicable skipped check must pass."

    $postSnapshotPlan = $plan | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $postSnapshotPlan.decision = "reuse_attestation"
    $postSnapshotPlan.reusedRemoteAttestation = $true
    $postSnapshotPlan.postSnapshotChangedPaths = @("DocuArchiCore.cs")
    $postSnapshotPlan | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planPath -Encoding utf8
    $postSnapshotBlocked = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$postSnapshotBlocked.failureCode) "OPSXJ_GATE_POST_SNAPSHOT_NOT_ALLOWLISTED" "A source change after snapshot must block reuse."

    $archiveSyncPlan = $plan | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $archiveSyncPlan.decision = "reuse_attestation"
    $archiveSyncPlan.reusedRemoteAttestation = $true
    $archiveSyncPlan.archiveEvidence = $true
    $archiveSyncPlan.postSnapshotChangedPaths = @("openspec/changes/archive/2026-08-22-sample/sync.md", "openspec/specs/jira-scrum-387/spec.md")
    $archiveSyncPlan | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planPath -Encoding utf8
    $archiveSyncPassed = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$archiveSyncPassed.status) "passed" "The gate must accept the canonical specification synchronized by a marked archive."

    $plan | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planPath -Encoding utf8
    $pending = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath -RemoteRunStatus "in_progress" -RemoteRunConclusion ""
    Assert-Equal ([string]$pending.failureCode) "OPSXJ_GATE_ATTESTATION_REMOTE_PENDING" "Pending remote run must block."

    # A plan carried as a file must retain every path beyond Linux's 128 KiB
    # per-environment-string limit. This is a fixture, not remote attestation.
    $largePlan = $plan | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $largePlan.changedPaths = @(1..1500 | ForEach-Object { "Docs/Architecture/Core/Opsxj/SCRUM-500-transporte-plan-validacion/Evidencias/registro-extenso-de-validacion-$_-con-ruta-completa.json" })
    $largeJson = $largePlan | ConvertTo-Json -Depth 20
    if ([Text.Encoding]::UTF8.GetByteCount($largeJson) -le 131072) { throw 'Large-plan fixture must exceed 128 KiB.' }
    [IO.File]::WriteAllText($planPath,$largeJson,[Text.UTF8Encoding]::new($false))
    $largeAttestation = New-Attestation $largePlan
    $largeAttestation | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $largePassed = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$largePassed.status) 'passed' 'A complete large plan transported by file must pass with compatible evidence.'
    Assert-Equal @((Get-Content -LiteralPath $planPath -Raw | ConvertFrom-Json).changedPaths).Count 1500 'File transport must retain all changed paths.'
    $largeAttestation.manifestDigest = 'sha256:' + ('e' * 64)
    $largeAttestation | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $largeBlocked = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$largeBlocked.failureCode) 'OPSXJ_GATE_ATTESTATION_IDENTITY_MISMATCH' 'Large-file transport must still reject incompatible evidence.'
    $plan | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planPath -Encoding utf8

    $legacy = $attestation | ConvertTo-Json -Depth 20 | ConvertFrom-Json
    $legacy.schemaVersion = 1
    $legacy | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $legacyBlocked = Invoke-ValidationGate -PlanPath $planPath -AttestationPath $attestationPath
    Assert-Equal ([string]$legacyBlocked.failureCode) "OPSXJ_CONTRACT_ATTESTATION_LEGACY_SCHEMA" "Legacy attestation must not authorize the gate."

    Write-Output "PASS: validation-gate blocks incompatible evidence and accepts only compatible remote attestations."
}
finally {
    Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

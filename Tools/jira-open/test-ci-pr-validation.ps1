$ErrorActionPreference = "Stop"

function Assert-Equals {
    param(
        [object]$Actual,
        [object]$Expected,
        [string]$Message
    )

    if ($Actual -ne $Expected) {
        throw "$Message Expected '$Expected'. Actual '$Actual'."
    }
}

function Assert-Contains {
    param(
        [string]$Value,
        [string]$Expected
    )

    if (-not $Value.Contains($Expected)) {
        throw "Expected output to contain '$Expected'. Actual: $Value"
    }
}

function Assert-NotContains {
    param(
        [string]$Value,
        [string]$Unexpected
    )

    if ($Value.Contains($Unexpected)) {
        throw "Output must not contain '$Unexpected'. Actual: $Value"
    }
}

function Invoke-Decision {
    param(
        [string]$MetadataPath,
        [string]$EventName = "pull_request",
        [string]$RefName = "feature",
        [string]$ChangedRepo = "DocuArchiCore",
        [string[]]$ChangedFiles = @(),
        [bool]$RangeAvailable = $false
    )

    $scriptPath = Join-Path $PSScriptRoot "ci-pr-validation.ps1"
    $arguments = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $scriptPath, "-MetadataPath", $MetadataPath, "-EventName", $EventName, "-RefName", $RefName, "-ChangedRepo", $ChangedRepo, "-RangeAvailable", $RangeAvailable)
    if (@($ChangedFiles).Count -gt 0) {
        $arguments += "-ChangedFiles"
        $arguments += @($ChangedFiles)
    }
    $json = & powershell @arguments
    if ($LASTEXITCODE -ne 0) {
        throw "ci-pr-validation.ps1 failed unexpectedly. $json"
    }
    return ($json | ConvertFrom-Json)
}

function Invoke-ExpectedFailure {
    param(
        [string]$MetadataPath,
        [string]$EventName = "pull_request",
        [string]$RefName = "feature",
        [string]$ChangedRepo = "DocuArchiCore"
    )

    $scriptPath = Join-Path $PSScriptRoot "ci-pr-validation.ps1"
    $previousEap = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    try {
        try {
            return (& powershell -NoProfile -ExecutionPolicy Bypass -File $scriptPath -MetadataPath $MetadataPath -EventName $EventName -RefName $RefName -ChangedRepo $ChangedRepo 2>&1 | Out-String)
        }
        catch {
            return ($_.Exception.Message | Out-String)
        }
    }
    finally {
        $ErrorActionPreference = $previousEap
    }
}

function Write-Metadata {
    param(
        [string]$Path,
        [string]$ValidationMode,
        [string]$Repo = "MiApp.Models",
        [string]$PrType = "implementation",
        [bool]$FinalIntegration = $false,
        [bool]$FullReconstructRequired = $false,
        [string[]]$Guards = @()
    )

    $payload = [ordered]@{
        strategy = "multi_repo_compatible_sequence"
        repo = $Repo
        prType = $PrType
        validationMode = $ValidationMode
        finalIntegration = $FinalIntegration
        fullReconstructRequired = $FullReconstructRequired
    }
    if ($Guards.Count -gt 0) {
        $payload.guards = @($Guards)
    }

    $payload | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $Path -NoNewline
}

function Invoke-ValidationPlan {
    param(
        [string]$ManifestPath,
        [string]$BaseSha,
        [string]$HeadSha,
        [string]$EventName = "pull_request",
        [string[]]$ChangedFiles = @(),
        [string[]]$PostSnapshotChangedFiles = @(),
        [string]$AttestationPath = "",
        [switch]$ArchiveEvidence
    )

    $scriptPath = Join-Path $PSScriptRoot "ci-validation-plan.ps1"
    $arguments = @(
        "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $scriptPath,
        "-ManifestPath", $ManifestPath,
        "-EventName", $EventName,
        "-Output", "json"
    )
    if (-not [string]::IsNullOrWhiteSpace($BaseSha)) { $arguments += @("-BaseSha", $BaseSha) }
    if (-not [string]::IsNullOrWhiteSpace($HeadSha)) { $arguments += @("-HeadSha", $HeadSha) }
    $changedFilesPath = ""
    $postSnapshotChangedFilesPath = ""
    if (@($ChangedFiles).Count -gt 0) {
        $changedFilesPath = Join-Path ([IO.Path]::GetTempPath()) ("opsxj-plan-paths-" + [guid]::NewGuid().ToString("N") + ".txt")
        @($ChangedFiles) | Set-Content -LiteralPath $changedFilesPath -Encoding utf8
        $arguments += @("-FullChangedFilesPath", $changedFilesPath)
    }
    if (@($PostSnapshotChangedFiles).Count -gt 0) {
        $postSnapshotChangedFilesPath = Join-Path ([IO.Path]::GetTempPath()) ("opsxj-plan-post-paths-" + [guid]::NewGuid().ToString("N") + ".txt")
        @($PostSnapshotChangedFiles) | Set-Content -LiteralPath $postSnapshotChangedFilesPath -Encoding utf8
        $arguments += @("-PostSnapshotChangedFilesPath", $postSnapshotChangedFilesPath)
    }
    if (-not [string]::IsNullOrWhiteSpace($AttestationPath)) { $arguments += @("-AttestationPath", $AttestationPath) }
    if ($ArchiveEvidence) { $arguments += "-ArchiveEvidence" }
    try {
        $json = & powershell @arguments
        if ($LASTEXITCODE -ne 0) { throw "ci-validation-plan.ps1 failed unexpectedly. $json" }
        return ($json | ConvertFrom-Json)
    }
    finally {
        if (-not [string]::IsNullOrWhiteSpace($changedFilesPath)) { Remove-Item -LiteralPath $changedFilesPath -Force -ErrorAction SilentlyContinue }
        if (-not [string]::IsNullOrWhiteSpace($postSnapshotChangedFilesPath)) { Remove-Item -LiteralPath $postSnapshotChangedFilesPath -Force -ErrorAction SilentlyContinue }
    }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-ci-pr-validation-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $missingPath = Join-Path $tempRoot "missing.json"
    $missingDecision = Invoke-Decision -MetadataPath $missingPath -ChangedRepo "DocuArchiCore"
    Assert-Equals -Actual ([bool]$missingDecision.metadata_found) -Expected $false -Message "Metadata missing should be reported."
    Assert-Equals -Actual ([string]$missingDecision.effective_validation_mode) -Expected "full_reconstruct" -Message "Missing metadata must keep current behavior."

    $invalidPath = Join-Path $tempRoot "invalid.json"
    Set-Content -LiteralPath $invalidPath -Value "{ not-json" -NoNewline
    $invalidOutput = Invoke-ExpectedFailure -MetadataPath $invalidPath
    Assert-Contains -Value $invalidOutput -Expected "Invalid .opsxj/pr-validation.json"

    $docsPath = Join-Path $tempRoot "docs.json"
    Write-Metadata -Path $docsPath -ValidationMode "docs_only" -Repo "DocuArchiCore" -PrType "documentation"
    $docsDecision = Invoke-Decision -MetadataPath $docsPath -ChangedFiles @("Docs/Architecture/readme.md") -RangeAvailable $true
    Assert-Equals -Actual ([string]$docsDecision.effective_validation_mode) -Expected "docs_only" -Message "docs_only should remain docs_only for PR."

    $repoBuildPath = Join-Path $tempRoot "repo-build.json"
    Write-Metadata -Path $repoBuildPath -ValidationMode "repo_build" -Repo "MiApp.Services"
    $repoBuildDecision = Invoke-Decision -MetadataPath $repoBuildPath -ChangedFiles @("MiApp.Services/Service.cs") -RangeAvailable $true
    Assert-Equals -Actual ([string]$repoBuildDecision.effective_validation_mode) -Expected "full_reconstruct" -Message "Source changes must force full_reconstruct."
    Assert-Equals -Actual ([string]$repoBuildDecision.build_target) -Expected "..\MiApp.Services\MiApp.Services.csproj" -Message "repo_build target mismatch."

    $guardPath = Join-Path $tempRoot "guard.json"
    Write-Metadata -Path $guardPath -ValidationMode "architecture_guard" -Repo "MiApp.Models" -PrType "cleanup" -Guards @("models_no_storage_dtos")
    $guardDecision = Invoke-Decision -MetadataPath $guardPath -ChangedFiles @("MiApp.Models/Model.cs") -RangeAvailable $true
    Assert-Equals -Actual ([string]$guardDecision.effective_validation_mode) -Expected "full_reconstruct" -Message "Source changes override narrow metadata modes."
    Assert-Equals -Actual ([string]@($guardDecision.guards)[0]) -Expected "models_no_storage_dtos" -Message "Guard allowlist output mismatch."

    $unknownGuardPath = Join-Path $tempRoot "unknown-guard.json"
    Write-Metadata -Path $unknownGuardPath -ValidationMode "architecture_guard" -Repo "MiApp.Models" -PrType "cleanup" -Guards @("Invoke-Anything")
    $unknownGuardOutput = Invoke-ExpectedFailure -MetadataPath $unknownGuardPath
    Assert-Contains -Value $unknownGuardOutput -Expected "Unsupported guard"

    $finalPath = Join-Path $tempRoot "final.json"
    Write-Metadata -Path $finalPath -ValidationMode "repo_build" -Repo "DocuArchiCore" -PrType "final_integration" -FinalIntegration $true
    $finalDecision = Invoke-Decision -MetadataPath $finalPath -ChangedFiles @("DocuArchiCore.csproj") -RangeAvailable $true
    Assert-Equals -Actual ([string]$finalDecision.effective_validation_mode) -Expected "full_reconstruct" -Message "finalIntegration must force full_reconstruct."

    $pushPath = Join-Path $tempRoot "push.json"
    Write-Metadata -Path $pushPath -ValidationMode "docs_only" -Repo "DocuArchiCore" -PrType "documentation"
    $pushDecision = Invoke-Decision -MetadataPath $pushPath -EventName "push" -RefName "main" -ChangedFiles @("openspec/changes/archive/2026-01-01-sample/tasks.md") -RangeAvailable $true
    Assert-Equals -Actual ([string]$pushDecision.effective_validation_mode) -Expected "docs_only" -Message "Archive-only pushes to main must not rebuild the solution."

    $toolingDecision = Invoke-Decision -MetadataPath $missingPath -ChangedFiles @("Tools/jira-open/opsxj.ps1") -RangeAvailable $true
    Assert-Equals -Actual ([string]$toolingDecision.effective_validation_mode) -Expected "fast_check" -Message "Tooling-only changes must select the lightweight mode."

    $manifestDecision = Invoke-Decision -MetadataPath $missingPath -ChangedFiles @("openspec/changes/scrum-372/build-manifest.json") -RangeAvailable $true
    Assert-Equals -Actual ([string]$manifestDecision.effective_validation_mode) -Expected "full_reconstruct" -Message "A manifest change must force complete reconstruction."

    $planManifestPath = Join-Path $tempRoot "build-manifest.json"
    $fixtureManifestPath = Join-Path $PSScriptRoot "fixtures/multirepo-contracts/build-manifest.valid.json"
    ((Get-Content -LiteralPath $fixtureManifestPath -Raw) -replace "https://example.invalid/", "https://github.com/miguelurueta/") | Set-Content -LiteralPath $planManifestPath -Encoding utf8
    $planManifest = Get-Content -LiteralPath $planManifestPath -Raw | ConvertFrom-Json
    $planManifest | Add-Member -NotePropertyName validationProfiles -NotePropertyValue @("opsxj")
    $planManifest | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planManifestPath -Encoding utf8
    $baseSha = "a" * 40
    $headSha = "b" * 40
    $newUnit = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFiles @("Tools/jira-open/ci-pr-validation.ps1")
    Assert-Equals -Actual ([string]$newUnit.status) -Expected "ready" -Message "OPSXJ functional change must produce a plan."
    Assert-Equals -Actual ([string]$newUnit.decision) -Expected "validate_new_unit" -Message "Functional change must require remote validation."
    Assert-Equals -Actual ((@($newUnit.profiles) -join ",")) -Expected "opsxj" -Message "OPSXJ profile was not selected."
    Assert-Equals -Actual ((@($newUnit.requiredChecks) -join ",")) -Expected "opsxj-tests" -Message "OPSXJ required check mismatch."

    $wrapperChangedFilesPath = Join-Path $tempRoot "wrapper-changed-files.txt"
    $wrapperGithubOutputPath = Join-Path $tempRoot "wrapper-github-output.txt"
    Set-Content -LiteralPath $wrapperChangedFilesPath -Value "Tools/jira-open/ci-pr-validation.ps1" -NoNewline
    $wrapperScriptPath = Join-Path $PSScriptRoot "ci-pr-validation.ps1"
    $wrapperOutput = & powershell -NoProfile -ExecutionPolicy Bypass -File $wrapperScriptPath -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFilesPath $wrapperChangedFilesPath -Output github -GithubOutputPath $wrapperGithubOutputPath 2>&1
    if ($LASTEXITCODE -ne 0) { throw "Plan compatibility wrapper failed: $($wrapperOutput -join ' ')" }
    $wrapperGithubOutput = Get-Content -LiteralPath $wrapperGithubOutputPath -Raw
    Assert-Contains -Value $wrapperGithubOutput -Expected "plan_base64="
    Assert-Contains -Value $wrapperGithubOutput -Expected "validation_unit_id=$($newUnit.validationUnitId)"

    $attestationPath = Join-Path $tempRoot "validation-attestation.json"
    [ordered]@{
        schemaVersion = 2
        origin = "remote"
        validationUnitId = [string]$newUnit.validationUnitId
        functionalSha = [string]$newUnit.functionalSha
        manifestDigest = [string]$newUnit.manifestDigest
        profiles = @($newUnit.profiles)
        requiredChecks = @($newUnit.requiredChecks)
        checkResults = @($newUnit.requiredChecks | ForEach-Object { [ordered]@{ name = [string]$_; conclusion = "success"; applicable = $true } })
        runId = "fixture-run-386"
        conclusion = "success"
        snapshotHeadSha = $baseSha
        materializedHeads = @($newUnit.materializedHeads)
    } | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $attestationPath -Encoding utf8
    $reusedUnit = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFiles @("Tools/jira-open/ci-pr-validation.ps1") -PostSnapshotChangedFiles @("Docs/Architecture/evidence.md") -AttestationPath $attestationPath
    Assert-Equals -Actual ([string]$reusedUnit.decision) -Expected "reuse_attestation" -Message "Allowlisted evidence with matching remote attestation must reuse the unit."
    Assert-Equals -Actual ([bool]$reusedUnit.requiresHeavyValidation) -Expected $false -Message "Reused evidence must not schedule a redundant heavy validation."

    $archiveReuse = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFiles @("openspec/changes/archive/2026-08-21-sample/operationalSnapshot.json", "openspec/changes/archive/2026-08-21-sample/flow-metrics.json") -PostSnapshotChangedFiles @("openspec/changes/archive/2026-08-21-sample/operationalSnapshot.json", "openspec/changes/archive/2026-08-21-sample/flow-metrics.json") -AttestationPath $attestationPath -ArchiveEvidence
    Assert-Equals -Actual ([string]$archiveReuse.decision) -Expected "reuse_attestation" -Message "Allowlisted archive evidence must reuse its recorded functional unit."
    Assert-Equals -Actual ([bool]$archiveReuse.requiresHeavyValidation) -Expected $false -Message "Archive evidence must not schedule a heavy reconstruction."
    $archiveSyncReuse = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFiles @("openspec/changes/archive/2026-08-21-sample/sync.md", "openspec/specs/jira-scrum-387/spec.md") -PostSnapshotChangedFiles @("openspec/changes/archive/2026-08-21-sample/sync.md", "openspec/specs/jira-scrum-387/spec.md") -AttestationPath $attestationPath -ArchiveEvidence
    Assert-Equals -Actual ([string]$archiveSyncReuse.decision) -Expected "reuse_attestation" -Message "An archive must reuse its attestation when synchronizing its canonical OpenSpec specification."
    Assert-Equals -Actual ([bool]$archiveSyncReuse.requiresHeavyValidation) -Expected $false -Message "Archive specification synchronization must not schedule a redundant reconstruction."
    $nonArchiveSync = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFiles @("Tools/jira-open/ci-pr-validation.ps1") -PostSnapshotChangedFiles @("openspec/specs/jira-scrum-387/spec.md") -AttestationPath $attestationPath
    Assert-Equals -Actual ([string]$nonArchiveSync.failureCode) -Expected "OPSXJ_PLAN_POST_SNAPSHOT_NOT_ALLOWLISTED" -Message "A canonical OpenSpec specification outside archive evidence must not reuse an attestation."
    $archiveWithoutEvidence = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFiles @("openspec/changes/archive/2026-08-21-sample/operationalSnapshot.json") -PostSnapshotChangedFiles @("openspec/changes/archive/2026-08-21-sample/operationalSnapshot.json") -ArchiveEvidence
    Assert-Equals -Actual ([string]$archiveWithoutEvidence.failureCode) -Expected "OPSXJ_PLAN_ARCHIVE_ATTESTATION_MISSING" -Message "Archive evidence without its recorded remote attestation must block."
    Assert-Equals -Actual ([string]$archiveWithoutEvidence.validationUnitId) -Expected ([string]$newUnit.validationUnitId) -Message "Archive identity must remain available to recover a remote attestation without state.runId."
    Assert-Equals -Actual ((@($archiveWithoutEvidence.profiles) -join ",")) -Expected ((@($newUnit.profiles) -join ",")) -Message "Archive identity must use the manifest snapshot profiles."

    $docsWithoutEvidence = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFiles @("Docs/Architecture/new-evidence.md")
    Assert-Equals -Actual ([string]$docsWithoutEvidence.status) -Expected "ready" -Message "Documentation without an attestation must schedule its own visible validation."
    Assert-Equals -Actual ([string]$docsWithoutEvidence.decision) -Expected "validate_new_unit" -Message "Documentation without an attestation must validate a new unit."
    Assert-Equals -Actual ((@($docsWithoutEvidence.profiles) -join ",")) -Expected "docs" -Message "Documentation-only validation must select the docs profile."
    Assert-Equals -Actual ((@($docsWithoutEvidence.requiredChecks) -join ",")) -Expected "docs-structure" -Message "Documentation-only validation must expose its required check."
    Assert-Equals -Actual ([bool]$docsWithoutEvidence.requiresHeavyValidation) -Expected $true -Message "Documentation without reusable evidence must not skip validation."

    $laterFunctionalChange = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -ChangedFiles @("Tools/jira-open/ci-pr-validation.ps1", "MiApp.Services/Service.cs") -PostSnapshotChangedFiles @("MiApp.Services/Service.cs") -AttestationPath $attestationPath
    Assert-Equals -Actual ([string]$laterFunctionalChange.status) -Expected "blocked" -Message "A later functional change must block attestation reuse."
    Assert-Equals -Actual ([string]$laterFunctionalChange.failureCode) -Expected "OPSXJ_PLAN_POST_SNAPSHOT_NOT_ALLOWLISTED" -Message "Later functional change must name the invalidated snapshot."

    $missingPrSha = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha "" -HeadSha $headSha -ChangedFiles @("Tools/jira-open/ci-pr-validation.ps1")
    Assert-Equals -Actual ([string]$missingPrSha.failureCode) -Expected "OPSXJ_PLAN_SHA_UNVERIFIABLE" -Message "Missing PR SHA must not fall back to a green result."

    $profileUnion = Invoke-ValidationPlan -ManifestPath $planManifestPath -BaseSha $baseSha -HeadSha $headSha -EventName "push" -ChangedFiles @("DocuArchiCore.csproj", "Tools/jira-open/ci-pr-validation.ps1", "Tools/e2e-agent/test/example.test.js")
    Assert-Equals -Actual ((@($profileUnion.profiles) -join ",")) -Expected "backend,e2e-node,opsxj" -Message "Profile union mismatch."

    $workflowPath = Join-Path $PSScriptRoot "../../.github/workflows/multirepo-backend-build.yml"
    $workflowText = Get-Content -LiteralPath $workflowPath -Raw
    Assert-Contains -Value $workflowText -Expected "github.repository"
    Assert-Contains -Value $workflowText -Expected "github.event.pull_request.number || github.ref"
    Assert-Contains -Value $workflowText -Expected "ci-summary:"
    Assert-Contains -Value $workflowText -Expected "OPSXJ CI flow summary"
    Assert-Contains -Value $workflowText -Expected "github.event.pull_request.base.sha"
    Assert-Contains -Value $workflowText -Expected "github.event.pull_request.head.sha"
    Assert-Contains -Value $workflowText -Expected "validation-gate:"
    Assert-Contains -Value $workflowText -Expected "validation-gate.ps1"
    Assert-Contains -Value $workflowText -Expected "needs.multirepo-build.result"
    Assert-Contains -Value $workflowText -Expected "ArchiveEvidence"
    Assert-Contains -Value $workflowText -Expected "archive_manifest_changed"
    Assert-Contains -Value $workflowText -Expected 'artifact_name=""'
    Assert-Contains -Value $workflowText -Expected "plan_base64"
    Assert-Contains -Value $workflowText -Expected "openspec/changes/archive"
    Assert-NotContains -Value $workflowText -Unexpected "github.event.before"
    $reusablePath = Join-Path $PSScriptRoot "../../.github/workflows/reusable-multirepo-backend-build.yml"
    $reusableText = Get-Content -LiteralPath $reusablePath -Raw
    Assert-Contains -Value $reusableText -Expected "multirepo-heavy-"
    Assert-Contains -Value $reusableText -Expected "validation-attestation.json"
    Assert-Contains -Value $reusableText -Expected 'origin = "remote"'
    Assert-Contains -Value $reusableText -Expected "workspace_root=`$integrationWorkspace"
    Assert-Contains -Value $reusableText -Expected "steps.plan.outputs.workspace_root"
    Assert-Contains -Value $reusableText -Expected "@fission-ai/openspec@1.7.0"
    Assert-Contains -Value $reusableText -Expected "openspec.cmd --version"
    Assert-Contains -Value $reusableText -Expected "-File Tools/jira-open/ci-validate.ps1"
    Assert-Contains -Value $reusableText -Expected "dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config"
    Assert-Contains -Value $reusableText -Expected "Documentation is intentionally validated at the submitted head"
    Assert-NotContains -Value $reusableText -Unexpected '-WorkspaceRoot "${{ github.workspace }}"'

    Write-Output "PASS: ci-pr-validation immutable plan and attestation rules."
}
finally {
    Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

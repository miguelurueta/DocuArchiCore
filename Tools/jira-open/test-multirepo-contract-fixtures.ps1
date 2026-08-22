$ErrorActionPreference = "Stop"

. (Join-Path $PSScriptRoot "multirepo-contracts.ps1")

function Assert-True { param([bool]$Condition, [string]$Message) if (-not $Condition) { throw $Message } }
function Assert-Equal { param([object]$Actual, [object]$Expected, [string]$Message) if ($Actual -ne $Expected) { throw "$Message Expected '$Expected'; actual '$Actual'." } }
function Read-Fixture { param([string]$Name) return (Get-Content -LiteralPath (Join-Path $fixtureRoot $Name) -Raw | ConvertFrom-Json) }
function Assert-ExpectedFailure {
    param([scriptblock]$Action, [string]$Code)
    try { & $Action; throw "Expected failure '$Code'." }
    catch {
        if (-not $_.Exception.Message.Contains($Code)) { throw "Expected '$Code'. Actual: $($_.Exception.Message)" }
        if (-not $_.Exception.Message.Contains("Next action:")) { throw "Failure '$Code' did not include a next action." }
    }
}
function Invoke-Git {
    param([string]$Path, [string[]]$Arguments)
    $old = $ErrorActionPreference
    try { $ErrorActionPreference = "Continue"; $result = & git -C $Path @Arguments 2>&1; $code = $LASTEXITCODE }
    finally { $ErrorActionPreference = $old }
    if ($code -ne 0) { throw "Git setup failed: $($result -join ' ')" }
    return @($result)
}
function Invoke-GitGlobal {
    param([string[]]$Arguments)
    $old = $ErrorActionPreference
    try { $ErrorActionPreference = "Continue"; $result = & git @Arguments 2>&1; $code = $LASTEXITCODE }
    finally { $ErrorActionPreference = $old }
    if ($code -ne 0) { throw "Git setup failed: $($result -join ' ')" }
    return @($result)
}
function New-LocalBareRepository {
    param([string]$Root, [string]$Name)
    $bare = Join-Path $Root "$Name.git"
    $seed = Join-Path $Root "$Name.seed"
    Invoke-GitGlobal @("init", "--bare", $bare) | Out-Null
    New-Item -ItemType Directory -Path $seed -Force | Out-Null
    Invoke-Git $seed @("init") | Out-Null
    Invoke-Git $seed @("config", "user.email", "fixture@example.invalid") | Out-Null
    Invoke-Git $seed @("config", "user.name", "Multirepo Fixture") | Out-Null
    Set-Content -LiteralPath (Join-Path $seed "README.md") -Value $Name -NoNewline
    Invoke-Git $seed @("add", ".") | Out-Null
    Invoke-Git $seed @("commit", "-m", "fixture $Name") | Out-Null
    Invoke-Git $seed @("branch", "-M", "main") | Out-Null
    Invoke-Git $seed @("remote", "add", "origin", $bare) | Out-Null
    Invoke-Git $seed @("push", "-u", "origin", "main") | Out-Null
    $sha = [string](Invoke-Git $seed @("rev-parse", "HEAD") | Select-Object -First 1)
    return [pscustomobject]@{ name = $Name; bare = $bare; sha = $sha.ToLowerInvariant() }
}

$fixtureRoot = Join-Path $PSScriptRoot "fixtures\multirepo-contracts"
$manifestScript = Join-Path $PSScriptRoot "multirepo-manifest.ps1"
$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-contract-fixtures-" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $catalog = Read-Fixture "repo-catalog.valid.json"
    $manifest = Read-Fixture "build-manifest.valid.json"
    $dependency = Read-Fixture "dependency-resolution.valid.json"
    Assert-Equal (@($catalog.repos | Where-Object { $_.requiredForBackendBuild }).Count) 7 "Fixture catalog topology mismatch."
    Assert-Equal (@($catalog.repos | Where-Object { $_.canonicalName -eq "DocuArchiCore.Web" -and -not $_.requiredForBackendBuild }).Count) 1 "Optional Web fixture missing."
    $contract = Assert-BuildManifestContract -Manifest $manifest -Catalog $catalog
    Assert-True ($contract.digest -match "^sha256:[0-9a-f]{64}$") "Manifest digest is not normalized SHA-256."
    [void](Assert-DependencyResolutionContract $dependency)
    Assert-Equal (Assert-OrchestrationStateContract (Read-Fixture "orchestration-state.1.0.valid.json")).mode "legacy" "Legacy state was not accepted."
    Assert-Equal (Assert-OrchestrationStateContract (Read-Fixture "orchestration-state.1.1.valid.json")).mode "current" "Current state was not accepted."
    [void](Assert-ValidationPlanContract (Read-Fixture "validation-plan.valid.json"))
    $opsxjOnlyPlan = (Read-Fixture "validation-plan.valid.json" | ConvertTo-Json -Depth 20 | ConvertFrom-Json)
    $opsxjOnlyPlan.profiles = @("opsxj")
    $opsxjOnlyPlan.requiredChecks = @("opsxj-tests")
    [void](Assert-ValidationPlanContract $opsxjOnlyPlan)
    $invalidProfilePlan = ($opsxjOnlyPlan | ConvertTo-Json -Depth 20 | ConvertFrom-Json)
    $invalidProfilePlan.profiles = @("untrusted-profile")
    Assert-ExpectedFailure { Assert-ValidationPlanContract $invalidProfilePlan | Out-Null } "OPSXJ_CONTRACT_PLAN_PROFILE_INVALID"
    [void](Assert-IntegrationValidationProfileContract (Read-Fixture "integration-validation-profile.valid.json"))
    $unlockedProfile = (Read-Fixture "integration-validation-profile.valid.json" | ConvertTo-Json -Depth 20 | ConvertFrom-Json)
    $unlockedProfile.restore.command = "dotnet restore DocuArchiCore.sln"
    Assert-ExpectedFailure { Assert-IntegrationValidationProfileContract $unlockedProfile | Out-Null } "OPSXJ_CONTRACT_INTEGRATION_PROFILE_RESTORE_INVALID"

    $equivalent = ($manifest | ConvertTo-Json -Depth 20 | ConvertFrom-Json)
    $equivalent.repositories = @($equivalent.repositories | Sort-Object repo -Descending)
    $equivalent | Add-Member -NotePropertyName generatedAtUtc -NotePropertyValue "2099-12-31T23:59:59Z"
    $equivalent | Add-Member -NotePropertyName localPath -NotePropertyValue "C:\\personal\\workspace"
    $equivalent | Add-Member -NotePropertyName token -NotePropertyValue "not-a-secret-fixture"
    Assert-Equal (Get-BuildManifestDigest $equivalent) (Get-BuildManifestDigest $manifest) "Equivalent manifests produced different digests."
    Assert-Equal (Get-ValidationUnitId $manifest.coordinator.sha $equivalent "combined" "1.0") (Get-ValidationUnitId $manifest.coordinator.sha $manifest "combined" "1.0") "Equivalent manifests produced different validationUnitId values."

    foreach ($case in @(
        @{ file = "build-manifest.invalid-name.json"; code = "OPSXJ_CONTRACT_MANIFEST_NAME_INVALID" },
        @{ file = "build-manifest.invalid-remote.json"; code = "OPSXJ_CONTRACT_MANIFEST_REMOTE_UNAUTHORIZED" },
        @{ file = "build-manifest.invalid-sha.json"; code = "OPSXJ_CONTRACT_SHA_INVALID" },
        @{ file = "build-manifest.invalid-incomplete.json"; code = "OPSXJ_CONTRACT_MANIFEST_CARDINALITY_INVALID" },
        @{ file = "build-manifest.invalid-duplicate.json"; code = "OPSXJ_CONTRACT_MANIFEST_DUPLICATE" },
        @{ file = "build-manifest.invalid-undeclared.json"; code = "OPSXJ_CONTRACT_MANIFEST_REPO_UNDECLARED" }
    )) {
        $invalid = Read-Fixture $case.file
        Assert-ExpectedFailure { Assert-BuildManifestContract $invalid $catalog | Out-Null } $case.code
    }
    Assert-ExpectedFailure { Assert-BuildManifestContract $manifest $catalog $dependency | Out-Null } "OPSXJ_CONTRACT_TRANSIENT_DEPENDENCY_IN_FINAL_MANIFEST"

    $plan = Read-Fixture "validation-plan.valid.json"
    $same = Read-Fixture "validation-attestation.same-unit.valid.json"
    $other = Read-Fixture "validation-attestation.other-unit.invalid.json"
    [void](Assert-ValidationAttestationContract $same $plan.validationUnitId)
    Assert-ExpectedFailure { Assert-ValidationAttestationContract $other $plan.validationUnitId | Out-Null } "OPSXJ_CONTRACT_ATTESTATION_UNIT_MISMATCH"
    Assert-Equal ((Get-ContractChangeClassification @("Docs/Architecture/fixture.md")) -join ",") "docs" "Documentation classification failed."
    Assert-Equal ((Get-ContractChangeClassification @("Tools/jira-open/test.ps1")) -join ",") "opsxj" "OPSXJ classification failed."
    Assert-Equal ((Get-ContractChangeClassification @("Tools/e2e-agent/test/example.test.js")) -join ",") "e2e-node" "Node/E2E classification failed."
    [void](Assert-PostSnapshotEvidencePaths @("Docs/Architecture/fixture.md", "openspec/changes/archive/x/validation-evidence.json"))
    Assert-ExpectedFailure { Assert-PostSnapshotEvidencePaths @("MiApp.Services/Service.cs") | Out-Null } "OPSXJ_CONTRACT_FUNCTIONAL_CHANGE_AFTER_SNAPSHOT"

    $workspace = Join-Path $tempRoot "development"
    $integrationWorkspace = Join-Path $tempRoot "integration"
    New-Item -ItemType Directory -Path $workspace -Force | Out-Null
    $remotes = @{}
    foreach ($repo in @(Get-RequiredCatalogRepositories $catalog)) { $remotes[$repo.canonicalName] = New-LocalBareRepository $tempRoot $repo.canonicalName }
    $core = $remotes["DocuArchiCore"]
    $corePath = Join-Path $workspace "DocuArchiCore"
    Invoke-GitGlobal @("clone", $core.bare, $corePath) | Out-Null
    Invoke-Git $corePath @("checkout", "main") | Out-Null
    foreach ($repo in @($catalog.repos | Where-Object { $remotes.ContainsKey($_.canonicalName) })) {
        $repo.remoteUrl = $remotes[$repo.canonicalName].bare
    }
    $localManifest = ($manifest | ConvertTo-Json -Depth 20 | ConvertFrom-Json)
    foreach ($entry in @($localManifest.coordinator) + @($localManifest.repositories)) {
        $entry.remote = $remotes[$entry.repo].bare
        $entry.sha = $remotes[$entry.repo].sha
    }
    $catalogPath = Join-Path $tempRoot "repo-catalog.json"
    $manifestPath = Join-Path $tempRoot "build-manifest.json"
    $catalog | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $catalogPath -Encoding utf8
    $localManifest | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $manifestPath -Encoding utf8
    $materialize = & powershell -NoProfile -ExecutionPolicy Bypass -File $manifestScript -Command materialize -ManifestPath $manifestPath -CatalogPath $catalogPath -WorkspaceRoot $integrationWorkspace -CoordinatorPath $corePath -Output json 2>&1
    if ($LASTEXITCODE -ne 0) { throw "Local seven-repository materialization failed: $($materialize -join ' ')" }
    $result = (($materialize -join "`n") | ConvertFrom-Json)
    Assert-Equal @($result.heads).Count 7 "Materialization did not resolve seven local SHAs."
    $localManifest.repositories[0].sha = ("f" * 40)
    $localManifest | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $manifestPath -Encoding utf8
    $old = $ErrorActionPreference
    try { $ErrorActionPreference = "Continue"; $unreachable = & powershell -NoProfile -ExecutionPolicy Bypass -File $manifestScript -Command materialize -ManifestPath $manifestPath -CatalogPath $catalogPath -WorkspaceRoot $integrationWorkspace -CoordinatorPath $corePath -Output json 2>&1 | Out-String; $exit = $LASTEXITCODE }
    finally { $ErrorActionPreference = $old }
    Assert-True ($exit -ne 0) "Inaccessible SHA must fail against the local bare remote."
    Assert-True ($unreachable.Contains("OPSXJ_MULTIREPO_MANIFEST_SHA_UNREACHABLE")) "Inaccessible SHA did not return the manifest error code: $unreachable"

    Write-Output "PASS: deterministic multi-repo contract fixtures."
}
finally {
    if (Test-Path -LiteralPath $tempRoot) { Remove-Item -LiteralPath $tempRoot -Recurse -Force }
}

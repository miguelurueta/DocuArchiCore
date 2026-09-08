Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Throw-MultirepoContractError {
    param([string]$Code, [string]$Message, [string]$NextAction = "Correct the contract fixture and retry.")
    throw "${Code}: $Message Next action: $NextAction"
}

function Get-ContractProperty {
    param([object]$Object, [string]$Name)
    if ($null -eq $Object) { return $null }
    $property = $Object.PSObject.Properties[$Name]
    if ($null -eq $property) { return $null }
    return $property.Value
}

function Get-NormalizedContractRemote {
    param([string]$Remote)
    if ([string]::IsNullOrWhiteSpace($Remote)) { return "" }
    return (($Remote.Trim() -replace "\\", "/").TrimEnd("/").ToLowerInvariant())
}

function Assert-ContractSha {
    param([string]$Sha, [string]$Context)
    if ([string]::IsNullOrWhiteSpace($Sha) -or $Sha -notmatch "^[0-9a-fA-F]{40}$") {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_SHA_INVALID" "$Context must contain a 40-hex SHA." "Use an immutable commit SHA from the authorized remote."
    }
    return $Sha.ToLowerInvariant()
}

function Test-VolatileContractProperty {
    param([string]$Name)
    return $Name -match "(?i)(^|_)(generatedatutc|resolvedatutc|createdatutc|startedat|completedat|duration|durationms|localpath|workspacepath|path|token|secret|password|credential|authorization)$"
}

function ConvertTo-NormalizedContractValue {
    param([object]$Value, [string]$PropertyName = "")

    if ($null -eq $Value) { return $null }
    if ($Value -is [string]) {
        if ($PropertyName -match "(?i)(sha|headsha|functionalsha)$") { return $Value.ToLowerInvariant() }
        if ($PropertyName -match "(?i)remote$") { return Get-NormalizedContractRemote $Value }
        return $Value
    }
    if ($Value -is [bool] -or $Value -is [byte] -or $Value -is [int] -or $Value -is [long] -or $Value -is [double] -or $Value -is [decimal]) {
        return $Value
    }

    if ($Value -is [System.Collections.IDictionary] -or $Value -is [pscustomobject]) {
        $result = [ordered]@{}
        $properties = if ($Value -is [System.Collections.IDictionary]) {
            @($Value.Keys | ForEach-Object { [string]$_ } | Sort-Object)
        }
        else {
            @($Value.PSObject.Properties.Name | Sort-Object)
        }
        foreach ($name in $properties) {
            if (Test-VolatileContractProperty $name) { continue }
            $child = if ($Value -is [System.Collections.IDictionary]) { $Value[$name] } else { Get-ContractProperty -Object $Value -Name $name }
            $result[$name] = ConvertTo-NormalizedContractValue -Value $child -PropertyName $name
        }
        return [pscustomobject]$result
    }

    if ($Value -is [System.Collections.IEnumerable]) {
        $items = New-Object System.Collections.Generic.List[object]
        foreach ($item in $Value) { [void]$items.Add((ConvertTo-NormalizedContractValue -Value $item)) }
        return @($items | Sort-Object { $_ | ConvertTo-Json -Depth 64 -Compress })
    }
    return [string]$Value
}

function ConvertTo-CanonicalContractJson {
    param([object]$Value)
    return ((ConvertTo-NormalizedContractValue -Value $Value) | ConvertTo-Json -Depth 64 -Compress)
}

function Get-ContractSha256 {
    param([string]$Text)
    $algorithm = [System.Security.Cryptography.SHA256]::Create()
    try {
        $bytes = [System.Text.Encoding]::UTF8.GetBytes($Text)
        return "sha256:" + ([System.BitConverter]::ToString($algorithm.ComputeHash($bytes)).Replace("-", "").ToLowerInvariant())
    }
    finally { $algorithm.Dispose() }
}

function Get-BuildManifestDigest {
    param([object]$Manifest)
    return Get-ContractSha256 (ConvertTo-CanonicalContractJson $Manifest)
}

function Get-RequiredCatalogRepositories {
    param([object]$Catalog)
    $repositories = @($Catalog.repos | Where-Object { [bool](Get-ContractProperty $_ "requiredForBackendBuild") })
    if ($repositories.Count -ne 7) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_CATALOG_TOPOLOGY_INVALID" "Catalog must declare exactly seven required backend repositories." "Align the fixture with repo-catalog.json."
    }
    return @($repositories)
}

function Assert-DependencyResolutionContract {
    param([object]$DependencyResolution)
    if ([string](Get-ContractProperty $DependencyResolution "schemaVersion") -ne "1.0") {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_DEPENDENCY_SCHEMA_INVALID" "dependencyResolution.schemaVersion must be '1.0'."
    }
    foreach ($entry in @($DependencyResolution.entries)) {
        foreach ($field in @("repo", "remote", "sha", "selection", "reasonCode", "pr")) {
            if ($null -eq (Get-ContractProperty $entry $field)) {
                Throw-MultirepoContractError "OPSXJ_CONTRACT_DEPENDENCY_INCOMPLETE" "Dependency entry is missing '$field'."
            }
        }
        [void](Assert-ContractSha -Sha ([string]$entry.sha) -Context "Dependency '$($entry.repo)'")
        if (@("merged_base", "declared_pr") -notcontains [string]$entry.selection) {
            Throw-MultirepoContractError "OPSXJ_CONTRACT_DEPENDENCY_SELECTION_INVALID" "Dependency '$($entry.repo)' has unsupported selection '$($entry.selection)'."
        }
        if ([string]$entry.selection -eq "declared_pr" -and [string](Get-ContractProperty $entry.pr "state") -ne "open") {
            Throw-MultirepoContractError "OPSXJ_CONTRACT_DEPENDENCY_PR_STATE_INVALID" "A declared PR dependency must record an open PR."
        }
    }
    return $DependencyResolution
}

function Assert-OrchestrationStateContract {
    param([object]$State)
    $version = [string](Get-ContractProperty $State "schemaVersion")
    if ($version -eq "1.0") { return [pscustomobject]@{ mode = "legacy"; state = $State } }
    if ($version -ne "1.1") {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_STATE_SCHEMA_INVALID" "orchestration-state.schemaVersion must be '1.0' or '1.1'."
    }
    [void](Assert-DependencyResolutionContract -DependencyResolution (Get-ContractProperty $State "dependencyResolution"))
    return [pscustomobject]@{ mode = "current"; state = $State }
}

function Assert-BuildManifestContract {
    param([object]$Manifest, [object]$Catalog, [object]$DependencyResolution = $null)
    if ([int](Get-ContractProperty $Manifest "schemaVersion") -ne 1) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_MANIFEST_SCHEMA_INVALID" "build-manifest.schemaVersion must be 1."
    }
    $required = @(Get-RequiredCatalogRepositories $Catalog)
    $expected = @{}
    foreach ($repo in $required) { $expected[[string]$repo.canonicalName] = $repo }
    $entries = @($Manifest.coordinator) + @($Manifest.repositories)
    if ($entries.Count -ne 7) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_MANIFEST_CARDINALITY_INVALID" "Final manifest must contain exactly seven required repositories."
    }
    $seen = @{}
    foreach ($entry in $entries) {
        foreach ($field in @("repo", "remote", "sha")) {
            if ([string]::IsNullOrWhiteSpace([string](Get-ContractProperty $entry $field))) {
                Throw-MultirepoContractError "OPSXJ_CONTRACT_MANIFEST_INCOMPLETE" "Manifest entry is missing '$field'."
            }
        }
        $name = [string]$entry.repo
        if ($seen.ContainsKey($name)) {
            Throw-MultirepoContractError "OPSXJ_CONTRACT_MANIFEST_DUPLICATE" "Manifest contains duplicate repository '$name'."
        }
        if (-not $expected.ContainsKey($name)) {
            Throw-MultirepoContractError "OPSXJ_CONTRACT_MANIFEST_REPO_UNDECLARED" "Manifest repository '$name' is not declared as required by the catalog."
        }
        if ($name -cne [string]$expected[$name].canonicalName) {
            Throw-MultirepoContractError "OPSXJ_CONTRACT_MANIFEST_NAME_INVALID" "Manifest repository '$name' is not canonical."
        }
        if ((Get-NormalizedContractRemote $entry.remote) -ne (Get-NormalizedContractRemote $expected[$name].remoteUrl)) {
            Throw-MultirepoContractError "OPSXJ_CONTRACT_MANIFEST_REMOTE_UNAUTHORIZED" "Manifest remote for '$name' is not authorized by the catalog."
        }
        [void](Assert-ContractSha -Sha ([string]$entry.sha) -Context "Manifest '$name'")
        $seen[$name] = $entry
    }
    if ([string]$Manifest.coordinator.repo -ne [string]$Catalog.workspace.coordinatorRepo) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_MANIFEST_COORDINATOR_INVALID" "Manifest coordinator must match the catalog coordinator."
    }
    if ($null -ne $DependencyResolution) {
        [void](Assert-DependencyResolutionContract $DependencyResolution)
        foreach ($dependency in @($DependencyResolution.entries | Where-Object { $_.selection -eq "declared_pr" -and $_.pr.state -eq "open" })) {
            if ($seen.ContainsKey([string]$dependency.repo) -and [string]$seen[[string]$dependency.repo].sha -eq [string]$dependency.sha) {
                Throw-MultirepoContractError "OPSXJ_CONTRACT_TRANSIENT_DEPENDENCY_IN_FINAL_MANIFEST" "Final manifest uses open PR dependency '$($dependency.repo)'." "Merge the dependency or use an approved integration branch before generating the final manifest."
            }
        }
    }
    return [pscustomobject]@{ manifest = $Manifest; digest = Get-BuildManifestDigest $Manifest; entries = $entries }
}

function Get-ValidationUnitId {
    param([string]$FunctionalSha, [object]$Manifest, [string]$Profile, [string]$ClassifierVersion)
    $functional = Assert-ContractSha -Sha $FunctionalSha -Context "functionalSha"
    if ([string]::IsNullOrWhiteSpace($Profile) -or [string]::IsNullOrWhiteSpace($ClassifierVersion)) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_VALIDATION_ID_INPUT_INVALID" "profile and classifierVersion are required."
    }
    $manifestDigest = Get-BuildManifestDigest $Manifest
    $heads = @($Manifest.coordinator) + @($Manifest.repositories) | ForEach-Object { Assert-ContractSha -Sha ([string]$_.sha) -Context "manifest SHA" }
    if ($heads.Count -ne 7) { Throw-MultirepoContractError "OPSXJ_CONTRACT_VALIDATION_ID_TOPOLOGY_INVALID" "validationUnitId requires seven manifest SHAs." }
    $identity = [ordered]@{ functionalSha = $functional; manifestDigest = $manifestDigest; repositoryShas = @($heads | Sort-Object); profile = $Profile; classifierVersion = $ClassifierVersion }
    return Get-ContractSha256 (ConvertTo-CanonicalContractJson $identity)
}

function Get-ManifestMaterializedHeads {
    param([object]$Manifest)

    $entries = @($Manifest.coordinator) + @($Manifest.repositories)
    if ($entries.Count -ne 7) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_MATERIALIZED_HEADS_INVALID" "A validation unit requires exactly seven manifest heads."
    }
    return @($entries | ForEach-Object {
            [pscustomobject]@{
                repo = [string]$_.repo
                sha = Assert-ContractSha -Sha ([string]$_.sha) -Context "materialized head '$([string]$_.repo)'"
            }
        } | Sort-Object repo)
}

function Assert-ValidationPlanContract {
    param([object]$Plan)
    if ([int](Get-ContractProperty $Plan "schemaVersion") -ne 1) { Throw-MultirepoContractError "OPSXJ_CONTRACT_PLAN_SCHEMA_INVALID" "validation-plan.schemaVersion must be 1." }
    foreach ($field in @("functionalSha", "manifestDigest", "validationUnitId", "classifierVersion", "profiles", "requiredChecks", "materializedHeads")) {
        if ($null -eq (Get-ContractProperty $Plan $field)) { Throw-MultirepoContractError "OPSXJ_CONTRACT_PLAN_INCOMPLETE" "Validation plan is missing '$field'." }
    }
    [void](Assert-ContractSha $Plan.functionalSha "validation-plan.functionalSha")
    $allowedProfiles = @("backend", "opsxj", "e2e-node", "docs")
    $declaredProfiles = @($Plan.profiles | ForEach-Object { ([string]$_).Trim() } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Sort-Object -Unique)
    if ($declaredProfiles.Count -eq 0) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_PLAN_PROFILE_MISSING" "Validation plan must declare at least one applicable profile."
    }
    foreach ($profile in $declaredProfiles) {
        if ($allowedProfiles -notcontains $profile) {
            Throw-MultirepoContractError "OPSXJ_CONTRACT_PLAN_PROFILE_INVALID" "Validation plan declares unsupported profile '$profile'."
        }
    }
    return $Plan
}

function Assert-ValidationAttestationContract {
    param(
        [object]$Attestation,
        [string]$ExpectedValidationUnitId,
        [switch]$RequireGateSchema
    )
    $schemaVersion = [int](Get-ContractProperty $Attestation "schemaVersion")
    if ($schemaVersion -notin @(1, 2)) { Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_SCHEMA_INVALID" "validation-attestation.schemaVersion must be 1 or 2." }
    if ($RequireGateSchema -and $schemaVersion -ne 2) { Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_LEGACY_SCHEMA" "validation-gate requires schemaVersion 2 with check results." "Run a current immutable validation; legacy artifacts cannot authorize a merge." }
    if ([string]$Attestation.origin -ne "remote") { Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_ORIGIN_INVALID" "Attestation origin must be remote." }
    foreach ($field in @("validationUnitId", "functionalSha", "manifestDigest", "profiles", "runId", "conclusion", "materializedHeads")) {
        if ($null -eq (Get-ContractProperty $Attestation $field)) { Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_INCOMPLETE" "Attestation is missing '$field'." }
    }
    if (-not [string]::IsNullOrWhiteSpace($ExpectedValidationUnitId) -and [string]$Attestation.validationUnitId -ne $ExpectedValidationUnitId) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_UNIT_MISMATCH" "Attestation belongs to another validationUnitId." "Obtain a successful remote attestation for the current functional snapshot."
    }
    if ($schemaVersion -eq 2) {
        foreach ($field in @("requiredChecks", "checkResults", "snapshotHeadSha")) {
            if ($null -eq (Get-ContractProperty $Attestation $field)) { Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_INCOMPLETE" "Schema 2 attestation is missing '$field'." }
        }
        $heads = @(Get-ContractProperty $Attestation "materializedHeads")
        if ($heads.Count -ne 7) { Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_HEADS_INVALID" "Schema 2 attestation must declare seven materialized heads." }
        foreach ($head in $heads) {
            if ([string]::IsNullOrWhiteSpace([string](Get-ContractProperty $head "repo"))) { Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_HEADS_INVALID" "A materialized head is missing repo." }
            [void](Assert-ContractSha -Sha ([string](Get-ContractProperty $head "sha")) -Context "attestation materialized head")
        }
        foreach ($check in @(Get-ContractProperty $Attestation "checkResults")) {
            foreach ($field in @("name", "conclusion", "applicable")) {
                if ($null -eq (Get-ContractProperty $check $field)) { Throw-MultirepoContractError "OPSXJ_CONTRACT_ATTESTATION_CHECK_RESULT_INVALID" "A check result is missing '$field'." }
            }
        }
    }
    return $Attestation
}

function Assert-IntegrationValidationProfileContract {
    param([object]$Profile)
    if ([int](Get-ContractProperty $Profile "schemaVersion") -ne 1) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_INTEGRATION_PROFILE_SCHEMA_INVALID" "integration-validation-profile.schemaVersion must be 1."
    }
    foreach ($field in @("profileId", "sdk", "restore", "build", "testPlan")) {
        if ($null -eq (Get-ContractProperty $Profile $field)) {
            Throw-MultirepoContractError "OPSXJ_CONTRACT_INTEGRATION_PROFILE_INCOMPLETE" "Integration validation profile is missing '$field'."
        }
    }
    if ([string]::IsNullOrWhiteSpace([string]$Profile.profileId)) {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_INTEGRATION_PROFILE_ID_INVALID" "Integration validation profile must declare profileId."
    }
    if ([string]$Profile.sdk.source -ne "global.json") {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_INTEGRATION_PROFILE_SDK_INVALID" "Integration validation profile must obtain the SDK from global.json."
    }
    if ([string]$Profile.restore.command -ne "dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config" -or [string]$Profile.restore.sources -ne "NuGet.config") {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_INTEGRATION_PROFILE_RESTORE_INVALID" "Integration validation profile must use the declared solution, locked mode, and NuGet.config."
    }
    if ([string]$Profile.build.command -ne "dotnet build DocuArchiCore.sln --configuration Release --no-restore") {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_INTEGRATION_PROFILE_BUILD_INVALID" "Integration validation profile must build the declared solution in Release without restore."
    }
    if ([string]$Profile.testPlan.source -ne "received-validation-plan" -or [string]$Profile.testPlan.execution -ne "deferred-to-prompt-13") {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_INTEGRATION_PROFILE_TEST_PLAN_INVALID" "Integration validation profile must defer received validation-plan execution to Prompt 13."
    }
    return $Profile
}

function Get-ContractChangeClassification {
    param([string[]]$Paths)
    $profiles = New-Object System.Collections.Generic.HashSet[string]([System.StringComparer]::OrdinalIgnoreCase)
    foreach ($raw in @($Paths)) {
        $path = ([string]$raw).Replace("\\", "/")
        if ($path -match "(^|/)(build-manifest\.json|global\.json|NuGet\.config|Directory\.Build\.(props|targets)|packages\.lock\.json)$" -or $path -match "\.(cs|csproj|sln|props|targets)$" -or $path -match "^\.github/workflows/(multirepo-backend-build|reusable-multirepo-backend-build)\.yml$") { [void]$profiles.Add("backend"); continue }
        if ($path -like "Tools/e2e-agent/*") { [void]$profiles.Add("e2e-node"); continue }
        if ($path -like "Tools/jira-open/*") { [void]$profiles.Add("opsxj"); continue }
        if ($path -like "Docs/*" -or $path -like "docs/*" -or $path -like "openspec/*" -or $path -match "\.(md|png|jpg|jpeg|gif|svg|pdf|drawio)$") { [void]$profiles.Add("docs"); continue }
        [void]$profiles.Add("backend")
    }
    if ($profiles.Count -eq 0) { [void]$profiles.Add("docs") }
    return @($profiles | Sort-Object)
}

function Assert-PostSnapshotEvidencePaths {
    param([string[]]$Paths)
    $profiles = @(Get-ContractChangeClassification $Paths)
    if ($profiles -contains "backend" -or $profiles -contains "opsxj" -or $profiles -contains "e2e-node") {
        Throw-MultirepoContractError "OPSXJ_CONTRACT_FUNCTIONAL_CHANGE_AFTER_SNAPSHOT" "Post-snapshot changes require a new validation unit: $($profiles -join ', ')." "Generate a new manifest, plan and remote attestation."
    }
    return [pscustomobject]@{ profiles = $profiles; reusable = $true }
}

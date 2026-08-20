param(
    [ValidateSet("generate", "validate", "plan", "materialize")]
    [string]$Command = "validate",
    [string]$ManifestPath,
    [string]$CatalogPath,
    [string]$WorkspaceRoot,
    [string]$CoordinatorPath,
    [string]$CoordinatorSha,
    [ValidateSet("merged_base", "approved_integration_branch")]
    [string]$SourceKind = "merged_base",
    [string]$ApprovedIntegrationBranch = "",
    [switch]$VerifyRemote,
    [ValidateSet("json", "human")]
    [string]$Output = "json"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot "..\.."))
if ([string]::IsNullOrWhiteSpace($CatalogPath)) {
    $CatalogPath = Join-Path $repoRoot "openspec\context\repo-catalog.json"
}
if ([string]::IsNullOrWhiteSpace($CoordinatorPath)) { $CoordinatorPath = $repoRoot }
$CoordinatorPath = [System.IO.Path]::GetFullPath($CoordinatorPath)
if ([string]::IsNullOrWhiteSpace($WorkspaceRoot)) {
    $WorkspaceRoot = [System.IO.Path]::GetFullPath((Join-Path $CoordinatorPath ".."))
}
$WorkspaceRoot = [System.IO.Path]::GetFullPath($WorkspaceRoot)

. (Join-Path $PSScriptRoot "multirepo-contracts.ps1")

function Throw-ManifestError {
    param([string]$Code, [string]$Message, [string]$NextAction = "Correct the build manifest and retry.")
    throw "OPSXJ_MULTIREPO_MANIFEST_$($Code): $Message Next action: $NextAction"
}

function Read-ManifestJson {
    param([string]$Path, [string]$Name)
    if ([string]::IsNullOrWhiteSpace($Path) -or -not (Test-Path -LiteralPath $Path)) {
        Throw-ManifestError "NOT_FOUND" "$Name was not found."
    }
    try { return (Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json) }
    catch { Throw-ManifestError "JSON_INVALID" "$Name is not valid JSON." }
}

function Invoke-ManifestGit {
    param([string]$WorkingDirectory, [string[]]$Arguments)
    $previousPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $result = if ([string]::IsNullOrWhiteSpace($WorkingDirectory)) { & git @Arguments 2>&1 } else { & git -C $WorkingDirectory @Arguments 2>&1 }
        $exitCode = $LASTEXITCODE
    }
    finally { $ErrorActionPreference = $previousPreference }
    return [pscustomobject]@{ exitCode = $exitCode; output = @($result) }
}

function Get-GitHead {
    param([string]$Path, [string]$RepoName)
    $result = Invoke-ManifestGit -WorkingDirectory $Path -Arguments @("rev-parse", "--verify", "HEAD")
    $sha = [string]($result.output | Select-Object -First 1)
    if ($result.exitCode -ne 0 -or $sha -notmatch "^[0-9a-fA-F]{40}$") {
        Throw-ManifestError "SOURCE_HEAD_INVALID" "Repository '$RepoName' does not have a resolvable HEAD SHA." "Checkout an immutable source commit before generating the manifest."
    }
    return $sha.ToLowerInvariant()
}

function Get-GitBranch {
    param([string]$Path, [string]$RepoName)
    $result = Invoke-ManifestGit -WorkingDirectory $Path -Arguments @("branch", "--show-current")
    $branch = [string]($result.output | Select-Object -First 1)
    if ($result.exitCode -ne 0 -or [string]::IsNullOrWhiteSpace($branch)) {
        Throw-ManifestError "SOURCE_BRANCH_INVALID" "Repository '$RepoName' is detached or has no source branch." "Use an allowed base branch or an approved integration branch."
    }
    return $branch.Trim()
}

function Get-CatalogRepoPath {
    param($CatalogEntry)
    if ([string]$CatalogEntry.canonicalName -eq [string]$script:catalog.workspace.coordinatorRepo) { return $CoordinatorPath }
    return [System.IO.Path]::GetFullPath((Join-Path $CoordinatorPath ([string]$CatalogEntry.relativePath)))
}

function Get-RequiredCatalogEntries {
    param($Catalog)
    if ($null -eq $Catalog.workspace -or [string]::IsNullOrWhiteSpace([string]$Catalog.workspace.coordinatorRepo)) {
        Throw-ManifestError "CATALOG_INVALID" "repo-catalog.json does not define workspace.coordinatorRepo."
    }
    $required = @($Catalog.repos | Where-Object { [bool]$_.requiredForBackendBuild })
    if ($required.Count -ne 7) {
        Throw-ManifestError "CATALOG_TOPOLOGY_INVALID" "repo-catalog.json must declare exactly seven required backend repositories." "Repair the catalog before generating a final manifest."
    }
    $seen = @{}
    foreach ($entry in $required) {
        $name = [string]$entry.canonicalName
        if ([string]::IsNullOrWhiteSpace($name) -or $name -cne [string]$entry.name) {
            Throw-ManifestError "CATALOG_NAME_INVALID" "A required catalog repository does not have a canonical name."
        }
        if ($seen.ContainsKey($name.ToLowerInvariant())) { Throw-ManifestError "CATALOG_DUPLICATE" "Catalog declares '$name' more than once." }
        if ([string]::IsNullOrWhiteSpace([string]$entry.remoteUrl)) { Throw-ManifestError "CATALOG_REMOTE_INVALID" "Catalog repository '$name' has no authorized remote." }
        $seen[$name.ToLowerInvariant()] = $true
    }
    if (-not $seen.ContainsKey(([string]$Catalog.workspace.coordinatorRepo).ToLowerInvariant())) {
        Throw-ManifestError "CATALOG_COORDINATOR_INVALID" "The coordinator is not one of the seven required repositories."
    }
    return @($required)
}

function Get-ManifestEntryList {
    param($Manifest)
    if ($null -eq $Manifest.coordinator) { Throw-ManifestError "COORDINATOR_MISSING" "Manifest does not define the coordinator." }
    return @($Manifest.coordinator) + @($Manifest.repositories)
}

function Assert-ManifestContract {
    param($Catalog, $Manifest)
    if ([int]$Manifest.schemaVersion -ne 1) { Throw-ManifestError "SCHEMA_INVALID" "build-manifest.schemaVersion must be 1." }
    if ([string]$Manifest.catalogVersion -ne [string]$Catalog.catalogVersion) { Throw-ManifestError "CATALOG_VERSION_INVALID" "Manifest catalogVersion does not match repo-catalog.json." }
    if ([string]$Manifest.solution -ne [string]$Catalog.workspace.solutionRelativePath) { Throw-ManifestError "SOLUTION_INVALID" "Manifest solution does not match repo-catalog.json." }
    if ([string]$Manifest.coordinator.snapshotKind -ne "functional_commit") { Throw-ManifestError "SNAPSHOT_KIND_INVALID" "Manifest coordinator snapshotKind must be functional_commit." }
    try { $contract = Assert-BuildManifestContract -Manifest $Manifest -Catalog $Catalog }
    catch { Throw-ManifestError "CONTRACT_INVALID" $_.Exception.Message }
    return [pscustomobject]@{ catalog = $Catalog; manifest = $Manifest; entries = @(Get-ManifestEntryList $Manifest); digest = [string]$contract.digest }
}

function New-RemoteScratch {
    $path = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-manifest-remote-" + [guid]::NewGuid().ToString("N"))
    New-Item -ItemType Directory -Path $path -Force | Out-Null
    $init = Invoke-ManifestGit -WorkingDirectory "" -Arguments @("init", "--bare", $path)
    if ($init.exitCode -ne 0) { Remove-Item -LiteralPath $path -Recurse -Force -ErrorAction SilentlyContinue; Throw-ManifestError "SCRATCH_INIT_FAILED" "Unable to initialize temporary Git verification storage." }
    return $path
}

function Assert-RemoteShaReachable {
    param([string]$RepoName, [string]$Remote, [string]$Sha, [string]$RequiredBranch = "")
    $scratch = New-RemoteScratch
    try {
        $fetchSha = Invoke-ManifestGit -WorkingDirectory $scratch -Arguments @("fetch", "--no-tags", $Remote, $Sha, "--depth=1")
        if ($fetchSha.exitCode -ne 0) {
            Throw-ManifestError "SHA_UNREACHABLE" "SHA '$Sha' for '$RepoName' is not reachable from its authorized remote." "Use a merged commit or approved integration branch SHA."
        }
        $exists = Invoke-ManifestGit -WorkingDirectory $scratch -Arguments @("cat-file", "-e", "$Sha`^{commit}")
        if ($exists.exitCode -ne 0) { Throw-ManifestError "SHA_UNREACHABLE" "SHA '$Sha' for '$RepoName' is not a commit in its authorized remote." }
        if (-not [string]::IsNullOrWhiteSpace($RequiredBranch)) {
            $branchFetch = Invoke-ManifestGit -WorkingDirectory $scratch -Arguments @("fetch", "--no-tags", $Remote, "refs/heads/$($RequiredBranch):refs/heads/verified-source")
            if ($branchFetch.exitCode -ne 0) {
                Throw-ManifestError "SOURCE_BRANCH_UNREACHABLE" "Branch '$RequiredBranch' for '$RepoName' is not reachable from its authorized remote." "Use an allowed merged base or declare an approved integration branch."
            }
            $ancestor = Invoke-ManifestGit -WorkingDirectory $scratch -Arguments @("merge-base", "--is-ancestor", $Sha, "refs/heads/verified-source")
            if ($ancestor.exitCode -ne 0) {
                Throw-ManifestError "SOURCE_NOT_FINAL" "SHA '$Sha' for '$RepoName' is not contained by '$RequiredBranch'." "Merge it first or use an explicitly approved integration branch."
            }
        }
    }
    finally { Remove-Item -LiteralPath $scratch -Recurse -Force -ErrorAction SilentlyContinue }
}

function Assert-FinalSource {
    param($CatalogEntry, [string]$RepoPath, [string]$Sha)
    $repoName = [string]$CatalogEntry.canonicalName
    $branch = Get-GitBranch -Path $RepoPath -RepoName $repoName
    if ($SourceKind -eq "merged_base") {
        $allowed = @($CatalogEntry.allowedBaseBranches)
        if ($allowed -notcontains $branch) {
            Throw-ManifestError "SOURCE_BRANCH_NOT_ALLOWED" "Repository '$repoName' is on '$branch', which is not an allowed base branch." "Checkout an allowed base branch before generating the final manifest."
        }
    }
    else {
        if ([string]::IsNullOrWhiteSpace($ApprovedIntegrationBranch) -or $branch -ne $ApprovedIntegrationBranch) {
            Throw-ManifestError "INTEGRATION_BRANCH_NOT_APPROVED" "Repository '$repoName' must be checked out at the explicitly approved integration branch." "Pass -ApprovedIntegrationBranch with the formal integration branch name."
        }
    }
    Assert-RemoteShaReachable -RepoName $repoName -Remote ([string]$CatalogEntry.remoteUrl) -Sha $Sha -RequiredBranch $branch
    return [pscustomobject]@{ selection = $SourceKind; branch = $branch }
}

function New-Manifest {
    param($Catalog)
    if (Test-Path -LiteralPath $ManifestPath) {
        Throw-ManifestError "CANDIDATE_EXISTS" "A build manifest already exists for this change." "Archive or explicitly replace the prior candidate through an audited operation."
    }
    $entries = @()
    foreach ($catalogEntry in @(Get-RequiredCatalogEntries $Catalog)) {
        $repoPath = Get-CatalogRepoPath $catalogEntry
        if (-not (Test-Path -LiteralPath (Join-Path $repoPath ".git"))) {
            Throw-ManifestError "SOURCE_REPOSITORY_MISSING" "Required repository '$($catalogEntry.canonicalName)' is not available locally." "Use the dedicated reconstruction workflow after the source is merged."
        }
        $sha = if ([string]$catalogEntry.canonicalName -eq [string]$Catalog.workspace.coordinatorRepo -and -not [string]::IsNullOrWhiteSpace($CoordinatorSha)) { Assert-ContractSha $CoordinatorSha "CoordinatorSha" } else { Get-GitHead -Path $repoPath -RepoName ([string]$catalogEntry.canonicalName) }
        $source = Assert-FinalSource -CatalogEntry $catalogEntry -RepoPath $repoPath -Sha $sha
        $entries += [pscustomobject]@{ repo = [string]$catalogEntry.canonicalName; remote = [string]$catalogEntry.remoteUrl; sha = $sha; source = $source }
    }
    $coordinatorName = [string]$Catalog.workspace.coordinatorRepo
    $coordinator = @($entries | Where-Object { $_.repo -eq $coordinatorName })[0]
    return [pscustomobject]@{
        schemaVersion = 1
        catalogVersion = [string]$Catalog.catalogVersion
        solution = [string]$Catalog.workspace.solutionRelativePath
        coordinator = [pscustomobject]@{ repo = $coordinator.repo; remote = $coordinator.remote; sha = $coordinator.sha; snapshotKind = "functional_commit"; source = $coordinator.source }
        repositories = @($entries | Where-Object { $_.repo -ne $coordinatorName })
    }
}

function Test-PathEqualOrDescendant {
    param([string]$Candidate, [string]$Parent)
    $candidateFull = [System.IO.Path]::GetFullPath($Candidate).TrimEnd([char[]]@('\', '/'))
    $parentFull = [System.IO.Path]::GetFullPath($Parent).TrimEnd([char[]]@('\', '/'))
    return $candidateFull.Equals($parentFull, [System.StringComparison]::OrdinalIgnoreCase) -or $candidateFull.StartsWith($parentFull + [System.IO.Path]::DirectorySeparatorChar, [System.StringComparison]::OrdinalIgnoreCase)
}

function Assert-DedicatedMaterializationRoot {
    param($Catalog)
    $developmentRoot = [System.IO.Path]::GetFullPath((Join-Path $CoordinatorPath ".."))
    if ((Test-PathEqualOrDescendant $WorkspaceRoot $developmentRoot) -or (Test-PathEqualOrDescendant $developmentRoot $WorkspaceRoot)) {
        Throw-ManifestError "WORKSPACE_NOT_DEDICATED" "WorkspaceRoot overlaps the development workspace." "Provide a clean integration directory outside the coordinator workspace."
    }
    if (Test-Path -LiteralPath $WorkspaceRoot) {
        $expected = @((Get-RequiredCatalogEntries $Catalog | ForEach-Object { [string]$_.canonicalName }))
        foreach ($item in @(Get-ChildItem -LiteralPath $WorkspaceRoot -Force)) {
            if ($item.Name -notin $expected -and $item.Name -ne ".opsxj-integration-workspace.json") {
                Throw-ManifestError "WORKSPACE_NOT_CLEAN" "WorkspaceRoot contains unmanaged item '$($item.Name)'." "Use an empty or OPSXJ-managed integration directory."
            }
        }
    }
}

function Materialize-Manifest {
    param($Contract)
    Assert-DedicatedMaterializationRoot -Catalog $Contract.catalog
    New-Item -ItemType Directory -Path $WorkspaceRoot -Force | Out-Null
    $heads = New-Object System.Collections.Generic.List[object]
    foreach ($entry in @($Contract.entries)) {
        $destination = Join-Path $WorkspaceRoot ([string]$entry.repo)
        if (Test-Path -LiteralPath $destination) {
            if (-not (Test-Path -LiteralPath (Join-Path $destination ".git"))) {
                Throw-ManifestError "DESTINATION_INVALID" "Destination for '$($entry.repo)' exists but is not a Git repository."
            }
            $dirty = Invoke-ManifestGit -WorkingDirectory $destination -Arguments @("status", "--porcelain")
            if ($dirty.exitCode -ne 0 -or -not [string]::IsNullOrWhiteSpace(($dirty.output -join ""))) {
                Throw-ManifestError "DESTINATION_DIRTY" "Dedicated destination '$($entry.repo)' is not clean." "Use a new integration workspace or remove the stale managed workspace."
            }
        }
        else {
            $clone = Invoke-ManifestGit -WorkingDirectory "" -Arguments @("clone", "--no-checkout", [string]$entry.remote, $destination)
            if ($clone.exitCode -ne 0) { Throw-ManifestError "CLONE_FAILED" "Repository '$($entry.repo)' could not be materialized from its authorized remote." }
        }
        $origin = Invoke-ManifestGit -WorkingDirectory $destination -Arguments @("remote", "get-url", "origin")
        $actualRemote = [string]($origin.output | Select-Object -First 1)
        if ($origin.exitCode -ne 0 -or (Get-NormalizedContractRemote $actualRemote) -ne (Get-NormalizedContractRemote ([string]$entry.remote))) {
            Throw-ManifestError "REMOTE_UNAUTHORIZED" "Destination origin for '$($entry.repo)' does not match the manifest remote."
        }
        $fetch = Invoke-ManifestGit -WorkingDirectory $destination -Arguments @("fetch", "origin", [string]$entry.sha, "--depth=1")
        if ($fetch.exitCode -ne 0) { Throw-ManifestError "SHA_UNREACHABLE" "Manifest SHA for '$($entry.repo)' could not be fetched from its authorized remote." }
        $exists = Invoke-ManifestGit -WorkingDirectory $destination -Arguments @("cat-file", "-e", "$($entry.sha)`^{commit}")
        if ($exists.exitCode -ne 0) { Throw-ManifestError "SHA_UNREACHABLE" "Manifest SHA for '$($entry.repo)' does not exist in its authorized remote." }
        $checkout = Invoke-ManifestGit -WorkingDirectory $destination -Arguments @("checkout", "--detach", [string]$entry.sha)
        if ($checkout.exitCode -ne 0) { Throw-ManifestError "CHECKOUT_FAILED" "Repository '$($entry.repo)' could not checkout its manifest SHA." }
        $head = Get-GitHead -Path $destination -RepoName ([string]$entry.repo)
        if ($head -ne ([string]$entry.sha).ToLowerInvariant()) { Throw-ManifestError "HEAD_MISMATCH" "Repository '$($entry.repo)' HEAD does not match its manifest SHA." }
        [void]$heads.Add([pscustomobject]@{ repo = [string]$entry.repo; sha = $head })
    }
    return @($heads.ToArray())
}

$catalog = Read-ManifestJson -Path $CatalogPath -Name "repo-catalog.json"
$result = $null
switch ($Command) {
    "generate" {
        if ([string]::IsNullOrWhiteSpace($ManifestPath)) { Throw-ManifestError "MANIFEST_PATH_REQUIRED" "ManifestPath is required for generate." }
        $manifest = New-Manifest -Catalog $catalog
        $manifestDirectory = Split-Path -Parent $ManifestPath
        if (-not [string]::IsNullOrWhiteSpace($manifestDirectory)) { New-Item -ItemType Directory -Path $manifestDirectory -Force | Out-Null }
        $manifest | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $ManifestPath -Encoding utf8
        $contract = Assert-ManifestContract -Catalog $catalog -Manifest $manifest
        $result = [pscustomobject]@{ status = "PASS"; command = $Command; manifestPath = $ManifestPath; repositoryCount = @($contract.entries).Count; coordinatorSha = [string]$manifest.coordinator.sha; manifestDigest = $contract.digest }
    }
    "validate" {
        if ([string]::IsNullOrWhiteSpace($ManifestPath)) { Throw-ManifestError "MANIFEST_PATH_REQUIRED" "ManifestPath is required for validate." }
        $manifest = Read-ManifestJson -Path $ManifestPath -Name "build manifest"
        $contract = Assert-ManifestContract -Catalog $catalog -Manifest $manifest
        if ($VerifyRemote) { foreach ($entry in @($contract.entries)) { Assert-RemoteShaReachable -RepoName ([string]$entry.repo) -Remote ([string]$entry.remote) -Sha ([string]$entry.sha) } }
        $result = [pscustomobject]@{ status = "PASS"; command = $Command; manifestPath = $ManifestPath; repositoryCount = @($contract.entries).Count; coordinatorSha = [string]$manifest.coordinator.sha; manifestDigest = $contract.digest; remoteVerification = [bool]$VerifyRemote }
    }
    "plan" {
        if ([string]::IsNullOrWhiteSpace($ManifestPath)) { Throw-ManifestError "MANIFEST_PATH_REQUIRED" "ManifestPath is required for plan." }
        $manifest = Read-ManifestJson -Path $ManifestPath -Name "build manifest"
        $contract = Assert-ManifestContract -Catalog $catalog -Manifest $manifest
        $result = [pscustomobject]@{ status = "PASS"; command = $Command; manifestPath = $ManifestPath; repositoryCount = @($contract.entries).Count; coordinatorSha = [string]$manifest.coordinator.sha; manifestDigest = $contract.digest; plannedHeads = @($contract.entries | ForEach-Object { [pscustomobject]@{ repo = [string]$_.repo; sha = [string]$_.sha } }) }
    }
    "materialize" {
        if ([string]::IsNullOrWhiteSpace($ManifestPath)) { Throw-ManifestError "MANIFEST_PATH_REQUIRED" "ManifestPath is required for materialize." }
        $manifest = Read-ManifestJson -Path $ManifestPath -Name "build manifest"
        $contract = Assert-ManifestContract -Catalog $catalog -Manifest $manifest
        $heads = Materialize-Manifest -Contract $contract
        $result = [pscustomobject]@{ status = "PASS"; command = $Command; manifestPath = $ManifestPath; repositoryCount = @($heads).Count; coordinatorSha = [string]$manifest.coordinator.sha; manifestDigest = $contract.digest; heads = @($heads) }
    }
}

if ($Output -eq "json") { $result | ConvertTo-Json -Depth 12 }
else { Write-Output "$($result.status) multirepo manifest $($result.command): $($result.repositoryCount) repositories" }

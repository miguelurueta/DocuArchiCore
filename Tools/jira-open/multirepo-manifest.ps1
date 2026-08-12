param(
    [ValidateSet("generate", "validate", "materialize")]
    [string]$Command = "validate",
    [string]$ManifestPath,
    [string]$CatalogPath,
    [string]$WorkspaceRoot,
    [string]$CoordinatorPath,
    [string]$CoordinatorSha,
    [switch]$VerifyRemote,
    [ValidateSet("json", "human")]
    [string]$Output = "json"
)

$ErrorActionPreference = "Stop"

$repoRoot = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot "..\.."))
if ([string]::IsNullOrWhiteSpace($CatalogPath)) {
    $CatalogPath = Join-Path $repoRoot "openspec\context\repo-catalog.json"
}
if ([string]::IsNullOrWhiteSpace($CoordinatorPath)) {
    $CoordinatorPath = $repoRoot
}
$CoordinatorPath = [System.IO.Path]::GetFullPath($CoordinatorPath)
if ([string]::IsNullOrWhiteSpace($WorkspaceRoot)) {
    $WorkspaceRoot = [System.IO.Path]::GetFullPath((Join-Path $CoordinatorPath ".."))
}
$WorkspaceRoot = [System.IO.Path]::GetFullPath($WorkspaceRoot)

function Throw-ManifestError {
    param([string]$Message)
    throw "OPSXJ_MULTIREPO_MANIFEST_INVALID: $Message"
}

function Get-NormalizedRemote {
    param([string]$Remote)
    if ([string]::IsNullOrWhiteSpace($Remote)) { return "" }
    return (($Remote.Trim() -replace "\\", "/").TrimEnd("/").ToLowerInvariant())
}

function Read-ManifestJson {
    param([string]$Path, [string]$Name)
    if ([string]::IsNullOrWhiteSpace($Path) -or -not (Test-Path -LiteralPath $Path)) {
        Throw-ManifestError "$Name was not found."
    }
    try {
        return (Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json)
    }
    catch {
        Throw-ManifestError "$Name is not valid JSON."
    }
}

function Get-RequiredCatalogEntries {
    param($Catalog)

    if ($null -eq $Catalog.workspace -or [string]::IsNullOrWhiteSpace([string]$Catalog.workspace.coordinatorRepo)) {
        Throw-ManifestError "repo-catalog.json does not define workspace.coordinatorRepo."
    }
    $required = @($Catalog.repos | Where-Object { [bool]$_.requiredForBackendBuild -eq $true })
    if ($required.Count -eq 0) {
        Throw-ManifestError "repo-catalog.json has no requiredForBackendBuild repositories."
    }

    $seen = @{}
    foreach ($entry in $required) {
        $name = [string]$entry.name
        if ([string]::IsNullOrWhiteSpace($name) -or $name -ne [string]$entry.canonicalName) {
            Throw-ManifestError "Catalog contains a repository without a canonical name."
        }
        if ($seen.ContainsKey($name.ToLowerInvariant())) {
            Throw-ManifestError "Catalog contains duplicate repository '$name'."
        }
        if ([string]::IsNullOrWhiteSpace([string]$entry.remoteUrl)) {
            Throw-ManifestError "Catalog repository '$name' has no remoteUrl."
        }
        $seen[$name.ToLowerInvariant()] = $entry
    }

    $coordinatorName = [string]$Catalog.workspace.coordinatorRepo
    if (-not $seen.ContainsKey($coordinatorName.ToLowerInvariant())) {
        Throw-ManifestError "Coordinator '$coordinatorName' is not a required backend repository."
    }
    return @($required)
}

function Invoke-GitQuiet {
    param([string]$WorkingDirectory, [string[]]$Arguments)
    $previousPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $result = if ([string]::IsNullOrWhiteSpace($WorkingDirectory)) { & git @Arguments 2>&1 } else { & git -C $WorkingDirectory @Arguments 2>&1 }
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousPreference
    }
    return [pscustomobject]@{ exitCode = $exitCode; output = @($result) }
}

function Get-GitHead {
    param([string]$Path, [string]$RepoName)
    $result = Invoke-GitQuiet -WorkingDirectory $Path -Arguments @("rev-parse", "--verify", "HEAD")
    $sha = [string]($result.output | Select-Object -First 1)
    if ($result.exitCode -ne 0 -or $sha -notmatch "^[0-9a-fA-F]{40}$") {
        Throw-ManifestError "Repository '$RepoName' does not have a resolvable HEAD SHA."
    }
    return $sha.ToLowerInvariant()
}

function Get-CatalogRepoPath {
    param($CatalogEntry)
    if ([string]$CatalogEntry.name -eq [string]$script:catalog.workspace.coordinatorRepo) {
        return $CoordinatorPath
    }
    return [System.IO.Path]::GetFullPath((Join-Path $CoordinatorPath ([string]$CatalogEntry.relativePath)))
}

function Get-ManifestEntryList {
    param($Manifest)
    $entries = New-Object System.Collections.Generic.List[object]
    if ($null -eq $Manifest.coordinator) {
        Throw-ManifestError "Manifest does not define coordinator."
    }
    [void]$entries.Add($Manifest.coordinator)
    foreach ($entry in @($Manifest.repositories)) {
        [void]$entries.Add($entry)
    }
    return @($entries.ToArray())
}

function Assert-ManifestContract {
    param($Catalog, $Manifest)

    if ([int]$Manifest.schemaVersion -ne 1) {
        Throw-ManifestError "schemaVersion must be 1."
    }
    if ([string]$Manifest.solution -ne [string]$Catalog.workspace.solutionRelativePath) {
        Throw-ManifestError "Manifest solution does not match repo-catalog.json."
    }

    $required = @(Get-RequiredCatalogEntries -Catalog $Catalog)
    $catalogByName = @{}
    foreach ($entry in $required) { $catalogByName[([string]$entry.name).ToLowerInvariant()] = $entry }
    $entries = @(Get-ManifestEntryList -Manifest $Manifest)
    if ($entries.Count -ne $required.Count) {
        Throw-ManifestError "Manifest must contain exactly $($required.Count) required backend repositories."
    }

    $seen = @{}
    foreach ($entry in $entries) {
        foreach ($property in @("repo", "remote", "sha")) {
            if ($null -eq $entry.PSObject.Properties[$property] -or [string]::IsNullOrWhiteSpace([string]$entry.$property)) {
                Throw-ManifestError "Manifest repository entry is missing '$property'."
            }
        }
        $repoName = [string]$entry.repo
        $key = $repoName.ToLowerInvariant()
        if ($seen.ContainsKey($key)) {
            Throw-ManifestError "Manifest contains duplicate repository '$repoName'."
        }
        if (-not $catalogByName.ContainsKey($key)) {
            Throw-ManifestError "Manifest repository '$repoName' is not required by the catalog."
        }
        $catalogEntry = $catalogByName[$key]
        if ($repoName -ne [string]$catalogEntry.canonicalName) {
            Throw-ManifestError "Manifest repository '$repoName' is not canonical."
        }
        if ((Get-NormalizedRemote ([string]$entry.remote)) -ne (Get-NormalizedRemote ([string]$catalogEntry.remoteUrl))) {
            Throw-ManifestError "Manifest remote for '$repoName' does not match the catalog."
        }
        if ([string]$entry.sha -notmatch "^[0-9a-fA-F]{40}$") {
            Throw-ManifestError "Manifest SHA for '$repoName' is invalid."
        }
        $seen[$key] = $true
    }

    $coordinatorName = [string]$Catalog.workspace.coordinatorRepo
    if ([string]$Manifest.coordinator.repo -ne $coordinatorName) {
        Throw-ManifestError "Manifest coordinator must be '$coordinatorName'."
    }
    foreach ($entry in $required) {
        if (-not $seen.ContainsKey(([string]$entry.name).ToLowerInvariant())) {
            Throw-ManifestError "Manifest is missing required repository '$($entry.name)'."
        }
    }

    return [pscustomobject]@{ catalog = $Catalog; manifest = $Manifest; entries = $entries }
}

function New-Manifest {
    param($Catalog)
    $required = @(Get-RequiredCatalogEntries -Catalog $Catalog)
    $entries = @()
    foreach ($entry in $required) {
        $repoPath = Get-CatalogRepoPath -CatalogEntry $entry
        if (-not (Test-Path -LiteralPath (Join-Path $repoPath ".git"))) {
            Throw-ManifestError "Required repository '$($entry.name)' is not available locally."
        }
        $sha = if ([string]$entry.name -eq [string]$Catalog.workspace.coordinatorRepo -and -not [string]::IsNullOrWhiteSpace($CoordinatorSha)) { $CoordinatorSha } else { Get-GitHead -Path $repoPath -RepoName ([string]$entry.name) }
        if ($sha -notmatch "^[0-9a-fA-F]{40}$") {
            Throw-ManifestError "CoordinatorSha must be a 40-character SHA."
        }
        $entries += [pscustomobject]@{
            repo = [string]$entry.canonicalName
            remote = [string]$entry.remoteUrl
            sha = $sha.ToLowerInvariant()
        }
    }
    $coordinatorName = [string]$Catalog.workspace.coordinatorRepo
    $coordinator = @($entries | Where-Object { $_.repo -eq $coordinatorName })[0]
    return [pscustomobject]@{
        schemaVersion = 1
        catalogVersion = [string]$Catalog.catalogVersion
        solution = [string]$Catalog.workspace.solutionRelativePath
        coordinator = [pscustomobject]@{
            repo = $coordinator.repo
            remote = $coordinator.remote
            sha = $coordinator.sha
            snapshotKind = "functional_commit"
        }
        repositories = @($entries | Where-Object { $_.repo -ne $coordinatorName })
    }
}

function Materialize-Manifest {
    param($Contract)

    $heads = New-Object System.Collections.Generic.List[object]
    foreach ($entry in @($Contract.entries)) {
        $destination = Join-Path $WorkspaceRoot ([string]$entry.repo)
        if ([string]$entry.repo -eq [string]$Contract.catalog.workspace.coordinatorRepo) {
            $destination = $CoordinatorPath
        }
        if (-not (Test-Path -LiteralPath (Join-Path $destination ".git"))) {
            if (Test-Path -LiteralPath $destination) {
                Throw-ManifestError "Destination for '$($entry.repo)' exists but is not a Git repository."
            }
            $clone = Invoke-GitQuiet -WorkingDirectory "" -Arguments @("clone", "--no-checkout", [string]$entry.remote, $destination)
            if ($clone.exitCode -ne 0) {
                Throw-ManifestError "Repository '$($entry.repo)' could not be materialized from its authorized remote."
            }
        }
        $origin = Invoke-GitQuiet -WorkingDirectory $destination -Arguments @("remote", "get-url", "origin")
        $actualRemote = [string]($origin.output | Select-Object -First 1)
        if ($origin.exitCode -ne 0 -or (Get-NormalizedRemote $actualRemote) -ne (Get-NormalizedRemote ([string]$entry.remote))) {
            Throw-ManifestError "Repository '$($entry.repo)' origin does not match the manifest remote."
        }
        $fetch = Invoke-GitQuiet -WorkingDirectory $destination -Arguments @("fetch", "origin", [string]$entry.sha, "--depth=1")
        if ($fetch.exitCode -ne 0) {
            Throw-ManifestError "Manifest SHA for '$($entry.repo)' could not be fetched from its authorized remote."
        }
        $exists = Invoke-GitQuiet -WorkingDirectory $destination -Arguments @("cat-file", "-e", "$($entry.sha)^{commit}")
        if ($exists.exitCode -ne 0) {
            Throw-ManifestError "Manifest SHA for '$($entry.repo)' does not exist in its authorized remote."
        }
        $checkout = Invoke-GitQuiet -WorkingDirectory $destination -Arguments @("checkout", "--detach", [string]$entry.sha)
        if ($checkout.exitCode -ne 0) {
            Throw-ManifestError "Repository '$($entry.repo)' could not checkout the manifest SHA."
        }
        $head = Get-GitHead -Path $destination -RepoName ([string]$entry.repo)
        if ($head -ne ([string]$entry.sha).ToLowerInvariant()) {
            Throw-ManifestError "Repository '$($entry.repo)' HEAD does not match its manifest SHA."
        }
        [void]$heads.Add([pscustomobject]@{ repo = [string]$entry.repo; sha = $head; path = $destination })
    }
    return @($heads.ToArray())
}

$catalog = Read-ManifestJson -Path $CatalogPath -Name "repo-catalog.json"
switch ($Command) {
    "generate" {
        if ([string]::IsNullOrWhiteSpace($ManifestPath)) {
            Throw-ManifestError "ManifestPath is required for generate."
        }
        $manifest = New-Manifest -Catalog $catalog
        $manifestDirectory = Split-Path -Parent $ManifestPath
        if (-not [string]::IsNullOrWhiteSpace($manifestDirectory)) {
            New-Item -ItemType Directory -Path $manifestDirectory -Force | Out-Null
        }
        $manifest | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $ManifestPath -Encoding utf8
        $result = [pscustomobject]@{ status = "PASS"; command = $Command; manifestPath = $ManifestPath; repositoryCount = 1 + @($manifest.repositories).Count; coordinatorSha = [string]$manifest.coordinator.sha }
    }
    "validate" {
        if ([string]::IsNullOrWhiteSpace($ManifestPath)) {
            Throw-ManifestError "ManifestPath is required for validate."
        }
        $manifest = Read-ManifestJson -Path $ManifestPath -Name "build manifest"
        $contract = Assert-ManifestContract -Catalog $catalog -Manifest $manifest
        $result = [pscustomobject]@{ status = "PASS"; command = $Command; manifestPath = $ManifestPath; repositoryCount = @($contract.entries).Count; coordinatorSha = [string]$manifest.coordinator.sha; remoteVerification = [bool]$VerifyRemote }
    }
    "materialize" {
        if ([string]::IsNullOrWhiteSpace($ManifestPath)) {
            Throw-ManifestError "ManifestPath is required for materialize."
        }
        $manifest = Read-ManifestJson -Path $ManifestPath -Name "build manifest"
        $contract = Assert-ManifestContract -Catalog $catalog -Manifest $manifest
        $heads = Materialize-Manifest -Contract $contract
        $result = [pscustomobject]@{ status = "PASS"; command = $Command; manifestPath = $ManifestPath; repositoryCount = @($heads).Count; heads = @($heads) }
    }
}

if ($Output -eq "json") {
    $result | ConvertTo-Json -Depth 10
}
else {
    Write-Output "$($result.status) multirepo manifest $($result.command): $($result.repositoryCount) repositories"
}

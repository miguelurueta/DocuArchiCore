param(
    [string]$RepoRoot,
    [string]$WorkspaceRoot,

    [ValidateSet("human", "json")]
    [string]$Output = "human",

    [switch]$CheckOnlineRemotes
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($RepoRoot)) {
    $RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
}
$RepoRoot = [System.IO.Path]::GetFullPath($RepoRoot)

if ([string]::IsNullOrWhiteSpace($WorkspaceRoot)) {
    $WorkspaceRoot = [System.IO.Path]::GetFullPath((Join-Path $RepoRoot ".."))
}
$WorkspaceRoot = [System.IO.Path]::GetFullPath($WorkspaceRoot)

$ReportDir = Join-Path $PSScriptRoot ".opsxj\reports"
$ReportPath = Join-Path $ReportDir "workspace-hygiene-report.json"
$started = Get-Date
$runId = [guid]::NewGuid().ToString("N")

function ConvertTo-DisplayPath {
    param([string]$Path)
    if ([string]::IsNullOrWhiteSpace($Path)) { return "" }
    try {
        $full = [System.IO.Path]::GetFullPath($Path)
        $root = $WorkspaceRoot.TrimEnd("\", "/")
        if ($full.StartsWith($root, [System.StringComparison]::OrdinalIgnoreCase)) {
            $relative = $full.Substring($root.Length).TrimStart("\", "/")
            if ([string]::IsNullOrWhiteSpace($relative)) { return "." }
            return ($relative -replace "\\", "/")
        }
        return ($full -replace "\\", "/")
    }
    catch {
        return ($Path -replace "\\", "/")
    }
}

function New-Finding {
    param(
        [string]$Severity,
        [string]$Type,
        [string]$Message,
        [string]$Path = "",
        [string]$Repo = "",
        [string]$Origin = "",
        [string]$SuggestedAction = "Review manually before changing the workspace."
    )
    [pscustomobject]@{
        severity = $Severity
        type = $Type
        repo = $Repo
        path = (ConvertTo-DisplayPath $Path)
        origin = $Origin
        message = $Message
        suggestedAction = $SuggestedAction
    }
}

function Read-JsonFile {
    param([string]$Path, [string]$Name)
    if (-not (Test-Path -LiteralPath $Path)) {
        throw "$Name not found: $(ConvertTo-DisplayPath $Path)"
    }
    try {
        return (Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json)
    }
    catch {
        throw "$Name is invalid JSON: $($_.Exception.Message)"
    }
}

function Test-RequiredCommand {
    param([string]$Name)
    return ($null -ne (Get-Command $Name -ErrorAction SilentlyContinue))
}

function Resolve-InWorkspacePath {
    param([string]$Base, [string]$RelativePath)
    $full = [System.IO.Path]::GetFullPath((Join-Path $Base $RelativePath))
    $root = $WorkspaceRoot.TrimEnd("\", "/")
    if (-not $full.StartsWith($root, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "Path escapes workspace root: $RelativePath"
    }
    return $full
}

function Test-RelativePolicyPath {
    param([string]$Path)
    if ([string]::IsNullOrWhiteSpace($Path)) { return $false }
    if ([System.IO.Path]::IsPathRooted($Path)) { return $false }
    if ($Path -match "^[a-zA-Z][a-zA-Z0-9+.-]*://") { return $false }
    $full = [System.IO.Path]::GetFullPath((Join-Path $WorkspaceRoot $Path))
    return $full.StartsWith($WorkspaceRoot.TrimEnd("\", "/"), [System.StringComparison]::OrdinalIgnoreCase)
}

function Normalize-RemoteUrl {
    param([string]$Url)
    if ([string]::IsNullOrWhiteSpace($Url)) { return "" }
    $value = ($Url.Trim() -replace "\\", "/")
    if ($value -match "^git@github\.com:(.+)$") {
        $value = "https://github.com/$($Matches[1])"
    }
    $value = $value.TrimEnd("/")
    if ($value.EndsWith(".git", [System.StringComparison]::OrdinalIgnoreCase)) {
        $value = $value.Substring(0, $value.Length - 4)
    }
    return $value.ToLowerInvariant()
}

function Get-GitOrigin {
    param([string]$Path)
    if (-not (Test-Path -LiteralPath (Join-Path $Path ".git"))) { return "" }
    $previousErrorActionPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $origin = & git -C $Path remote get-url origin 2>$null
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
    }
    if ($exitCode -ne 0) { return "" }
    return (($origin | Select-Object -First 1) -as [string]).Trim()
}

function Get-RepoAbsolutePath {
    param($Repo)
    return Resolve-InWorkspacePath -Base $RepoRoot -RelativePath ([string]$Repo.relativePath)
}

function Test-PathUnderAny {
    param([string]$Path, [string[]]$Roots)
    $full = [System.IO.Path]::GetFullPath($Path).TrimEnd("\", "/")
    foreach ($root in @($Roots)) {
        if ([string]::IsNullOrWhiteSpace($root)) { continue }
        $rootFull = [System.IO.Path]::GetFullPath($root).TrimEnd("\", "/")
        if ($full.Equals($rootFull, [System.StringComparison]::OrdinalIgnoreCase) -or
            $full.StartsWith($rootFull + [System.IO.Path]::DirectorySeparatorChar, [System.StringComparison]::OrdinalIgnoreCase) -or
            $full.StartsWith($rootFull + [System.IO.Path]::AltDirectorySeparatorChar, [System.StringComparison]::OrdinalIgnoreCase)) {
            return $true
        }
    }
    return $false
}

function Test-NameMatchesPattern {
    param([string]$Name, [object[]]$Patterns)
    foreach ($pattern in @($Patterns)) {
        if ($Name -like [string]$pattern) { return $true }
    }
    return $false
}

function Test-PolicyContract {
    param($Policy, $Catalog)
    $findings = New-Object System.Collections.Generic.List[object]
    if ([string]::IsNullOrWhiteSpace([string]$Policy.schemaVersion)) {
        $findings.Add((New-Finding "error" "invalid-policy" "workspace-layout-policy.json must define schemaVersion.")) | Out-Null
    }
    if ([string]::IsNullOrWhiteSpace([string]$Policy.policyVersion)) {
        $findings.Add((New-Finding "error" "invalid-policy" "workspace-layout-policy.json must define policyVersion.")) | Out-Null
    }
    foreach ($property in @("allowedAuxiliaryPaths", "managedWorktreeRoots", "ambiguousNamePatterns")) {
        if (-not ($Policy.PSObject.Properties.Name -contains $property) -or @($Policy.$property).Count -eq 0) {
            $findings.Add((New-Finding "error" "invalid-policy" "workspace-layout-policy.json must define $property.")) | Out-Null
        }
    }
    foreach ($path in @($Policy.allowedAuxiliaryPaths + $Policy.managedWorktreeRoots)) {
        if (-not (Test-RelativePolicyPath ([string]$path))) {
            $findings.Add((New-Finding "error" "invalid-policy" "Policy path '$path' must be relative and stay inside workspace." "" "" "" "Use relative workspace paths only.")) | Out-Null
        }
        if ([string]$path -match "^[a-zA-Z][a-zA-Z0-9+.-]*://") {
            $findings.Add((New-Finding "error" "invalid-policy" "Policy path '$path' must not contain remote URLs.")) | Out-Null
        }
    }
    $catalogNames = @($Catalog.repos | ForEach-Object { [string]$_.name })
    foreach ($path in @($Policy.allowedAuxiliaryPaths + $Policy.managedWorktreeRoots)) {
        $leaf = Split-Path ([string]$path) -Leaf
        if ($catalogNames -contains $leaf -or $catalogNames -contains [string]$path) {
            $findings.Add((New-Finding "error" "invalid-policy" "Policy must not duplicate official repo '$path'.")) | Out-Null
        }
    }
    return $findings.ToArray()
}

function Get-GitFolders {
    $folders = New-Object System.Collections.Generic.List[string]
    foreach ($gitPath in @(Get-ChildItem -LiteralPath $WorkspaceRoot -Recurse -Force -ErrorAction SilentlyContinue | Where-Object { $_.Name -eq ".git" })) {
        $repoPath = if ($gitPath.PSIsContainer) { Split-Path -Parent $gitPath.FullName } else { Split-Path -Parent $gitPath.FullName }
        if ($repoPath -match "\\(\.opsxj\\reports|bin|obj|node_modules)($|\\)") { continue }
        $folders.Add([System.IO.Path]::GetFullPath($repoPath)) | Out-Null
    }
    return @($folders.ToArray() | Sort-Object -Unique)
}

function Get-WorktreeEntries {
    param([string[]]$OfficialRepoPaths)
    $entries = New-Object System.Collections.Generic.List[object]
    foreach ($repoPath in @($OfficialRepoPaths)) {
        if (-not (Test-Path -LiteralPath (Join-Path $repoPath ".git"))) { continue }
        $previousErrorActionPreference = $ErrorActionPreference
        try {
            $ErrorActionPreference = "Continue"
            $lines = @(& git -C $repoPath worktree list --porcelain 2>$null)
            $exitCode = $LASTEXITCODE
        }
        finally {
            $ErrorActionPreference = $previousErrorActionPreference
        }
        if ($exitCode -ne 0) { continue }
        foreach ($line in $lines) {
            if ($line -like "worktree *") {
                $path = $line.Substring("worktree ".Length)
                $entries.Add([pscustomobject]@{
                    sourceRepo = $repoPath
                    path = [System.IO.Path]::GetFullPath($path)
                }) | Out-Null
            }
        }
    }
    return @($entries.ToArray() | Sort-Object path -Unique)
}

$errors = New-Object System.Collections.Generic.List[object]
$warnings = New-Object System.Collections.Generic.List[object]
$infos = New-Object System.Collections.Generic.List[object]
$reposDetected = New-Object System.Collections.Generic.List[object]
$reposCatalogued = New-Object System.Collections.Generic.List[object]
$ambiguousClones = New-Object System.Collections.Generic.List[object]
$duplicateOrigins = New-Object System.Collections.Generic.List[object]
$orphanWorktrees = New-Object System.Collections.Generic.List[object]
$unknownRepositories = New-Object System.Collections.Generic.List[object]
$managedWorktrees = New-Object System.Collections.Generic.List[object]
$unmanagedWorktrees = New-Object System.Collections.Generic.List[object]
$catalog = $null
$policy = $null

try {
    if (-not (Test-Path -LiteralPath $WorkspaceRoot)) {
        throw "WorkspaceRoot does not exist: $WorkspaceRoot"
    }
    if (-not (Test-RequiredCommand "git")) {
        throw "Git executable was not found."
    }

    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    $policyPath = Join-Path $RepoRoot "openspec\context\workspace-layout-policy.json"
    $catalog = Read-JsonFile -Path $catalogPath -Name "repo-catalog"
    $policy = Read-JsonFile -Path $policyPath -Name "workspace-layout-policy"

    foreach ($finding in @(Test-PolicyContract -Policy $policy -Catalog $catalog)) {
        if ($finding.severity -eq "error") { $errors.Add($finding) | Out-Null } else { $warnings.Add($finding) | Out-Null }
    }

    $officialPaths = @{}
    $officialOrigins = @{}
    $officialPathList = New-Object System.Collections.Generic.List[string]
    foreach ($repo in @($catalog.repos)) {
        $repoPath = Get-RepoAbsolutePath $repo
        $origin = if (Test-Path -LiteralPath $repoPath) { Get-GitOrigin $repoPath } else { "" }
        $expectedOrigin = Normalize-RemoteUrl ([string]$repo.remoteUrl)
        $officialPaths[($repoPath.ToLowerInvariant())] = [string]$repo.name
        $officialOrigins[$expectedOrigin] = [string]$repo.name
        $officialPathList.Add($repoPath) | Out-Null
        $status = if (Test-Path -LiteralPath $repoPath) { "present" } elseif ([bool]$repo.requiredForBackendBuild) { "missing" } else { "optional_missing" }
        $entry = [pscustomobject]@{
            name = [string]$repo.name
            path = (ConvertTo-DisplayPath $repoPath)
            expectedOrigin = [string]$repo.remoteUrl
            origin = $origin
            status = $status
        }
        $reposCatalogued.Add($entry) | Out-Null
        if ($status -eq "missing") {
            $warnings.Add((New-Finding "warning" "missing-repository" "Catalog repo '$($repo.name)' is absent." $repoPath ([string]$repo.name) "" "Materialize the repo with workspace bootstrap if it is needed.")) | Out-Null
        }
    }

    $allowedAuxiliaryRoots = @($policy.allowedAuxiliaryPaths | ForEach-Object { Resolve-InWorkspacePath -Base $WorkspaceRoot -RelativePath ([string]$_) })
    $managedRoots = @($policy.managedWorktreeRoots | ForEach-Object { Resolve-InWorkspacePath -Base $WorkspaceRoot -RelativePath ([string]$_) })
    $gitFolders = @(Get-GitFolders)
    $originGroups = @{}

    foreach ($folder in $gitFolders) {
        $origin = Get-GitOrigin $folder
        $normalizedOrigin = Normalize-RemoteUrl $origin
        $isOfficialPath = $officialPaths.ContainsKey($folder.ToLowerInvariant())
        $officialRepoByOrigin = if ($officialOrigins.ContainsKey($normalizedOrigin)) { $officialOrigins[$normalizedOrigin] } else { "" }
        $leaf = Split-Path $folder -Leaf
        $isAllowedAuxiliary = Test-PathUnderAny -Path $folder -Roots $allowedAuxiliaryRoots
        $isAmbiguousName = Test-NameMatchesPattern -Name $leaf -Patterns @($policy.ambiguousNamePatterns)
        $repoName = if ($isOfficialPath) { $officialPaths[$folder.ToLowerInvariant()] } elseif ($officialRepoByOrigin) { $officialRepoByOrigin } else { "" }

        $entry = [pscustomobject]@{
            repo = $repoName
            absolutePath = $folder
            path = (ConvertTo-DisplayPath $folder)
            origin = $origin
            officialPath = $isOfficialPath
            allowedAuxiliary = $isAllowedAuxiliary
        }
        $reposDetected.Add($entry) | Out-Null

        if (-not [string]::IsNullOrWhiteSpace($normalizedOrigin)) {
            if (-not $originGroups.ContainsKey($normalizedOrigin)) {
                $originGroups[$normalizedOrigin] = New-Object System.Collections.Generic.List[object]
            }
            $originGroups[$normalizedOrigin].Add($entry) | Out-Null
        }

        if (($isAmbiguousName -or ($officialRepoByOrigin -and -not $isOfficialPath)) -and -not $isAllowedAuxiliary) {
            $finding = New-Finding "warning" "ambiguous-clone" "Folder appears to be a historical or ambiguous clone." $folder $repoName $origin "Review manually and archive outside the active workspace if no longer needed."
            $warnings.Add($finding) | Out-Null
            $ambiguousClones.Add($finding) | Out-Null
        }
        elseif (-not $isOfficialPath -and -not $isAllowedAuxiliary -and -not $officialRepoByOrigin) {
            $finding = New-Finding "warning" "unknown-repository" "Git repository is not declared in repo-catalog.json and is not allowed by workspace-layout-policy.json." $folder "" $origin "Move it outside the active workspace if it is not part of DocuArchi."
            $warnings.Add($finding) | Out-Null
            $unknownRepositories.Add($finding) | Out-Null
        }
    }

    foreach ($key in $originGroups.Keys) {
        $items = @($originGroups[$key].ToArray())
        if ($items.Count -gt 1) {
            foreach ($item in $items) {
                if (-not [bool]$item.officialPath) {
                    $finding = New-Finding "warning" "duplicate-origin" "Multiple Git folders point to the same normalized origin." $item.absolutePath $item.repo $item.origin "Keep the official path active and archive duplicates manually."
                    $warnings.Add($finding) | Out-Null
                    $duplicateOrigins.Add($finding) | Out-Null
                }
            }
        }
    }

    foreach ($worktree in @(Get-WorktreeEntries -OfficialRepoPaths $officialPathList.ToArray())) {
        $exists = Test-Path -LiteralPath $worktree.path
        $isManaged = Test-PathUnderAny -Path $worktree.path -Roots $managedRoots
        if (-not $exists) {
            $finding = New-Finding "warning" "orphan-worktree" "Git worktree path is listed but cannot be resolved." $worktree.path "" "" "Review the worktree manually from its source repo."
            $warnings.Add($finding) | Out-Null
            $orphanWorktrees.Add($finding) | Out-Null
        }
        elseif ($officialPaths.ContainsKey($worktree.path.ToLowerInvariant())) {
            $infos.Add((New-Finding "info" "official-worktree" "Git worktree is the official catalog path." $worktree.path $officialPaths[$worktree.path.ToLowerInvariant()] "" "No action required.")) | Out-Null
        }
        elseif ($isManaged) {
            $managedWorktrees.Add([pscustomobject]@{ path = (ConvertTo-DisplayPath $worktree.path); sourceRepo = (ConvertTo-DisplayPath $worktree.sourceRepo) }) | Out-Null
        }
        else {
            $finding = New-Finding "warning" "unmanaged-worktree" "Git worktree is valid but outside managed worktree roots." $worktree.path "" "" "Use a managed worktree root for future worktrees."
            $warnings.Add($finding) | Out-Null
            $unmanagedWorktrees.Add($finding) | Out-Null
        }
    }

    if ($CheckOnlineRemotes) {
        $infos.Add((New-Finding "info" "online-check-requested" "Online remote checking was requested, but SCRUM-265 keeps remote validation advisory and non-mutating." "" "" "" "Use repository-specific tooling for deeper remote diagnostics.")) | Out-Null
    }
}
catch {
    $errors.Add((New-Finding "error" "runtime-error" $_.Exception.Message "" "" "" "Fix the reported runtime input and rerun workspace:hygiene.")) | Out-Null
}

$duration = [int]((Get-Date) - $started).TotalMilliseconds
$warningArray = $warnings.ToArray()
$errorArray = $errors.ToArray()
$infoArray = $infos.ToArray()
$workspaceMode = if (@($reposCatalogued | Where-Object { $_.status -eq "missing" }).Count -gt 0) { "partial" } else { "full" }
$status = if ($errorArray.Count -gt 0) { "FAIL" } elseif ($warningArray.Count -gt 0) { "WARN" } else { "PASS" }

$report = [pscustomobject]@{
    status = $status
    command = "workspace:hygiene"
    runId = $runId
    timestamp = (Get-Date).ToString("o")
    workspaceMode = $workspaceMode
    workspaceRoot = (ConvertTo-DisplayPath $WorkspaceRoot)
    repoRoot = (ConvertTo-DisplayPath $RepoRoot)
    catalogVersion = if ($null -ne $catalog) { [string]$catalog.catalogVersion } else { "" }
    policyVersion = if ($null -ne $policy) { [string]$policy.policyVersion } else { "" }
    checkOnlineRemotes = [bool]$CheckOnlineRemotes
    reposDetected = $reposDetected.ToArray()
    reposCatalogued = $reposCatalogued.ToArray()
    ambiguousClones = $ambiguousClones.ToArray()
    duplicateOrigins = $duplicateOrigins.ToArray()
    orphanWorktrees = $orphanWorktrees.ToArray()
    unknownRepositories = $unknownRepositories.ToArray()
    managedWorktrees = $managedWorktrees.ToArray()
    unmanagedWorktrees = $unmanagedWorktrees.ToArray()
    warnings = $warningArray
    errors = $errorArray
    infos = $infoArray
    durationMs = $duration
}

New-Item -ItemType Directory -Path $ReportDir -Force | Out-Null
$report | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $ReportPath -Encoding UTF8

if ($Output -eq "json") {
    $report | ConvertTo-Json -Depth 12
}
else {
    Write-Output "$($report.status) workspace:hygiene"
    Write-Output ""
    Write-Output "WorkspaceMode: $($report.workspaceMode)"
    Write-Output "CatalogVersion: $($report.catalogVersion)"
    Write-Output "PolicyVersion: $($report.policyVersion)"
    Write-Output "Report: $(ConvertTo-DisplayPath $ReportPath)"
    Write-Output "ReposDetected: $(@($report.reposDetected).Count)"
    Write-Output "AmbiguousClones: $(@($report.ambiguousClones).Count)"
    Write-Output "DuplicateOrigins: $(@($report.duplicateOrigins).Count)"
    Write-Output "UnknownRepositories: $(@($report.unknownRepositories).Count)"
    Write-Output "Warnings: $(@($report.warnings).Count)"
    Write-Output "Errors: $(@($report.errors).Count)"
    foreach ($finding in @($report.errors + $report.warnings)) {
        Write-Output ""
        Write-Output "Type:"
        Write-Output $finding.type
        Write-Output "Severity:"
        Write-Output $finding.severity
        if (-not [string]::IsNullOrWhiteSpace($finding.repo)) {
            Write-Output "Repo:"
            Write-Output $finding.repo
        }
        if (-not [string]::IsNullOrWhiteSpace($finding.path)) {
            Write-Output "Path:"
            Write-Output $finding.path
        }
        if (-not [string]::IsNullOrWhiteSpace($finding.origin)) {
            Write-Output "Origin:"
            Write-Output $finding.origin
        }
        Write-Output "Problem:"
        Write-Output $finding.message
        Write-Output "Suggested Action:"
        Write-Output $finding.suggestedAction
    }
}

if ($report.status -eq "FAIL") { exit 1 }
exit 0

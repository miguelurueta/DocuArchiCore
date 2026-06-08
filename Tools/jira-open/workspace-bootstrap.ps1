param(
    [string]$RepoRoot,
    [string]$WorkspaceRoot,

    [ValidateSet("required", "on_demand")]
    [string]$Materialization = "required",

    [string[]]$IncludeOptionalRepos = @(),

    [switch]$DryRun,
    [switch]$SkipRestore,

    [ValidateSet("human", "json")]
    [string]$Output = "human"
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
$ReportPath = Join-Path $ReportDir "workspace-bootstrap-report.json"

function New-Finding {
    param(
        [string]$Severity,
        [string]$Code,
        [string]$Message,
        [string]$Path = ""
    )

    [pscustomobject]@{
        severity = $Severity
        code = $Code
        message = $Message
        path = (ConvertTo-DisplayPath $Path)
    }
}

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
    $command = Get-Command $Name -ErrorAction SilentlyContinue
    return ($null -ne $command)
}

function Get-RepoAbsolutePath {
    param($Repo)
    return [System.IO.Path]::GetFullPath((Join-Path $RepoRoot ([string]$Repo.relativePath)))
}

function Test-PathInsideWorkspace {
    param([string]$Path)
    $full = [System.IO.Path]::GetFullPath($Path)
    $root = $WorkspaceRoot.TrimEnd("\", "/")
    return $full.StartsWith($root, [System.StringComparison]::OrdinalIgnoreCase)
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

function Normalize-RemoteUrl {
    param([string]$Url)
    if ([string]::IsNullOrWhiteSpace($Url)) { return "" }
    return (($Url.Trim() -replace "\\", "/").TrimEnd("/"))
}

function Test-GitDirty {
    param([string]$Path)
    if (-not (Test-Path -LiteralPath (Join-Path $Path ".git"))) { return $false }
    $status = & git -C $Path status --porcelain 2>$null
    return (-not [string]::IsNullOrWhiteSpace(($status -join "")))
}

function Test-CatalogContract {
    param($Catalog)
    $errors = New-Object System.Collections.Generic.List[object]

    foreach ($field in @("schemaVersion", "catalogVersion", "workspace", "repos")) {
        if ($Catalog.PSObject.Properties.Name -notcontains $field) {
            $errors.Add((New-Finding "error" "invalid_catalog" "repo-catalog.json missing '$field'." "openspec/context/repo-catalog.json")) | Out-Null
        }
    }

    $seen = @{}
    foreach ($repo in @($Catalog.repos)) {
        foreach ($field in @("name", "relativePath", "remoteUrl", "projectFile", "requiredForBackendBuild", "optional", "materializeOnlyOnExplicitImpact")) {
            if ($repo.PSObject.Properties.Name -notcontains $field) {
                $errors.Add((New-Finding "error" "invalid_catalog_repo" "Repo '$($repo.name)' missing '$field'." "openspec/context/repo-catalog.json")) | Out-Null
            }
        }
        $name = [string]$repo.name
        if ($seen.ContainsKey($name)) {
            $errors.Add((New-Finding "error" "duplicate_repo" "Catalog declares repo '$name' more than once." "openspec/context/repo-catalog.json")) | Out-Null
        }
        else {
            $seen[$name] = $true
        }
    }

    return $errors.ToArray()
}

function Get-WorkspaceMode {
    param($Repos)
    $required = @($Repos | Where-Object { [bool]$_.requiredForBackendBuild -eq $true })
    $present = @($required | Where-Object { Test-Path -LiteralPath (Get-RepoAbsolutePath $_) })
    if ($present.Count -eq 0) { return "CATALOG_ONLY" }
    if ($present.Count -eq $required.Count) { return "FULL" }
    return "PARTIAL"
}

function New-RepoResult {
    param($Repo, [string]$Status, [string]$Path, [string]$Message = "")
    [pscustomobject]@{
        name = [string]$Repo.name
        requiredForBackendBuild = [bool]$Repo.requiredForBackendBuild
        optional = [bool]$Repo.optional
        materializeOnlyOnExplicitImpact = [bool]$Repo.materializeOnlyOnExplicitImpact
        relativePath = [string]$Repo.relativePath
        path = (ConvertTo-DisplayPath $Path)
        remoteUrl = [string]$Repo.remoteUrl
        status = $Status
        message = $Message
    }
}

$started = Get-Date
$warnings = New-Object System.Collections.Generic.List[object]
$errors = New-Object System.Collections.Generic.List[object]
$repoResults = New-Object System.Collections.Generic.List[object]

try {
    if (-not (Test-Path -LiteralPath $RepoRoot)) {
        throw "RepoRoot does not exist: $RepoRoot"
    }
    if (-not (Test-Path -LiteralPath $WorkspaceRoot)) {
        throw "WorkspaceRoot does not exist: $WorkspaceRoot"
    }

    foreach ($command in @("git", "dotnet", "node", "npm")) {
        if (-not (Test-RequiredCommand $command)) {
            $errors.Add((New-Finding "error" "missing_prerequisite" "Required command '$command' was not found in PATH." "")) | Out-Null
        }
    }

    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    $catalog = Read-JsonFile -Path $catalogPath -Name "repo-catalog.json"
    foreach ($error in @(Test-CatalogContract $catalog)) { $errors.Add($error) | Out-Null }

    if ($errors.Count -eq 0) {
        $includeOptionalSet = @{}
        foreach ($name in @($IncludeOptionalRepos)) {
            if (-not [string]::IsNullOrWhiteSpace($name)) {
                $includeOptionalSet[$name.Trim()] = $true
            }
        }

        foreach ($repo in @($catalog.repos)) {
            $repoPath = Get-RepoAbsolutePath $repo
            $isRequired = [bool]$repo.requiredForBackendBuild
            $isOptionalRequested = $includeOptionalSet.ContainsKey([string]$repo.name)
            $shouldMaterialize = $isRequired -or ($Materialization -eq "on_demand" -and $isOptionalRequested)

            if (-not (Test-PathInsideWorkspace $repoPath)) {
                $errors.Add((New-Finding "error" "path_outside_workspace" "Repo '$($repo.name)' resolves outside WorkspaceRoot." $repoPath)) | Out-Null
                $repoResults.Add((New-RepoResult $repo "failed" $repoPath "Path outside WorkspaceRoot.")) | Out-Null
                continue
            }

            if (-not $shouldMaterialize) {
                $repoResults.Add((New-RepoResult $repo "skipped" $repoPath "Optional repo not requested.")) | Out-Null
                continue
            }

            if (Test-Path -LiteralPath $repoPath) {
                if (-not (Test-Path -LiteralPath (Join-Path $repoPath ".git"))) {
                    $errors.Add((New-Finding "error" "existing_non_git_folder" "Target path for '$($repo.name)' exists but is not a Git repo. Bootstrap will not overwrite it." $repoPath)) | Out-Null
                    $repoResults.Add((New-RepoResult $repo "failed" $repoPath "Existing non-Git folder.")) | Out-Null
                    continue
                }

                $origin = Get-GitOrigin $repoPath
                if (-not [string]::IsNullOrWhiteSpace($origin) -and (Normalize-RemoteUrl $origin) -ne (Normalize-RemoteUrl ([string]$repo.remoteUrl))) {
                    $warnings.Add((New-Finding "warning" "remote_mismatch" "Repo '$($repo.name)' origin differs from catalog. Bootstrap will not modify it." $repoPath)) | Out-Null
                    $repoResults.Add((New-RepoResult $repo "warning" $repoPath "Origin mismatch: $origin")) | Out-Null
                    continue
                }

                if (Test-GitDirty $repoPath) {
                    $warnings.Add((New-Finding "warning" "dirty_repo" "Repo '$($repo.name)' has local changes. Bootstrap will not pull or checkout." $repoPath)) | Out-Null
                    $repoResults.Add((New-RepoResult $repo "dirty" $repoPath "Existing repo has local changes.")) | Out-Null
                    continue
                }

                $repoResults.Add((New-RepoResult $repo "existing" $repoPath "Repo already present.")) | Out-Null
                continue
            }

            if ($DryRun) {
                $repoResults.Add((New-RepoResult $repo "planned" $repoPath "Would clone missing repo.")) | Out-Null
                continue
            }

            $parent = Split-Path -Parent $repoPath
            if (-not (Test-Path -LiteralPath $parent)) {
                New-Item -ItemType Directory -Path $parent -Force | Out-Null
            }

            $previousErrorActionPreference = $ErrorActionPreference
            try {
                $ErrorActionPreference = "Continue"
                $cloneOutput = & git clone ([string]$repo.remoteUrl) $repoPath 2>&1
                $cloneExitCode = $LASTEXITCODE
            }
            finally {
                $ErrorActionPreference = $previousErrorActionPreference
            }
            if ($cloneExitCode -ne 0) {
                $errors.Add((New-Finding "error" "clone_failed" "Clone failed for '$($repo.name)': $($cloneOutput -join ' ')" $repoPath)) | Out-Null
                $repoResults.Add((New-RepoResult $repo "failed" $repoPath "Clone failed.")) | Out-Null
                continue
            }

            $repoResults.Add((New-RepoResult $repo "cloned" $repoPath "Repo cloned.")) | Out-Null
        }
    }

    $workspaceMode = if ($null -ne $catalog) { Get-WorkspaceMode @($catalog.repos) } else { "UNKNOWN" }

    $restoreResult = [pscustomobject]@{
        skipped = $true
        exitCode = $null
        message = "Skipped."
    }
    if (-not $SkipRestore -and -not $DryRun -and $workspaceMode -eq "FULL" -and $errors.Count -eq 0) {
        $solutionRelative = if ($catalog.workspace.PSObject.Properties.Name -contains "solutionRelativePath") { [string]$catalog.workspace.solutionRelativePath } else { "DocuArchiCore.sln" }
        $solutionPath = Join-Path $RepoRoot $solutionRelative
        if (Test-Path -LiteralPath $solutionPath) {
            $previousErrorActionPreference = $ErrorActionPreference
            try {
                $ErrorActionPreference = "Continue"
                $restoreOutput = & dotnet restore $solutionPath 2>&1
                $restoreExitCode = $LASTEXITCODE
            }
            finally {
                $ErrorActionPreference = $previousErrorActionPreference
            }
            $restoreResult = [pscustomobject]@{
                skipped = $false
                exitCode = $restoreExitCode
                message = if ($restoreExitCode -eq 0) { "Restore completed." } else { ($restoreOutput -join " ") }
            }
            if ($restoreExitCode -ne 0) {
                $errors.Add((New-Finding "error" "restore_failed" "dotnet restore failed." $solutionPath)) | Out-Null
            }
        }
        else {
            $warnings.Add((New-Finding "warning" "solution_missing" "Solution file was not found; restore skipped." $solutionPath)) | Out-Null
        }
    }

    $status = if ($errors.Count -gt 0) { "FAIL" } elseif ($warnings.Count -gt 0 -or @($repoResults | Where-Object { $_.status -in @("planned", "dirty", "warning") }).Count -gt 0) { "WARN" } else { "PASS" }
    $duration = [int]((Get-Date) - $started).TotalMilliseconds
    $catalogVersion = ""
    if ($null -ne $catalog) {
        $catalogVersion = [string]$catalog.catalogVersion
    }
    $repoArray = $repoResults.ToArray()
    $warningArray = $warnings.ToArray()
    $errorArray = $errors.ToArray()

    $report = [pscustomobject]@{
        status = $status
        command = "workspace:bootstrap"
        dryRun = [bool]$DryRun
        materialization = $Materialization
        workspaceMode = $workspaceMode
        catalogVersion = $catalogVersion
        repoRoot = (ConvertTo-DisplayPath $RepoRoot)
        workspaceRoot = (ConvertTo-DisplayPath $WorkspaceRoot)
        repos = $repoArray
        restore = $restoreResult
        warnings = $warningArray
        errors = $errorArray
        durationMs = $duration
    }
}
catch {
    $errors.Add((New-Finding "error" "runtime_error" $_.Exception.Message "")) | Out-Null
    $repoArray = $repoResults.ToArray()
    $warningArray = $warnings.ToArray()
    $errorArray = $errors.ToArray()
    $duration = [int]((Get-Date) - $started).TotalMilliseconds
    $report = [pscustomobject]@{
        status = "FAIL"
        command = "workspace:bootstrap"
        dryRun = [bool]$DryRun
        materialization = $Materialization
        workspaceMode = "UNKNOWN"
        catalogVersion = ""
        repoRoot = (ConvertTo-DisplayPath $RepoRoot)
        workspaceRoot = (ConvertTo-DisplayPath $WorkspaceRoot)
        repos = $repoArray
        restore = $null
        warnings = $warningArray
        errors = $errorArray
        durationMs = $duration
    }
}

New-Item -ItemType Directory -Path $ReportDir -Force | Out-Null
$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $ReportPath -Encoding UTF8

if ($Output -eq "json") {
    $report | ConvertTo-Json -Depth 10
}
else {
    Write-Output "$($report.status) workspace:bootstrap"
    Write-Output ""
    Write-Output "WorkspaceMode: $($report.workspaceMode)"
    Write-Output "CatalogVersion: $($report.catalogVersion)"
    Write-Output "DryRun: $($report.dryRun)"
    Write-Output "Report: $(ConvertTo-DisplayPath $ReportPath)"
    Write-Output "Repos: $(@($report.repos).Count)"
    Write-Output "Warnings: $(@($report.warnings).Count)"
    Write-Output "Errors: $(@($report.errors).Count)"
    foreach ($finding in @($report.errors + $report.warnings)) {
        Write-Output ""
        Write-Output "$($finding.severity.ToUpperInvariant()): $($finding.code)"
        Write-Output $finding.message
        if (-not [string]::IsNullOrWhiteSpace($finding.path)) {
            Write-Output "Path: $($finding.path)"
        }
    }
}

if ($report.status -eq "FAIL") { exit 1 }
exit 0

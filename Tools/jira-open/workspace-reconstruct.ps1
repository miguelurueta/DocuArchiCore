param(
    [string]$RepoRoot,
    [string]$WorkspaceRoot,

    [ValidateSet("required", "on_demand")]
    [string]$Materialization = "required",

    [string[]]$IncludeOptionalRepos = @(),

    [string]$ManifestPath = "",

    [switch]$DryRun,
    [switch]$SkipRestore,
    [switch]$SkipBuild,
    [switch]$SkipApiValidation,
    [switch]$NonInteractive,

    [ValidateSet("none", "fetch", "pull")]
    [string]$SyncMode = "none",

    [ValidateSet("human", "json")]
    [string]$Output = "human",

    [string]$ToolRoot
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($ToolRoot)) {
    $ToolRoot = $PSScriptRoot
}
$ToolRoot = [System.IO.Path]::GetFullPath($ToolRoot)

if ([string]::IsNullOrWhiteSpace($RepoRoot)) {
    $RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
}
$RepoRoot = [System.IO.Path]::GetFullPath($RepoRoot)

if ([string]::IsNullOrWhiteSpace($WorkspaceRoot)) {
    $WorkspaceRoot = [System.IO.Path]::GetFullPath((Join-Path $RepoRoot ".."))
}
$WorkspaceRoot = [System.IO.Path]::GetFullPath($WorkspaceRoot)

$ReportDir = Join-Path $PSScriptRoot ".opsxj\reports"
$ReportPath = Join-Path $ReportDir "workspace-reconstruction-report.json"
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

function Normalize-RemoteUrl {
    param([string]$Url)
    if ([string]::IsNullOrWhiteSpace($Url)) { return "" }
    return (($Url.Trim() -replace "\\", "/").TrimEnd("/"))
}

function Protect-RemoteUrl {
    param([string]$Url)
    if ([string]::IsNullOrWhiteSpace($Url)) { return "" }
    return ($Url -replace "://([^/@:]+):([^/@]+)@", "://***:***@")
}

function Get-RepoAbsolutePath {
    param($Repo)
    return [System.IO.Path]::GetFullPath((Join-Path $RepoRoot ([string]$Repo.relativePath)))
}

function Test-GitDirty {
    param([string]$Path)
    if (-not (Test-Path -LiteralPath (Join-Path $Path ".git"))) { return $false }
    $previousErrorActionPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $status = & git -C $Path status --porcelain 2>$null
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
    }
    if ($exitCode -ne 0) { return $false }
    return -not [string]::IsNullOrWhiteSpace(($status -join ""))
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

function Test-CatalogContract {
    param($Catalog)
    $findings = New-Object System.Collections.Generic.List[object]
    foreach ($field in @("schemaVersion", "catalogVersion", "workspace", "repos")) {
        if ($Catalog.PSObject.Properties.Name -notcontains $field) {
            $findings.Add((New-Finding "error" "invalid_catalog" "repo-catalog.json missing '$field'." "openspec/context/repo-catalog.json")) | Out-Null
        }
    }
    $seen = @{}
    foreach ($repo in @($Catalog.repos)) {
        foreach ($field in @("name", "canonicalName", "relativePath", "remoteUrl", "projectFile", "requiredForBackendBuild", "optional", "materializeOnlyOnExplicitImpact", "allowedBaseBranches")) {
            if ($repo.PSObject.Properties.Name -notcontains $field) {
                $findings.Add((New-Finding "error" "invalid_catalog_repo" "Repo '$($repo.name)' missing '$field'." "openspec/context/repo-catalog.json")) | Out-Null
            }
        }
        $name = [string]$repo.name
        if ($seen.ContainsKey($name)) {
            $findings.Add((New-Finding "error" "duplicate_repo" "Catalog declares repo '$name' more than once." "openspec/context/repo-catalog.json")) | Out-Null
        }
        else {
            $seen[$name] = $true
        }
    }
    return $findings.ToArray()
}

function Get-WorkspaceMode {
    param($Repos)
    $required = @($Repos | Where-Object { [bool]$_.requiredForBackendBuild -eq $true })
    $present = @($required | Where-Object { Test-Path -LiteralPath (Get-RepoAbsolutePath $_) })
    if ($present.Count -eq 0) { return "CATALOG_ONLY" }
    if ($present.Count -eq $required.Count) { return "FULL" }
    return "PARTIAL"
}

function New-StepResult {
    param(
        [string]$Name,
        [string]$Status = "SKIPPED",
        [Nullable[int]]$ExitCode = $null,
        [string]$Message = "",
        [object]$Report = $null,
        [int]$DurationMs = 0
    )
    [pscustomobject]@{
        name = $Name
        status = $Status
        exitCode = $ExitCode
        message = $Message
        report = $Report
        durationMs = $DurationMs
    }
}

function Invoke-ToolScript {
    param(
        [string]$Name,
        [string]$ScriptName,
        [string[]]$Arguments = @()
    )

    $scriptPath = Join-Path $ToolRoot $ScriptName
    if (-not (Test-Path -LiteralPath $scriptPath)) {
        return New-StepResult -Name $Name -Status "SKIPPED" -Message "$ScriptName unavailable."
    }

    $stepStarted = Get-Date
    $commandArgs = @("-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $scriptPath) + $Arguments
    $previousErrorActionPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $outputText = & powershell @commandArgs 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
    }

    $duration = [int]((Get-Date) - $stepStarted).TotalMilliseconds
    $joined = ($outputText -join "`n")
    $json = $null
    if (-not [string]::IsNullOrWhiteSpace($joined)) {
        try {
            $json = $joined | ConvertFrom-Json
        }
        catch {
            return New-StepResult -Name $Name -Status "WARN" -ExitCode $exitCode -Message "Output could not be parsed as JSON." -Report $joined -DurationMs $duration
        }
    }

    $status = if ($null -ne $json -and $json.PSObject.Properties.Name -contains "status") { [string]$json.status } elseif ($exitCode -eq 0) { "PASS" } else { "FAIL" }
    return New-StepResult -Name $Name -Status $status -ExitCode $exitCode -Message "$Name completed with status $status." -Report $json -DurationMs $duration
}

function Invoke-GitSync {
    param($Catalog, [System.Collections.Generic.List[object]]$Warnings, [System.Collections.Generic.List[object]]$Errors)

    $results = New-Object System.Collections.Generic.List[object]
    foreach ($repo in @($Catalog.repos)) {
        $repoPath = Get-RepoAbsolutePath $repo
        if (-not (Test-Path -LiteralPath $repoPath)) { continue }
        if (-not (Test-Path -LiteralPath (Join-Path $repoPath ".git"))) { continue }

        $origin = Get-GitOrigin $repoPath
        if (-not [string]::IsNullOrWhiteSpace($origin) -and (Normalize-RemoteUrl $origin) -ne (Normalize-RemoteUrl ([string]$repo.remoteUrl))) {
            $finding = New-Finding "error" "remote_mismatch" "Repo '$($repo.name)' origin differs from catalog: $(Protect-RemoteUrl $origin)" $repoPath
            if ($NonInteractive) {
                $Errors.Add($finding) | Out-Null
                $results.Add([pscustomobject]@{ repo = [string]$repo.name; status = "failed"; action = "remote_mismatch"; path = (ConvertTo-DisplayPath $repoPath) }) | Out-Null
            }
            else {
                $Warnings.Add((New-Finding "warning" "remote_mismatch" $finding.message $repoPath)) | Out-Null
                $results.Add([pscustomobject]@{ repo = [string]$repo.name; status = "skipped"; action = "remote_mismatch"; path = (ConvertTo-DisplayPath $repoPath) }) | Out-Null
            }
            continue
        }

        if ($SyncMode -eq "none") {
            $results.Add([pscustomobject]@{ repo = [string]$repo.name; status = "skipped"; action = "none"; path = (ConvertTo-DisplayPath $repoPath) }) | Out-Null
            continue
        }

        if ($SyncMode -eq "pull" -and (Test-GitDirty $repoPath)) {
            $Warnings.Add((New-Finding "warning" "dirty_repo" "Repo '$($repo.name)' has local changes. Pull was skipped." $repoPath)) | Out-Null
            $results.Add([pscustomobject]@{ repo = [string]$repo.name; status = "skipped"; action = "dirty"; path = (ConvertTo-DisplayPath $repoPath) }) | Out-Null
            continue
        }

        $gitArgs = if ($SyncMode -eq "fetch") { @("fetch", "--all", "--prune") } else { @("pull") }
        $previousErrorActionPreference = $ErrorActionPreference
        try {
            $ErrorActionPreference = "Continue"
            $syncOutput = & git -C $repoPath @gitArgs 2>&1
            $syncExitCode = $LASTEXITCODE
        }
        finally {
            $ErrorActionPreference = $previousErrorActionPreference
        }

        if ($syncExitCode -eq 0) {
            $results.Add([pscustomobject]@{ repo = [string]$repo.name; status = "passed"; action = $SyncMode; path = (ConvertTo-DisplayPath $repoPath) }) | Out-Null
        }
        else {
            $Errors.Add((New-Finding "error" "sync_failed" "Git $SyncMode failed for '$($repo.name)': $($syncOutput -join ' ')" $repoPath)) | Out-Null
            $results.Add([pscustomobject]@{ repo = [string]$repo.name; status = "failed"; action = $SyncMode; path = (ConvertTo-DisplayPath $repoPath) }) | Out-Null
        }
    }
    return $results.ToArray()
}

function Invoke-Build {
    param($Catalog)
    if ($SkipBuild) { return New-StepResult -Name "build" -Status "SKIPPED" -Message "Skipped by parameter." }
    if ($DryRun) { return New-StepResult -Name "build" -Status "SKIPPED" -Message "Skipped in DryRun." }
    $workspaceMode = Get-WorkspaceMode @($Catalog.repos)
    if ($workspaceMode -ne "FULL") { return New-StepResult -Name "build" -Status "SKIPPED" -Message "Workspace mode '$workspaceMode' does not allow full build." }
    $solutionRelative = if ($Catalog.workspace.PSObject.Properties.Name -contains "solutionRelativePath") { [string]$Catalog.workspace.solutionRelativePath } else { "DocuArchiCore.sln" }
    $solutionPath = Join-Path $RepoRoot $solutionRelative
    if (-not (Test-Path -LiteralPath $solutionPath)) {
        return New-StepResult -Name "build" -Status "WARN" -Message "Solution file missing: $(ConvertTo-DisplayPath $solutionPath)."
    }

    $stepStarted = Get-Date
    $previousErrorActionPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $buildOutput = & dotnet build $solutionPath --no-restore 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
    }
    $duration = [int]((Get-Date) - $stepStarted).TotalMilliseconds
    return New-StepResult -Name "build" -Status $(if ($exitCode -eq 0) { "PASS" } else { "FAIL" }) -ExitCode $exitCode -Message ($buildOutput -join "`n") -DurationMs $duration
}

$warnings = New-Object System.Collections.Generic.List[object]
$errors = New-Object System.Collections.Generic.List[object]
$catalog = $null
$syncResults = @()
$hygieneStep = New-StepResult -Name "hygiene"
$bootstrapStep = New-StepResult -Name "bootstrap"
$guardStep = New-StepResult -Name "guard"
$doctorStep = New-StepResult -Name "doctor"
$apiStep = New-StepResult -Name "apiValidation"
$buildStep = New-StepResult -Name "build"
$manifestStep = New-StepResult -Name "manifest" -Message "No manifest supplied; using legacy workspace reconstruction."

try {
    foreach ($command in @("git", "dotnet", "node", "npm")) {
        if (-not (Test-RequiredCommand $command)) {
            $errors.Add((New-Finding "error" "missing_prerequisite" "Required command '$command' was not found in PATH." "")) | Out-Null
        }
    }

    if (-not (Test-Path -LiteralPath $RepoRoot)) { throw "RepoRoot does not exist: $RepoRoot" }
    if (-not (Test-Path -LiteralPath $WorkspaceRoot)) { throw "WorkspaceRoot does not exist: $WorkspaceRoot" }

    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    $catalog = Read-JsonFile -Path $catalogPath -Name "repo-catalog.json"
    foreach ($finding in @(Test-CatalogContract $catalog)) { $errors.Add($finding) | Out-Null }

    if ($errors.Count -eq 0 -and -not [string]::IsNullOrWhiteSpace($ManifestPath)) {
        # Workflow inputs describe a versioned path inside the coordinator
        # checkout. Resolve relative values from RepoRoot rather than from the
        # caller's current directory (npm --prefix changes it to Tools/jira-open).
        $manifestFullPath = if ([System.IO.Path]::IsPathRooted($ManifestPath)) {
            [System.IO.Path]::GetFullPath($ManifestPath)
        }
        else {
            [System.IO.Path]::GetFullPath((Join-Path $RepoRoot $ManifestPath))
        }
        $manifestArgs = @(
            "-Command", "materialize",
            "-ManifestPath", $manifestFullPath,
            "-CatalogPath", $catalogPath,
            "-WorkspaceRoot", $WorkspaceRoot,
            "-CoordinatorPath", $RepoRoot,
            "-Output", "json"
        )
        $manifestStep = Invoke-ToolScript -Name "manifest" -ScriptName "multirepo-manifest.ps1" -Arguments $manifestArgs
        if ($manifestStep.status -ne "PASS") {
            $errors.Add((New-Finding "error" "manifest_materialization_failed" "The multi-repo build manifest could not be validated and materialized. Restore a valid manifest before build." $manifestFullPath)) | Out-Null
        }
    }

    if ($errors.Count -eq 0) {
        $syncResults = Invoke-GitSync -Catalog $catalog -Warnings $warnings -Errors $errors
    }

    if ($errors.Count -eq 0) {
        $commonArgs = @("-RepoRoot", $RepoRoot, "-WorkspaceRoot", $WorkspaceRoot, "-Output", "json")

        $hygieneStep = Invoke-ToolScript -Name "hygiene" -ScriptName "workspace-hygiene.ps1" -Arguments $commonArgs
        if ($hygieneStep.status -eq "SKIPPED") {
            $warnings.Add((New-Finding "warning" "hygiene_unavailable" $hygieneStep.message "")) | Out-Null
        }
        elseif ($hygieneStep.status -eq "FAIL") {
            $warnings.Add((New-Finding "warning" "hygiene_failed" "workspace:hygiene failed in advisory mode." "")) | Out-Null
        }
        elseif ($hygieneStep.status -ne "PASS") {
            $warnings.Add((New-Finding "warning" "hygiene_warning" "workspace:hygiene reported advisory findings." "")) | Out-Null
        }

        $bootstrapArgs = $commonArgs + @("-Materialization", $Materialization)
        if ($DryRun) { $bootstrapArgs += "-DryRun" }
        if ($SkipRestore) { $bootstrapArgs += "-SkipRestore" }
        foreach ($repoName in @($IncludeOptionalRepos)) {
            if (-not [string]::IsNullOrWhiteSpace($repoName)) {
                $bootstrapArgs += @("-IncludeOptionalRepos", $repoName)
            }
        }
        $bootstrapStep = Invoke-ToolScript -Name "bootstrap" -ScriptName "workspace-bootstrap.ps1" -Arguments $bootstrapArgs
        if ($bootstrapStep.status -eq "SKIPPED") {
            $errors.Add((New-Finding "error" "bootstrap_unavailable" $bootstrapStep.message "")) | Out-Null
        }
        elseif ($bootstrapStep.status -eq "FAIL") {
            if ($DryRun) {
                $warnings.Add((New-Finding "warning" "bootstrap_dry_run_findings" "workspace:bootstrap reported findings during DryRun. No repo was modified." "")) | Out-Null
            }
            else {
                $errors.Add((New-Finding "error" "bootstrap_failed" "workspace:bootstrap failed. See bootstrap report." "")) | Out-Null
            }
        }

        $guardArgs = @("-RepoRoot", $RepoRoot, "-Mode", "advisory", "-Output", "json")
        $guardStep = Invoke-ToolScript -Name "guard" -ScriptName "workspace-guard.ps1" -Arguments $guardArgs
        if ($guardStep.status -eq "SKIPPED") {
            $warnings.Add((New-Finding "warning" "guard_unavailable" $guardStep.message "")) | Out-Null
        }
        elseif ($guardStep.status -ne "PASS") {
            $warnings.Add((New-Finding "warning" "guard_advisory" "workspace:guard advisory reported findings." "")) | Out-Null
        }

        if ($DryRun) {
            $doctorStep = New-StepResult -Name "doctor" -Status "SKIPPED" -Message "Skipped in DryRun."
        }
        else {
            $doctorArgs = $commonArgs + @("-CheckAmbiguousClones")
            $doctorStep = Invoke-ToolScript -Name "doctor" -ScriptName "workspace-doctor.ps1" -Arguments $doctorArgs
            if ($doctorStep.status -eq "SKIPPED") {
                $warnings.Add((New-Finding "warning" "doctor_unavailable" $doctorStep.message "")) | Out-Null
            }
            elseif ($doctorStep.status -eq "FAIL") {
                $errors.Add((New-Finding "error" "doctor_failed" "workspace:doctor failed. See doctor report." "")) | Out-Null
            }
            elseif ($doctorStep.status -ne "PASS") {
                $warnings.Add((New-Finding "warning" "doctor_warning" "workspace:doctor reported warnings." "")) | Out-Null
            }
        }

        $buildStep = Invoke-Build -Catalog $catalog
        if ($buildStep.status -eq "FAIL") {
            $errors.Add((New-Finding "error" "build_failed" "dotnet build failed." "")) | Out-Null
        }
        elseif ($buildStep.status -eq "WARN") {
            $warnings.Add((New-Finding "warning" "build_warning" $buildStep.message "")) | Out-Null
        }

        if ($DryRun) {
            $apiStep = New-StepResult -Name "apiValidation" -Status "SKIPPED" -Message "Skipped in DryRun."
        }
        elseif ($SkipApiValidation) {
            $apiStep = New-StepResult -Name "apiValidation" -Status "SKIPPED" -Message "Skipped by parameter."
        }
        else {
            $apiArgs = $commonArgs + @("-ValidateOnly", "-NoBrowser")
            $apiStep = Invoke-ToolScript -Name "apiValidation" -ScriptName "api-run.ps1" -Arguments $apiArgs
            if ($apiStep.status -eq "SKIPPED") {
                $warnings.Add((New-Finding "warning" "api_run_unavailable" $apiStep.message "")) | Out-Null
            }
            elseif ($apiStep.status -eq "FAIL") {
                $errors.Add((New-Finding "error" "api_validation_failed" "api:run validation failed. Swagger is not reported as validated." "")) | Out-Null
            }
            elseif ($apiStep.status -ne "PASS") {
                $warnings.Add((New-Finding "warning" "api_validation_warning" "api:run reported warnings. Swagger may not be fully validated." "")) | Out-Null
            }
        }
    }

    $workspaceMode = if ($null -ne $catalog) { Get-WorkspaceMode @($catalog.repos) } else { "UNKNOWN" }
    $status = if ($errors.Count -gt 0) { "FAIL" } elseif ($warnings.Count -gt 0) { "WARN" } else { "PASS" }
}
catch {
    $errors.Add((New-Finding "error" "runtime_error" $_.Exception.Message "")) | Out-Null
    $workspaceMode = if ($null -ne $catalog) { Get-WorkspaceMode @($catalog.repos) } else { "UNKNOWN" }
    $status = "FAIL"
}

$duration = [int]((Get-Date) - $started).TotalMilliseconds
$catalogVersion = if ($null -ne $catalog) { [string]$catalog.catalogVersion } else { "" }
$bootstrapReport = $bootstrapStep.report
$repoArray = if ($null -ne $bootstrapReport -and $bootstrapReport.PSObject.Properties.Name -contains "repos") { @($bootstrapReport.repos) } else { @() }

$report = [pscustomobject]@{
    status = $status
    command = "workspace:reconstruct"
    reconstructionRunId = $runId
    workspaceMode = $workspaceMode
    catalogVersion = $catalogVersion
    repoRoot = (ConvertTo-DisplayPath $RepoRoot)
    workspaceRoot = (ConvertTo-DisplayPath $WorkspaceRoot)
    materialization = $Materialization
    syncMode = $SyncMode
    manifestPath = if ([string]::IsNullOrWhiteSpace($ManifestPath)) { "" } else { ConvertTo-DisplayPath $ManifestPath }
    dryRun = [bool]$DryRun
    reposCloned = @($repoArray | Where-Object { $_.status -eq "cloned" })
    reposExisting = @($repoArray | Where-Object { $_.status -eq "existing" })
    reposDirty = @($repoArray | Where-Object { $_.status -eq "dirty" })
    reposFailed = @($repoArray | Where-Object { $_.status -eq "failed" })
    sync = $syncResults
    hygiene = $hygieneStep
    bootstrap = $bootstrapStep
    guard = $guardStep
    doctor = $doctorStep
    build = $buildStep
    apiValidation = $apiStep
    manifest = $manifestStep
    warnings = $warnings.ToArray()
    errors = $errors.ToArray()
    durationMs = $duration
}

New-Item -ItemType Directory -Path $ReportDir -Force | Out-Null
$report | ConvertTo-Json -Depth 14 | Set-Content -LiteralPath $ReportPath -Encoding UTF8

if ($Output -eq "json") {
    $report | ConvertTo-Json -Depth 14
}
else {
    Write-Output "$($report.status) workspace:reconstruct"
    Write-Output ""
    Write-Output "WorkspaceMode: $($report.workspaceMode)"
    Write-Output "CatalogVersion: $($report.catalogVersion)"
    Write-Output "SyncMode: $($report.syncMode)"
    Write-Output "DryRun: $($report.dryRun)"
    Write-Output "Report: $(ConvertTo-DisplayPath $ReportPath)"
    Write-Output "Hygiene: $($report.hygiene.status)"
    Write-Output "Bootstrap: $($report.bootstrap.status)"
    Write-Output "Guard: $($report.guard.status)"
    Write-Output "Doctor: $($report.doctor.status)"
    Write-Output "Build: $($report.build.status)"
    Write-Output "ApiValidation: $($report.apiValidation.status)"
    Write-Output "Manifest: $($report.manifest.status)"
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

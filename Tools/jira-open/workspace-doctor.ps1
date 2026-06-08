param(
    [ValidateSet("local", "ci")]
    [string]$Mode = "local",

    [ValidateSet("human", "json")]
    [string]$Output = "human",

    [string]$RepoRoot,
    [string]$WorkspaceRoot,
    [switch]$ValidateSwagger,
    [switch]$SkipGuard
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
$ReportPath = Join-Path $ReportDir "workspace-doctor-report.json"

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
    $command = Get-Command $Name -ErrorAction SilentlyContinue
    return ($null -ne $command)
}

function Get-RepoAbsolutePath {
    param($Repo)
    return [System.IO.Path]::GetFullPath((Join-Path $RepoRoot ([string]$Repo.relativePath)))
}

function Get-RepoByName {
    param($Catalog, [string]$Name)
    return @($Catalog.repos | Where-Object { [string]$_.name -eq $Name } | Select-Object -First 1)[0]
}

function Get-RepoNameForProject {
    param($Catalog, [string]$ProjectPath)
    $full = [System.IO.Path]::GetFullPath($ProjectPath)
    $best = $null
    $bestLength = -1
    foreach ($repo in @($Catalog.repos)) {
        $repoPath = Get-RepoAbsolutePath $repo
        if ($full.StartsWith($repoPath.TrimEnd("\", "/"), [System.StringComparison]::OrdinalIgnoreCase) -and $repoPath.Length -gt $bestLength) {
            $best = [string]$repo.name
            $bestLength = $repoPath.Length
        }
    }
    return $best
}

function Get-AllowedTargets {
    param($Catalog, [string]$From)
    $rule = @($Catalog.allowedProjectReferences | Where-Object { [string]$_.from -eq $From } | Select-Object -First 1)
    if ($rule.Count -eq 0) { return @() }
    return @($rule[0].to | ForEach-Object { [string]$_ })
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

function Get-WorkspaceMode {
    param($Repos)
    $required = @($Repos | Where-Object { [bool]$_.requiredForBackendBuild -eq $true })
    $present = @($required | Where-Object { Test-Path -LiteralPath (Get-RepoAbsolutePath $_) })
    if ($present.Count -eq 0) { return "CATALOG_ONLY" }
    if ($present.Count -eq $required.Count) { return "FULL" }
    return "PARTIAL"
}

function Test-CatalogContract {
    param($Catalog)
    $errors = New-Object System.Collections.Generic.List[object]
    foreach ($field in @("schemaVersion", "catalogVersion", "workspace", "repos", "allowedProjectReferences")) {
        if ($Catalog.PSObject.Properties.Name -notcontains $field) {
            $errors.Add((New-Finding "error" "invalid_catalog" "repo-catalog.json missing '$field'." "openspec/context/repo-catalog.json")) | Out-Null
        }
    }
    foreach ($repo in @($Catalog.repos)) {
        foreach ($field in @("name", "relativePath", "remoteUrl", "projectFile", "requiredForBackendBuild", "optional", "materializeOnlyOnExplicitImpact")) {
            if ($repo.PSObject.Properties.Name -notcontains $field) {
                $errors.Add((New-Finding "error" "invalid_catalog_repo" "Repo '$($repo.name)' missing '$field'." "openspec/context/repo-catalog.json")) | Out-Null
            }
        }
    }
    return $errors.ToArray()
}

function Test-ProjectReferences {
    param($Catalog, [System.Collections.Generic.List[object]]$Findings)
    foreach ($repo in @($Catalog.repos)) {
        $repoPath = Get-RepoAbsolutePath $repo
        $projectPath = Join-Path $repoPath ([string]$repo.projectFile)
        if (-not (Test-Path -LiteralPath $projectPath)) { continue }
        try {
            [xml]$xml = Get-Content -LiteralPath $projectPath -Raw
        }
        catch {
            $Findings.Add((New-Finding "error" "invalid_csproj" "Project file '$($repo.projectFile)' is not valid XML." $projectPath)) | Out-Null
            continue
        }

        $fromRepo = [string]$repo.name
        $allowed = @(Get-AllowedTargets $Catalog $fromRepo)
        foreach ($node in @($xml.Project.ItemGroup.ProjectReference)) {
            $include = [string]$node.Include
            if ([string]::IsNullOrWhiteSpace($include)) { continue }
            $targetPath = [System.IO.Path]::GetFullPath((Join-Path $repoPath $include))
            $toRepo = Get-RepoNameForProject $Catalog $targetPath
            if ([string]::IsNullOrWhiteSpace($toRepo)) {
                $Findings.Add((New-Finding "warning" "unknown_project_reference" "$fromRepo references a project outside the catalog." $projectPath)) | Out-Null
                continue
            }
            if ($toRepo -eq "DocuArchiCore.Web" -and $fromRepo -ne "DocuArchiCore.Web") {
                $Findings.Add((New-Finding "error" "backend_reference_to_web" "$fromRepo must not reference DocuArchiCore.Web." $projectPath)) | Out-Null
            }
            if ($allowed -notcontains $toRepo) {
                $Findings.Add((New-Finding "error" "disallowed_project_reference" "$fromRepo references $toRepo but catalog does not allow it." $projectPath)) | Out-Null
            }
        }
    }
}

function Test-SecretMarkers {
    param([System.Collections.Generic.List[object]]$Findings)
    $patterns = @(("pass" + "word"), ("connection" + "String"), ("Client" + "Secret"), ("Access" + "Token"), ("Api" + "Key"), ("Bear" + "er"), ("Private" + "Key"))
    $files = Get-ChildItem -Path $RepoRoot -Recurse -File -ErrorAction SilentlyContinue |
        Where-Object {
            $_.FullName -notmatch "\\(\.git|bin|obj|node_modules|\.tmp|\.opsxj|reports|Docs|wwwroot|Views)\\" -and
            $_.Extension -in @(".json", ".config", ".xml", ".ps1", ".cmd", ".yml", ".yaml", ".env")
        }
    foreach ($file in @($files)) {
        $lines = @(Get-Content -LiteralPath $file.FullName -ErrorAction SilentlyContinue)
        for ($i = 0; $i -lt $lines.Count; $i++) {
            foreach ($pattern in $patterns) {
                if ($lines[$i] -match [regex]::Escape($pattern)) {
                    $Findings.Add((New-Finding "warning" "secret_marker" "File contains possible secret marker '$pattern' at line $($i + 1). Value omitted." $file.FullName)) | Out-Null
                    break
                }
            }
        }
    }
}

function Test-AmbiguousClones {
    param($Catalog, [System.Collections.Generic.List[object]]$Findings)
    $catalogPaths = @{}
    foreach ($repo in @($Catalog.repos)) {
        $catalogPaths[[System.IO.Path]::GetFullPath((Get-RepoAbsolutePath $repo)).ToLowerInvariant()] = [string]$repo.name
    }

    $candidates = Get-ChildItem -LiteralPath $WorkspaceRoot -Directory -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -match "(\.scrum|\.clean|\.local)" -or (Test-Path -LiteralPath (Join-Path $_.FullName ".git")) }
    foreach ($candidate in @($candidates)) {
        $key = [System.IO.Path]::GetFullPath($candidate.FullName).ToLowerInvariant()
        if ($catalogPaths.ContainsKey($key)) { continue }
        $origin = Get-GitOrigin $candidate.FullName
        if ([string]::IsNullOrWhiteSpace($origin)) { continue }
        $matchingRepo = @($Catalog.repos | Where-Object { (Normalize-RemoteUrl ([string]$_.remoteUrl)) -eq (Normalize-RemoteUrl $origin) } | Select-Object -First 1)
        if ($matchingRepo.Count -gt 0) {
            $Findings.Add((New-Finding "warning" "ambiguous_clone" "Folder '$($candidate.Name)' points to catalog origin for '$($matchingRepo[0].name)' but is outside the expected path." $candidate.FullName)) | Out-Null
        }
    }
}

function Invoke-GuardAdvisory {
    $guardScript = Join-Path $PSScriptRoot "workspace-guard.ps1"
    if (-not (Test-Path -LiteralPath $guardScript)) {
        return [pscustomobject]@{ available = $false; exitCode = $null; status = "SKIPPED"; violations = 0; message = "workspace-guard.ps1 not found." }
    }

    $guardOutput = & powershell -NoProfile -ExecutionPolicy Bypass -File $guardScript -RepoRoot $RepoRoot -Mode advisory -Output json 2>&1
    $exit = $LASTEXITCODE
    try {
        $json = ($guardOutput -join "`n") | ConvertFrom-Json
        return [pscustomobject]@{
            available = $true
            exitCode = $exit
            status = [string]$json.status
            violations = @($json.violations).Count
            message = "Guard advisory executed."
        }
    }
    catch {
        return [pscustomobject]@{
            available = $true
            exitCode = $exit
            status = "WARN"
            violations = 0
            message = "Guard advisory output could not be parsed."
        }
    }
}

function Test-SwaggerLightweight {
    param($Catalog, [System.Collections.Generic.List[object]]$Findings)
    $api = Get-RepoByName $Catalog "DocuArchi.Api"
    if ($null -eq $api) {
        $Findings.Add((New-Finding "warning" "swagger_skipped" "DocuArchi.Api is not declared in catalog." "")) | Out-Null
        return [pscustomobject]@{ status = "SKIPPED"; message = "API repo not declared." }
    }
    $apiPath = Get-RepoAbsolutePath $api
    $apiProject = Join-Path $apiPath ([string]$api.projectFile)
    if (-not (Test-Path -LiteralPath $apiProject)) {
        $Findings.Add((New-Finding "warning" "swagger_skipped" "API project is not present; Swagger validation skipped." $apiProject)) | Out-Null
        return [pscustomobject]@{ status = "SKIPPED"; message = "API project missing." }
    }

    $launchSettings = Join-Path $apiPath "Properties\launchSettings.json"
    if (-not (Test-Path -LiteralPath $launchSettings)) {
        $Findings.Add((New-Finding "warning" "swagger_skipped" "launchSettings.json is not present; Swagger endpoint cannot be inferred." $launchSettings)) | Out-Null
        return [pscustomobject]@{ status = "SKIPPED"; message = "launchSettings missing." }
    }

    return [pscustomobject]@{ status = "CONFIGURED"; message = "API project and launch settings are present. Doctor does not start the API." }
}

$started = Get-Date
$warnings = New-Object System.Collections.Generic.List[object]
$errors = New-Object System.Collections.Generic.List[object]
$repoResults = New-Object System.Collections.Generic.List[object]
$catalog = $null
$guardSummary = [pscustomobject]@{ available = $false; status = "SKIPPED"; violations = 0; message = "Guard skipped." }
$swaggerSummary = [pscustomobject]@{ status = "SKIPPED"; message = "ValidateSwagger not requested." }

try {
    foreach ($command in @("git", "dotnet", "node", "npm")) {
        if (-not (Test-RequiredCommand $command)) {
            $errors.Add((New-Finding "error" "missing_prerequisite" "Required command '$command' was not found in PATH." "")) | Out-Null
        }
    }

    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    $catalog = Read-JsonFile -Path $catalogPath -Name "repo-catalog.json"
    foreach ($error in @(Test-CatalogContract $catalog)) { $errors.Add($error) | Out-Null }

    if ($errors.Count -eq 0) {
        foreach ($repo in @($catalog.repos)) {
            $repoPath = Get-RepoAbsolutePath $repo
            $exists = Test-Path -LiteralPath $repoPath
            $projectPath = Join-Path $repoPath ([string]$repo.projectFile)
            $origin = if ($exists) { Get-GitOrigin $repoPath } else { "" }
            $repoStatus = if ($exists) { "present" } elseif ([bool]$repo.requiredForBackendBuild) { "missing" } else { "optional_missing" }
            if (-not $exists -and [bool]$repo.requiredForBackendBuild) {
                $warnings.Add((New-Finding "warning" "missing_required_repo" "Required repo '$($repo.name)' is missing." $repoPath)) | Out-Null
            }
            if ($exists -and -not (Test-Path -LiteralPath (Join-Path $repoPath ".git"))) {
                $warnings.Add((New-Finding "warning" "repo_not_git" "Repo path '$($repo.name)' exists but is not a Git repository." $repoPath)) | Out-Null
            }
            if ($exists -and -not [string]::IsNullOrWhiteSpace($origin) -and (Normalize-RemoteUrl $origin) -ne (Normalize-RemoteUrl ([string]$repo.remoteUrl))) {
                $warnings.Add((New-Finding "warning" "remote_mismatch" "Repo '$($repo.name)' origin differs from catalog." $repoPath)) | Out-Null
            }
            if ($exists -and [bool]$repo.requiredForBackendBuild -and -not (Test-Path -LiteralPath $projectPath)) {
                $errors.Add((New-Finding "error" "project_missing" "Required repo '$($repo.name)' is missing project file '$($repo.projectFile)'." $projectPath)) | Out-Null
            }
            $repoResults.Add([pscustomobject]@{
                name = [string]$repo.name
                requiredForBackendBuild = [bool]$repo.requiredForBackendBuild
                optional = [bool]$repo.optional
                path = (ConvertTo-DisplayPath $repoPath)
                projectFile = [string]$repo.projectFile
                status = $repoStatus
                origin = $origin
            }) | Out-Null
        }

        $solutionRelative = if ($catalog.workspace.PSObject.Properties.Name -contains "solutionRelativePath") { [string]$catalog.workspace.solutionRelativePath } else { "DocuArchiCore.sln" }
        $solutionPath = Join-Path $RepoRoot $solutionRelative
        if (-not (Test-Path -LiteralPath $solutionPath)) {
            $errors.Add((New-Finding "error" "solution_missing" "Solution file is missing." $solutionPath)) | Out-Null
        }

        $sdkOutput = & dotnet --list-sdks 2>$null
        if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace(($sdkOutput -join ""))) {
            $errors.Add((New-Finding "error" "sdk_missing" "dotnet SDK list could not be read." "")) | Out-Null
        }
        elseif (($sdkOutput -join "`n") -notmatch "^10\.") {
            $warnings.Add((New-Finding "warning" "sdk_net10_not_found" "No .NET 10 SDK was found in dotnet --list-sdks." "")) | Out-Null
        }

        Test-ProjectReferences -Catalog $catalog -Findings $errors
        Test-AmbiguousClones -Catalog $catalog -Findings $warnings
        Test-SecretMarkers -Findings $warnings

        if (-not $SkipGuard) {
            $guardSummary = Invoke-GuardAdvisory
            if (-not $guardSummary.available) {
                $warnings.Add((New-Finding "warning" "guard_unavailable" $guardSummary.message "")) | Out-Null
            }
            elseif ($guardSummary.status -ne "PASS") {
                $warnings.Add((New-Finding "warning" "guard_advisory" "workspace:guard advisory reported $($guardSummary.violations) violation(s)." "")) | Out-Null
            }
        }

        if ($ValidateSwagger) {
            $swaggerSummary = Test-SwaggerLightweight -Catalog $catalog -Findings $warnings
        }
    }

    $workspaceMode = if ($null -ne $catalog) { Get-WorkspaceMode @($catalog.repos) } else { "UNKNOWN" }
    $status = if ($errors.Count -gt 0 -or ($Mode -eq "ci" -and @($warnings | Where-Object code -eq "missing_required_repo").Count -gt 0)) { "FAIL" } elseif ($warnings.Count -gt 0) { "WARN" } else { "PASS" }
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
        command = "workspace:doctor"
        mode = $Mode
        workspaceMode = $workspaceMode
        catalogVersion = $catalogVersion
        repoRoot = (ConvertTo-DisplayPath $RepoRoot)
        workspaceRoot = (ConvertTo-DisplayPath $WorkspaceRoot)
        repos = $repoArray
        guard = $guardSummary
        swagger = $swaggerSummary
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
        command = "workspace:doctor"
        mode = $Mode
        workspaceMode = "UNKNOWN"
        catalogVersion = ""
        repoRoot = (ConvertTo-DisplayPath $RepoRoot)
        workspaceRoot = (ConvertTo-DisplayPath $WorkspaceRoot)
        repos = $repoArray
        guard = $guardSummary
        swagger = $swaggerSummary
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
    Write-Output "$($report.status) workspace:doctor"
    Write-Output ""
    Write-Output "Mode: $($report.mode)"
    Write-Output "WorkspaceMode: $($report.workspaceMode)"
    Write-Output "CatalogVersion: $($report.catalogVersion)"
    Write-Output "Report: $(ConvertTo-DisplayPath $ReportPath)"
    Write-Output "Repos: $(@($report.repos).Count)"
    Write-Output "Guard: $($report.guard.status)"
    Write-Output "Swagger: $($report.swagger.status)"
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

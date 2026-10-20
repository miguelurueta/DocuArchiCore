param(
    [ValidateSet("local", "ci")]
    [string]$Mode = "local",

    [ValidateSet("human", "json")]
    [string]$Output = "human",

    [string]$RepoRoot,
    [string]$WorkspaceRoot,
    [switch]$ValidateSwagger,
    [switch]$CheckAmbiguousClones,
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
$ConfigReportPath = Join-Path $ReportDir "workspace-config-report.json"
$HygieneReportPath = Join-Path $ReportDir "workspace-hygiene-report.json"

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

function Read-OptionalJsonFile {
    param([string]$Path, [string]$Name)
    if (-not (Test-Path -LiteralPath $Path)) {
        return $null
    }
    return Read-JsonFile -Path $Path -Name $Name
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
        $repoPrefix = $repoPath.TrimEnd("\", "/") + [System.IO.Path]::DirectorySeparatorChar
        if ($full.StartsWith($repoPrefix, [System.StringComparison]::OrdinalIgnoreCase) -and $repoPath.Length -gt $bestLength) {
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
        $includes = @($xml.Project.ItemGroup.ProjectReference | ForEach-Object { [string]$_.Include } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
        if (@($includes | Where-Object { $_.Contains('$(') }).Count -gt 0) {
            # Let MSBuild evaluate properties, imports and conditions without
            # restoring packages or executing build targets.
            $previousPreference = $ErrorActionPreference
            try {
                $ErrorActionPreference = "Continue"
                $evaluationOutput = & dotnet msbuild $projectPath -nologo -getItem:ProjectReference 2>&1
                $evaluationExitCode = $LASTEXITCODE
                $ErrorActionPreference = "Stop"
                if ($evaluationExitCode -ne 0) { throw "MSBuild evaluation failed." }
                $evaluation = ($evaluationOutput -join "`n") | ConvertFrom-Json
                if ($null -eq $evaluation.Items.ProjectReference) { throw "Missing evaluated references." }
                $includes = @($evaluation.Items.ProjectReference | ForEach-Object { [string]$_.FullPath })
            }
            catch {
                $Findings.Add((New-Finding "error" "project_reference_evaluation_failed" "Could not evaluate project references with MSBuild. Run dotnet msbuild with -getItem:ProjectReference for this project." $projectPath)) | Out-Null
                continue
            }
            finally {
                $ErrorActionPreference = $previousPreference
            }
        }
        foreach ($include in $includes) {
            if ([string]::IsNullOrWhiteSpace($include)) { continue }
            $targetPath = if ([System.IO.Path]::IsPathRooted($include)) { [System.IO.Path]::GetFullPath($include) } else { [System.IO.Path]::GetFullPath((Join-Path (Split-Path -Parent $projectPath) $include)) }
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
            $_.FullName -notmatch "\\openspec\\context\\(config-catalog|workspace-secrets-baseline|workspace-guard-baseline|repo-catalog)\.json$" -and
            $_.FullName -notmatch "\\Tools\\jira-open\\(workspace-guard|workspace-doctor|test-.*|test-config-catalog)\.ps1$" -and
            $_.Name -notlike "*.example.json" -and
            $_.Name -notlike "*.template" -and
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

function Test-UnsafeSecretValue {
    param([string]$Value)
    if ([string]::IsNullOrWhiteSpace($Value)) { return $false }
    if ($Value -match '<[^>]+>' -or $Value -match '\$\{[^}]+\}' -or $Value -match '^\*+$') { return $false }
    if ($Value -match '(?i)(pwd|password|token|secret|apikey|clientsecret|privatekey)\s*=') { return $true }
    if ($Value -match '(?i)\b(server|host)\s*=.+;\s*(uid|user id|user)\s*=.+;\s*(pwd|password)\s*=') { return $true }
    if ($Value -match '(?i)^Bearer\s+[A-Za-z0-9_\.\-]{12,}') { return $true }
    if ($Value -match '-----BEGIN .*PRIVATE KEY-----') { return $true }
    return $false
}

function Test-ConfigTemplateLine {
    param([string]$Line)
    if ([string]::IsNullOrWhiteSpace($Line)) { return $false }
    if ($Line -match '<[^>]+>' -or $Line -match '\$\{[^}]+\}' -or $Line -match '\*{3,}' -or $Line -match 'example\.invalid') { return $false }
    if ($Line -match '(?i)(pwd|password|secret|token|apikey|clientsecret|privatekey)\s*["'']?\s*[:=]\s*["'']?[^"''\s,;]{4,}') { return $true }
    if ($Line -match '(?i)\b(server|host)\s*=.+;\s*(uid|user id|user)\s*=.+;\s*(pwd|password)\s*=\s*[^;<>\$\{\}\*]+') { return $true }
    return $false
}

function Test-ConfigurationCatalog {
    param(
        [object]$ConfigCatalog,
        [System.Collections.Generic.List[object]]$Warnings,
        [System.Collections.Generic.List[object]]$Errors
    )

    $settings = New-Object System.Collections.Generic.List[object]
    $path = Join-Path $RepoRoot "openspec\context\config-catalog.json"
    if ($null -eq $ConfigCatalog) {
        $Errors.Add((New-Finding "error" "config_catalog_missing" "config-catalog.json is missing." $path)) | Out-Null
        return [pscustomobject]@{ status = "FAIL"; catalogVersion = ""; settingsChecked = 0; settings = @() }
    }

    foreach ($field in @("schemaVersion", "catalogVersion", "settings")) {
        if ($ConfigCatalog.PSObject.Properties.Name -notcontains $field) {
            $Errors.Add((New-Finding "error" "config_catalog_invalid" "config-catalog.json missing '$field'." $path)) | Out-Null
        }
    }

    $validSources = @("user-secrets", "environment", "codespaces-secret", "github-secret", "azure-devops-variable", "env-local", "example-file")
    $keys = @{}
    $envVars = @{}
    foreach ($setting in @($ConfigCatalog.settings)) {
        $key = [string]$setting.key
        foreach ($field in @("key", "required", "secret", "category", "sources", "exampleValue", "owners")) {
            if ($setting.PSObject.Properties.Name -notcontains $field) {
                $Errors.Add((New-Finding "error" "config_catalog_invalid" "Config setting '$key' missing '$field'." $path)) | Out-Null
            }
        }
        if (-not [string]::IsNullOrWhiteSpace($key)) {
            if ($keys.ContainsKey($key)) {
                $Errors.Add((New-Finding "error" "config_catalog_duplicate_key" "Duplicate config key '$key'." $path)) | Out-Null
            }
            $keys[$key] = $true
        }
        $environmentVariable = [string]$setting.environmentVariable
        if (-not [string]::IsNullOrWhiteSpace($environmentVariable)) {
            if ($envVars.ContainsKey($environmentVariable)) {
                $Errors.Add((New-Finding "error" "config_catalog_duplicate_env" "Duplicate environment variable '$environmentVariable'." $path)) | Out-Null
            }
            $envVars[$environmentVariable] = $true
        }
        foreach ($source in @($setting.sources)) {
            if ($validSources -notcontains [string]$source) {
                $Errors.Add((New-Finding "error" "config_catalog_invalid_source" "Config key '$key' uses invalid source '$source'." $path)) | Out-Null
            }
        }
        if ([bool]$setting.secret -eq $true -and (Test-UnsafeSecretValue ([string]$setting.exampleValue))) {
            $Errors.Add((New-Finding "error" "config_catalog_secret_value" "Config key '$key' has unsafe example value. Value omitted." $path)) | Out-Null
        }

        $configured = $false
        if (-not [string]::IsNullOrWhiteSpace($environmentVariable)) {
            $configured = -not [string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable($environmentVariable))
        }
        if ([bool]$setting.required -and [bool]$setting.secret -and -not $configured) {
            $Warnings.Add((New-Finding "warning" "config_required_not_resolved" "Required secret config '$key' was not resolved from environment. Value omitted." $path)) | Out-Null
        }
        $settings.Add([pscustomobject]@{
            key = $key
            required = [bool]$setting.required
            secret = [bool]$setting.secret
            category = [string]$setting.category
            environmentVariable = $environmentVariable
            configuredFromEnvironment = $configured
            value = "<redacted>"
        }) | Out-Null
    }

    return [pscustomobject]@{
        status = if (@($Errors | Where-Object { $_.code -like "config_*" }).Count -gt 0) { "FAIL" } elseif (@($Warnings | Where-Object { $_.code -like "config_*" }).Count -gt 0) { "WARN" } else { "PASS" }
        catalogVersion = [string]$ConfigCatalog.catalogVersion
        settingsChecked = $settings.Count
        settings = $settings.ToArray()
    }
}

function Test-ConfigurationTemplates {
    param(
        [System.Collections.Generic.List[object]]$Warnings,
        [System.Collections.Generic.List[object]]$Errors
    )
    foreach ($name in @("appsettings.Development.example.json", "appsettings.Local.example.json", ".env.local.template")) {
        $path = Join-Path $RepoRoot $name
        if (-not (Test-Path -LiteralPath $path)) {
            $Warnings.Add((New-Finding "warning" "config_template_missing" "Configuration template '$name' is missing." $path)) | Out-Null
            continue
        }
        if ($name -like "*.json") {
            try {
                Get-Content -LiteralPath $path -Raw | ConvertFrom-Json | Out-Null
            }
            catch {
                $Errors.Add((New-Finding "error" "config_template_invalid" "Configuration template '$name' is invalid JSON." $path)) | Out-Null
            }
        }
        $lines = @(Get-Content -LiteralPath $path -ErrorAction SilentlyContinue)
        for ($i = 0; $i -lt $lines.Count; $i++) {
            if (Test-ConfigTemplateLine $lines[$i]) {
                $Errors.Add((New-Finding "error" "config_template_secret_value" "Configuration template '$name' contains unsafe secret-like value at line $($i + 1). Value omitted." $path)) | Out-Null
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

function Invoke-WorkspaceHygiene {
    $script = Join-Path $PSScriptRoot "workspace-hygiene.ps1"
    if (-not (Test-Path -LiteralPath $script)) {
        return [pscustomobject]@{
            available = $false
            status = "SKIPPED"
            warnings = 0
            errors = 0
            message = "workspace-hygiene.ps1 was not found."
        }
    }

    $previousErrorActionPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $outputText = & powershell -NoProfile -ExecutionPolicy Bypass -File $script -RepoRoot $RepoRoot -WorkspaceRoot $WorkspaceRoot -Output json 2>$null
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
    }

    try {
        $json = ($outputText -join "`n") | ConvertFrom-Json
        return [pscustomobject]@{
            available = $true
            exitCode = $exitCode
            status = [string]$json.status
            warnings = @($json.warnings).Count
            errors = @($json.errors).Count
            ambiguousClones = @($json.ambiguousClones).Count
            duplicateOrigins = @($json.duplicateOrigins).Count
            unknownRepositories = @($json.unknownRepositories).Count
            report = (ConvertTo-DisplayPath $HygieneReportPath)
            message = "workspace:hygiene executed."
        }
    }
    catch {
        return [pscustomobject]@{
            available = $true
            exitCode = $exitCode
            status = "FAIL"
            warnings = 0
            errors = 1
            ambiguousClones = 0
            duplicateOrigins = 0
            unknownRepositories = 0
            report = (ConvertTo-DisplayPath $HygieneReportPath)
            message = "workspace:hygiene output could not be parsed."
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
$configurationSummary = [pscustomobject]@{ status = "SKIPPED"; catalogVersion = ""; settingsChecked = 0; settings = @() }
$hygieneSummary = [pscustomobject]@{ available = $false; status = "SKIPPED"; warnings = 0; errors = 0; ambiguousClones = 0; duplicateOrigins = 0; unknownRepositories = 0; report = ""; message = "Hygiene not requested." }

try {
    foreach ($command in @("git", "dotnet", "node", "npm")) {
        if (-not (Test-RequiredCommand $command)) {
            $errors.Add((New-Finding "error" "missing_prerequisite" "Required command '$command' was not found in PATH." "")) | Out-Null
        }
    }

    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    $configCatalogPath = Join-Path $RepoRoot "openspec\context\config-catalog.json"
    $catalog = Read-JsonFile -Path $catalogPath -Name "repo-catalog.json"
    $configCatalog = Read-OptionalJsonFile -Path $configCatalogPath -Name "config-catalog.json"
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
        Test-ConfigurationTemplates -Warnings $warnings -Errors $errors
        $configurationSummary = Test-ConfigurationCatalog -ConfigCatalog $configCatalog -Warnings $warnings -Errors $errors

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

        if ($CheckAmbiguousClones) {
            $hygieneSummary = Invoke-WorkspaceHygiene
            if (-not $hygieneSummary.available) {
                $warnings.Add((New-Finding "warning" "hygiene_unavailable" $hygieneSummary.message "")) | Out-Null
            }
            elseif ($hygieneSummary.status -eq "FAIL") {
                $warnings.Add((New-Finding "warning" "hygiene_failed" $hygieneSummary.message "")) | Out-Null
            }
            elseif ($hygieneSummary.status -ne "PASS") {
                $warnings.Add((New-Finding "warning" "hygiene_warning" "workspace:hygiene reported $($hygieneSummary.warnings) warning(s)." "")) | Out-Null
            }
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
        configuration = $configurationSummary
        hygiene = $hygieneSummary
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
        configuration = $configurationSummary
        hygiene = $hygieneSummary
        warnings = $warningArray
        errors = $errorArray
        durationMs = $duration
    }
}

New-Item -ItemType Directory -Path $ReportDir -Force | Out-Null
$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $ReportPath -Encoding UTF8
$configurationReport = [pscustomobject]@{
    status = $report.configuration.status
    workspaceMode = $report.workspaceMode
    configCatalogVersion = $report.configuration.catalogVersion
    settingsChecked = $report.configuration.settingsChecked
    settings = $report.configuration.settings
    warnings = @($report.warnings | Where-Object { [string]$_.code -like "config_*" })
    errors = @($report.errors | Where-Object { [string]$_.code -like "config_*" })
}
$configurationReport | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $ConfigReportPath -Encoding UTF8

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
    Write-Output "Configuration: $($report.configuration.status)"
    Write-Output "Hygiene: $($report.hygiene.status)"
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

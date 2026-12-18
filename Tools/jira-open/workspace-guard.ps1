param(
    [ValidateSet("advisory", "strict")]
    [string]$Mode = "advisory",

    [ValidateSet("human", "json")]
    [string]$Output = "human",

    [switch]$ChangedOnly,

    [string]$RepoRoot
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($RepoRoot)) {
    $RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
}
$RepoRoot = [System.IO.Path]::GetFullPath($RepoRoot)
$ReportDir = Join-Path $PSScriptRoot ".opsxj\reports"
$SecretScanReportPath = Join-Path $ReportDir "workspace-secret-scan-report.json"

function New-GuardViolation {
    param(
        [string]$Rule,
        [string]$Severity,
        [string]$File,
        [object]$Line,
        [string]$Problem,
        [string]$Expected,
        [bool]$Baseline = $false
    )

    [pscustomobject]@{
        rule = $Rule
        severity = $Severity
        file = (Normalize-GuardPath $File)
        line = if ($null -ne $Line) { [int]$Line } else { $null }
        problem = $Problem
        expected = $Expected
        baseline = $Baseline
    }
}

function Normalize-GuardPath {
    param([string]$Path)
    if ([string]::IsNullOrWhiteSpace($Path)) { return "" }

    $candidate = $Path
    if (-not [System.IO.Path]::IsPathRooted($candidate)) {
        $candidate = Join-Path $RepoRoot $candidate
    }

    try {
        $full = [System.IO.Path]::GetFullPath($candidate)
        $root = $RepoRoot.TrimEnd("\", "/")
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

function Get-LineNumber {
    param(
        [string]$Path,
        [string]$Needle
    )

    if (-not (Test-Path -LiteralPath $Path)) { return $null }
    $lines = @(Get-Content -LiteralPath $Path)
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i].Contains($Needle)) {
            return ($i + 1)
        }
    }
    return $null
}

function Read-JsonFile {
    param([string]$Path, [string]$Name)
    if (-not (Test-Path -LiteralPath $Path)) {
        throw "$Name not found: $(Normalize-GuardPath $Path)"
    }
    try {
        return (Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json)
    }
    catch {
        throw "$Name is invalid JSON: $($_.Exception.Message)"
    }
}

function Get-RepoByName {
    param($Catalog, [string]$Name)
    return @($Catalog.repos | Where-Object { [string]$_.name -eq $Name } | Select-Object -First 1)[0]
}

function Get-RepoRootFromEntry {
    param($Repo)
    return [System.IO.Path]::GetFullPath((Join-Path $RepoRoot ([string]$Repo.relativePath)))
}

function Get-RepoNameForProject {
    param($Catalog, [string]$ProjectPath)

    $full = [System.IO.Path]::GetFullPath($ProjectPath)
    $best = $null
    $bestLength = -1
    foreach ($repo in @($Catalog.repos)) {
        $repoPath = Get-RepoRootFromEntry $repo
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

function Test-CatalogContract {
    param($Catalog)
    $violations = New-Object System.Collections.Generic.List[object]

    foreach ($field in @("schemaVersion", "workspace", "repos", "allowedProjectReferences")) {
        if ($Catalog.PSObject.Properties.Name -notcontains $field) {
            $violations.Add((New-GuardViolation "invalid-repo-catalog" "error" "openspec/context/repo-catalog.json" $null "repo-catalog.json missing '$field'." "Restore SCRUM-259 catalog contract.")) | Out-Null
        }
    }

    foreach ($repo in @($Catalog.repos)) {
        foreach ($field in @("name", "role", "relativePath", "requiredForBackendBuild", "optional", "materializeOnlyOnExplicitImpact")) {
            if ($repo.PSObject.Properties.Name -notcontains $field) {
                $violations.Add((New-GuardViolation "invalid-repo-catalog" "error" "openspec/context/repo-catalog.json" $null "Repo '$($repo.name)' missing '$field'." "Add the required catalog field.")) | Out-Null
            }
        }
    }

    $repoRule = @($Catalog.allowedProjectReferences | Where-Object { [string]$_.from -eq "MiApp.Repository" } | Select-Object -First 1)
    if ($repoRule.Count -eq 0 -or @($repoRule[0].to) -contains "MiApp.Services") {
        $violations.Add((New-GuardViolation "invalid-repo-catalog" "error" "openspec/context/repo-catalog.json" $null "MiApp.Repository must not allow MiApp.Services." "Remove MiApp.Services from MiApp.Repository allowedProjectReferences.")) | Out-Null
    }

    $web = Get-RepoByName $Catalog "DocuArchiCore.Web"
    if ($null -eq $web -or [bool]$web.requiredForBackendBuild -ne $false -or [bool]$web.optional -ne $true -or [bool]$web.materializeOnlyOnExplicitImpact -ne $true) {
        $violations.Add((New-GuardViolation "invalid-repo-catalog" "error" "openspec/context/repo-catalog.json" $null "DocuArchiCore.Web must be optional and outside backend build." "Set requiredForBackendBuild=false, optional=true and materializeOnlyOnExplicitImpact=true.")) | Out-Null
    }

    return $violations.ToArray()
}

function Read-Baseline {
    param([string]$Path)
    if (-not (Test-Path -LiteralPath $Path)) {
        throw "workspace-guard-baseline.json not found: $(Normalize-GuardPath $Path)"
    }
    return Read-JsonFile -Path $Path -Name "workspace-guard-baseline.json"
}

function Read-OptionalJsonFile {
    param([string]$Path, [string]$Name)
    if (-not (Test-Path -LiteralPath $Path)) {
        return $null
    }
    return Read-JsonFile -Path $Path -Name $Name
}

function Test-BaselineContract {
    param($Baseline)
    $violations = New-Object System.Collections.Generic.List[object]
    if ([string]$Baseline.schemaVersion -ne "1.0") {
        $violations.Add((New-GuardViolation "invalid-baseline" "error" "openspec/context/workspace-guard-baseline.json" $null "workspace-guard-baseline.json schemaVersion must be 1.0." "Set schemaVersion to 1.0.")) | Out-Null
    }

    $validSeverities = @("error", "warning", "info")
    foreach ($entry in @($Baseline.entries)) {
        foreach ($field in @("rule", "file", "reason", "owner", "acceptedUntil", "severity")) {
            if ($entry.PSObject.Properties.Name -notcontains $field -or [string]::IsNullOrWhiteSpace([string]$entry.$field)) {
                $violations.Add((New-GuardViolation "invalid-baseline" "error" "openspec/context/workspace-guard-baseline.json" $null "Baseline entry missing '$field'." "Provide rule, file, reason, owner, acceptedUntil and severity.")) | Out-Null
            }
        }

        if ($validSeverities -notcontains [string]$entry.severity) {
            $violations.Add((New-GuardViolation "invalid-baseline" "error" "openspec/context/workspace-guard-baseline.json" $null "Baseline severity '$($entry.severity)' is invalid." "Use error, warning or info.")) | Out-Null
        }

        $acceptedUntil = [datetime]::MinValue
        if (-not [datetime]::TryParseExact([string]$entry.acceptedUntil, "yyyy-MM-dd", [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::None, [ref]$acceptedUntil)) {
            $violations.Add((New-GuardViolation "invalid-baseline" "error" "openspec/context/workspace-guard-baseline.json" $null "Baseline acceptedUntil '$($entry.acceptedUntil)' is invalid." "Use ISO date yyyy-MM-dd.")) | Out-Null
        }
        elseif ($Mode -eq "strict" -and $acceptedUntil.Date -lt (Get-Date).Date) {
            $violations.Add((New-GuardViolation "expired-baseline" "error" ([string]$entry.file) $null "Baseline entry for '$($entry.rule)' expired on $($entry.acceptedUntil)." "Resolve the debt or extend acceptedUntil with architecture approval.")) | Out-Null
        }
    }
    return $violations.ToArray()
}

function Test-SecretsBaselineContract {
    param($Baseline)
    $violations = New-Object System.Collections.Generic.List[object]
    if ($null -eq $Baseline) {
        $violations.Add((New-GuardViolation "invalid-secrets-baseline" "error" "openspec/context/workspace-secrets-baseline.json" $null "workspace-secrets-baseline.json not found." "Create a secrets baseline with schemaVersion 1.0 and entries array.")) | Out-Null
        return $violations.ToArray()
    }
    if ([string]$Baseline.schemaVersion -ne "1.0") {
        $violations.Add((New-GuardViolation "invalid-secrets-baseline" "error" "openspec/context/workspace-secrets-baseline.json" $null "workspace-secrets-baseline.json schemaVersion must be 1.0." "Set schemaVersion to 1.0.")) | Out-Null
    }
    if ($Baseline.PSObject.Properties.Name -notcontains "entries") {
        $violations.Add((New-GuardViolation "invalid-secrets-baseline" "error" "openspec/context/workspace-secrets-baseline.json" $null "workspace-secrets-baseline.json missing entries array." "Add entries array, even when empty.")) | Out-Null
        return $violations.ToArray()
    }

    $validSeverities = @("error", "warning", "info")
    foreach ($entry in @($Baseline.entries)) {
        foreach ($field in @("rule", "file", "owner", "reason", "acceptedUntil", "severity")) {
            if ($entry.PSObject.Properties.Name -notcontains $field -or [string]::IsNullOrWhiteSpace([string]$entry.$field)) {
                $violations.Add((New-GuardViolation "invalid-secrets-baseline" "error" "openspec/context/workspace-secrets-baseline.json" $null "Secrets baseline entry missing '$field'." "Provide rule, file, owner, reason, acceptedUntil and severity.")) | Out-Null
            }
        }
        if ($validSeverities -notcontains [string]$entry.severity) {
            $violations.Add((New-GuardViolation "invalid-secrets-baseline" "error" "openspec/context/workspace-secrets-baseline.json" $null "Secrets baseline severity '$($entry.severity)' is invalid." "Use error, warning or info.")) | Out-Null
        }
        $acceptedUntil = [datetime]::MinValue
        if (-not [datetime]::TryParseExact([string]$entry.acceptedUntil, "yyyy-MM-dd", [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::None, [ref]$acceptedUntil)) {
            $violations.Add((New-GuardViolation "invalid-secrets-baseline" "error" "openspec/context/workspace-secrets-baseline.json" $null "Secrets baseline acceptedUntil '$($entry.acceptedUntil)' is invalid." "Use ISO date yyyy-MM-dd.")) | Out-Null
        }
        elseif ($Mode -eq "strict" -and $acceptedUntil.Date -lt (Get-Date).Date) {
            $violations.Add((New-GuardViolation "expired-secrets-baseline" "error" ([string]$entry.file) $null "Secrets baseline entry for '$($entry.rule)' expired on $($entry.acceptedUntil)." "Remove the secret, move it to local configuration, or extend with approval.")) | Out-Null
        }
    }
    return $violations.ToArray()
}

function Test-BaselineHit {
    param($Baseline, [object]$Violation)
    foreach ($entry in @($Baseline.entries)) {
        if ([string]$entry.rule -eq [string]$Violation.rule -and (Normalize-GuardPath ([string]$entry.file)) -eq (Normalize-GuardPath ([string]$Violation.file))) {
            return $true
        }
    }
    return $false
}

function Test-SecretsBaselineHit {
    param($Baseline, [object]$Violation)
    if ($null -eq $Baseline) { return $false }
    foreach ($entry in @($Baseline.entries)) {
        if ([string]$entry.rule -eq [string]$Violation.rule -and (Normalize-GuardPath ([string]$entry.file)) -eq (Normalize-GuardPath ([string]$Violation.file))) {
            return $true
        }
    }
    return $false
}

function Test-ConfigCatalogContract {
    param($Catalog)
    $violations = New-Object System.Collections.Generic.List[object]
    $path = "openspec/context/config-catalog.json"
    if ($null -eq $Catalog) {
        $violations.Add((New-GuardViolation "invalid-config-catalog" "error" $path $null "config-catalog.json not found." "Create openspec/context/config-catalog.json.")) | Out-Null
        return $violations.ToArray()
    }
    foreach ($field in @("schemaVersion", "catalogVersion", "settings")) {
        if ($Catalog.PSObject.Properties.Name -notcontains $field) {
            $violations.Add((New-GuardViolation "invalid-config-catalog" "error" $path $null "config-catalog.json missing '$field'." "Restore SCRUM-264 config catalog contract.")) | Out-Null
        }
    }
    if ([string]$Catalog.schemaVersion -ne "1.0") {
        $violations.Add((New-GuardViolation "invalid-config-catalog" "error" $path $null "config-catalog.json schemaVersion must be 1.0." "Set schemaVersion to 1.0.")) | Out-Null
    }

    $validSources = @("user-secrets", "environment", "codespaces-secret", "github-secret", "azure-devops-variable", "env-local", "example-file")
    $keys = @{}
    $envVars = @{}
    foreach ($setting in @($Catalog.settings)) {
        foreach ($field in @("key", "required", "secret", "category", "sources", "exampleValue", "owners")) {
            if ($setting.PSObject.Properties.Name -notcontains $field) {
                $violations.Add((New-GuardViolation "invalid-config-catalog" "error" $path $null "Config setting '$($setting.key)' missing '$field'." "Add the required setting field.")) | Out-Null
            }
        }
        $key = [string]$setting.key
        if (-not [string]::IsNullOrWhiteSpace($key)) {
            if ($keys.ContainsKey($key)) {
                $violations.Add((New-GuardViolation "invalid-config-catalog" "error" $path $null "Duplicate config key '$key'." "Keep each config key unique.")) | Out-Null
            }
            $keys[$key] = $true
        }
        $environmentVariable = [string]$setting.environmentVariable
        if (-not [string]::IsNullOrWhiteSpace($environmentVariable)) {
            if ($envVars.ContainsKey($environmentVariable)) {
                $violations.Add((New-GuardViolation "invalid-config-catalog" "error" $path $null "Duplicate environmentVariable '$environmentVariable'." "Keep each environment variable unique.")) | Out-Null
            }
            $envVars[$environmentVariable] = $true
        }
        foreach ($source in @($setting.sources)) {
            if ($validSources -notcontains [string]$source) {
                $violations.Add((New-GuardViolation "invalid-config-catalog" "error" $path $null "Config key '$key' uses invalid source '$source'." "Use an approved configuration source.")) | Out-Null
            }
        }
        if ([bool]$setting.secret -eq $true -and (Test-UnsafeSecretValue ([string]$setting.exampleValue))) {
            $violations.Add((New-GuardViolation "config-catalog-secret-value" "error" $path $null "Config key '$key' has an unsafe secret example." "Use placeholders such as <REQUIRED_SECRET>.")) | Out-Null
        }
    }
    return $violations.ToArray()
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

function Test-HighConfidenceSecretLine {
    param([string]$Line)
    if ([string]::IsNullOrWhiteSpace($Line)) { return $false }
    # Roslyn's JSON inventory contains parameter declarations, not token values.
    # Remove only the exact public CancellationToken type annotation from this
    # field before applying all existing patterns to the remainder of the line.
    # Other token values, fields and type-like suffixes must still be scanned.
    if ($Line -match '^\s*"parameters"\s*:\s*"') {
        $Line = [regex]::Replace($Line,
            '(?i)\b(?:cancellationToken|token)\s*:\s*System\.Threading\.CancellationToken(?=[\s,"'']|$)',
            'CancellationToken (tipo C#)')
    }
    if ($Line -match '<[^>]+>' -or $Line -match '\$\{[^}]+\}' -or $Line -match '\*{3,}' -or $Line -match 'example\.invalid') { return $false }
    if ($Line -match '(?i)(pwd|password|secret|token|apikey|clientsecret|privatekey)\s*["'']?\s*[:=]\s*["'']?[^"''\s,;]{4,}') { return $true }
    if ($Line -match '(?i)\b(server|host)\s*=.+;\s*(uid|user id|user)\s*=.+;\s*(pwd|password)\s*=\s*[^;<>\$\{\}\*]+') { return $true }
    if ($Line -match '(?i)Authorization\s*[:=]\s*Bearer\s+[A-Za-z0-9_\.\-]{12,}') { return $true }
    if ($Line -match '(?i)\bBearer\s+[A-Za-z0-9_\.\-]{20,}') { return $true }
    if ($Line -match '-----BEGIN .*PRIVATE KEY-----') { return $true }
    return $false
}

function Get-SecretCandidateFiles {
    param($ChangedSet)
    $allowedExtensions = @(".json", ".config", ".ps1", ".cmd", ".yml", ".yaml", ".md", ".env")
    return @(Get-ChildItem -LiteralPath $RepoRoot -Recurse -File -ErrorAction SilentlyContinue |
        Where-Object {
            ($allowedExtensions -contains $_.Extension -or $_.Name -eq ".env" -or $_.Name -like "*.template") -and
            $_.FullName -notmatch "\\(\.git|bin|obj|node_modules|\.tmp|\.opsxj|reports|wwwroot|Views)\\" -and
            $_.FullName -notmatch "\\openspec\\changes\\" -and
            $_.FullName -notmatch "\\openspec\\context\\(config-catalog|workspace-secrets-baseline|workspace-guard-baseline|repo-catalog)\.json$" -and
            $_.FullName -notmatch "\\Tools\\jira-open\\(workspace-guard|workspace-doctor|test-.*|test-config-catalog)\.ps1$" -and
            (Test-ShouldEvaluateFile $_.FullName $ChangedSet)
        })
}

function Test-VersionedSecrets {
    param($ChangedSet)
    $violations = New-Object System.Collections.Generic.List[object]
    foreach ($file in @(Get-SecretCandidateFiles $ChangedSet)) {
        $lines = @(Get-Content -LiteralPath $file.FullName -ErrorAction SilentlyContinue)
        for ($i = 0; $i -lt $lines.Count; $i++) {
            if (Test-HighConfidenceSecretLine $lines[$i]) {
                # SCRUM-264 blocks newly changed secrets. Historical full-workspace
                # findings stay advisory until the enterprise baseline flow lands.
                $severity = if ($Mode -eq "strict" -and $ChangedOnly) { "error" } else { "warning" }
                $violations.Add((New-GuardViolation "no-versioned-secret" $severity $file.FullName ($i + 1) "File contains a high-confidence secret pattern. Value redacted." "Move the value to User Secrets, environment variables, Codespaces Secrets or .env.local.")) | Out-Null
            }
        }
    }
    return $violations.ToArray()
}

function Test-ConfigTemplates {
    param($ChangedSet)
    $violations = New-Object System.Collections.Generic.List[object]
    $templateNames = @("appsettings.Development.example.json", "appsettings.Local.example.json", ".env.local.template")
    foreach ($name in $templateNames) {
        $path = Join-Path $RepoRoot $name
        if (-not (Test-Path -LiteralPath $path)) {
            $violations.Add((New-GuardViolation "missing-config-template" "warning" $path $null "Expected configuration template '$name' is missing." "Create safe placeholders for local configuration.")) | Out-Null
            continue
        }
        if (-not (Test-ShouldEvaluateFile $path $ChangedSet)) { continue }
        if ($name -like "*.json") {
            try {
                Get-Content -LiteralPath $path -Raw | ConvertFrom-Json | Out-Null
            }
            catch {
                $violations.Add((New-GuardViolation "invalid-config-template" "error" $path $null "Configuration template '$name' is invalid JSON." "Fix JSON syntax.")) | Out-Null
            }
        }
        $lines = @(Get-Content -LiteralPath $path -ErrorAction SilentlyContinue)
        for ($i = 0; $i -lt $lines.Count; $i++) {
            if (Test-HighConfidenceSecretLine $lines[$i]) {
                $violations.Add((New-GuardViolation "config-template-secret-value" "error" $path ($i + 1) "Configuration template contains unsafe secret-like value. Value redacted." "Replace with placeholders.")) | Out-Null
            }
        }
    }
    return $violations.ToArray()
}

function Add-ChangedFilesFromGitRepo {
    param(
        [hashtable]$Set,
        [string]$GitRoot
    )

    if (-not (Test-Path -LiteralPath (Join-Path $GitRoot ".git"))) {
        return
    }

    $previousErrorActionPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $changed = & git -C $GitRoot diff --name-only HEAD 2>$null
        $diffExitCode = $LASTEXITCODE
        $untracked = & git -C $GitRoot ls-files --others --exclude-standard 2>$null
        $untrackedExitCode = $LASTEXITCODE
        if ($diffExitCode -ne 0) {
            $changed = @()
        }
        if ($untrackedExitCode -ne 0) {
            $untracked = @()
        }
        foreach ($path in @($changed + $untracked)) {
            if ([string]::IsNullOrWhiteSpace($path)) { continue }
            $fullPath = [System.IO.Path]::GetFullPath((Join-Path $GitRoot $path))
            $Set[(Normalize-GuardPath $fullPath)] = $true
        }
    }
    catch {}
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
    }
}

function Get-ChangedFileSet {
    param($Catalog)

    $set = @{}
    Add-ChangedFilesFromGitRepo -Set $set -GitRoot $RepoRoot

    foreach ($repo in @($Catalog.repos)) {
        $repoPath = Get-RepoRootFromEntry $repo
        if ($repoPath -and $repoPath -ne $RepoRoot) {
            Add-ChangedFilesFromGitRepo -Set $set -GitRoot $repoPath
        }
    }

    return ,$set
}

function Test-ShouldEvaluateFile {
    param([string]$Path, $ChangedSet)
    if (-not $ChangedOnly) { return $true }
    $relative = Normalize-GuardPath $Path
    return $ChangedSet.ContainsKey($relative)
}

function Get-CsprojFiles {
    param($Catalog, $ChangedSet)
    $files = New-Object System.Collections.Generic.List[string]
    foreach ($repo in @($Catalog.repos)) {
        if ([string]::IsNullOrWhiteSpace([string]$repo.projectFile)) { continue }
        $projectPath = Join-Path (Get-RepoRootFromEntry $repo) ([string]$repo.projectFile)
        if ((Test-Path -LiteralPath $projectPath) -and (Test-ShouldEvaluateFile $projectPath $ChangedSet)) {
            $files.Add($projectPath) | Out-Null
        }
    }
    return $files.ToArray()
}

function Test-RequiredRepos {
    param($Catalog)
    $violations = New-Object System.Collections.Generic.List[object]
    foreach ($repo in @($Catalog.repos)) {
        if ([bool]$repo.requiredForBackendBuild) {
            $path = Get-RepoRootFromEntry $repo
            if (-not (Test-Path -LiteralPath $path)) {
                $violations.Add((New-GuardViolation "no-missing-required-repo" "error" $path $null "Required repo '$($repo.name)' is absent." "Clone or materialize the required backend repo.")) | Out-Null
            }
        }
    }
    return $violations.ToArray()
}

function Get-CrossRepoTarget {
    param($Catalog, [string]$ProjectPath, [string]$IncludeValue)
    if ([string]::IsNullOrWhiteSpace($IncludeValue)) { return $null }
    $projectDir = Split-Path -Parent $ProjectPath
    $target = [System.IO.Path]::GetFullPath((Join-Path $projectDir $IncludeValue))
    $fromRepo = Get-RepoNameForProject $Catalog $ProjectPath
    $toRepo = Get-RepoNameForProject $Catalog $target
    if ($fromRepo -and $toRepo -and $fromRepo -ne $toRepo) {
        return [pscustomobject]@{ from = $fromRepo; to = $toRepo; target = $target }
    }
    return $null
}

function Resolve-ProjectPath {
    param(
        [string]$ProjectPath,
        $ProjectXml,
        [string]$IncludeValue
    )

    if ([string]::IsNullOrWhiteSpace($IncludeValue)) { return $null }

    $resolved = $IncludeValue
    $propertyPattern = [regex]'\$\(([^)]+)\)'
    foreach ($match in @($propertyPattern.Matches($IncludeValue))) {
        $propertyName = [string]$match.Groups[1].Value
        $propertyValue = $null
        foreach ($propertyGroup in @($ProjectXml.Project.PropertyGroup)) {
            $propertyNode = @($propertyGroup.ChildNodes | Where-Object { $_.Name -eq $propertyName } | Select-Object -First 1)
            if ($propertyNode.Count -gt 0 -and -not [string]::IsNullOrWhiteSpace([string]$propertyNode[0].InnerText)) {
                $propertyValue = [string]$propertyNode[0].InnerText
                break
            }
        }

        if ([string]::IsNullOrWhiteSpace($propertyValue) -or $propertyValue -match '\$\(') {
            return $null
        }
        $resolved = $resolved.Replace([string]$match.Value, $propertyValue)
    }

    return [System.IO.Path]::GetFullPath((Join-Path (Split-Path -Parent $ProjectPath) $resolved))
}

function Test-CsprojRules {
    param($Catalog, [string[]]$ProjectFiles)
    $violations = New-Object System.Collections.Generic.List[object]
    foreach ($projectPath in $ProjectFiles) {
        $fromRepo = Get-RepoNameForProject $Catalog $projectPath
        if (-not $fromRepo) { continue }
        [xml]$xml = $null
        try {
            $xml = [xml](Get-Content -LiteralPath $projectPath -Raw)
        }
        catch {
            $violations.Add((New-GuardViolation "invalid-csproj" "error" $projectPath $null "Could not parse csproj XML. $($_.Exception.Message)" "Fix project XML.")) | Out-Null
            continue
        }

        foreach ($node in @($xml.Project.ItemGroup.ProjectReference)) {
            $include = [string]$node.Include
            if ([string]::IsNullOrWhiteSpace($include)) { continue }
            $targetPath = Resolve-ProjectPath -ProjectPath $projectPath -ProjectXml $xml -IncludeValue $include
            if ([string]::IsNullOrWhiteSpace($targetPath)) {
                $line = Get-LineNumber $projectPath $include
                $violations.Add((New-GuardViolation "unresolved-project-reference" "error" $projectPath $line "$fromRepo contains a ProjectReference whose MSBuild properties cannot be resolved by the workspace guard." "Declare a literal default value for every property used by ProjectReference Include.")) | Out-Null
                continue
            }
            $toRepo = Get-RepoNameForProject $Catalog $targetPath
            $allowed = Get-AllowedTargets $Catalog $fromRepo
            if ($toRepo -and $allowed -notcontains $toRepo) {
                $line = Get-LineNumber $projectPath $include
                $violations.Add((New-GuardViolation "no-disallowed-project-reference" "error" $projectPath $line "$fromRepo references $toRepo but catalog does not allow it." "Update allowedProjectReferences only if architecture approves the dependency.")) | Out-Null
            }
            if ($toRepo -eq "DocuArchiCore.Web" -and $fromRepo -ne "DocuArchiCore.Web") {
                $line = Get-LineNumber $projectPath $include
                $violations.Add((New-GuardViolation "no-backend-reference-to-web" "error" $projectPath $line "$fromRepo references DocuArchiCore.Web." "Keep Web outside backend build; materialize it only for explicit UI impact.")) | Out-Null
            }
        }

        foreach ($ruleSpec in @(
            @{ item = "Compile"; rule = "no-cross-repo-compile-include" },
            @{ item = "None"; rule = "no-cross-repo-none-include" },
            @{ item = "Content"; rule = "no-cross-repo-content-include" }
        )) {
            $nodes = @($xml.Project.ItemGroup | ForEach-Object { $_.($ruleSpec.item) })
            foreach ($node in $nodes) {
                $include = [string]$node.Include
                $cross = Get-CrossRepoTarget $Catalog $projectPath $include
                if ($cross) {
                    $line = Get-LineNumber $projectPath $include
                    $violations.Add((New-GuardViolation $ruleSpec.rule "error" $projectPath $line "$($cross.from) includes file from $($cross.to)." "Move the file to the owning repo or an approved shared project.")) | Out-Null
                }
                $link = [string]$node.Link
                if ($cross -and -not [string]::IsNullOrWhiteSpace($link)) {
                    $line = Get-LineNumber $projectPath $link
                    $violations.Add((New-GuardViolation "no-cross-repo-link" "error" $projectPath $line "$($cross.from) links file from $($cross.to)." "Do not materialize files from another repo with Link.")) | Out-Null
                }
            }
        }
    }
    return $violations.ToArray()
}

function Test-SolutionProjects {
    param($Catalog, $ChangedSet)
    $violations = New-Object System.Collections.Generic.List[object]
    $solution = Join-Path $RepoRoot ([string]$Catalog.workspace.solutionRelativePath)
    if (-not (Test-Path -LiteralPath $solution)) { return $violations.ToArray() }
    if (-not (Test-ShouldEvaluateFile $solution $ChangedSet)) { return $violations.ToArray() }
    try {
        $lines = Get-Content -LiteralPath $solution
    }
    catch {
        $violations.Add((New-GuardViolation "invalid-sln" "error" $solution $null "Could not read solution. $($_.Exception.Message)" "Fix solution file.")) | Out-Null
        return $violations.ToArray()
    }
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        if ($line -match 'Project\(".*"\)\s*=\s*"[^"]+",\s*"([^"]+\.csproj)"') {
            $projectRelative = $Matches[1]
            $projectPath = [System.IO.Path]::GetFullPath((Join-Path (Split-Path -Parent $solution) $projectRelative))
            if (-not (Test-Path -LiteralPath $projectPath)) {
                $violations.Add((New-GuardViolation "no-missing-sln-project" "error" $solution ($i + 1) "Solution references missing project '$projectRelative'." "Restore the project file or remove the stale solution entry.")) | Out-Null
            }
        }
    }
    return $violations.ToArray()
}

function Test-SatelliteToolingCopies {
    param($Catalog)
    $violations = New-Object System.Collections.Generic.List[object]
    if ($ChangedOnly) {
        return $violations.ToArray()
    }
    foreach ($repo in @($Catalog.repos)) {
        if ([string]$repo.name -eq "DocuArchiCore") { continue }
        $toolPath = Join-Path (Get-RepoRootFromEntry $repo) "Tools\jira-open"
        if (Test-Path -LiteralPath $toolPath) {
            $violations.Add((New-GuardViolation "no-satellite-tools-jira-open-copy" "warning" $toolPath $null "Satellite repo '$($repo.name)' contains Tools/jira-open." "Keep jira-open tooling centralized in DocuArchiCore.")) | Out-Null
        }
    }
    return $violations.ToArray()
}

function Test-SecretMarkers {
    param($ChangedSet)
    $violations = New-Object System.Collections.Generic.List[object]
    if ($ChangedOnly) {
        return $violations.ToArray()
    }
    $patterns = @("password", "connectionString", "ClientSecret", "AccessToken", "ApiKey", "Bearer", "PrivateKey")
    $excludedNames = @("workspace-guard.ps1", "test-workspace-guard.ps1", "test-repo-catalog.ps1")
    $allowedExtensions = @(".json", ".config", ".ps1", ".yml", ".yaml")
    $candidateFiles = Get-ChildItem -LiteralPath $RepoRoot -Recurse -File -ErrorAction SilentlyContinue |
        Where-Object {
            ($allowedExtensions -contains $_.Extension -or $_.Name -eq ".env") -and
            $_.FullName -notmatch "\\(\.git|bin|obj|node_modules|\.tmp|reports|Docs|wwwroot|Views)\\" -and
            $_.FullName -notmatch "\\openspec\\context\\(config-catalog|workspace-secrets-baseline|workspace-guard-baseline|repo-catalog)\.json$" -and
            $excludedNames -notcontains $_.Name -and
            (Test-ShouldEvaluateFile $_.FullName $ChangedSet)
        }
    foreach ($file in $candidateFiles) {
        $lines = Get-Content -LiteralPath $file.FullName -ErrorAction SilentlyContinue
        for ($i = 0; $i -lt $lines.Count; $i++) {
            foreach ($pattern in $patterns) {
                if ($lines[$i] -match $pattern) {
                    $violations.Add((New-GuardViolation "no-obvious-secret-marker" "warning" $file.FullName ($i + 1) "File contains obvious secret marker '$pattern'." "Move secrets to local environment configuration; Prompt 2C will add enterprise scanner.")) | Out-Null
                    break
                }
            }
        }
    }
    return $violations.ToArray()
}

function Write-HumanResult {
    param([string]$Status, [object[]]$Violations, [int]$BaselineHits)
    Write-Output "$Status workspace:guard"
    Write-Output ""
    Write-Output "Mode: $Mode"
    Write-Output "ChangedOnly: $([bool]$ChangedOnly)"
    Write-Output "Violations: $($Violations.Count)"
    Write-Output "BaselineHits: $BaselineHits"
    foreach ($violation in $Violations) {
        Write-Output ""
        Write-Output "Rule:"
        Write-Output $violation.rule
        Write-Output "Severity:"
        Write-Output $violation.severity
        Write-Output "File:"
        Write-Output $violation.file
        Write-Output "Line:"
        Write-Output $(if ($null -ne $violation.line) { $violation.line } else { "n/a" })
        Write-Output "Problem:"
        Write-Output $violation.problem
        Write-Output "Expected:"
        Write-Output $violation.expected
        Write-Output "Baseline:"
        Write-Output $violation.baseline
    }
}

function Complete-Guard {
    param([object[]]$Violations, [int]$BaselineHits)
    $unbaselined = @($Violations | Where-Object { -not [bool]$_.baseline })
    $errors = @($unbaselined | Where-Object { [string]$_.severity -eq "error" })
    $warnings = @($unbaselined | Where-Object { [string]$_.severity -eq "warning" })
    $status = if ($errors.Count -gt 0) { "FAIL" } elseif ($warnings.Count -gt 0) { "WARN" } else { "PASS" }

    if ($Output -eq "json") {
        [pscustomobject]@{
            status = $status
            mode = $Mode
            changedOnly = [bool]$ChangedOnly
            summary = [pscustomobject]@{
                violations = $Violations.Count
                baselineHits = $BaselineHits
                warnings = $warnings.Count
            }
            violations = @($Violations)
        } | ConvertTo-Json -Depth 8
    }
    else {
        Write-HumanResult -Status $status -Violations $Violations -BaselineHits $BaselineHits
    }

    if ($Mode -eq "strict" -and $errors.Count -gt 0) {
        exit 1
    }
    exit 0
}

try {
    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    $baselinePath = Join-Path $RepoRoot "openspec\context\workspace-guard-baseline.json"
    $configCatalogPath = Join-Path $RepoRoot "openspec\context\config-catalog.json"
    $secretsBaselinePath = Join-Path $RepoRoot "openspec\context\workspace-secrets-baseline.json"
    $catalog = Read-JsonFile -Path $catalogPath -Name "repo-catalog.json"
    $baseline = Read-Baseline -Path $baselinePath
    $configCatalog = Read-OptionalJsonFile -Path $configCatalogPath -Name "config-catalog.json"
    $secretsBaseline = Read-OptionalJsonFile -Path $secretsBaselinePath -Name "workspace-secrets-baseline.json"
    $changedSet = Get-ChangedFileSet $catalog

    $violations = New-Object System.Collections.Generic.List[object]
    foreach ($v in @(Test-CatalogContract $catalog)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-BaselineContract $baseline)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-ConfigCatalogContract $configCatalog)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-SecretsBaselineContract $secretsBaseline)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-RequiredRepos $catalog)) { $violations.Add($v) | Out-Null }
    $projectFiles = @(Get-CsprojFiles -Catalog $catalog -ChangedSet $changedSet)
    foreach ($v in @(Test-CsprojRules -Catalog $catalog -ProjectFiles $projectFiles)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-SolutionProjects -Catalog $catalog -ChangedSet $changedSet)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-SatelliteToolingCopies $catalog)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-ConfigTemplates $changedSet)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-VersionedSecrets $changedSet)) { $violations.Add($v) | Out-Null }
    foreach ($v in @(Test-SecretMarkers $changedSet)) { $violations.Add($v) | Out-Null }

    $baselineHits = 0
    foreach ($violation in $violations.ToArray()) {
        if (Test-BaselineHit -Baseline $baseline -Violation $violation) {
            $violation.baseline = $true
            $baselineHits++
        }
        elseif (Test-SecretsBaselineHit -Baseline $secretsBaseline -Violation $violation) {
            $violation.baseline = $true
            $baselineHits++
        }
    }

    $secretViolations = @($violations.ToArray() | Where-Object { [string]$_.rule -in @("no-versioned-secret", "config-template-secret-value", "config-catalog-secret-value", "invalid-secrets-baseline", "expired-secrets-baseline") })
    New-Item -ItemType Directory -Path $ReportDir -Force | Out-Null
    [pscustomobject]@{
        status = if (@($secretViolations | Where-Object { [string]$_.severity -eq "error" -and -not [bool]$_.baseline }).Count -gt 0) { "FAIL" } elseif ($secretViolations.Count -gt 0) { "WARN" } else { "PASS" }
        workspaceMode = "not-evaluated"
        configCatalogVersion = if ($null -ne $configCatalog) { [string]$configCatalog.catalogVersion } else { "" }
        secretsDetected = $secretViolations.Count
        baselineMatches = @($secretViolations | Where-Object { [bool]$_.baseline }).Count
        newViolations = @($secretViolations | Where-Object { -not [bool]$_.baseline }).Count
        warnings = @($secretViolations | Where-Object { [string]$_.severity -eq "warning" })
        errors = @($secretViolations | Where-Object { [string]$_.severity -eq "error" })
    } | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $SecretScanReportPath -Encoding UTF8

    Complete-Guard -Violations $violations.ToArray() -BaselineHits $baselineHits
}
catch {
    $runtimeMessage = $_.Exception.Message
    $runtimeViolation = New-GuardViolation "runtime-validation" "error" "." $null $runtimeMessage "Fix guard runtime input and rerun."
    Complete-Guard -Violations @($runtimeViolation) -BaselineHits 0
}

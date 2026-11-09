param(
    [string]$RepoRoot,
    [string]$WorkspaceRoot,
    [string]$IssueKey,
    [int]$Port = 5022,
    [string]$Urls,
    [int]$TimeoutSeconds = 60,
    [string]$LaunchProfile = "http",
    [switch]$NoBrowser,
    [switch]$ValidateOnly,
    [switch]$KeepRunning,
    [ValidateSet("human", "json")]
    [string]$Output = "human",
    [switch]$SkipDoctor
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
$ReportPath = Join-Path $ReportDir "api-run-report.json"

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
    param([string]$Severity, [string]$Code, [string]$Message, [string]$Path = "")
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

function Remove-JsonLineComments {
    param([string]$Content)
    $builder = [System.Text.StringBuilder]::new()
    $inString = $false
    $escaped = $false
    for ($i = 0; $i -lt $Content.Length; $i++) {
        $char = $Content[$i]
        if ($escaped) {
            [void]$builder.Append($char)
            $escaped = $false
            continue
        }
        if ($char -eq "\") {
            [void]$builder.Append($char)
            if ($inString) { $escaped = $true }
            continue
        }
        if ($char -eq '"') {
            $inString = -not $inString
            [void]$builder.Append($char)
            continue
        }
        if (-not $inString -and $char -eq "/" -and $i + 1 -lt $Content.Length -and $Content[$i + 1] -eq "/") {
            while ($i -lt $Content.Length -and $Content[$i] -ne "`n") {
                $i++
            }
            if ($i -lt $Content.Length) {
                [void]$builder.Append($Content[$i])
            }
            continue
        }
        [void]$builder.Append($char)
    }
    return $builder.ToString()
}

function Get-RepoAbsolutePath {
    param($Repo)
    return [System.IO.Path]::GetFullPath((Join-Path $RepoRoot ([string]$Repo.relativePath)))
}

function Get-RepoByNameOrRole {
    param($Catalog)
    $byName = @($Catalog.repos | Where-Object { [string]$_.name -eq "DocuArchi.Api" -or [string]$_.canonicalName -eq "DocuArchi.Api" })
    if ($byName.Count -eq 1) { return $byName[0] }
    $byRole = @($Catalog.repos | Where-Object { [string]$_.role -eq "api-boundary" })
    if ($byRole.Count -eq 1) { return $byRole[0] }
    if ($byName.Count -gt 1 -or $byRole.Count -gt 1) {
        throw "API repo declaration is ambiguous in repo-catalog.json."
    }
    throw "DocuArchi.Api is not declared in repo-catalog.json."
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

function Get-WorkspaceMode {
    param($Catalog)
    $required = @($Catalog.repos | Where-Object { [bool]$_.requiredForBackendBuild -eq $true -and [string]$_.relativePath -ne "." })
    $present = @($required | Where-Object { Test-Path -LiteralPath (Get-RepoAbsolutePath $_) })
    if ($present.Count -eq 0) { return "CATALOG_ONLY" }
    if ($present.Count -eq $required.Count) { return "FULL" }
    return "PARTIAL"
}

function Test-PortAvailable {
    param([int]$CandidatePort)
    $listener = $null
    try {
        $listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback, $CandidatePort)
        $listener.Start()
        return $true
    }
    catch {
        return $false
    }
    finally {
        if ($null -ne $listener) { $listener.Stop() }
    }
}

function Resolve-RunUrl {
    param([int]$PreferredPort, [string]$PreferredUrls, [bool]$ExplicitPort, [bool]$ExplicitUrls, [System.Collections.Generic.List[object]]$Warnings)
    if (-not [string]::IsNullOrWhiteSpace($PreferredUrls)) {
        $uri = [uri]$PreferredUrls
        if ($uri.Port -le 0) { throw "URL must include a valid port: $PreferredUrls" }
        if (-not (Test-PortAvailable $uri.Port)) {
            throw "Requested URL port is already occupied: $($uri.Port)"
        }
        return [pscustomobject]@{ urls = $PreferredUrls; port = $uri.Port; explicit = $true }
    }

    if ($PreferredPort -le 0 -or $PreferredPort -gt 65535) {
        throw "Port is invalid: $PreferredPort"
    }

    if (Test-PortAvailable $PreferredPort) {
        return [pscustomobject]@{ urls = "http://localhost:$PreferredPort"; port = $PreferredPort; explicit = $ExplicitPort }
    }

    if ($ExplicitPort) {
        throw "Requested port is already occupied: $PreferredPort"
    }

    foreach ($candidate in 5023, 5024, 5025) {
        if (Test-PortAvailable $candidate) {
            $Warnings.Add((New-Finding "warning" "alternate_port" "Default port $PreferredPort was occupied; using $candidate." "")) | Out-Null
            return [pscustomobject]@{ urls = "http://localhost:$candidate"; port = $candidate; explicit = $false }
        }
    }
    throw "Default port $PreferredPort and fallback ports 5023-5025 are occupied."
}

function Get-ValidationBaseUrl {
    param([string]$RunUrls)
    $uri = [uri]$RunUrls
    $hostName = if ($uri.Host -eq "0.0.0.0" -or $uri.Host -eq "*" -or $uri.Host -eq "+") { "localhost" } else { $uri.Host }
    return "{0}://{1}:{2}" -f $uri.Scheme, $hostName, $uri.Port
}

function Test-ProjectReferencesPresent {
    param($Catalog, $ApiRepo, [string]$ApiProject, [System.Collections.Generic.List[object]]$Errors)
    try {
        [xml]$xml = Get-Content -LiteralPath $ApiProject -Raw
    }
    catch {
        $Errors.Add((New-Finding "error" "invalid_api_project" "API project file is not valid XML." $ApiProject)) | Out-Null
        return
    }
    $apiRepoPath = Get-RepoAbsolutePath $ApiRepo
    foreach ($node in @($xml.Project.ItemGroup.ProjectReference)) {
        $include = [string]$node.Include
        if ([string]::IsNullOrWhiteSpace($include)) { continue }
        $targetPath = [System.IO.Path]::GetFullPath((Join-Path $apiRepoPath $include))
        $targetRepo = Get-RepoNameForProject -Catalog $Catalog -ProjectPath $targetPath
        if ([string]::IsNullOrWhiteSpace($targetRepo)) {
            $Errors.Add((New-Finding "error" "unknown_project_reference" "DocuArchi.Api references a project outside repo-catalog.json." $ApiProject)) | Out-Null
            continue
        }
        $targetRepoEntry = @($Catalog.repos | Where-Object { [string]$_.name -eq $targetRepo } | Select-Object -First 1)[0]
        if ($null -eq $targetRepoEntry -or -not (Test-Path -LiteralPath (Get-RepoAbsolutePath $targetRepoEntry))) {
            $Errors.Add((New-Finding "error" "missing_project_reference_repo" "DocuArchi.Api requires missing repo '$targetRepo'." $ApiProject)) | Out-Null
        }
        if (-not (Test-Path -LiteralPath $targetPath)) {
            $Errors.Add((New-Finding "error" "missing_project_reference" "DocuArchi.Api ProjectReference target is missing: $include" $targetPath)) | Out-Null
        }
    }
}

function Test-LaunchProfile {
    param([string]$ApiRepoPath, [string]$ProfileName, [bool]$UsingUrls, [System.Collections.Generic.List[object]]$Errors)
    if ($UsingUrls -or [string]::IsNullOrWhiteSpace($ProfileName)) { return }
    $launchPath = Join-Path $ApiRepoPath "Properties\launchSettings.json"
    if (-not (Test-Path -LiteralPath $launchPath)) {
        $Errors.Add((New-Finding "error" "launch_settings_missing" "launchSettings.json is missing for launch profile '$ProfileName'." $launchPath)) | Out-Null
        return
    }
    try {
        $launchContent = Get-Content -LiteralPath $launchPath -Raw
        $launch = Remove-JsonLineComments $launchContent | ConvertFrom-Json
        if ($launch.profiles.PSObject.Properties.Name -notcontains $ProfileName) {
            $Errors.Add((New-Finding "error" "launch_profile_missing" "Launch profile '$ProfileName' was not found." $launchPath)) | Out-Null
        }
    }
    catch {
        $Errors.Add((New-Finding "error" "launch_settings_invalid" "launchSettings.json is invalid JSON." $launchPath)) | Out-Null
    }
}

function Invoke-DoctorPreflight {
    param([System.Collections.Generic.List[object]]$Warnings)
    if ($SkipDoctor) { return [pscustomobject]@{ status = "SKIPPED"; exitCode = $null; message = "Skipped by parameter." } }
    $doctor = Join-Path $PSScriptRoot "workspace-doctor.ps1"
    if (-not (Test-Path -LiteralPath $doctor)) {
        $Warnings.Add((New-Finding "warning" "doctor_unavailable" "workspace-doctor.ps1 not found; using api-run preflight only." "")) | Out-Null
        return [pscustomobject]@{ status = "SKIPPED"; exitCode = $null; message = "Doctor unavailable." }
    }
    $previousErrorActionPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = "Continue"
        $doctorOutput = & powershell -NoProfile -ExecutionPolicy Bypass -File $doctor -RepoRoot $RepoRoot -WorkspaceRoot $WorkspaceRoot -Mode local -Output json -ValidateSwagger 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousErrorActionPreference
    }
    return [pscustomobject]@{ status = if ($exitCode -eq 0) { "OK" } else { "WARN" }; exitCode = $exitCode; message = ($doctorOutput -join "`n") }
}

function Wait-ForSwagger {
    param([string]$SwaggerUrl, [int]$Timeout, [System.Collections.Generic.List[object]]$Errors)
    $started = Get-Date
    do {
        try {
            $response = Invoke-WebRequest -Uri $SwaggerUrl -UseBasicParsing -TimeoutSec 5
            if ($response.StatusCode -eq 200) {
                $json = $response.Content | ConvertFrom-Json
                $properties = @($json.PSObject.Properties.Name)
                if ($properties -notcontains "openapi") { throw "Swagger JSON missing openapi." }
                if ($null -eq $json.info -or [string]::IsNullOrWhiteSpace([string]$json.info.version)) { throw "Swagger JSON missing info.version." }
                if ($null -eq $json.paths -or @($json.paths.PSObject.Properties).Count -eq 0) { throw "Swagger JSON paths is empty." }
                return [pscustomobject]@{ ok = $true; durationMs = [int]((Get-Date) - $started).TotalMilliseconds; message = "Swagger OK." }
            }
        }
        catch {
            Start-Sleep -Milliseconds 500
        }
    } while (((Get-Date) - $started).TotalSeconds -lt $Timeout)

    $Errors.Add((New-Finding "error" "swagger_unreachable" "Swagger endpoint not reachable or invalid. Expected: $SwaggerUrl" "")) | Out-Null
    return [pscustomobject]@{ ok = $false; durationMs = [int]((Get-Date) - $started).TotalMilliseconds; message = "Swagger failed." }
}

function Test-HealthFallback {
    param([string]$BaseUrl)
    try {
        $response = Invoke-WebRequest -Uri "$BaseUrl/health" -UseBasicParsing -TimeoutSec 3
        return [pscustomobject]@{ status = if ($response.StatusCode -eq 200) { "PASS" } else { "WARN" }; message = "Health endpoint returned $($response.StatusCode)." }
    }
    catch {
        return [pscustomobject]@{ status = "NOT_CONFIGURED"; message = "Health endpoint not configured." }
    }
}

function Stop-ApiProcess {
    param($Process)
    if ($null -eq $Process -or $Process.HasExited) { return }
    try {
        Stop-Process -Id $Process.Id -Force -ErrorAction SilentlyContinue
        $Process.WaitForExit(5000) | Out-Null
    }
    catch {
    }
}

$startedAt = Get-Date
$warnings = New-Object System.Collections.Generic.List[object]
$errors = New-Object System.Collections.Generic.List[object]
$apiProcess = $null
$catalog = $null
$apiRepo = $null
$apiProject = ""
$workspaceMode = "UNKNOWN"
$runUrls = ""
$selectedPort = $Port
$swaggerUrl = ""
$swaggerResult = [pscustomobject]@{ ok = $false; durationMs = 0; message = "Not executed." }
$healthResult = [pscustomobject]@{ status = "SKIPPED"; message = "Not executed." }
$doctorResult = [pscustomobject]@{ status = "SKIPPED"; exitCode = $null; message = "Not executed." }
$shouldKeepProcessAlive = (-not [bool]$ValidateOnly)
$stdoutPath = ""
$stderrPath = ""

try {
    if ($ValidateOnly -and $KeepRunning) {
        throw "-ValidateOnly and -KeepRunning are mutually exclusive."
    }
    if ($TimeoutSeconds -le 0) {
        throw "TimeoutSeconds must be greater than zero."
    }
    $dotnetCommand = Get-Command "dotnet" -ErrorAction SilentlyContinue
    if ($null -eq $dotnetCommand) {
        throw "dotnet command was not found in PATH."
    }

    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    $catalog = Read-JsonFile -Path $catalogPath -Name "repo-catalog.json"
    $apiRepo = Get-RepoByNameOrRole -Catalog $catalog
    if ([string]$apiRepo.name -ne "DocuArchi.Api" -and [string]$apiRepo.canonicalName -ne "DocuArchi.Api") {
        throw "Resolved API repo is not DocuArchi.Api."
    }
    if ([string]$apiRepo.projectFile -ne "DocuArchi.Api.csproj") {
        throw "Resolved API project must be DocuArchi.Api.csproj, got '$($apiRepo.projectFile)'."
    }

    $apiRepoPath = Get-RepoAbsolutePath $apiRepo
    $apiProject = Join-Path $apiRepoPath ([string]$apiRepo.projectFile)
    if ([System.IO.Path]::GetFileName($apiProject) -eq "DocuArchiCore.csproj") {
        throw "DocuArchiCore.csproj is not a valid API startup project."
    }

    $workspaceMode = Get-WorkspaceMode -Catalog $catalog

    if (-not (Test-Path -LiteralPath $apiRepoPath)) {
        if ($ValidateOnly -and $workspaceMode -eq "CATALOG_ONLY") {
            $warnings.Add((New-Finding "warning" "catalog_only" "Catalog resolved DocuArchi.Api, but repo is not materialized; Swagger was not validated." $apiRepoPath)) | Out-Null
        }
        else {
            throw "DocuArchi.Api repo is missing. Run workspace:bootstrap first."
        }
    }
    elseif (-not (Test-Path -LiteralPath $apiProject)) {
        throw "API project file not found: $(ConvertTo-DisplayPath $apiProject)"
    }

    if (Test-Path -LiteralPath $apiProject) {
        Test-ProjectReferencesPresent -Catalog $catalog -ApiRepo $apiRepo -ApiProject $apiProject -Errors $errors
        Test-LaunchProfile -ApiRepoPath $apiRepoPath -ProfileName $LaunchProfile -UsingUrls (-not [string]::IsNullOrWhiteSpace($Urls)) -Errors $errors
    }

    $deliveryHelper = Join-Path $PSScriptRoot "local-delivery.cjs"
    if (Test-Path -LiteralPath $deliveryHelper) {
        $deliveryArguments = @($deliveryHelper, "api-check-project", $RepoRoot, $apiProject)
        if (-not [string]::IsNullOrWhiteSpace($IssueKey)) { $deliveryArguments += $IssueKey }
        $deliveryRaw = (& node @deliveryArguments | Out-String)
        if ($LASTEXITCODE -ne 0) {
            $errors.Add((New-Finding "error" "local_delivery_pending" "Use api-run from the primary checkout and complete opsxj:orchestrate:local-delivery before startup; supply IssueKey when several changes require delivery." "")) | Out-Null
        }
    }
    else {
        $policyStates = @(Get-ChildItem -LiteralPath (Join-Path $RepoRoot "openspec/changes") -Filter orchestration-state.json -Recurse -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notmatch '[\\/]archive[\\/]' } | Where-Object { (Get-Content -LiteralPath $_.FullName -Raw) -match '"localDelivery"' })
        if ($policyStates.Count -gt 0) {
            $errors.Add((New-Finding "error" "local_delivery_helper_missing" "Local delivery is required but its verifier is unavailable." "")) | Out-Null
        }
    }

    $doctorResult = Invoke-DoctorPreflight -Warnings $warnings
    if ($doctorResult.status -eq "WARN") {
        $warnings.Add((New-Finding "warning" "doctor_warning" "workspace:doctor returned warnings or failed preflight; api-run continued with local validation." "")) | Out-Null
    }

    $explicitPort = $PSBoundParameters.ContainsKey("Port")
    $explicitUrls = $PSBoundParameters.ContainsKey("Urls")
    if ($errors.Count -eq 0 -and (Test-Path -LiteralPath $apiProject)) {
        $resolvedUrl = Resolve-RunUrl -PreferredPort $Port -PreferredUrls $Urls -ExplicitPort $explicitPort -ExplicitUrls $explicitUrls -Warnings $warnings
        $runUrls = [string]$resolvedUrl.urls
        $selectedPort = [int]$resolvedUrl.port
        $baseUrl = Get-ValidationBaseUrl -RunUrls $runUrls
        $swaggerUrl = "$baseUrl/swagger/v1/swagger.json"
    }

    if ($errors.Count -eq 0 -and (Test-Path -LiteralPath $apiProject)) {
        $dotnetArgs = @("run", "--project", $apiProject)
        if (-not [string]::IsNullOrWhiteSpace($Urls)) {
            $dotnetArgs += @("--urls", $runUrls)
        }
        else {
            $dotnetArgs += @("--launch-profile", $LaunchProfile)
            if ($runUrls -ne "http://localhost:5022") {
                $dotnetArgs += @("--urls", $runUrls)
            }
        }

        $stdoutPath = Join-Path $env:TEMP ("api-run-out-" + [guid]::NewGuid().ToString("N") + ".log")
        $stderrPath = Join-Path $env:TEMP ("api-run-err-" + [guid]::NewGuid().ToString("N") + ".log")
        $apiProcess = Start-Process -FilePath $dotnetCommand.Source -ArgumentList $dotnetArgs -WorkingDirectory $apiRepoPath -WindowStyle Hidden -PassThru -RedirectStandardOutput $stdoutPath -RedirectStandardError $stderrPath
        $swaggerResult = Wait-ForSwagger -SwaggerUrl $swaggerUrl -Timeout $TimeoutSeconds -Errors $errors
        if (-not $swaggerResult.ok) {
            $healthResult = Test-HealthFallback -BaseUrl $baseUrl
        }
    }

    $status = if ($errors.Count -gt 0) { "FAIL" } elseif ($warnings.Count -gt 0 -or $workspaceMode -eq "CATALOG_ONLY") { "WARN" } else { "PASS" }
}
catch {
    $errors.Add((New-Finding "error" "runtime_error" $_.Exception.Message "")) | Out-Null
    $status = "FAIL"
}
finally {
    if ($ValidateOnly -or -not $shouldKeepProcessAlive -or $errors.Count -gt 0) {
        Stop-ApiProcess -Process $apiProcess
    }
}

$catalogVersion = ""
if ($null -ne $catalog) {
    $catalogVersion = [string]$catalog.catalogVersion
}

$apiRepoName = ""
if ($null -ne $apiRepo) {
    $apiRepoName = [string]$apiRepo.name
}

$processId = $null
$processKeepRunning = $false
if ($null -ne $apiProcess -and -not $apiProcess.HasExited) {
    $processId = $apiProcess.Id
    $processKeepRunning = $true
}

$report = [pscustomobject]@{
    status = $status
    command = "api:run"
    workspaceMode = $workspaceMode
    catalogVersion = $catalogVersion
    apiRepo = $apiRepoName
    apiProject = (ConvertTo-DisplayPath $apiProject)
    launchProfile = $LaunchProfile
    port = $selectedPort
    urls = $runUrls
    swaggerUrl = $swaggerUrl
    swaggerValidated = [bool]$swaggerResult.ok
    swagger = $swaggerResult
    health = $healthResult
    doctor = $doctorResult
    processId = $processId
    keepRunning = $processKeepRunning
    validateOnly = [bool]$ValidateOnly
    noBrowser = [bool]$NoBrowser
    warnings = $warnings.ToArray()
    errors = $errors.ToArray()
    durationMs = [int]((Get-Date) - $startedAt).TotalMilliseconds
}

New-Item -ItemType Directory -Path $ReportDir -Force | Out-Null
$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $ReportPath -Encoding UTF8

if ($Output -eq "json") {
    $report | ConvertTo-Json -Depth 10
}
else {
    Write-Output "$($report.status) api:run"
    Write-Output ""
    Write-Output "API:"
    Write-Output $report.apiRepo
    Write-Output "Project:"
    Write-Output $report.apiProject
    Write-Output "WorkspaceMode:"
    Write-Output $report.workspaceMode
    Write-Output "Port:"
    Write-Output $report.port
    Write-Output "Swagger:"
    Write-Output $(if ($report.swaggerValidated) { "OK" } else { "NOT_OK" })
    Write-Output "Report:"
    Write-Output (ConvertTo-DisplayPath $ReportPath)
    $allFindings = @($report.errors) + @($report.warnings)
    foreach ($finding in $allFindings) {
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

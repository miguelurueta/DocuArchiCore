param(
    [Parameter(Mandatory = $true, Position = 0)]
    [ValidateSet("new", "orchestrate:new", "orchestrate:publish", "orchestrate:status", "orchestrate:local-delivery", "validation:evidence", "archive", "orchestrate:archive", "jira-done", "jira-blocked", "jira-review", "doctor", "jira-pending", "jira-batch", "prompt-review", "docs-review")]
    [string]$Command,

    [Parameter(Position = 1)]
    [string]$IssueOrChange,

    [switch]$SkipJira,
    [switch]$SelectRepos,
    [switch]$Yes,
    [switch]$SkipSpecs,
    [switch]$NoValidate,
    [switch]$Reopen,
    [switch]$NonInteractive,
    [switch]$ForceIncompleteTasks,
    [switch]$RequireValidationEvidence,
    [switch]$TemporaryPublicRepos,
    [switch]$Resume,
    [switch]$AutoMerge,
    [switch]$MeasurePublish,
    [switch]$MeasurePublishCi,
    [switch]$Finalize,
    [ValidateSet("development", "final")]
    [string]$Stage = "development",
    [string]$IssueKey,
    [ValidateSet("workspace_guard", "dotnet_build", "api_run")]
    [string]$Type,
    [ValidateSet("changed_only", "repo_build", "full_reconstruct", "swagger_validate")]
    [string]$Scope,
    [ValidateSet("PASS", "FAIL")]
    [string]$Status,
    [string]$Source = "manual",
    [ValidateSet("text", "json")]
    [string]$Output = "text",
    [string[]]$BatchArguments = @()
)

$ErrorActionPreference = "Stop"
$script:OpsxjPublishMeasurement = $null
$script:OpsxjLocalDeliveryAttempted = $false
if (($MeasurePublish -or $MeasurePublishCi) -and $Command -ne 'orchestrate:publish') {
    throw 'OPSXJ_MEASUREMENT_COMMAND_INVALID: -MeasurePublish and -MeasurePublishCi are supported only by orchestrate:publish.'
}

[Net.ServicePointManager]::SecurityProtocol = `
    [Net.ServicePointManager]::SecurityProtocol -bor `
    [Net.SecurityProtocolType]::Tls12

function Get-HttpStatusCodeFromException {
    param([object]$Exception)

    try {
        if ($Exception -and $Exception.Response -and $Exception.Response.StatusCode) {
            return [int]$Exception.Response.StatusCode
        }
    }
    catch {
        return $null
    }

    return $null
}

function Test-IsTransientNetworkFailure {
    param(
        [int]$StatusCode,
        [string]$Message
    )

    if ($StatusCode -eq 408 -or $StatusCode -eq 429) { return $true }
    if ($StatusCode -ge 500 -and $StatusCode -lt 600) { return $true }
    if ($StatusCode -eq 0) { return $true }

    $text = ([string]$Message).ToLowerInvariant()
    if ($text -match "no es posible conectar") { return $true }
    if ($text -match "timed out|timeout") { return $true }
    if ($text -match "name or service not known") { return $true }
    if ($text -match "temporary|temporarily|temporarily unavailable") { return $true }
    if ($text -match "unable to connect|connection reset|connection refused") { return $true }
    if ($text -match "remote server") { return $true }

    return $false
}

function Invoke-JiraRestMethod {
    param(
        [string]$Method,
        [string]$Uri,
        [hashtable]$Headers,
        [string]$Body,
        [int]$MaxAttempts = 4
    )

    $attempt = 1
    while ($attempt -le $MaxAttempts) {
        try {
            if ([string]::IsNullOrWhiteSpace($Body)) {
                return Invoke-RestMethod -Method $Method -Uri $Uri -Headers $Headers
            }

            return Invoke-RestMethod -Method $Method -Uri $Uri -Headers $Headers -Body $Body
        }
        catch {
            $statusCode = Get-HttpStatusCodeFromException -Exception $_.Exception
            if ($null -eq $statusCode) { $statusCode = 0 }
            $message = $_.Exception.Message
            $isTransient = Test-IsTransientNetworkFailure -StatusCode $statusCode -Message $message
            $isLastAttempt = $attempt -ge $MaxAttempts
            if (-not $isTransient -or $isLastAttempt) {
                throw
            }

            $delayMs = [int](500 * [math]::Pow(2, $attempt - 1))
            Start-Sleep -Milliseconds $delayMs
            $attempt++
        }
    }
}

function Get-JiraConfigValue {
    param(
        [string]$Key,
        [string]$ConfigPath
    )

    if (-not (Test-Path $ConfigPath)) {
        return $null
    }

    $line = Get-Content -Path $ConfigPath |
        Where-Object { $_ -match "^\s*$Key\s*=" } |
        Select-Object -First 1

    if (-not $line) { return $null }
    return (($line -split "=", 2)[1]).Trim()
}

function Get-ConfigValue {
    param(
        [string]$Key,
        [string]$ConfigPath,
        [string]$DefaultValue = ""
    )

    $fileValue = Get-JiraConfigValue -Key $Key -ConfigPath $ConfigPath
    if (-not [string]::IsNullOrWhiteSpace($fileValue)) {
        return $fileValue.Trim()
    }

    $envValue = [Environment]::GetEnvironmentVariable($Key)
    if (-not [string]::IsNullOrWhiteSpace($envValue)) {
        return $envValue.Trim()
    }

    return $DefaultValue
}

function Get-FirstConfigValue {
    param(
        [string[]]$Keys,
        [string]$ConfigPath,
        [string]$DefaultValue = ""
    )

    foreach ($k in $Keys) {
        $value = Get-ConfigValue -Key $k -ConfigPath $ConfigPath
        if (-not [string]::IsNullOrWhiteSpace($value)) {
            return $value.Trim()
        }
    }

    return $DefaultValue
}

function Get-ToolConfig {
    $configPath = Join-Path $PSScriptRoot ".jira-open.env"
    return @{
        jiraBaseUrl = Get-ConfigValue -Key "JIRA_BASE_URL" -ConfigPath $configPath
        jiraEmail = Get-ConfigValue -Key "JIRA_EMAIL" -ConfigPath $configPath
        jiraApiToken = Get-ConfigValue -Key "JIRA_API_TOKEN" -ConfigPath $configPath
        jiraProjectKey = Get-ConfigValue -Key "JIRA_PROJECT_KEY" -ConfigPath $configPath
        gitRemoteName = Get-ConfigValue -Key "GIT_REMOTE_NAME" -ConfigPath $configPath -DefaultValue "origin"
        gitBaseBranch = Get-ConfigValue -Key "GIT_BASE_BRANCH" -ConfigPath $configPath
        githubToken = Get-FirstConfigValue -Keys @("GITHUB_TOKEN") -ConfigPath $configPath
        githubRepo = Get-FirstConfigValue -Keys @("GITHUBREPO", "GITHUB_REPO") -ConfigPath $configPath
    }
}

function Get-ExecutionMode {
    param([switch]$NonInteractive)

    if ($NonInteractive) {
        return "noninteractive"
    }

    return "legacy"
}

function Write-CodexAgentHint {
    param(
        [string]$CommandName,
        [string]$IssueOrChange
    )

    $scope = if ([string]::IsNullOrWhiteSpace($IssueOrChange)) { "<sin-ticket>" } else { $IssueOrChange }
    $docPath = "Docs/Codex-Agent-Strategy.md"

    $miniHint = "Usa subagente mini para exploracion, resumen Jira/OpenSpec, clasificacion de impacto, analisis focal de repos, logs, pruebas focales y documentacion tecnica."
    $mainHint = "Usa agente principal para Jira/Git/GitHub, PRs, archive, decisiones multi-repo, validacion final y cierre del flujo."

    Write-Output ("Codex agent hint [{0}] {1}" -f $CommandName, $scope)

    switch ($CommandName) {
        "new" {
            Write-Output "  - Recomendado: mini para leer/resumir ticket y preparar proposal/design/spec/tasks."
            Write-Output "  - Principal: ejecutar opsxj:new, validar resultado y decidir cierre del flujo."
        }
        "orchestrate:new" {
            Write-Output "  - Recomendado: mini para clasificacion de impacto y lectura focal por repo."
            Write-Output "  - Principal: ejecutar orchestrate:new, control Jira/Git/PR coordinador y decisiones multi-repo."
        }
        "orchestrate:publish" {
            Write-Output "  - Recomendado: mini para revisar diffs, pruebas focales y documentacion satelite."
            Write-Output "  - Principal: ejecutar publish, abrir PRs, validar repos impactados y consistencia multi-repo."
            Write-Output "  - Si GitHub Actions esta bloqueado por minutos en repos privados, usar -TemporaryPublicRepos para abrir y restaurar la ventana publica controlada."
        }
        "archive" {
            Write-Output "  - Recomendado: mini para revisar tasks/specs pendientes y preparar cierre documental."
            Write-Output "  - Principal: ejecutar archive, validar merges y transicionar Jira."
        }
        "orchestrate:archive" {
            Write-Output "  - Recomendado: mini para revisar estado de repos y evidencia documental."
            Write-Output "  - Principal: ejecutar orchestrate:archive, validar merges multi-repo, cleanup y cierre final."
        }
        "jira-done" {
            Write-Output "  - Recomendado: principal. Este comando es operacion de gobierno sobre Jira."
        }
        "jira-blocked" {
            Write-Output "  - Recomendado: principal. Este comando mueve Jira a Bloqueado/Pendiente si la transicion esta disponible."
        }
        "jira-review" {
            Write-Output "  - Recomendado: principal. Este comando mueve Jira a En revisión si la transicion esta disponible."
        }
        "prompt-review" {
            Write-Output "  - Recomendado: principal. Este comando valida texto local del prompt antes de llevarlo a Jira."
            Write-Output "  - No consulta Jira, no consulta GitHub y no modifica el prompt evaluado."
        }
        "docs-review" {
            Write-Output "  - Recomendado: mini para revisar estructura y contenido de documentacion tecnica enterprise."
            Write-Output "  - No consulta Jira, no consulta GitHub y no modifica la documentacion evaluada."
        }
        "doctor" {
            Write-Output "  - Recomendado: mini para revisar reportes, logs y contexto operativo."
            Write-Output "  - Principal: ejecutar doctor y decidir acciones correctivas del flujo."
        }
        default {
            Write-Output "  - $miniHint"
            Write-Output "  - $mainHint"
        }
    }

    Write-Output ("  - Politica operativa: {0}" -f $docPath)
    Write-Output "  - Nota: el script no controla el modelo de Codex; solo orienta su uso."
}

function Get-IssueKeyFromChangeName {
    param([string]$ChangeName)
    if (-not $ChangeName) { return $null }

    if ($ChangeName -match "^([A-Za-z]+-\d+)$") {
        return $Matches[1].ToUpperInvariant()
    }
    if ($ChangeName -match "^([A-Za-z]+-\d+)-") {
        return $Matches[1].ToUpperInvariant()
    }

    return $null
}

function Get-RepoRoot {
    return (Resolve-Path (Join-Path $PSScriptRoot "..\\..")).Path
}

function Get-OrchestratorWorkspaceRoot {
    param([string]$RepoRoot)

    $repoDir = Get-Item -LiteralPath $RepoRoot
    if ($null -eq $repoDir.Parent) {
        throw "Workspace root could not be resolved for '$RepoRoot'."
    }

    return $repoDir.Parent.FullName
}

function Read-WorkspaceGuardJsonFile {
    param([string]$Path)

    if (-not (Test-Path -LiteralPath $Path)) { return $null }
    try {
        return (Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json)
    }
    catch {
        return $null
    }
}

function Get-WorkspaceGuardWorkspaceMode {
    param([string]$RepoRoot)

    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    $catalog = Read-WorkspaceGuardJsonFile -Path $catalogPath
    if ($null -eq $catalog -or $null -eq $catalog.repos) {
        return "CATALOG_ONLY"
    }

    $required = @($catalog.repos | Where-Object { [bool]$_.requiredForBackendBuild })
    if ($required.Count -eq 0) {
        return "CATALOG_ONLY"
    }

    $present = 0
    foreach ($repo in $required) {
        $relativePath = [string]$repo.relativePath
        if ([string]::IsNullOrWhiteSpace($relativePath)) { continue }
        $repoPath = [System.IO.Path]::GetFullPath((Join-Path $RepoRoot $relativePath))
        if (Test-Path -LiteralPath $repoPath) {
            $present++
        }
    }

    if ($present -eq $required.Count) { return "FULL" }
    if ($present -gt 0) { return "PARTIAL" }
    return "CATALOG_ONLY"
}

function Test-PackageJsonHasWorkspaceGuardScript {
    param([string]$RepoRoot)

    $packagePath = Join-Path $RepoRoot "Tools\jira-open\package.json"
    $packageJson = Read-WorkspaceGuardJsonFile -Path $packagePath
    if ($null -eq $packageJson -or $null -eq $packageJson.scripts) { return $false }
    return ($packageJson.scripts.PSObject.Properties.Name -contains "opsxj:workspace:guard")
}

function Get-WorkspaceGuardPreconditionFailures {
    param([string]$RepoRoot)

    $failures = New-Object System.Collections.Generic.List[string]
    foreach ($relativePath in @(
        "openspec\context\repo-catalog.json",
        "openspec\context\workspace-guard-baseline.json",
        "Tools\jira-open\workspace-guard.ps1",
        "Tools\jira-open\package.json"
    )) {
        if (-not (Test-Path -LiteralPath (Join-Path $RepoRoot $relativePath))) {
            $failures.Add($relativePath) | Out-Null
        }
    }
    if (-not (Test-PackageJsonHasWorkspaceGuardScript -RepoRoot $RepoRoot)) {
        $failures.Add("Tools\jira-open\package.json script opsxj:workspace:guard") | Out-Null
    }
    return $failures.ToArray()
}

function Invoke-WorkspaceGuardGate {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$FlowName,
        [ValidateSet("advisory", "strict")]
        [string]$GuardMode,
        [switch]$ChangedOnly,
        [switch]$Required,
        [string]$Mode = "legacy"
    )

    $runId = [guid]::NewGuid().ToString("N")
    $workspaceMode = Get-WorkspaceGuardWorkspaceMode -RepoRoot $RepoRoot
    $catalog = Read-WorkspaceGuardJsonFile -Path (Join-Path $RepoRoot "openspec\context\repo-catalog.json")
    $baseline = Read-WorkspaceGuardJsonFile -Path (Join-Path $RepoRoot "openspec\context\workspace-guard-baseline.json")
    $preconditions = @(Get-WorkspaceGuardPreconditionFailures -RepoRoot $RepoRoot)

    $context = @{
        guardRunId = $runId
        guardMode = $GuardMode
        changedOnly = [bool]$ChangedOnly
        workspaceMode = $workspaceMode
        repoCatalogVersion = if ($catalog -and $catalog.catalogVersion) { [string]$catalog.catalogVersion } else { "" }
        baselineVersion = if ($baseline -and $baseline.schemaVersion) { [string]$baseline.schemaVersion } else { "" }
        guardDurationMs = 0
        baselineMatches = 0
        newViolations = 0
        warnings = 0
        errors = 0
        exitCode = $null
        flowName = $FlowName
    }

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "workspace_guard_start" -Status "ok" -Message "workspace guard gate started." -Data $context -Mode $Mode

    if (-not [string]::IsNullOrWhiteSpace($env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE)) {
        $testExitCode = [int]$env:OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE
        $testStatus = if ($testExitCode -eq 0) { "PASS" } else { "FAIL" }
        $context.exitCode = $testExitCode
        $context.status = $testStatus
        $context.guardDurationMs = 0
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "workspace_guard_result" -Status $(if ($testExitCode -eq 0) { "ok" } else { "error" }) -Message "workspace guard gate completed by test hook." -Data $context -Mode $Mode
        if ($testExitCode -ne 0 -and $Required) {
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "workspace_guard_blocked" -Status "error" -Message "workspace guard blocked flow by test hook." -Data $context -Mode $Mode
            throw "workspace guard failed for $FlowName.`nFAIL workspace:guard`nRule:`ntest-workspace-guard`nSeverity:`nerror`nFile:`nTools/jira-open/opsxj.ps1`nProblem:`nTest hook requested guard failure.`nExpected:`nClear OPSXJ_TEST_WORKSPACE_GUARD_EXIT_CODE or fix guard violation."
        }
        return [pscustomobject]@{
            status = $testStatus
            exitCode = $testExitCode
            workspaceMode = $workspaceMode
            output = "$testStatus workspace:guard"
            context = $context
        }
    }

    if ($preconditions.Count -gt 0) {
        $message = "workspace guard preconditions missing: $($preconditions -join ', ')"
        $context.preconditions = @($preconditions)
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "workspace_guard_result" -Status "warning" -Message $message -Data $context -Mode $Mode
        if ($Required) {
            throw $message
        }
        Write-Output "WARNING workspace:guard advisory skipped. $message"
        return [pscustomobject]@{
            status = "SKIPPED"
            exitCode = 0
            workspaceMode = $workspaceMode
            output = $message
        }
    }

    $guardScript = Join-Path $RepoRoot "Tools\jira-open\workspace-guard.ps1"
    $args = @(
        "-NoProfile",
        "-ExecutionPolicy", "Bypass",
        "-File", $guardScript,
        "-RepoRoot", $RepoRoot,
        "-Mode", $GuardMode,
        "-Output", "json"
    )
    if ($ChangedOnly) {
        $args += "-ChangedOnly"
    }

    $started = Get-Date
    $previousEap = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    $outputLines = & powershell @args 2>&1
    $exitCode = $LASTEXITCODE
    $ErrorActionPreference = $previousEap
    $durationMs = [int]((Get-Date) - $started).TotalMilliseconds
    $outputText = ($outputLines | ForEach-Object { "$_" }) -join "`n"

    $parsed = $null
    try {
        if (-not [string]::IsNullOrWhiteSpace($outputText)) {
            $parsed = $outputText | ConvertFrom-Json
        }
    }
    catch {
        $parsed = $null
    }

    $status = if ($null -ne $parsed -and $parsed.status) { [string]$parsed.status } elseif ($exitCode -eq 0) { "PASS" } else { "FAIL" }
    $warnings = 0
    $baselineHits = 0
    $errors = 0
    if ($null -ne $parsed -and $parsed.summary) {
        if ($null -ne $parsed.summary.warnings) { $warnings = [int]$parsed.summary.warnings }
        if ($null -ne $parsed.summary.baselineHits) { $baselineHits = [int]$parsed.summary.baselineHits }
    }
    if ($null -ne $parsed -and $parsed.violations) {
        $errors = @($parsed.violations | Where-Object { [string]$_.severity -eq "error" -and -not [bool]$_.baseline }).Count
    }

    $context.guardDurationMs = $durationMs
    $context.baselineMatches = $baselineHits
    $context.newViolations = $errors
    $context.warnings = $warnings
    $context.errors = $errors
    $context.exitCode = $exitCode
    $context.status = $status

    $logStatus = if ($exitCode -eq 0) { if ($status -eq "WARN") { "warning" } else { "ok" } } else { "error" }
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "workspace_guard_result" -Status $logStatus -Message "workspace guard gate completed." -Data $context -Mode $Mode

    if ($exitCode -ne 0 -and $Required) {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "workspace_guard_blocked" -Status "error" -Message "workspace guard blocked flow." -Data $context -Mode $Mode
        throw "workspace guard failed for $FlowName.`n$outputText"
    }

    if ($exitCode -ne 0) {
        Write-Output "WARNING workspace:guard advisory failed but did not block $FlowName."
        if (-not [string]::IsNullOrWhiteSpace($outputText)) {
            Write-Output $outputText
        }
    }

    return [pscustomobject]@{
        status = $status
        exitCode = $exitCode
        workspaceMode = $workspaceMode
        output = $outputText
        context = $context
    }
}

function Get-ImpactRepoCatalog {
    return @(
        "DocuArchi.Api",
        "DocuArchiCore",
        "DocuArchiCore.Abstractions",
        "DocuArchiCore.Web",
        "MiApp.DTOs",
        "MiApp.Services",
        "MiApp.Repository",
        "MiApp.Models"
    )
}

function Prompt-SelectImpactRepos {
    param(
        [string]$IssueKey,
        [string[]]$RepoCatalog
    )

    Write-Output "Select impacted repositories for $IssueKey."
    Write-Output "Use comma-separated numbers (example: 1,3,6). Type 'all' for all repositories."
    for ($i = 0; $i -lt $RepoCatalog.Count; $i++) {
        Write-Output ("[{0}] {1}" -f ($i + 1), $RepoCatalog[$i])
    }

    $inputValue = Read-Host "Impacted repos"
    if ([string]::IsNullOrWhiteSpace($inputValue)) {
        return @()
    }

    $trimmed = $inputValue.Trim()
    if ($trimmed.ToLowerInvariant() -eq "all") {
        return $RepoCatalog
    }

    $selected = New-Object System.Collections.Generic.List[string]
    $tokens = $trimmed -split ","
    foreach ($token in $tokens) {
        $candidate = $token.Trim()
        if (-not $candidate) { continue }
        if ($candidate -notmatch "^\d+$") {
            throw "Invalid selection '$candidate'. Use only numbers separated by commas, or 'all'."
        }
        $index = [int]$candidate
        if ($index -lt 1 -or $index -gt $RepoCatalog.Count) {
            throw "Selection '$candidate' is out of range (1-$($RepoCatalog.Count))."
        }
        $repoName = $RepoCatalog[$index - 1]
        if (-not $selected.Contains($repoName)) {
            $selected.Add($repoName)
        }
    }

    return @($selected)
}

function Apply-ImpactSelectionToSync {
    param(
        [string]$SyncText,
        [string[]]$SelectedRepos
    )

    if ($null -eq $SelectedRepos) {
        return $SyncText
    }

    $selectedSet = @{}
    foreach ($repo in $SelectedRepos) {
        if (-not [string]::IsNullOrWhiteSpace($repo)) {
            $selectedSet[$repo.ToLowerInvariant()] = $true
        }
    }

    $configPath = Join-Path $PSScriptRoot ".jira-open.env"
    $repoCatalog = Get-ImpactRepoCatalog
    $readOnlyRepos = Resolve-ConfiguredRepoList -ConfigKey "OPSXJ_READONLY_REPOS" -ConfigPath $configPath -RepoCatalog $repoCatalog
    $readOnlySet = @{}
    foreach ($repo in $readOnlyRepos) {
        $readOnlySet[$repo.ToLowerInvariant()] = $true
    }
    $traceabilityRepos = Resolve-ConfiguredRepoList -ConfigKey "OPSXJ_TRACEABILITY_REPOS" -ConfigPath $configPath -RepoCatalog $repoCatalog
    $traceabilitySet = @{}
    foreach ($repo in $traceabilityRepos) {
        $traceabilitySet[$repo.ToLowerInvariant()] = $true
    }
    $implementationRepos = Resolve-ConfiguredRepoList -ConfigKey "OPSXJ_IMPLEMENTATION_REPOS" -ConfigPath $configPath -RepoCatalog $repoCatalog
    $implementationSet = @{}
    foreach ($repo in $implementationRepos) {
        $implementationSet[$repo.ToLowerInvariant()] = $true
    }

    $repoCatalogSet = @{}
    foreach ($repoName in $repoCatalog) {
        $repoCatalogSet[$repoName.ToLowerInvariant()] = $true
    }

    $lines = $SyncText -split "`r?`n"
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        $syncRow = ConvertFrom-SyncRow -Line $line
        if ($null -eq $syncRow) {
            continue
        }

        $repo = [string]$syncRow.repo
        if (-not $repoCatalogSet.ContainsKey($repo.ToLowerInvariant())) {
            continue
        }

        $isReadOnly = $readOnlySet.ContainsKey($repo.ToLowerInvariant())
        $isImpacted = $selectedSet.ContainsKey($repo.ToLowerInvariant()) -and (-not $isReadOnly)
        $impactType = "no_code_change"
        if ($isImpacted) {
            if ($repo -eq "DocuArchiCore") {
                $impactType = "implementation_required"
            }
            elseif ($implementationSet.ContainsKey($repo.ToLowerInvariant())) {
                $impactType = "implementation_required"
            }
            elseif ($traceabilitySet.ContainsKey($repo.ToLowerInvariant())) {
                $impactType = "traceability_only"
            }
            else {
                $impactType = "traceability_only"
            }
        }

        $impact = if ($isImpacted) { "yes" } else { "no" }
        $motivo = if ($isReadOnly) { "solo consulta (sin cambios)" } elseif ($impactType -eq "traceability_only") { "trazabilidad centralizada sin diff funcional" } elseif ($impactType -eq "implementation_required") { "<definir alcance>" } else { "fuera de alcance" }
        $opsNew = if ($impactType -eq "implementation_required") { "pending" } elseif ($isImpacted) { "n/a" } else { "n/a" }
        $pr = if ($impactType -eq "implementation_required") { "pending" } elseif ($isImpacted) { "n/a" } else { "n/a" }
        $opsArchive = if ($isImpacted) { "pending" } else { "n/a" }
        $status = if ($impactType -eq "implementation_required") { "todo" } elseif ($impactType -eq "traceability_only") { "tracked" } else { "n_a" }
        $lines[$i] = (Format-SyncRow -Repo $repo -Impact $impact -ImpactType $impactType -Reason $motivo -OpsNew $opsNew -Pr $pr -OpsArchive $opsArchive -Status $status)
    }

    return ($lines -join "`n")
}

function Normalize-SyncCellValue {
    param([string]$Value)

    $text = [string]$Value
    if ([string]::IsNullOrWhiteSpace($text)) {
        return ""
    }

    $normalized = $text.Trim().Replace([string][char]96, "")
    if ($normalized -match '^\$\((?<value>.*)\)$') {
        $normalized = [string]$Matches["value"]
    }

    return $normalized.Trim()
}

function Format-SyncRow {
    param(
        [string]$Repo,
        [string]$Impact,
        [string]$ImpactType,
        [string]$Reason,
        [string]$OpsNew,
        [string]$Pr,
        [string]$OpsArchive,
        [string]$Status
    )

    return ("| `{0}` | `{1}` | `{2}` | `{3}` | `{4}` | `{5}` | `{6}` | `{7}` |" -f $Repo, $Impact, $ImpactType, $Reason, $OpsNew, $Pr, $OpsArchive, $Status)
}

function ConvertFrom-SyncRow {
    param([string]$Line)

    if ([string]::IsNullOrWhiteSpace($Line)) {
        return $null
    }

    if ($Line -match '^\|\s*(?<repo>[^|]+)\|\s*(?<impact>[^|]+)\|\s*(?<impactType>[^|]+)\|\s*(?<reason>[^|]+)\|\s*(?<opsNew>[^|]+)\|\s*(?<pr>[^|]+)\|\s*(?<opsArchive>[^|]+)\|\s*(?<status>[^|]+)\|') {
        $repo = Normalize-SyncCellValue -Value ([string]$Matches["repo"])
        return [pscustomobject]@{
            repo = $repo
            impact = Normalize-SyncCellValue -Value ([string]$Matches["impact"])
            impactType = Normalize-SyncCellValue -Value ([string]$Matches["impactType"])
            reason = Normalize-SyncCellValue -Value ([string]$Matches["reason"])
            opsNew = Normalize-SyncCellValue -Value ([string]$Matches["opsNew"])
            pr = Normalize-SyncCellValue -Value ([string]$Matches["pr"])
            opsArchive = Normalize-SyncCellValue -Value ([string]$Matches["opsArchive"])
            status = Normalize-SyncCellValue -Value ([string]$Matches["status"])
        }
    }

    if ($Line -match '^\|\s*(?<repo>[^|]+)\|\s*(?<impact>[^|]+)\|\s*(?<reason>[^|]+)\|\s*(?<opsNew>[^|]+)\|\s*(?<pr>[^|]+)\|\s*(?<opsArchive>[^|]+)\|\s*(?<status>[^|]+)\|') {
        $repo = Normalize-SyncCellValue -Value ([string]$Matches["repo"])
        $impact = Normalize-SyncCellValue -Value ([string]$Matches["impact"])
        $impactType = if ($impact.ToLowerInvariant() -eq "yes") { "implementation_required" } else { "no_code_change" }
        return [pscustomobject]@{
            repo = $repo
            impact = $impact
            impactType = $impactType
            reason = Normalize-SyncCellValue -Value ([string]$Matches["reason"])
            opsNew = Normalize-SyncCellValue -Value ([string]$Matches["opsNew"])
            pr = Normalize-SyncCellValue -Value ([string]$Matches["pr"])
            opsArchive = Normalize-SyncCellValue -Value ([string]$Matches["opsArchive"])
            status = Normalize-SyncCellValue -Value ([string]$Matches["status"])
        }
    }

    return $null
}

function Get-PrCompositionStrategyTemplate {
    return @(
        "## PR Composition Strategy",
        "",
        "Strategy: pending",
        "",
        "Topology template: none",
        "",
        "Allowed topology templates:",
        "- none",
        "- dto-service-api-core",
        "",
        "Allowed values:",
        "- docs_only",
        "- single_repo",
        "- multi_repo_independent",
        "- multi_repo_compatible_sequence",
        "- multi_repo_breaking_sequence",
        "",
        "Final integration PR: pending",
        "",
        "Full reconstruct policy: pending",
        "",
        "PR Plan:",
        "",
        "| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |",
        "|---|---|---|---|---|---|",
        "| 1 | pending | pending | pending | pending | pending |"
    ) -join "`n"
}

function Normalize-PrCompositionValue {
    param([string]$Value)

    $text = [string]$Value
    if ([string]::IsNullOrWhiteSpace($text)) {
        return ""
    }

    return $text.Trim().Replace([string][char]96, "").Trim()
}

function Get-PrCompositionStrategyFromText {
    param(
        [string]$Raw,
        [string]$SourcePath = ""
    )

    if ([string]::IsNullOrWhiteSpace($Raw) -or $Raw -notmatch '(?im)^\s*##\s+PR Composition Strategy\s*$') {
        return [pscustomobject]@{
            exists = $false
            sourcePath = ""
            strategy = ""
            finalIntegrationPr = ""
            fullReconstructPolicy = ""
            plan = @()
        }
    }

    $strategy = ""
    $finalIntegrationPr = ""
    $fullReconstructPolicy = ""
    if ($raw -match '(?im)^\s*Strategy\s*:\s*(?<value>.+?)\s*$') {
        $strategy = Normalize-PrCompositionValue -Value $Matches["value"]
    }
    if ($raw -match '(?im)^\s*Final integration PR\s*:\s*(?<value>.+?)\s*$') {
        $finalIntegrationPr = Normalize-PrCompositionValue -Value $Matches["value"]
    }
    if ($raw -match '(?im)^\s*Full reconstruct policy\s*:\s*(?<value>.+?)\s*$') {
        $fullReconstructPolicy = Normalize-PrCompositionValue -Value $Matches["value"]
    }

    $plan = New-Object System.Collections.Generic.List[object]
    $lines = @($raw -split "`r?`n")
    $inPlan = $false
    foreach ($line in $lines) {
        $text = [string]$line
        if (-not $inPlan) {
            if ($text -match '(?i)^\s*PR Plan\s*:') {
                $inPlan = $true
            }
            continue
        }

        if ($text -match '^\s*##\s+') { break }
        if ([string]::IsNullOrWhiteSpace($text)) { continue }
        if ($text -notmatch '^\s*\|') { continue }

        $cells = @($text.Trim().Trim("|").Split("|") | ForEach-Object { Normalize-PrCompositionValue -Value $_ })
        if ($cells.Count -lt 6) { continue }
        if ($cells[0] -match '(?i)^order$') { continue }
        if ($cells[0] -match '^-+$') { continue }

        [void]$plan.Add([pscustomobject]@{
            order = [string]$cells[0]
            repo = [string]$cells[1]
            prType = [string]$cells[2]
            validationMode = [string]$cells[3]
            dependsOn = [string]$cells[4]
            mergeGate = [string]$cells[5]
        })
    }

    return [pscustomobject]@{
        exists = $true
        sourcePath = $sourcePath
        strategy = $strategy
        finalIntegrationPr = $finalIntegrationPr
        fullReconstructPolicy = $fullReconstructPolicy
        plan = @($plan.ToArray())
    }
}

function Get-ChangePrCompositionStrategy {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $changeRoot = Join-Path $RepoRoot ("openspec\changes\{0}" -f $ChangeName)
    $candidatePaths = @(
        (Join-Path $changeRoot "design.md"),
        (Join-Path $changeRoot "sync.md")
    )

    foreach ($path in $candidatePaths) {
        if (-not (Test-Path -LiteralPath $path)) { continue }
        $candidate = Get-Content -LiteralPath $path -Raw
        $composition = Get-PrCompositionStrategyFromText -Raw $candidate -SourcePath $path
        if ($composition.exists) {
            return $composition
        }
    }

    return (Get-PrCompositionStrategyFromText -Raw "")
}

function Split-PrCompositionDependencies {
    param([string]$Value)

    if ([string]::IsNullOrWhiteSpace($Value)) { return @() }
    $normalized = Normalize-PrCompositionValue -Value $Value
    if ($normalized.ToLowerInvariant() -in @("none", "n/a", "na", "-", "pending")) { return @() }

    return @($normalized -split ",|;" | ForEach-Object {
            $item = Normalize-PrCompositionValue -Value ([string]$_)
            if (-not [string]::IsNullOrWhiteSpace($item) -and $item.ToLowerInvariant() -notin @("none", "n/a", "na", "-")) {
                $item
            }
        })
}

function Get-PrCompositionDependencyStatus {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [object]$Composition,
        [array]$Entries,
        [switch]$CheckRemote
    )

    $entryLookup = @{}
    foreach ($entry in @($Entries)) {
        if (-not [string]::IsNullOrWhiteSpace([string]$entry.repo)) {
            $entryLookup[([string]$entry.repo).Trim().ToLowerInvariant()] = $entry
        }
    }

    $planRows = @($Composition.plan | Where-Object {
            $repo = ([string]$_.repo).Trim().ToLowerInvariant()
            $repo -notin @("", "pending")
        })
    $orderedRows = @($planRows | Sort-Object {
            $order = 0
            if ([int]::TryParse([string]$_.order, [ref]$order)) { return $order }
            return [int]::MaxValue
    })
    $pending = New-Object System.Collections.Generic.List[string]
    $pendingByRepo = @{}
    $errors = New-Object System.Collections.Generic.List[string]

    function Add-DependencyPending {
        param(
            [string]$RepoKey,
            [string]$Message
        )

        [void]$pending.Add($Message)
        if (-not $pendingByRepo.ContainsKey($RepoKey)) {
            $pendingByRepo[$RepoKey] = New-Object System.Collections.Generic.List[string]
        }
        [void]$pendingByRepo[$RepoKey].Add($Message)
    }

    foreach ($row in $orderedRows) {
        $repoName = ([string]$row.repo).Trim()
        $repoKey = $repoName.ToLowerInvariant()
        $dependencies = @(Split-PrCompositionDependencies -Value ([string]$row.dependsOn))
        if ($dependencies.Count -eq 0) { continue }

        if (-not $entryLookup.ContainsKey($repoKey)) {
            [void]$errors.Add("PR Plan repo '$repoName' is not present in sync.md.")
            continue
        }

        foreach ($dependency in $dependencies) {
            $dependencyKey = $dependency.Trim().ToLowerInvariant()
            if (-not $entryLookup.ContainsKey($dependencyKey)) {
                # Merge-gate prose such as "satellite PRs merged" is not a repository dependency.
                # Repository names are validated strictly when they are expressed as a token.
                if ($dependency -match "\s") { continue }
                [void]$errors.Add("Dependency '$dependency' for '$repoName' is not present in sync.md.")
                continue
            }

            $dependencyEntry = $entryLookup[$dependencyKey]
            $dependencyType = ([string]$dependencyEntry.impactType).ToLowerInvariant()
            if ($dependencyType -in @("traceability_only", "no_code_change")) { continue }

            $prReference = [string]$dependencyEntry.pr
            if ([string]::IsNullOrWhiteSpace($prReference) -or $prReference.Trim().ToLowerInvariant() -in @("pending", "n/a", "na", "-")) {
                Add-DependencyPending -RepoKey $repoKey -Message ("{0} waits for {1}: PR is pending" -f $repoName, $dependency)
                continue
            }
            if (-not $CheckRemote) { continue }

            try {
                $mergeStatus = Get-PullRequestMergeStatus -PrReference $prReference -Repo ""
                if (-not [bool]$mergeStatus.merged) {
                    Add-DependencyPending -RepoKey $repoKey -Message ("{0} waits for {1}: {2} [{3}]" -f $repoName, $dependency, $prReference, [string]$mergeStatus.state)
                }
            }
            catch {
                Add-DependencyPending -RepoKey $repoKey -Message ("{0} waits for {1}: unable to confirm merge status ({2})" -f $repoName, $dependency, $_.Exception.Message)
            }
        }
    }

    $orderedEntries = New-Object System.Collections.Generic.List[object]
    $seen = @{}
    foreach ($row in $orderedRows) {
        $repoKey = ([string]$row.repo).Trim().ToLowerInvariant()
        if ($entryLookup.ContainsKey($repoKey) -and -not $seen.ContainsKey($repoKey)) {
            [void]$orderedEntries.Add($entryLookup[$repoKey])
            $seen[$repoKey] = $true
        }
    }
    foreach ($entry in @($Entries)) {
        $repoKey = ([string]$entry.repo).Trim().ToLowerInvariant()
        if (-not $seen.ContainsKey($repoKey)) {
            [void]$orderedEntries.Add($entry)
            $seen[$repoKey] = $true
        }
    }

    $publishableEntries = @($orderedEntries | Where-Object {
            $repoKey = ([string]$_.repo).Trim().ToLowerInvariant()
            -not $pendingByRepo.ContainsKey($repoKey)
        })

    return [pscustomobject]@{
        ready = ($errors.Count -eq 0 -and $pending.Count -eq 0)
        errors = @($errors.ToArray())
        pending = @($pending.ToArray())
        orderedRows = @($orderedRows)
        orderedEntries = @($orderedEntries.ToArray())
        publishableEntries = @($publishableEntries)
        nextAction = if ($pending.Count -gt 0) { "Mergear las dependencias pendientes y reintentar orchestrate:publish." } elseif ($errors.Count -gt 0) { "Corregir el PR Plan y sync.md antes de publicar." } else { "Continuar con la validación y publicación en el orden del PR Plan." }
    }
}

function Assert-PrCompositionDependenciesReady {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$Mode,
        [object]$Composition,
        [array]$Entries,
        [switch]$AllowPublishableRoots
    )

    $status = Get-PrCompositionDependencyStatus -RepoRoot $RepoRoot -ChangeName $ChangeName -Composition $Composition -Entries $Entries -CheckRemote
    if (-not $status.ready) {
        $details = @($status.errors + $status.pending)
        $publishableImplementationEntries = @($status.publishableEntries | Where-Object {
                ([string]$_.impact).ToLowerInvariant() -eq "yes" -and
                ([string]$_.impactType).ToLowerInvariant() -notin @("traceability_only", "no_code_change")
            })
        if ($AllowPublishableRoots -and $status.errors.Count -eq 0 -and $publishableImplementationEntries.Count -gt 0) {
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "pr_dependency_gate" -Status "warning" -Message "PR dependency graph is partially ready; publishing root repositories only." -Data @{ change = $ChangeName; pending = @($status.pending); publishableRepos = @($publishableImplementationEntries | ForEach-Object { [string]$_.repo }); nextAction = [string]$status.nextAction } -Mode $Mode
            return $status
        }
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "pr_dependency_gate" -Status "error" -Message "PR dependency graph is not ready." -Data @{ change = $ChangeName; errors = @($details); nextAction = [string]$status.nextAction } -Mode $Mode
        Write-Output (($status | Select-Object ready, errors, pending, nextAction | ConvertTo-Json -Depth 6))
        throw ("Policy enforced: PR dependency graph is not ready. {0} Next action: {1}" -f ($details -join "; "), [string]$status.nextAction)
    }

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "pr_dependency_gate" -Status "ok" -Message "PR dependency graph is ready." -Data @{ change = $ChangeName; nextAction = [string]$status.nextAction } -Mode $Mode
    return $status
}

function Assert-PrCompositionStrategy {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$Mode,
        [ValidateSet("publish", "archive")]
        [string]$Stage
    )

    $composition = Get-ChangePrCompositionStrategy -RepoRoot $RepoRoot -ChangeName $ChangeName
    $errors = New-Object System.Collections.Generic.List[string]

    $allowedStrategies = @("docs_only", "single_repo", "multi_repo_independent", "multi_repo_compatible_sequence", "multi_repo_breaking_sequence")
    $allowedPrTypes = @("coordinator", "bridge", "consumer", "cleanup", "implementation", "final_integration", "documentation")
    $allowedValidationModes = @("docs_only", "fast_check", "repo_build", "architecture_guard", "full_reconstruct")
    $allowedFullPolicies = @("not_required", "final_pr_only", "every_backend_pr", "manual_dispatch_only")
    $placeholderValues = @("", "pending")

    if (-not $composition.exists) {
        [void]$errors.Add("PR Composition Strategy section is missing.")
    }
    else {
        $strategy = ([string]$composition.strategy).ToLowerInvariant()
        $finalIntegrationPr = ([string]$composition.finalIntegrationPr).ToLowerInvariant()
        $fullPolicy = ([string]$composition.fullReconstructPolicy).ToLowerInvariant()

        if ($placeholderValues -contains $strategy) {
            [void]$errors.Add("Strategy remains pending.")
        }
        elseif ($allowedStrategies -notcontains $strategy) {
            [void]$errors.Add("Invalid strategy '$($composition.strategy)'.")
        }

        if ($placeholderValues -contains $finalIntegrationPr) {
            [void]$errors.Add("Final integration PR remains pending.")
        }

        if ($placeholderValues -contains $fullPolicy) {
            [void]$errors.Add("Full reconstruct policy remains pending.")
        }
        elseif ($allowedFullPolicies -notcontains $fullPolicy) {
            [void]$errors.Add("Invalid full reconstruct policy '$($composition.fullReconstructPolicy)'.")
        }

        $plan = @($composition.plan)
        if ($plan.Count -eq 0) {
            [void]$errors.Add("PR Plan is empty.")
        }

        $nonPlaceholderRows = @($plan | Where-Object {
                $row = $_
                ($placeholderValues -notcontains ([string]$row.repo).ToLowerInvariant()) -and
                ($placeholderValues -notcontains ([string]$row.prType).ToLowerInvariant()) -and
                ($placeholderValues -notcontains ([string]$row.validationMode).ToLowerInvariant())
            })
        if ($nonPlaceholderRows.Count -eq 0) {
            [void]$errors.Add("PR Plan only contains placeholder rows.")
        }

        foreach ($row in $nonPlaceholderRows) {
            $prType = ([string]$row.prType).ToLowerInvariant()
            $validationMode = ([string]$row.validationMode).ToLowerInvariant()
            if ($allowedPrTypes -notcontains $prType) {
                [void]$errors.Add("Invalid PR Type '$($row.prType)' for repo '$($row.repo)'.")
            }
            if ($allowedValidationModes -notcontains $validationMode) {
                [void]$errors.Add("Invalid Validation Mode '$($row.validationMode)' for repo '$($row.repo)'.")
            }
        }

        if ($strategy -eq "docs_only") {
            if ($fullPolicy -and $fullPolicy -ne "not_required") {
                [void]$errors.Add("docs_only must use Full reconstruct policy not_required.")
            }
            $invalidDocsRows = @($nonPlaceholderRows | Where-Object { ([string]$_.validationMode).ToLowerInvariant() -ne "docs_only" })
            if ($invalidDocsRows.Count -gt 0) {
                [void]$errors.Add("docs_only must use Validation Mode docs_only.")
            }
        }

        if ($strategy -in @("multi_repo_compatible_sequence", "multi_repo_breaking_sequence")) {
            $orders = New-Object System.Collections.Generic.List[int]
            foreach ($row in $nonPlaceholderRows) {
                $orderValue = 0
                if (-not [int]::TryParse([string]$row.order, [ref]$orderValue)) {
                    [void]$errors.Add("Sequence strategy requires numeric order for repo '$($row.repo)'.")
                }
                else {
                    [void]$orders.Add($orderValue)
                }
            }
            if ($orders.Count -eq 0) {
                [void]$errors.Add("Sequence strategy requires ordered PR rows.")
            }
        }

        if ($strategy -eq "multi_repo_breaking_sequence") {
            $types = @($nonPlaceholderRows | ForEach-Object { ([string]$_.prType).ToLowerInvariant() })
            foreach ($requiredType in @("bridge", "cleanup", "final_integration")) {
                if ($types -notcontains $requiredType) {
                    [void]$errors.Add("multi_repo_breaking_sequence requires PR Type '$requiredType'.")
                }
            }
        }

        if ($Stage -in @("publish", "archive") -and $strategy -ne "docs_only") {
            $finalRows = @($nonPlaceholderRows | Where-Object { ([string]$_.prType).ToLowerInvariant() -eq "final_integration" })
            $fullRows = @($finalRows | Where-Object { ([string]$_.validationMode).ToLowerInvariant() -eq "full_reconstruct" })
            if ($fullRows.Count -eq 0) {
                [void]$errors.Add("Final integration PR must declare Validation Mode full_reconstruct before $Stage.")
            }
        }

        if ($Stage -eq "archive") {
            $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName)
            $syncByRepo = @{}
            foreach ($entry in $entries) {
                if (-not [string]::IsNullOrWhiteSpace([string]$entry.repo)) {
                    $syncByRepo[([string]$entry.repo).ToLowerInvariant()] = $entry
                }
            }

            foreach ($row in $nonPlaceholderRows) {
                $repoKey = ([string]$row.repo).ToLowerInvariant()
                if (-not $syncByRepo.ContainsKey($repoKey)) {
                    [void]$errors.Add("PR Plan repo '$($row.repo)' is not present in sync.md.")
                    continue
                }
                $entry = $syncByRepo[$repoKey]
                $prType = ([string]$row.prType).ToLowerInvariant()
                if ($prType -notin @("documentation", "coordinator", "final_integration") -and ([string]$entry.impactType).ToLowerInvariant() -eq "no_code_change") {
                    [void]$errors.Add("PR Plan repo '$($row.repo)' declares implementation work but sync.md marks no_code_change.")
                }
            }

        }
    }

    if ($errors.Count -gt 0) {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "pr_composition_strategy" -Status "error" -Message "PR Composition Strategy validation failed." -Data @{ change = $ChangeName; stage = $Stage; errors = @($errors) } -Mode $Mode
        $flowName = if ($Stage -eq "archive") { "opsxj:orchestrate:archive" } else { "opsxj:orchestrate:publish" }
        throw "Policy enforced: PR Composition Strategy must be completed before $flowName.`n$($errors -join "`n")"
    }

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "pr_composition_strategy" -Status "ok" -Message "PR Composition Strategy validation passed." -Data @{ change = $ChangeName; stage = $Stage; strategy = [string]$composition.strategy; fullReconstructPolicy = [string]$composition.fullReconstructPolicy; planRows = @($composition.plan).Count } -Mode $Mode
    return $composition
}

function Get-PrCompositionStrategyStatus {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $composition = Get-ChangePrCompositionStrategy -RepoRoot $RepoRoot -ChangeName $ChangeName
    $errors = New-Object System.Collections.Generic.List[string]

    $allowedStrategies = @("docs_only", "single_repo", "multi_repo_independent", "multi_repo_compatible_sequence", "multi_repo_breaking_sequence")
    $allowedPrTypes = @("coordinator", "bridge", "consumer", "cleanup", "implementation", "final_integration", "documentation")
    $allowedValidationModes = @("docs_only", "fast_check", "repo_build", "architecture_guard", "full_reconstruct")
    $allowedFullPolicies = @("not_required", "final_pr_only", "every_backend_pr", "manual_dispatch_only")
    $placeholderValues = @("", "pending")

    if (-not $composition.exists) {
        [void]$errors.Add("PR Composition Strategy section is missing.")
    }
    else {
        $strategy = ([string]$composition.strategy).ToLowerInvariant()
        $finalIntegrationPr = ([string]$composition.finalIntegrationPr).ToLowerInvariant()
        $fullPolicy = ([string]$composition.fullReconstructPolicy).ToLowerInvariant()
        $plan = @($composition.plan)
        $nonPlaceholderRows = @($plan | Where-Object {
                $row = $_
                ($placeholderValues -notcontains ([string]$row.repo).ToLowerInvariant()) -and
                ($placeholderValues -notcontains ([string]$row.prType).ToLowerInvariant()) -and
                ($placeholderValues -notcontains ([string]$row.validationMode).ToLowerInvariant())
            })

        if ($placeholderValues -contains $strategy) {
            [void]$errors.Add("Strategy remains pending.")
        }
        elseif ($allowedStrategies -notcontains $strategy) {
            [void]$errors.Add("Invalid strategy '$($composition.strategy)'.")
        }

        if ($placeholderValues -contains $finalIntegrationPr) {
            [void]$errors.Add("Final integration PR remains pending.")
        }

        if ($placeholderValues -contains $fullPolicy) {
            [void]$errors.Add("Full reconstruct policy remains pending.")
        }
        elseif ($allowedFullPolicies -notcontains $fullPolicy) {
            [void]$errors.Add("Invalid full reconstruct policy '$($composition.fullReconstructPolicy)'.")
        }

        if ($plan.Count -eq 0) {
            [void]$errors.Add("PR Plan is empty.")
        }
        if ($nonPlaceholderRows.Count -eq 0) {
            [void]$errors.Add("PR Plan only contains placeholder rows.")
        }

        foreach ($row in $nonPlaceholderRows) {
            $prType = ([string]$row.prType).ToLowerInvariant()
            $validationMode = ([string]$row.validationMode).ToLowerInvariant()
            if ($allowedPrTypes -notcontains $prType) {
                [void]$errors.Add("Invalid PR Type '$($row.prType)' for repo '$($row.repo)'.")
            }
            if ($allowedValidationModes -notcontains $validationMode) {
                [void]$errors.Add("Invalid Validation Mode '$($row.validationMode)' for repo '$($row.repo)'.")
            }
        }

        if ($strategy -eq "docs_only") {
            if ($fullPolicy -and $fullPolicy -ne "not_required") {
                [void]$errors.Add("docs_only must use Full reconstruct policy not_required.")
            }
            $invalidDocsRows = @($nonPlaceholderRows | Where-Object { ([string]$_.validationMode).ToLowerInvariant() -ne "docs_only" })
            if ($invalidDocsRows.Count -gt 0) {
                [void]$errors.Add("docs_only must use Validation Mode docs_only.")
            }
        }

        if ($strategy -in @("multi_repo_compatible_sequence", "multi_repo_breaking_sequence")) {
            $orderedRows = @($nonPlaceholderRows | Where-Object {
                    $orderValue = 0
                    [int]::TryParse([string]$_.order, [ref]$orderValue)
                })
            if ($orderedRows.Count -eq 0) {
                [void]$errors.Add("Sequence strategy requires ordered PR rows.")
            }
        }

        if ($strategy -eq "multi_repo_breaking_sequence") {
            $types = @($nonPlaceholderRows | ForEach-Object { ([string]$_.prType).ToLowerInvariant() })
            foreach ($requiredType in @("bridge", "cleanup", "final_integration")) {
                if ($types -notcontains $requiredType) {
                    [void]$errors.Add("multi_repo_breaking_sequence requires PR Type '$requiredType'.")
                }
            }
        }

        if ($strategy -ne "docs_only") {
            $finalRows = @($nonPlaceholderRows | Where-Object { ([string]$_.prType).ToLowerInvariant() -eq "final_integration" })
            $fullRows = @($finalRows | Where-Object { ([string]$_.validationMode).ToLowerInvariant() -eq "full_reconstruct" })
            if ($fullRows.Count -eq 0) {
                [void]$errors.Add("Final integration PR must declare Validation Mode full_reconstruct.")
            }
        }
    }

    return [pscustomobject]@{
        valid = ($errors.Count -eq 0)
        errors = @($errors.ToArray())
        strategy = $composition
    }
}

function Get-ValidationEvidenceCachePath {
    param([string]$RepoRoot)
    return (Join-Path $RepoRoot "Tools\jira-open\.opsxj\reports\validation-evidence.json")
}

function Get-ValidationEvidencePath {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    if ([string]::IsNullOrWhiteSpace($ChangeName)) {
        return (Get-ValidationEvidenceCachePath -RepoRoot $RepoRoot)
    }

    $changeRoot = Get-ChangeDirectory -RepoRoot $RepoRoot -ChangeName $ChangeName
    if ([string]::IsNullOrWhiteSpace([string]$changeRoot)) {
        $changeRoot = Join-Path $RepoRoot ("openspec\changes\{0}" -f $ChangeName)
    }
    return (Join-Path $changeRoot "validation-evidence.json")
}

function Get-CurrentHeadSha {
    param([string]$RepoRoot)
    return (Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "HEAD"))
}

function Read-ValidationEvidence {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    # The evidence committed with the OpenSpec change is authoritative.  The
    # historical .opsxj location remains a best-effort cache for old runners
    # and CI artifacts, but must never override a versioned record.
    $versionedPath = Get-ValidationEvidencePath -RepoRoot $RepoRoot -ChangeName $ChangeName
    $cachePath = Get-ValidationEvidenceCachePath -RepoRoot $RepoRoot
    $candidates = @(
        [pscustomobject]@{ path = $versionedPath; source = "versioned" },
        [pscustomobject]@{ path = $cachePath; source = "cache" }
    )

    foreach ($candidate in $candidates) {
        if (-not (Test-Path -LiteralPath ([string]$candidate.path))) { continue }
        try {
            $raw = Get-Content -LiteralPath ([string]$candidate.path) -Raw
            $data = $raw | ConvertFrom-Json
            return [pscustomobject]@{
                exists = $true
                path = [string]$candidate.path
                source = [string]$candidate.source
                error = ""
                data = $data
            }
        }
        catch {
            # An invalid versioned record is a real integrity problem and must
            # not be silently masked by a stale local cache.
            return [pscustomobject]@{
                exists = $true
                path = [string]$candidate.path
                source = [string]$candidate.source
                error = $_.Exception.Message
                data = $null
            }
        }
    }

    return [pscustomobject]@{
        exists = $false
        path = $versionedPath
        source = "missing"
        error = ""
        data = $null
    }
}

function Test-ValidationScopeSatisfies {
    param(
        [string]$ActualScope,
        [string[]]$AcceptedScopes
    )

    $actual = ([string]$ActualScope).ToLowerInvariant()
    if ($AcceptedScopes -contains $actual) { return $true }
    if ($actual -eq "full_reconstruct" -and ($AcceptedScopes -contains "repo_build" -or $AcceptedScopes -contains "changed_only")) { return $true }
    return $false
}

function Test-ValidationEvidenceCommitCurrent {
    param(
        [string]$RepoRoot,
        [string]$EvidenceCommitSha,
        [string]$CurrentHeadSha,
        [string]$ChangeName = ""
    )

    if ([string]::IsNullOrWhiteSpace($EvidenceCommitSha)) { return $false }
    if ($EvidenceCommitSha -eq $CurrentHeadSha) { return $true }

    $mergeBaseCheck = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("merge-base", "--is-ancestor", $EvidenceCommitSha, $CurrentHeadSha) -IgnoreExitCode
    if ($LASTEXITCODE -ne 0) { return $false }

    $changed = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("diff", "--name-only", "$EvidenceCommitSha..$CurrentHeadSha") -IgnoreExitCode
    $changedPaths = @($changed -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | ForEach-Object { ([string]$_).Replace("\", "/") })
    if ($changedPaths.Count -eq 0) { return $true }

    # Publish/review reconciles these same-change records after validation.
    # Implementation, contracts, tasks and documentation must still invalidate it.
    $coordinatorMetadata = @()
    if (-not [string]::IsNullOrWhiteSpace($ChangeName) -and $ChangeName -match '^[a-z0-9][a-z0-9-]*$') {
        $coordinatorMetadata = @(
            "openspec/changes/$ChangeName/architecture-review.json",
            "openspec/changes/$ChangeName/orchestration-state.json",
            "openspec/changes/$ChangeName/sync.md"
        )
    }
    foreach ($path in $changedPaths) {
        if ($path -ne "Tools/jira-open/.opsxj/reports/validation-evidence.json" -and
            $path -notmatch "^openspec/changes/(archive/[^/]+/)?[^/]+/validation-evidence\.json$" -and
            $path -notin $coordinatorMetadata) {
            return $false
        }
    }
    return $true
}

function Test-BackendApiImpact {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $backendRepos = @("docuarchi.api")
    $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName)
    foreach ($entry in $entries) {
        $repo = ([string]$entry.repo).ToLowerInvariant()
        $impact = ([string]$entry.impact).ToLowerInvariant()
        $impactType = ([string]$entry.impactType).ToLowerInvariant()
        if ($impact -eq "yes" -and $impactType -eq "implementation_required" -and $backendRepos -contains $repo) {
            return $true
        }
    }
    return $false
}

function Get-RequiredValidationEvidenceChecks {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [object]$Composition
    )

    $required = New-Object System.Collections.Generic.List[object]
    $rows = @($Composition.plan | Where-Object {
            $mode = ([string]$_.validationMode).ToLowerInvariant()
            -not [string]::IsNullOrWhiteSpace($mode) -and $mode -ne "pending"
        })

    $hasBackendApiImpact = Test-BackendApiImpact -RepoRoot $RepoRoot -ChangeName $ChangeName
    foreach ($row in $rows) {
        $mode = ([string]$row.validationMode).ToLowerInvariant()
        switch ($mode) {
            "docs_only" { }
            "fast_check" {
                [void]$required.Add([pscustomobject]@{ type = "workspace_guard"; acceptedScopes = @("changed_only", "full_reconstruct"); label = "workspace_guard changed_only PASS"; validationMode = $mode })
            }
            "architecture_guard" {
                [void]$required.Add([pscustomobject]@{ type = "workspace_guard"; acceptedScopes = @("changed_only", "full_reconstruct"); label = "workspace_guard changed_only PASS"; validationMode = $mode })
            }
            "repo_build" {
                [void]$required.Add([pscustomobject]@{ type = "dotnet_build"; acceptedScopes = @("repo_build", "full_reconstruct"); label = "dotnet_build repo_build PASS"; validationMode = $mode })
            }
            "full_reconstruct" {
                [void]$required.Add([pscustomobject]@{ type = "dotnet_build"; acceptedScopes = @("full_reconstruct"); label = "dotnet_build full_reconstruct PASS"; validationMode = $mode })
                if ($hasBackendApiImpact) {
                    [void]$required.Add([pscustomobject]@{ type = "api_run"; acceptedScopes = @("swagger_validate"); label = "api_run swagger_validate PASS"; validationMode = $mode })
                }
            }
        }
    }

    $unique = @{}
    foreach ($item in $required) {
        $key = "{0}:{1}" -f [string]$item.type, ((@($item.acceptedScopes) | Sort-Object) -join ",")
        $unique[$key] = $item
    }
    return @($unique.Values)
}

function Get-ValidationEvidenceStatus {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeName,
        [object]$Composition
    )

    $evidence = Read-ValidationEvidence -RepoRoot $RepoRoot -ChangeName $ChangeName
    $required = @(Get-RequiredValidationEvidenceChecks -RepoRoot $RepoRoot -ChangeName $ChangeName -Composition $Composition)
    $missing = New-Object System.Collections.Generic.List[string]
    $failed = New-Object System.Collections.Generic.List[string]
    $stale = New-Object System.Collections.Generic.List[string]
    $mismatched = New-Object System.Collections.Generic.List[string]
    $matched = New-Object System.Collections.Generic.List[object]
    $headSha = Get-CurrentHeadSha -RepoRoot $RepoRoot

    if ($required.Count -eq 0) {
        return [pscustomobject]@{
            exists = [bool]$evidence.exists
            path = [string]$evidence.path
            source = [string]$evidence.source
            error = [string]$evidence.error
            valid = [string]::IsNullOrWhiteSpace([string]$evidence.error)
            issueKey = if ($evidence.data) { [string]$evidence.data.issueKey } else { "" }
            changeName = if ($evidence.data) { [string]$evidence.data.changeName } else { "" }
            commitSha = if ($evidence.data) { [string]$evidence.data.commitSha } else { "" }
            currentHead = $headSha
            required = @()
            matched = @()
            missing = @()
            failed = @()
            stale = @()
            mismatched = @()
            checks = if ($evidence.data -and $evidence.data.checks) { @($evidence.data.checks) } else { @() }
        }
    }

    if (-not $evidence.exists) {
        foreach ($item in $required) { [void]$missing.Add([string]$item.label) }
    }
    elseif (-not [string]::IsNullOrWhiteSpace([string]$evidence.error)) {
        foreach ($item in $required) { [void]$missing.Add([string]$item.label) }
    }
    else {
        if (([string]$evidence.data.issueKey).ToUpperInvariant() -ne $IssueKey.ToUpperInvariant()) {
            [void]$mismatched.Add(("issueKey expected {0}, found {1}" -f $IssueKey.ToUpperInvariant(), [string]$evidence.data.issueKey))
        }
        if (([string]$evidence.data.changeName) -ne $ChangeName) {
            [void]$mismatched.Add(("changeName expected {0}, found {1}" -f $ChangeName, [string]$evidence.data.changeName))
        }

        $checks = @($evidence.data.checks)
        foreach ($item in $required) {
            $candidates = @($checks | Where-Object {
                    ([string]$_.type).ToLowerInvariant() -eq ([string]$item.type).ToLowerInvariant() -and
                    (Test-ValidationScopeSatisfies -ActualScope ([string]$_.scope) -AcceptedScopes @($item.acceptedScopes))
                })
            if ($candidates.Count -eq 0) {
                [void]$missing.Add([string]$item.label)
                continue
            }

            $passCandidates = @($candidates | Where-Object { ([string]$_.status).ToUpperInvariant() -eq "PASS" })
            if ($passCandidates.Count -eq 0) {
                [void]$failed.Add([string]$item.label)
                continue
            }

            $candidate = $passCandidates | Select-Object -First 1
            $candidateCommit = [string]$candidate.commitSha
            if ([string]::IsNullOrWhiteSpace($candidateCommit)) {
                [void]$stale.Add(("{0} has no commitSha" -f [string]$item.label))
                continue
            }
            $changeLocation = Resolve-OpenSpecChangeLocation -RepoRoot $RepoRoot -ChangeName $ChangeName
            $evidenceIsArchived = [string]$changeLocation.lifecycle -eq "archived"
            if (([string]$item.type) -in @("dotnet_build", "api_run") -and -not $evidenceIsArchived -and -not (Test-ValidationEvidenceCommitCurrent -RepoRoot $RepoRoot -EvidenceCommitSha $candidateCommit -CurrentHeadSha $headSha -ChangeName $ChangeName)) {
                [void]$stale.Add(("{0} commitSha {1} does not match HEAD {2}" -f [string]$item.label, $candidateCommit, $headSha))
                continue
            }

            [void]$matched.Add($candidate)
        }
    }

    $isValid = (
        [string]::IsNullOrWhiteSpace([string]$evidence.error) -and
        $missing.Count -eq 0 -and
        $failed.Count -eq 0 -and
        $stale.Count -eq 0 -and
        $mismatched.Count -eq 0
    )

    return [pscustomobject]@{
        exists = [bool]$evidence.exists
        path = [string]$evidence.path
        source = [string]$evidence.source
        error = [string]$evidence.error
        valid = [bool]$isValid
        issueKey = if ($evidence.data) { [string]$evidence.data.issueKey } else { "" }
        changeName = if ($evidence.data) { [string]$evidence.data.changeName } else { "" }
        commitSha = if ($evidence.data) { [string]$evidence.data.commitSha } else { "" }
        currentHead = $headSha
        required = @($required)
        matched = @($matched.ToArray())
        missing = @($missing.ToArray())
        failed = @($failed.ToArray())
        stale = @($stale.ToArray())
        mismatched = @($mismatched.ToArray())
        checks = if ($evidence.data -and $evidence.data.checks) { @($evidence.data.checks) } else { @() }
    }
}

function Assert-ValidationEvidenceGate {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeName,
        [object]$Composition,
        [string]$Mode = "legacy"
    )

    $status = Get-ValidationEvidenceStatus -RepoRoot $RepoRoot -IssueKey $IssueKey -ChangeName $ChangeName -Composition $Composition
    if ($status.valid) {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "validation_evidence" -Status "ok" -Message "Validation evidence gate passed." -Data @{ change = $ChangeName; required = @($status.required).Count; matched = @($status.matched).Count } -Mode $Mode
        return
    }

    $lines = New-Object System.Collections.Generic.List[string]
    [void]$lines.Add("Policy enforced: validation evidence is required before opsxj:orchestrate:publish.")
    [void]$lines.Add("")
    [void]$lines.Add("Issue:")
    [void]$lines.Add($IssueKey)
    [void]$lines.Add("")
    [void]$lines.Add("Change:")
    [void]$lines.Add($ChangeName)
    if (-not [string]::IsNullOrWhiteSpace([string]$status.error)) {
        [void]$lines.Add("")
        [void]$lines.Add("Invalid evidence JSON:")
        [void]$lines.Add([string]$status.error)
    }
    if (@($status.mismatched).Count -gt 0) {
        [void]$lines.Add("")
        [void]$lines.Add("Mismatch:")
        foreach ($item in @($status.mismatched)) { [void]$lines.Add("- $item") }
    }
    if (@($status.missing).Count -gt 0) {
        [void]$lines.Add("")
        [void]$lines.Add("Missing:")
        foreach ($item in @($status.missing)) { [void]$lines.Add("- $item") }
    }
    if (@($status.failed).Count -gt 0) {
        [void]$lines.Add("")
        [void]$lines.Add("Failed:")
        foreach ($item in @($status.failed)) { [void]$lines.Add("- $item") }
    }
    if (@($status.stale).Count -gt 0) {
        [void]$lines.Add("")
        [void]$lines.Add("Stale:")
        foreach ($item in @($status.stale)) { [void]$lines.Add("- $item") }
    }
    [void]$lines.Add("")
    [void]$lines.Add("Run validation manually, then record evidence:")
    [void]$lines.Add("npm.cmd --prefix Tools/jira-open run opsxj:validation:evidence -- -IssueKey $IssueKey -Type dotnet_build -Scope full_reconstruct -Status PASS")
    [void]$lines.Add("npm.cmd --prefix Tools/jira-open run opsxj:validation:evidence -- -IssueKey $IssueKey -Type api_run -Scope swagger_validate -Status PASS")
    [void]$lines.Add("")
    [void]$lines.Add("Then retry:")
    [void]$lines.Add("npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- $IssueKey -NonInteractive -RequireValidationEvidence")

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "validation_evidence" -Status "error" -Message "Validation evidence gate failed." -Data @{ change = $ChangeName; missing = @($status.missing); failed = @($status.failed); stale = @($status.stale); mismatched = @($status.mismatched); error = [string]$status.error } -Mode $Mode
    throw ($lines -join "`n")
}

function Invoke-ValidationEvidence {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$Type,
        [string]$Scope,
        [string]$Status,
        [string]$Source = "manual"
    )

    if ([string]::IsNullOrWhiteSpace($IssueKey) -or $IssueKey -notmatch "^[A-Za-z]+-\d+$") {
        throw "IssueKey is required and must match format ABC-123."
    }
    if ([string]::IsNullOrWhiteSpace($Type)) { throw "Type is required." }
    if ([string]::IsNullOrWhiteSpace($Scope)) { throw "Scope is required." }
    if ([string]::IsNullOrWhiteSpace($Status)) { throw "Status is required." }

    $normalizedIssueKey = $IssueKey.ToUpperInvariant()
    $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $normalizedIssueKey
    if ([string]::IsNullOrWhiteSpace($changeName)) {
        throw "Active change could not be resolved for '$normalizedIssueKey'. Run opsxj:orchestrate:new first."
    }

    $path = Get-ValidationEvidencePath -RepoRoot $RepoRoot -ChangeName $changeName
    $cachePath = Get-ValidationEvidenceCachePath -RepoRoot $RepoRoot
    New-Item -ItemType Directory -Path (Split-Path -Parent $path) -Force | Out-Null
    New-Item -ItemType Directory -Path (Split-Path -Parent $cachePath) -Force | Out-Null

    $now = (Get-Date).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ")
    $headSha = Get-CurrentHeadSha -RepoRoot $RepoRoot
    $existing = Read-ValidationEvidence -RepoRoot $RepoRoot -ChangeName $changeName
    $checks = New-Object System.Collections.Generic.List[object]
    if ($existing.exists -and [string]::IsNullOrWhiteSpace([string]$existing.error) -and $existing.data -and
        ([string]$existing.data.issueKey).ToUpperInvariant() -eq $normalizedIssueKey -and
        ([string]$existing.data.changeName) -eq $changeName) {
        foreach ($check in @($existing.data.checks)) {
            if (([string]$check.type).ToLowerInvariant() -eq $Type.ToLowerInvariant() -and
                ([string]$check.scope).ToLowerInvariant() -eq $Scope.ToLowerInvariant()) {
                continue
            }
            [void]$checks.Add($check)
        }
    }

    [void]$checks.Add([pscustomobject]@{
            type = $Type.ToLowerInvariant()
            scope = $Scope.ToLowerInvariant()
            status = $Status.ToUpperInvariant()
            source = if ([string]::IsNullOrWhiteSpace($Source)) { "manual" } else { $Source }
            generatedAtUtc = $now
            commitSha = $headSha
        })

    $payload = [ordered]@{
        schemaVersion = 1
        createdAtUtc = if ($existing.data -and -not [string]::IsNullOrWhiteSpace([string]$existing.data.createdAtUtc)) { [string]$existing.data.createdAtUtc } else { $now }
        generatedAtUtc = $now
        updatedAtUtc = $now
        issueKey = $normalizedIssueKey
        changeName = $changeName
        commitSha = $headSha
        source = if ([string]::IsNullOrWhiteSpace($Source)) { "manual" } else { $Source }
        result = if (@($checks | Where-Object { ([string]$_.status).ToUpperInvariant() -ne "PASS" }).Count -gt 0) { "FAIL" } else { "PASS" }
        checks = @($checks.ToArray())
    }

    $json = $payload | ConvertTo-Json -Depth 8
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($path, $json, $utf8NoBom)
    [System.IO.File]::WriteAllText($cachePath, $json, $utf8NoBom)
    Write-Output ("Validation evidence recorded: {0} {1} {2}" -f $Type.ToLowerInvariant(), $Scope.ToLowerInvariant(), $Status.ToUpperInvariant())
    Write-Output ("Path: {0}" -f $path)
    Write-Output ("Cache: {0}" -f $cachePath)
    Write-Output ("Commit: {0}" -f $headSha)
}

function Resolve-RepoRootForCatalogName {
    param(
        [string]$WorkspaceRoot,
        [string]$RepoName
    )

    if ([string]::IsNullOrWhiteSpace($WorkspaceRoot)) {
        throw "Workspace root is required."
    }
    if ([string]::IsNullOrWhiteSpace($RepoName)) {
        throw "Repository name is required."
    }

    $candidate = Join-Path $WorkspaceRoot $RepoName
    if ($RepoName -ieq "DocuArchiCore") {
        $nestedCandidate = Join-Path $candidate "DocuArchiCore"
        if (Test-Path -LiteralPath $nestedCandidate) {
            return (Resolve-Path -LiteralPath $nestedCandidate).Path
        }
    }

    if (-not (Test-Path -LiteralPath $candidate)) {
        throw "Repository path not found for '$RepoName': $candidate"
    }

    return (Resolve-Path -LiteralPath $candidate).Path
}

function Invoke-GitAtRepoRoot {
    param(
        [string]$RepoRoot,
        [string[]]$CliArgs,
        [switch]$IgnoreExitCode
    )

    Push-Location $RepoRoot
    try {
        return Invoke-Git -CliArgs $CliArgs -IgnoreExitCode:$IgnoreExitCode
    }
    finally {
        Pop-Location
    }
}

function Resolve-GitHubRepoForRepoRoot {
    param([string]$RepoRoot)

    Push-Location $RepoRoot
    try {
        $toolConfig = Get-ToolConfig
        $remoteName = [string]$toolConfig.gitRemoteName
        if ([string]::IsNullOrWhiteSpace($remoteName)) { $remoteName = "origin" }
        $githubRepo = [string]$toolConfig.githubRepo
        if ([string]::IsNullOrWhiteSpace($githubRepo)) {
            $githubRepo = Resolve-GitHubRepoFromRemote -RemoteName $remoteName
        }

        return [pscustomobject]@{
            remoteName = $remoteName
            githubRepo = $githubRepo
            baseBranch = Get-DefaultBaseBranch -RemoteName $remoteName -ConfiguredBaseBranch $toolConfig.gitBaseBranch
        }
    }
    finally {
        Pop-Location
    }
}

function Resolve-GitHubOwnerFromRepo {
    param(
        [string]$RepoRoot
    )

    $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
    $githubRepo = [string]$repoContext.githubRepo
    if ($githubRepo -match "^(?<owner>[^/]+)/(?<repo>[^/]+)$") {
        return $Matches["owner"]
    }

    throw "GitHub owner could not be resolved from repository '$githubRepo'."
}

function Resolve-TemporaryPublicRepoNames {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [object[]]$Entries = @()
    )

    $owner = Resolve-GitHubOwnerFromRepo -RepoRoot $RepoRoot
    $entries = if ($Entries.Count -gt 0) { @($Entries) } else { @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName) }
    $repos = New-Object System.Collections.ArrayList

    foreach ($entry in $entries) {
        if ($entry.impact -ne "yes") { continue }
        if (([string]$entry.impactType).ToLowerInvariant() -ne "implementation_required") { continue }

        $repoName = ([string]$entry.repo).Trim()
        if ([string]::IsNullOrWhiteSpace($repoName)) { continue }
        if ($repoName -match "/") {
            [void]$repos.Add($repoName)
        }
        else {
            [void]$repos.Add(("{0}/{1}" -f $owner, $repoName))
        }
    }

    return @($repos.ToArray() | Select-Object -Unique)
}

function Invoke-TemporaryRepositoryVisibility {
    param(
        [string]$RepoRoot,
        [ValidateSet("public", "private")]
        [string]$Visibility,
        [string[]]$Repos,
        [string]$IssueKey,
        [string]$Mode = "legacy"
    )

    if ($Repos.Count -eq 0) {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "repo_visibility_skip" -Status "warning" -Message "No impacted repositories were resolved for temporary visibility." -Data @{ visibility = $Visibility } -Mode $Mode
        return
    }

    $scriptPath = Join-Path $PSScriptRoot "repo-visibility.ps1"
    if (-not (Test-Path -LiteralPath $scriptPath)) {
        throw "repo-visibility.ps1 was not found at '$scriptPath'."
    }

    Write-Output ("Temporary repository visibility [{0}]: {1}" -f $Visibility, ($Repos -join ", "))
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "repo_visibility_$Visibility" -Status "ok" -Message "Changing repository visibility for controlled validation window." -Data @{ visibility = $Visibility; repos = @($Repos) } -Mode $Mode

    & $scriptPath -Visibility $Visibility -ConfirmVisibilityChange -Repos $Repos
    if ($LASTEXITCODE -ne 0) {
        throw "repo-visibility.ps1 failed while setting repositories to '$Visibility'."
    }
}

function Write-OpsxjLog {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$Step,
        [string]$Status,
        [string]$Message,
        [hashtable]$Data,
        [string]$Mode = "legacy"
    )

    if ([string]::IsNullOrWhiteSpace($RepoRoot)) { return }
    if ([string]::IsNullOrWhiteSpace($IssueKey)) { $IssueKey = "unknown" }
    if ([string]::IsNullOrWhiteSpace($Step)) { $Step = "unknown" }
    if ([string]::IsNullOrWhiteSpace($Status)) { $Status = "unknown" }
    if ($null -eq $Data) { $Data = @{} }

    if ($script:OpsxjPublishMeasurement) {
        Add-OpsxjPublishLogMeasurement -Step $Step -Status $Status -Data $Data
    }

    $logsDir = Join-Path $RepoRoot "openspec\\logs"
    New-Item -ItemType Directory -Path $logsDir -Force | Out-Null
    $logPath = Join-Path $logsDir "$($IssueKey.ToUpperInvariant()).log.jsonl"

    $entry = @{
        timestampUtc = (Get-Date).ToUniversalTime().ToString("o")
        issueKey = $IssueKey.ToUpperInvariant()
        mode = $Mode
        step = $Step
        status = $Status
        message = $Message
        data = $Data
    } | ConvertTo-Json -Depth 8 -Compress

    $maxAttempts = 5
    for ($attempt = 1; $attempt -le $maxAttempts; $attempt++) {
        try {
            Add-Content -Path $logPath -Value $entry
            break
        }
        catch {
            if ($attempt -ge $maxAttempts) {
                throw
            }
            Start-Sleep -Milliseconds (150 * $attempt)
        }
    }
}

function Get-IssueLockPath {
    param(
        [string]$RepoRoot,
        [string]$IssueKey
    )

    $commonDirectory = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @('rev-parse', '--git-common-dir')
    if (-not [IO.Path]::IsPathRooted($commonDirectory)) { $commonDirectory = Join-Path $RepoRoot $commonDirectory }
    $logsDir = Join-Path ([IO.Path]::GetFullPath($commonDirectory)) 'opsxj/locks'
    New-Item -ItemType Directory -Path $logsDir -Force | Out-Null
    return (Join-Path $logsDir "$($IssueKey.ToUpperInvariant()).lock")
}

function Acquire-IssueLock {
    param(
        [string]$RepoRoot,
        [string]$IssueKey
    )

    if ([string]::IsNullOrWhiteSpace($IssueKey)) {
        throw "Issue key is required to acquire lock."
    }

    $lockPath = Get-IssueLockPath -RepoRoot $RepoRoot -IssueKey $IssueKey
    $maxAttempts = 30
    for ($attempt = 1; $attempt -le $maxAttempts; $attempt++) {
        try {
            $stream = [System.IO.File]::Open($lockPath, [System.IO.FileMode]::OpenOrCreate, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
            $stream.SetLength(0)
            $writer = New-Object System.IO.StreamWriter($stream, [System.Text.Encoding]::UTF8, 1024, $true)
            $writer.WriteLine("pid=$PID")
            $writer.WriteLine("startedUtc=$([DateTime]::UtcNow.ToString('o'))")
            $writer.Flush()
            $writer.Dispose()
            $script:IssueLockPath = $lockPath
            $script:IssueLockStream = $stream
            return
        }
        catch {
            if ($attempt -ge $maxAttempts) {
                throw "Issue lock is busy for '$IssueKey'. Another opsxj command may be running."
            }
            Start-Sleep -Milliseconds 200
        }
    }
}

function Release-IssueLock {
    if ($null -ne $script:IssueLockStream) {
        try { $script:IssueLockStream.Dispose() } catch {}
        $script:IssueLockStream = $null
    }
    if (-not [string]::IsNullOrWhiteSpace($script:IssueLockPath) -and (Test-Path $script:IssueLockPath)) {
        try { Remove-Item -Path $script:IssueLockPath -Force } catch {}
    }
    $script:IssueLockPath = $null
}

function Get-ArchivedChangeDirectory {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $pattern = "*-$ChangeName"
    $roots = @(
        (Join-Path $RepoRoot "openspec\\archive"),
        (Join-Path $RepoRoot "openspec\\changes\\archive")
    )

    $matches = @()
    foreach ($archiveRoot in $roots) {
        if (-not (Test-Path $archiveRoot)) { continue }
        $matches += Get-ChildItem -Path $archiveRoot -Directory -ErrorAction SilentlyContinue |
            Where-Object { $_.Name -like $pattern }
    }
    $matches = $matches | Sort-Object LastWriteTime -Descending

    if ($matches.Count -eq 0) {
        return $null
    }

    return $matches[0].FullName
}

function Resolve-ArchivedChangeNameFromIssueKey {
    param(
        [string]$RepoRoot,
        [string]$IssueKey
    )

    $issueSlug = To-KebabCase $IssueKey
    if ([string]::IsNullOrWhiteSpace($issueSlug)) { return "" }
    $roots = @(
        (Join-Path $RepoRoot "openspec\archive"),
        (Join-Path $RepoRoot "openspec\changes\archive")
    )
    $matches = New-Object System.Collections.Generic.List[object]
    foreach ($root in $roots) {
        if (-not (Test-Path -LiteralPath $root)) { continue }
        foreach ($directory in @(Get-ChildItem -LiteralPath $root -Directory -ErrorAction SilentlyContinue)) {
            if ($directory.Name -match "^\d{4}-\d{2}-\d{2}-(?<change>.+)$" -and $Matches["change"] -like ("{0}-*" -f $issueSlug)) {
                [void]$matches.Add($directory)
            }
        }
    }
    if ($matches.Count -eq 0) { return "" }
    $latest = @($matches | Sort-Object LastWriteTime -Descending | Select-Object -First 1)[0]
    return ($latest.Name -replace "^\d{4}-\d{2}-\d{2}-", "")
}

function Get-ChangeDirectory {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $activePath = Join-Path $RepoRoot "openspec\\changes\\$ChangeName"
    if (Test-Path -LiteralPath $activePath) {
        return $activePath
    }

    return Get-ArchivedChangeDirectory -RepoRoot $RepoRoot -ChangeName $ChangeName
}

function Get-ChangeSyncPath {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $changePath = Get-ChangeDirectory -RepoRoot $RepoRoot -ChangeName $ChangeName
    if (-not $changePath) {
        return $null
    }

    return Join-Path $changePath "sync.md"
}

function Get-DetectedImpactRepos {
    param(
        [hashtable]$Issue,
        [string[]]$RepoCatalog
    )

    $text = ("{0} {1}" -f ([string]$Issue.summary), ([string]$Issue.description)).ToLowerInvariant()
    $keywords = @{
        "DocuArchi.Api" = @("api", "controller", "endpoint", "swagger", "program.cs")
        "DocuArchiCore" = @("openspec", "orquestador", "orchestrator", "sync.md", "contexto", "jira")
        "MiApp.DTOs" = @("dto", "dtos", "contract", "contrato", "request", "response")
        "MiApp.Models" = @("model", "modelo", "dapper", "tabla", "entity", "mapeo")
        "MiApp.Repository" = @("repository", "repositorio", "query", "consulta", "sql", "mysql", "insert", "update", "delete")
        "MiApp.Services" = @("service", "servicio", "automapper", "mapping", "business logic")
        "DocuArchiCore.Abstractions" = @("abstraction", "abstraccion", "interface contract", "shared interface")
        "DocuArchiCore.Web" = @("web", "frontend", "ui", "razor", "view")
    }

    $selected = New-Object System.Collections.Generic.List[string]
    foreach ($repo in $RepoCatalog) {
        $repoWords = $keywords[$repo]
        if ($null -eq $repoWords) { continue }
        foreach ($kw in $repoWords) {
            if ($text.Contains($kw.ToLowerInvariant())) {
                if (-not $selected.Contains($repo)) {
                    $selected.Add($repo)
                }
                break
            }
        }
    }

    $confidence = if ($selected.Count -gt 0) { "high" } else { "low" }
    return @{
        repos = @($selected)
        confidence = $confidence
    }
}

function Resolve-ConfiguredRepoList {
    param(
        [string]$ConfigKey,
        [string]$ConfigPath,
        [string[]]$RepoCatalog
    )

    $raw = Get-FirstConfigValue -Keys @($ConfigKey) -ConfigPath $ConfigPath
    if ([string]::IsNullOrWhiteSpace($raw)) {
        return @()
    }

    $configuredRepos = @(
        $raw -split "," |
        ForEach-Object { $_.Trim() } |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
    )
    if ($configuredRepos.Count -eq 0) {
        throw "$ConfigKey is configured but empty."
    }

    $catalogSet = @{}
    foreach ($repo in $RepoCatalog) { $catalogSet[$repo.ToLowerInvariant()] = $repo }

    $resolved = New-Object System.Collections.Generic.List[string]
    foreach ($repo in $configuredRepos) {
        $key = $repo.ToLowerInvariant()
        if (-not $catalogSet.ContainsKey($key)) {
            throw "$ConfigKey contains unknown repo '$repo'. Allowed values: $($RepoCatalog -join ', ')"
        }
        $canonical = $catalogSet[$key]
        if (-not $resolved.Contains($canonical)) {
            $resolved.Add($canonical)
        }
    }

    return @($resolved)
}

function Resolve-MigrationReadOnlyRepoPaths {
    param([string]$ConfigPath)

    $raw = Get-FirstConfigValue -Keys @("OPSXJ_MIGRATION_READONLY_REPO_PATHS") -ConfigPath $ConfigPath
    if ([string]::IsNullOrWhiteSpace($raw)) {
        return @()
    }

    $paths = @(
        $raw -split ";" |
        ForEach-Object { $_.Trim() } |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
    )
    return @($paths)
}

function Try-ResolveMigrationNetFunctionName {
    param([hashtable]$Issue)

    $text = ("{0}`n{1}" -f ([string]$Issue.summary), ([string]$Issue.description))
    $match = [regex]::Match(
        $text,
        '(?im)MIGRACI(?:O|Ó)N\s*[-_.]?\s*NET\s*[:\-]?\s*([A-Za-z_][A-Za-z0-9_]*)'
    )
    if ($match.Success) {
        return [string]$match.Groups[1].Value
    }

    return $null
}

function Resolve-ImpactReposForIssue {
    param(
        [hashtable]$Issue,
        [string[]]$RepoCatalog,
        [switch]$SelectRepos
    )

    if ($SelectRepos) {
        throw "Policy enforced: interactive repo selection is disabled. Use OPSXJ_IMPACT_REPOS (and optional OPSXJ_READONLY_REPOS) in Tools/jira-open/.jira-open.env or environment variable."
    }

    $configPath = Join-Path $PSScriptRoot ".jira-open.env"
    $readOnlyRepos = Resolve-ConfiguredRepoList -ConfigKey "OPSXJ_READONLY_REPOS" -ConfigPath $configPath -RepoCatalog $RepoCatalog
    $readOnlySet = @{}
    foreach ($repo in $readOnlyRepos) { $readOnlySet[$repo.ToLowerInvariant()] = $true }
    if ($readOnlyRepos.Count -gt 0) {
        Write-Output ("Read-only repos (solo consulta) from OPSXJ_READONLY_REPOS: {0}" -f ($readOnlyRepos -join ", "))
    }

    $configuredImpactRepos = Resolve-ConfiguredRepoList -ConfigKey "OPSXJ_IMPACT_REPOS" -ConfigPath $configPath -RepoCatalog $RepoCatalog
    if ($configuredImpactRepos.Count -gt 0) {
        $resolved = New-Object System.Collections.Generic.List[string]
        $excluded = New-Object System.Collections.Generic.List[string]
        foreach ($repo in $configuredImpactRepos) {
            if ($readOnlySet.ContainsKey($repo.ToLowerInvariant())) {
                if (-not $excluded.Contains($repo)) { $excluded.Add($repo) }
                continue
            }
            if (-not $resolved.Contains($repo)) { $resolved.Add($repo) }
        }

        if ($excluded.Count -gt 0) {
            Write-Output ("Excluded read-only repos from impact selection: {0}" -f ($excluded -join ", "))
        }

        Write-Output ("Impacted repos from OPSXJ_IMPACT_REPOS: {0}" -f ($resolved -join ", "))
        return @($resolved)
    }

    $detected = Get-DetectedImpactRepos -Issue $Issue -RepoCatalog $RepoCatalog
    $repos = @($detected.repos | Where-Object { -not $readOnlySet.ContainsKey($_.ToLowerInvariant()) })
    if ($repos.Count -gt 0) {
        Write-Output ("Auto-detected impacted repos: {0}" -f ($repos -join ", "))
        return $repos
    }

    # Non-interactive fallback to keep opsxj:new fully automated.
    Write-Output "No repo auto-detected. Falling back to full repository catalog."
    return @($RepoCatalog)
}

function Resolve-OrchestratedImpactTypes {
    param(
        [string[]]$SelectedRepos,
        [string[]]$RepoCatalog
    )

    $configPath = Join-Path $PSScriptRoot ".jira-open.env"
    $traceabilityRepos = Resolve-ConfiguredRepoList -ConfigKey "OPSXJ_TRACEABILITY_REPOS" -ConfigPath $configPath -RepoCatalog $RepoCatalog
    $traceabilitySet = @{}
    foreach ($repo in $traceabilityRepos) {
        $traceabilitySet[$repo.ToLowerInvariant()] = $true
    }
    $implementationRepos = Resolve-ConfiguredRepoList -ConfigKey "OPSXJ_IMPLEMENTATION_REPOS" -ConfigPath $configPath -RepoCatalog $RepoCatalog
    $implementationSet = @{}
    foreach ($repo in $implementationRepos) {
        $implementationSet[$repo.ToLowerInvariant()] = $true
    }

    $selectedSet = @{}
    foreach ($repo in $SelectedRepos) {
        if (-not [string]::IsNullOrWhiteSpace($repo)) {
            $selectedSet[$repo.ToLowerInvariant()] = $true
        }
    }

    $plan = @{}
    foreach ($repo in $RepoCatalog) {
        $key = $repo.ToLowerInvariant()
        $impact = "no"
        $impactType = "no_code_change"
        $reason = "fuera de alcance"
        if ($selectedSet.ContainsKey($key)) {
            $impact = "yes"
            if ($repo -eq "DocuArchiCore" -or $implementationSet.ContainsKey($key)) {
                $impactType = "implementation_required"
                $reason = "<definir alcance>"
            }
            else {
                $impactType = "traceability_only"
                $reason = "trazabilidad centralizada sin diff funcional"
            }
        }

        $plan[$repo] = @{
            impact = $impact
            impactType = $impactType
            reason = $reason
        }
    }

    return $plan
}

function To-KebabCase {
    param([string]$Value)
    if (-not $Value) { return "" }
    $normalized = $Value.ToLowerInvariant()
    $normalized = $normalized -replace "[^a-z0-9]+", "-"
    $normalized = $normalized.Trim("-")
    $normalized = $normalized -replace "-{2,}", "-"
    return $normalized
}

function Invoke-OpenSpec {
    param(
        [string]$RepoRoot,
        [string[]]$CliArgs
    )
    Push-Location $RepoRoot
    try {
        $output = & openspec.cmd @CliArgs 2>&1
        if ($output) {
            $output | ForEach-Object { Write-Output $_ }
        }
        if ($LASTEXITCODE -ne 0) {
            $text = if ($output) { ($output | Out-String).Trim() } else { "" }
            throw "openspec.cmd failed: $($CliArgs -join ' '). $text"
        }
    }
    finally {
        Pop-Location
    }
}

function Invoke-Git {
    param(
        [string[]]$CliArgs,
        [switch]$IgnoreExitCode
    )

    $previousEap = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    $output = & git @CliArgs 2>&1
    $exitCode = $LASTEXITCODE
    $ErrorActionPreference = $previousEap
    $text = ($output | ForEach-Object { "$_" }) -join "`n"

    if (-not $IgnoreExitCode -and $exitCode -ne 0) {
        throw "git $($CliArgs -join ' ') failed. $text"
    }

    return $text.Trim()
}

function Invoke-Gh {
    param(
        [string[]]$CliArgs,
        [switch]$IgnoreExitCode,
        [switch]$UseStoredCredentials
    )

    function Resolve-GhExecutable {
        $cmd = Get-Command gh -ErrorAction SilentlyContinue
        if ($cmd -and $cmd.Source) { return $cmd.Source }
        $fallback = "C:\\Program Files\\GitHub CLI\\gh.exe"
        if (Test-Path $fallback) { return $fallback }
        return $null
    }

    $toolConfig = Get-ToolConfig
    $token = [string]$toolConfig.githubToken
    $ghExe = Resolve-GhExecutable
    if (-not $ghExe) {
        throw "GitHub CLI (gh) is not installed or not in PATH. Install gh and retry."
    }

    $previousEap = $ErrorActionPreference
    $previousGhToken = [Environment]::GetEnvironmentVariable("GH_TOKEN")
    $previousGithubToken = [Environment]::GetEnvironmentVariable("GITHUB_TOKEN")
    try {
        if ($UseStoredCredentials) {
            Remove-Item Env:GH_TOKEN -ErrorAction SilentlyContinue
            Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue
        }
        elseif (-not [string]::IsNullOrWhiteSpace($token)) {
            $env:GH_TOKEN = $token
            $env:GITHUB_TOKEN = $token
        }

        $ErrorActionPreference = "Continue"
        $output = & $ghExe @CliArgs 2>&1
        $exitCode = $LASTEXITCODE
    }
    finally {
        $ErrorActionPreference = $previousEap
        if ($null -eq $previousGhToken) { Remove-Item Env:GH_TOKEN -ErrorAction SilentlyContinue } else { $env:GH_TOKEN = $previousGhToken }
        if ($null -eq $previousGithubToken) { Remove-Item Env:GITHUB_TOKEN -ErrorAction SilentlyContinue } else { $env:GITHUB_TOKEN = $previousGithubToken }
    }
    $text = ($output | ForEach-Object { "$_" }) -join "`n"

    if (-not $IgnoreExitCode -and $exitCode -ne 0) {
        throw "gh $($CliArgs -join ' ') failed. $text"
    }

    return $text.Trim()
}

function Get-GitHubApiHeaders {
    param([string]$Token)

    if ([string]::IsNullOrWhiteSpace($Token)) {
        throw "GitHub token is required for API requests."
    }

    return @{
        Authorization = "Bearer $Token"
        Accept = "application/vnd.github+json"
        "X-GitHub-Api-Version" = "2022-11-28"
        "User-Agent" = "opsxj-script"
    }
}

function Ensure-ArchiveWorkingBranch {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    Push-Location $RepoRoot
    try {
        $currentBranch = Invoke-Git -CliArgs @("rev-parse", "--abbrev-ref", "HEAD")
        if ($currentBranch -eq $ChangeName) {
            return
        }

        $toolConfig = Get-ToolConfig
        $remoteName = [string]$toolConfig.gitRemoteName
        if ([string]::IsNullOrWhiteSpace($remoteName)) { $remoteName = "origin" }
        $baseBranch = Get-DefaultBaseBranch -RemoteName $remoteName -ConfiguredBaseBranch $toolConfig.gitBaseBranch
        $changePath = Join-Path $RepoRoot ("openspec\changes\{0}" -f $ChangeName)
        if ($currentBranch -eq $baseBranch -and (Test-Path -LiteralPath $changePath)) {
            return
        }

        $dirtyOutput = Invoke-Git -CliArgs @("status", "--porcelain")
        $dirtyLines = @()
        if (-not [string]::IsNullOrWhiteSpace($dirtyOutput)) {
            $dirtyLines = @($dirtyOutput -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
        }
        $effectiveDirty = Get-EffectiveDirtyLines -DirtyLines $dirtyLines
        if ($effectiveDirty.Count -gt 0) {
            $dirtyPreview = ($effectiveDirty -join "; ")
            throw "Cannot switch from '$currentBranch' to '$ChangeName' because working tree has local changes. [$dirtyPreview]"
        }

        Invoke-Git -CliArgs @("show-ref", "--verify", "--quiet", "refs/heads/$ChangeName") -IgnoreExitCode | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw "Change branch '$ChangeName' does not exist locally."
        }

        Invoke-Git -CliArgs @("checkout", $ChangeName) | Out-Null
    }
    finally {
        Pop-Location
    }
}

function Assert-ToolAvailable {
    param([string]$ToolName)

    $tool = Get-Command $ToolName -ErrorAction SilentlyContinue
    if (-not $tool) {
        throw "Required tool '$ToolName' is not available in PATH."
    }
}

function Get-EffectiveDirtyLines {
    param([string[]]$DirtyLines)

    if ($null -eq $DirtyLines) {
        return @()
    }

    return @(
        $DirtyLines | Where-Object {
            $line = $_.Trim()
            -not ($line -match "openspec[\\/]+logs[\\/].+\.lock$")
        } | Where-Object {
            $line = $_.Trim()
            -not ($line -match "openspec[\\/]+logs[\\/].+\.jsonl$")
        } | Where-Object {
            $line = $_.Trim()
            -not ($line -match "^\?\?\s+openspec[\\/]+logs[\\/]?$")
        } | Where-Object {
            $line = $_.Trim()
            -not ($line -match "^\?\?\s+openspec[\\/]?$")
        } | Where-Object {
            $line = $_.Trim()
            -not ($line -match "^\?\?\s+openspec[\\/]+changes[\\/].+[\\/]\.opsxj-pr-url\.txt$")
        } | Where-Object {
            $line = $_.Trim()
            -not ($line -match "^\?\?\s+\.opsxj[\\/]+orchestrator([\\/].*)?$")
        } | Where-Object {
            $line = $_.Trim()
            -not ($line -match "^\?\?\s+\.opsxj[\\/]?$")
        }
    )
}

function Assert-CleanWorkingTree {
    param([string]$Reason)

    $dirtyOutput = Invoke-Git -CliArgs @("status", "--porcelain")
    $dirtyLines = @()
    if (-not [string]::IsNullOrWhiteSpace($dirtyOutput)) {
        $dirtyLines = @($dirtyOutput -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    }

    $effectiveDirty = Get-EffectiveDirtyLines -DirtyLines $dirtyLines
    if ($effectiveDirty.Count -gt 0) {
        $preview = ($effectiveDirty -join "; ")
        throw "Working tree must be clean for $Reason. [$preview]"
    }
}

function Assert-OrchestrationStateBeforeWorkspaceGuard {
    param(
        [string]$RepoRoot,
        [string]$IssueOrChange
    )

    if ([string]::IsNullOrWhiteSpace($IssueOrChange) -or $IssueOrChange -notmatch "^[A-Za-z]+-\d+$") {
        return
    }

    try {
        $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $IssueOrChange.ToUpperInvariant()
    }
    catch {
        # No active change is the expected first-run condition.
        return
    }

    $statePath = Get-OrchestrationStatePath -RepoRoot $RepoRoot -ChangeName $changeName
    if (Test-Path -LiteralPath $statePath) {
        Read-OrchestrationState -StatePath $statePath | Out-Null
    }
}

function Invoke-Preflight {
    param(
        [string]$RepoRoot,
        [string]$CommandName,
        [string]$IssueOrChange,
        [string]$Mode = "legacy"
    )

    if ([string]::IsNullOrWhiteSpace($RepoRoot) -or -not (Test-Path $RepoRoot)) {
        throw "Repository root could not be resolved."
    }

    Assert-ToolAvailable -ToolName "git"
    if ($CommandName -in @("new", "orchestrate:new", "orchestrate:publish", "orchestrate:status", "archive", "orchestrate:archive", "doctor")) {
        Assert-ToolAvailable -ToolName "openspec.cmd"
    }

    $insideWorkTree = Invoke-Git -CliArgs @("rev-parse", "--is-inside-work-tree")
    if ($insideWorkTree -ne "true") {
        throw "Current path is not inside a git repository."
    }

    if ($CommandName -eq "prompt-review") {
        if ([string]::IsNullOrWhiteSpace($IssueOrChange)) {
            throw "Prompt path or SCRUM key is required for prompt-review."
        }
        return
    }

    if ($CommandName -eq "docs-review") {
        if ([string]::IsNullOrWhiteSpace($IssueOrChange)) {
            throw "Documentation folder path or SCRUM key is required for docs-review."
        }
        return
    }

    if ($CommandName -eq "orchestrate:status") {
        if ([string]::IsNullOrWhiteSpace($IssueOrChange)) {
            throw "Issue key or change name is required for orchestrate:status."
        }
        return
    }

    if ($CommandName -eq "validation:evidence") {
        return
    }

    if ($CommandName -eq "orchestrate:local-delivery") {
        if ($IssueOrChange -notmatch '^[A-Za-z][A-Za-z0-9]*-\d+$') { throw 'Issue key is required for local delivery.' }
        Assert-ToolAvailable -ToolName 'node'
        Assert-ToolAvailable -ToolName 'dotnet'
        return
    }

    $toolConfig = Get-ToolConfig
    if ([string]::IsNullOrWhiteSpace([string]$toolConfig.jiraBaseUrl) -or
        [string]::IsNullOrWhiteSpace([string]$toolConfig.jiraEmail) -or
        [string]::IsNullOrWhiteSpace([string]$toolConfig.jiraApiToken)) {
        throw "Missing Jira configuration. Set JIRA_BASE_URL, JIRA_EMAIL and JIRA_API_TOKEN."
    }

    if ($CommandName -in @("new", "orchestrate:new", "orchestrate:publish", "archive", "orchestrate:archive")) {
        if ($Mode -eq "noninteractive" -and [string]::IsNullOrWhiteSpace([string]$toolConfig.githubToken)) {
            throw "Missing GITHUB_TOKEN. Token-based GitHub connection is required in -NonInteractive mode."
        }
        if ($Mode -ne "noninteractive" -and [string]::IsNullOrWhiteSpace([string]$toolConfig.githubToken)) {
            throw "Missing GITHUB_TOKEN. Token-based GitHub connection is required."
        }
    }

    if ($CommandName -eq "orchestrate:new") {
        Assert-OrchestrationStateBeforeWorkspaceGuard -RepoRoot $RepoRoot -IssueOrChange $IssueOrChange
    }

    if ($CommandName -in @("new", "orchestrate:new", "orchestrate:publish", "archive")) {
        Assert-CleanWorkingTree -Reason ("opsxj:{0}" -f $CommandName)
    }

    if ($CommandName -eq "new") {
        if ([string]::IsNullOrWhiteSpace($IssueOrChange)) {
            throw "Issue key is required for new."
        }
        if ($IssueOrChange -notmatch "^[A-Za-z]+-\d+$") {
            throw "Issue key must match format ABC-123."
        }
    }

    if ($CommandName -eq "jira-done") {
        if ([string]::IsNullOrWhiteSpace($IssueOrChange)) {
            throw "Issue key is required for jira-done."
        }
        if ($IssueOrChange -notmatch "^[A-Za-z]+-\d+$") {
            throw "Issue key must match format ABC-123."
        }
    }

    if ($CommandName -eq "archive" -and [string]::IsNullOrWhiteSpace($IssueOrChange)) {
        throw "Issue key or change name is required for archive."
    }

    if ($CommandName -eq "jira-pending") {
        if ([string]::IsNullOrWhiteSpace($IssueOrChange) -and [string]::IsNullOrWhiteSpace([string]$toolConfig.jiraProjectKey)) {
            throw "Project key is required. Pass <PROJECT_KEY>, <ISSUE-KEY>, or set JIRA_PROJECT_KEY."
        }
    }
}

function Invoke-Doctor {
    param(
        [string]$RepoRoot,
        [string]$IssueOrChange,
        [string]$Mode = "legacy"
    )

    $results = New-Object System.Collections.Generic.List[object]

    function Add-DoctorResult {
        param(
            [string]$Name,
            [scriptblock]$Check
        )

        try {
            & $Check
            $results.Add([pscustomobject]@{
                    check = $Name
                    status = "ok"
                    detail = ""
                })
        }
        catch {
            $results.Add([pscustomobject]@{
                    check = $Name
                    status = "fail"
                    detail = $_.Exception.Message
                })
        }
    }

    Add-DoctorResult -Name "git_available" -Check {
        Assert-ToolAvailable -ToolName "git"
    }
    Add-DoctorResult -Name "openspec_available" -Check {
        Assert-ToolAvailable -ToolName "openspec.cmd"
    }
    Add-DoctorResult -Name "inside_git_repo" -Check {
        $insideWorkTree = Invoke-Git -CliArgs @("rev-parse", "--is-inside-work-tree")
        if ($insideWorkTree -ne "true") {
            throw "Current path is not inside a git repository."
        }
    }
    Add-DoctorResult -Name "working_tree_clean" -Check {
        Assert-CleanWorkingTree -Reason "opsxj commands"
    }

    $toolConfig = Get-ToolConfig
    $remoteName = [string]$toolConfig.gitRemoteName
    if ([string]::IsNullOrWhiteSpace($remoteName)) {
        $remoteName = "origin"
    }

    Add-DoctorResult -Name "jira_config" -Check {
        if ([string]::IsNullOrWhiteSpace([string]$toolConfig.jiraBaseUrl) -or
            [string]::IsNullOrWhiteSpace([string]$toolConfig.jiraEmail) -or
            [string]::IsNullOrWhiteSpace([string]$toolConfig.jiraApiToken)) {
            throw "Missing Jira configuration. Set JIRA_BASE_URL, JIRA_EMAIL and JIRA_API_TOKEN."
        }
    }
    Add-DoctorResult -Name "github_token" -Check {
        if ([string]::IsNullOrWhiteSpace([string]$toolConfig.githubToken)) {
            if ($Mode -eq "noninteractive") {
                throw "Missing GITHUB_TOKEN. Token-based GitHub connection is required in -NonInteractive mode."
            }
            throw "Missing GITHUB_TOKEN. Token-based GitHub connection is required."
        }
    }
    Add-DoctorResult -Name "git_remote" -Check {
        $originUrl = Invoke-Git -CliArgs @("remote", "get-url", $remoteName) -IgnoreExitCode
        if ([string]::IsNullOrWhiteSpace($originUrl)) {
            throw "Git remote '$remoteName' is not configured."
        }
    }
    Add-DoctorResult -Name "base_branch_resolves" -Check {
        $baseBranch = Get-DefaultBaseBranch -RemoteName $remoteName -ConfiguredBaseBranch ([string]$toolConfig.gitBaseBranch)
        if ([string]::IsNullOrWhiteSpace($baseBranch)) {
            throw "Could not resolve base branch."
        }
        Invoke-Git -CliArgs @("show-ref", "--verify", "--quiet", "refs/remotes/$remoteName/$baseBranch") -IgnoreExitCode | Out-Null
        if ($LASTEXITCODE -ne 0) {
            Invoke-Git -CliArgs @("show-ref", "--verify", "--quiet", "refs/heads/$baseBranch") -IgnoreExitCode | Out-Null
            if ($LASTEXITCODE -ne 0) {
                throw "Resolved base branch '$baseBranch' does not exist locally or in '$remoteName'."
            }
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($IssueOrChange)) {
        Add-DoctorResult -Name "issue_format" -Check {
            if ($IssueOrChange -notmatch "^[A-Za-z]+-\d+$") {
                throw "Issue key must match format ABC-123."
            }
        }
        if ($IssueOrChange -match "^[A-Za-z]+-\d+$") {
            $issueKey = $IssueOrChange.ToUpperInvariant()
            Add-DoctorResult -Name "jira_issue_exists" -Check {
                $null = Get-JiraIssueData -IssueKey $issueKey
            }
        }
    }

    Write-Output "opsxj doctor report:"
    Write-Output ("execution_mode: {0}" -f $Mode)
    foreach ($item in $results) {
        if ($item.status -eq "ok") {
            Write-Output ("[ok]   {0}" -f $item.check)
        }
        else {
            Write-Output ("[fail] {0} :: {1}" -f $item.check, $item.detail)
        }
    }

    $failed = @($results | Where-Object { $_.status -eq "fail" })
    if ($failed.Count -gt 0) {
        throw "Doctor found $($failed.Count) failing check(s)."
    }

    Write-Output "Doctor passed. Environment is ready for opsxj:new / opsxj:archive."
}

function Invoke-GitHubApi {
    param(
        [string]$Method,
        [string]$Uri,
        [object]$Body,
        [string]$Token,
        [int]$TimeoutSec = 30,
        [int]$MaxAttempts = 3
    )

    $headers = Get-GitHubApiHeaders -Token $Token
    $request = @{
        Method = $Method
        Uri = $Uri
        Headers = $headers
        ErrorAction = "Stop"
    }
    # The focused OPSXJ tests replace Invoke-RestMethod with a lightweight
    # function. Do not pass cmdlet-only timeout parameters to that test seam.
    $restCommand = Get-Command Invoke-RestMethod -ErrorAction Stop
    if ($restCommand.CommandType -ne "Function") {
        $request.TimeoutSec = $TimeoutSec
    }
    if ($null -ne $Body) {
        $json = ($Body | ConvertTo-Json -Depth 10 -Compress)
        $request.Body = [System.Text.Encoding]::UTF8.GetBytes($json)
        $request.ContentType = "application/json; charset=utf-8"
    }

    $attempt = 1
    while ($attempt -le $MaxAttempts) {
        try {
            return Invoke-RestMethod @request
        }
        catch {
            $statusCode = Get-HttpStatusCodeFromException -Exception $_.Exception
            if ($null -eq $statusCode) { $statusCode = 0 }
            $transient = Test-IsTransientNetworkFailure -StatusCode $statusCode -Message $_.Exception.Message
            if ($transient -and $attempt -lt $MaxAttempts) {
                Start-Sleep -Milliseconds ([int](500 * [math]::Pow(2, $attempt - 1)))
                $attempt++
                continue
            }

            $errorCode = if ($transient) { "OPSXJ_GITHUB_TRANSIENT" } else { "OPSXJ_GITHUB_REMOTE_FAILURE" }
            throw "${errorCode}: GitHub request could not be completed (status: $statusCode). Next action: retry opsxj:orchestrate:publish -Resume after verifying GitHub availability."
        }
    }
}

function Parse-GitHubPullRequestReference {
    param([string]$PrReference)

    if ([string]::IsNullOrWhiteSpace($PrReference)) {
        return $null
    }

    $trimmed = $PrReference.Trim()
    if ($trimmed -match "^https://github\.com/(?<repo>[^/]+/[^/]+)/pull/(?<number>\d+)(?:/.*)?$") {
        return @{
            repo = [string]$Matches["repo"]
            number = [int]$Matches["number"]
        }
    }
    if ($trimmed -match "^\d+$") {
        return @{
            repo = $null
            number = [int]$trimmed
        }
    }

    return $null
}

function Get-DefaultBaseBranch {
    param(
        [string]$RemoteName,
        [string]$ConfiguredBaseBranch
    )

    function Test-GitRef {
        param([string]$RefName)
        & git show-ref --verify --quiet $RefName
        return ($LASTEXITCODE -eq 0)
    }

    if (-not [string]::IsNullOrWhiteSpace($ConfiguredBaseBranch)) {
        return $ConfiguredBaseBranch.Trim()
    }

    try {
        $remoteHead = Invoke-Git -CliArgs @("symbolic-ref", "refs/remotes/$RemoteName/HEAD")
        if ($remoteHead -match "refs/remotes/$RemoteName/(.+)$") {
            return $Matches[1]
        }
    }
    catch {
        # Fallback below
    }

    if (Test-GitRef -RefName "refs/heads/main") {
        return "main"
    }
    if (Test-GitRef -RefName "refs/heads/master") {
        return "master"
    }

    return "main"
}

function Convert-RemoteUrlToGitHubRepo {
    param([string]$RemoteUrl)

    if ([string]::IsNullOrWhiteSpace($RemoteUrl)) {
        return $null
    }

    $value = $RemoteUrl.Trim()

    if ($value -match "^git@github\.com:(?<repo>[^/]+/[^/]+?)(?:\.git)?/?$") {
        return $Matches["repo"]
    }
    if ($value -match "^https://github\.com/(?<repo>[^/]+/[^/]+?)(?:\.git)?/?$") {
        return $Matches["repo"]
    }
    if ($value -match "^ssh://git@github\.com/(?<repo>[^/]+/[^/]+?)(?:\.git)?/?$") {
        return $Matches["repo"]
    }

    return $null
}

function Resolve-GitHubRepoFromRemote {
    param([string]$RemoteName)

    $remoteUrl = Invoke-Git -CliArgs @("remote", "get-url", $RemoteName) -IgnoreExitCode
    if ([string]::IsNullOrWhiteSpace($remoteUrl)) {
        return $null
    }

    return Convert-RemoteUrlToGitHubRepo -RemoteUrl $remoteUrl
}

function Assert-GitHubPrerequisites {
    param(
        [switch]$SkipGhAuth,
        [string]$RemoteName,
        [string]$Mode = "legacy"
    )

    $toolConfig = Get-ToolConfig
    $githubToken = [string]$toolConfig.githubToken

    $ghCommand = Get-Command gh -ErrorAction SilentlyContinue
    $ghFallback = "C:\\Program Files\\GitHub CLI\\gh.exe"
    $ghExists = [bool]$ghCommand -or (Test-Path $ghFallback)

    if ($Mode -eq "noninteractive" -and [string]::IsNullOrWhiteSpace($githubToken)) {
        throw "GitHub connection requires GITHUB_TOKEN in -NonInteractive mode."
    }

    if ([string]::IsNullOrWhiteSpace($githubToken) -and -not $ghExists) {
        if (-not $SkipGhAuth) {
            throw "GitHub connection requires GITHUB_TOKEN or GitHub CLI (gh). Configure one and retry."
        }
    }

    $insideWorkTree = Invoke-Git -CliArgs @("rev-parse", "--is-inside-work-tree")
    if ($insideWorkTree -ne "true") {
        throw "Current path is not inside a git repository."
    }

    $originUrl = Invoke-Git -CliArgs @("remote", "get-url", $RemoteName) -IgnoreExitCode
    if (-not $originUrl) {
        throw "Git remote '$RemoteName' is not configured. Configure it before creating a PR."
    }

    if ($Mode -eq "noninteractive") {
        return
    }

    if (-not $SkipGhAuth -and [string]::IsNullOrWhiteSpace($githubToken)) {
        try {
            Invoke-Gh -CliArgs @("auth", "status") | Out-Null
        }
        catch {
            throw "GitHub CLI is not authenticated. Run 'gh auth login' and retry."
        }
    }
}

function Ensure-ChangeBranch {
    param([string]$BranchName)

    $currentBranch = Invoke-Git -CliArgs @("rev-parse", "--abbrev-ref", "HEAD")
    if ($currentBranch -eq $BranchName) {
        return $currentBranch
    }

    Invoke-Git -CliArgs @("show-ref", "--verify", "--quiet", "refs/heads/$BranchName") -IgnoreExitCode | Out-Null
    if ($LASTEXITCODE -eq 0) {
        Invoke-Git -CliArgs @("checkout", $BranchName) | Out-Null
    }
    else {
        Invoke-Git -CliArgs @("checkout", "-b", $BranchName) | Out-Null
    }

    return (Invoke-Git -CliArgs @("rev-parse", "--abbrev-ref", "HEAD"))
}

function Ensure-CommitForChangeArtifacts {
    param(
        [string]$ChangeName,
        [string]$CommitMessage
    )

    $changePath = "openspec/changes/$ChangeName"
    Invoke-Git -CliArgs @("add", "--", $changePath) | Out-Null

    $staged = Invoke-Git -CliArgs @("diff", "--cached", "--name-only", "--", $changePath)
    if (-not $staged) {
        return $false
    }

    Invoke-Git -CliArgs @("commit", "-m", $CommitMessage) | Out-Null
    return $true
}

function Get-ExistingPullRequest {
    param(
        [string]$BranchName,
        [string]$Repo
    )

    $toolConfig = Get-ToolConfig
    $githubToken = [string]$toolConfig.githubToken

    if (-not [string]::IsNullOrWhiteSpace($githubToken) -and -not [string]::IsNullOrWhiteSpace($Repo)) {
        $owner = ($Repo -split "/", 2)[0]
        $head = [uri]::EscapeDataString("${owner}:$BranchName")
        # A closed PR for a reused archive branch is historical evidence, not
        # a resumable publication. Reusing it would leave a new archive commit
        # without an open PR or current CI checks.
        $uri = "https://api.github.com/repos/$Repo/pulls?state=open&head=$head&per_page=1"
        $items = @(Invoke-GitHubApi -Method "Get" -Uri $uri -Token $githubToken -Body $null)
        foreach ($item in $items) {
            $url = [string]$item.html_url
            if ([string]::IsNullOrWhiteSpace($url)) {
                continue
            }

            return [pscustomobject]@{
                number = [string]$item.number
                title = [string]$item.title
                url = $url
            }
        }
        return $null
    }

    $args = @("pr", "list", "--head", $BranchName, "--state", "open", "--json", "number,title,url")
    if (-not [string]::IsNullOrWhiteSpace($Repo)) {
        $args += @("--repo", $Repo)
    }

    $json = Invoke-Gh -CliArgs $args
    if (-not $json) { return $null }

    $ghItems = @($json | ConvertFrom-Json)
    foreach ($ghItem in $ghItems) {
        $url = [string]$ghItem.url
        if ([string]::IsNullOrWhiteSpace($url)) {
            continue
        }

        return $ghItem
    }

    return $null
}

function Ensure-GitHubPullRequest {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [hashtable]$Issue,
        [string]$Mode = "legacy"
    )

    Push-Location $RepoRoot
    try {
        $toolConfig = Get-ToolConfig
        $remoteName = $toolConfig.gitRemoteName
        if (-not $remoteName) { $remoteName = "origin" }
        $githubRepo = [string]$toolConfig.githubRepo
        $githubToken = [string]$toolConfig.githubToken
        if ([string]::IsNullOrWhiteSpace($githubRepo)) {
            $githubRepo = Resolve-GitHubRepoFromRemote -RemoteName $remoteName
        }

        $fakePrUrl = [string]$env:OPSXJ_TEST_FAKE_PR_URL
        Assert-GitHubPrerequisites -SkipGhAuth:([bool]$fakePrUrl) -RemoteName $remoteName -Mode $Mode

        $branchName = Ensure-ChangeBranch -BranchName $ChangeName
        $commitTitle = "$($Issue.key): $($Issue.summary)"
        if ($commitTitle.Length -gt 120) {
            $commitTitle = $commitTitle.Substring(0, 120)
        }

        try {
            $createdCommit = Ensure-CommitForChangeArtifacts -ChangeName $ChangeName -CommitMessage $commitTitle
        }
        catch {
            throw "Unable to create commit for change artifacts. $($_.Exception.Message)"
        }

        if ($fakePrUrl) {
            $fakePrPath = Join-Path $RepoRoot "openspec\\changes\\$ChangeName\\.opsxj-pr-url.txt"
            if (Test-Path $fakePrPath) {
                return @{
                    created = $false
                    url = (Get-Content -Path $fakePrPath -Raw).Trim()
                    title = $Issue.summary
                    branch = $branchName
                    committed = $createdCommit
                }
            }

            $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
            [System.IO.File]::WriteAllText($fakePrPath, $fakePrUrl, $utf8NoBom)
            return @{
                created = $true
                url = $fakePrUrl
                title = $Issue.summary
                branch = $branchName
                committed = $createdCommit
            }
        }

        $existing = Get-ExistingPullRequest -BranchName $branchName -Repo $githubRepo
        if ($existing) {
            return @{
                created = $false
                url = [string]$existing.url
                title = [string]$existing.title
                branch = $branchName
                committed = $createdCommit
            }
        }

        if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -eq "1") {
            # Test-only escape hatch to avoid network/remote side effects in automated tests.
        }
        else {
            try {
                Invoke-Git -CliArgs @("push", "--set-upstream", $remoteName, $branchName) | Out-Null
            }
            catch {
                throw "Unable to push branch '$branchName' to remote '$remoteName'. $($_.Exception.Message)"
            }
        }

        $baseBranch = Get-DefaultBaseBranch -RemoteName $remoteName -ConfiguredBaseBranch $toolConfig.gitBaseBranch
        $prTitle = $Issue.summary
        if (-not $prTitle) { $prTitle = "Issue $($Issue.key)" }

        $bodyLines = @(
            "Generated by opsxj:new from Jira issue $($Issue.key).",
            "",
            "- Jira: $($Issue.url)",
            "- OpenSpec change: openspec/changes/$ChangeName/"
        )
        $prBody = $bodyLines -join "`n"

        try {
            if (-not [string]::IsNullOrWhiteSpace($githubToken)) {
                if ([string]::IsNullOrWhiteSpace($githubRepo)) {
                    throw "GitHub repository could not be resolved for token-based PR creation."
                }
                $uri = "https://api.github.com/repos/$githubRepo/pulls"
                $payload = @{
                    title = $prTitle
                    head = $branchName
                    base = $baseBranch
                    body = $prBody
                }
                $createdPr = Invoke-GitHubApi -Method "Post" -Uri $uri -Body $payload -Token $githubToken
                $prUrl = [string]$createdPr.html_url
            }
            else {
                $createArgs = @("pr", "create", "--base", $baseBranch, "--head", $branchName, "--title", $prTitle, "--body", $prBody)
                if (-not [string]::IsNullOrWhiteSpace($githubRepo)) {
                    $createArgs += @("--repo", $githubRepo)
                }
                $prUrl = Invoke-Gh -CliArgs $createArgs
            }
        }
        catch {
            throw "Unable to create pull request in GitHub. $($_.Exception.Message)"
        }

        if (-not $prUrl) {
            $createdPr = Get-ExistingPullRequest -BranchName $branchName -Repo $githubRepo
            if ($createdPr) {
                $prUrl = [string]$createdPr.url
            }
        }
        if (-not $prUrl) {
            throw "Pull request was created but URL could not be resolved from GitHub CLI output."
        }

        return @{
            created = $true
            url = $prUrl
            title = $prTitle
            branch = $branchName
            committed = $createdCommit
        }
    }
    finally {
        Pop-Location
    }
}

function Ensure-CommitForPaths {
    param(
        [string[]]$Paths,
        [string]$CommitMessage
    )

    if ($null -eq $Paths -or $Paths.Count -eq 0) {
        throw "At least one path is required to create a commit."
    }

    $gitArgs = @("add", "--")
    $gitArgs += $Paths
    Invoke-Git -CliArgs $gitArgs | Out-Null

    $diffArgs = @("diff", "--cached", "--name-only", "--")
    $diffArgs += $Paths
    $staged = Invoke-Git -CliArgs $diffArgs
    if (-not $staged) {
        return $false
    }

    Invoke-Git -CliArgs @("commit", "-m", $CommitMessage) | Out-Null
    return $true
}

function Ensure-CommitForWorkingTree {
    param([string]$CommitMessage)

    Invoke-Git -CliArgs @("add", "--all") | Out-Null
    $staged = Invoke-Git -CliArgs @("diff", "--cached", "--name-only")
    if ([string]::IsNullOrWhiteSpace($staged)) {
        return $false
    }

    Invoke-Git -CliArgs @("commit", "-m", $CommitMessage) | Out-Null
    return $true
}

function Get-OrchestratedRepoMarkerRelativePath {
    param(
        [string]$RepoName,
        [string]$ChangeName
    )

    $repoSlug = To-KebabCase $RepoName
    return ".opsxj/orchestrator/$repoSlug/$ChangeName.md"
}

function Write-OrchestratedRepoMarker {
    param(
        [string]$RepoRoot,
        [string]$RepoName,
        [string]$ChangeName,
        [hashtable]$Issue,
        [string]$CoordinatorRepoRoot
    )

    $relativePath = Get-OrchestratedRepoMarkerRelativePath -RepoName $RepoName -ChangeName $ChangeName
    $markerPath = Join-Path $RepoRoot $relativePath
    $markerDir = Split-Path -Parent $markerPath
    New-Item -ItemType Directory -Path $markerDir -Force | Out-Null

    $content = @(
        "# opsxj orchestrated change marker",
        "",
        "- issue: $($Issue.key)",
        "- change: $ChangeName",
        "- repo: $RepoName",
        "- orchestrator: $CoordinatorRepoRoot",
        "- jira: $($Issue.url)",
        "- created: $(Get-Date -Format 'yyyy-MM-ddTHH:mm:ssK')"
    ) -join "`n"

    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($markerPath, $content, $utf8NoBom)

    return $relativePath
}

function Get-OrchestratedManagedWorktreeRoot {
    param(
        [string]$WorkspaceRoot,
        [string]$IssueKey
    )

    return (Join-Path $WorkspaceRoot ".tmp\opsxj")
}

function Get-OrchestratedRepoWorktreePath {
    param(
        [string]$WorkspaceRoot,
        [string]$RepoName,
        [string]$ChangeName,
        [string]$IssueKey
    )

    $worktreeRoot = Get-OrchestratedManagedWorktreeRoot -WorkspaceRoot $WorkspaceRoot -IssueKey $IssueKey
    $issueSlug = if ([string]::IsNullOrWhiteSpace($IssueKey)) { "unknown" } else { (To-KebabCase $IssueKey) }
    if ($issueSlug.Length -gt 8) { $issueSlug = $issueSlug.Substring(0, 8).Trim("-") }
    $repoSlug = To-KebabCase $RepoName
    if ($repoSlug.Length -gt 8) { $repoSlug = $repoSlug.Substring(0, 8).Trim("-") }
    $changeSlug = $ChangeName
    if ($changeSlug.Length -gt 12) { $changeSlug = $changeSlug.Substring(0, 12).Trim("-") }
    return (Join-Path $worktreeRoot ("{0}-{1}-{2}" -f $issueSlug, $repoSlug, $changeSlug))
}

function Get-OrchestratedWorktreeMetadataPath {
    param(
        [string]$CoordinatorRepoRoot,
        [string]$IssueKey,
        [string]$RepoName
    )

    $issueSlug = if ([string]::IsNullOrWhiteSpace($IssueKey)) { "unknown" } else { $IssueKey.ToLowerInvariant() }
    $repoSlug = To-KebabCase $RepoName
    $metadataRoot = Join-Path $CoordinatorRepoRoot (".opsxj\orchestrator\worktrees\{0}" -f $issueSlug)
    New-Item -ItemType Directory -Path $metadataRoot -Force | Out-Null
    return (Join-Path $metadataRoot ("{0}.json" -f $repoSlug))
}

function Get-OrchestratedWorktreeMetadataRoot {
    param(
        [string]$CoordinatorRepoRoot,
        [string]$IssueKey
    )

    $issueSlug = if ([string]::IsNullOrWhiteSpace($IssueKey)) { "unknown" } else { $IssueKey.ToLowerInvariant() }
    return (Join-Path $CoordinatorRepoRoot (".opsxj\orchestrator\worktrees\{0}" -f $issueSlug))
}

function Read-OrchestratedWorktreeMetadata {
    param([string]$MetadataPath)

    if (-not (Test-Path -LiteralPath $MetadataPath)) {
        return $null
    }

    $raw = Get-Content -LiteralPath $MetadataPath -Raw
    if ([string]::IsNullOrWhiteSpace($raw)) {
        return $null
    }

    return ($raw | ConvertFrom-Json)
}

function Write-OrchestratedWorktreeMetadata {
    param(
        [string]$MetadataPath,
        [hashtable]$Metadata
    )

    $metadataDir = Split-Path -Parent $MetadataPath
    New-Item -ItemType Directory -Path $metadataDir -Force | Out-Null
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($MetadataPath, (($Metadata | ConvertTo-Json -Depth 8)), $utf8NoBom)
}

function Remove-ItemIfExists {
    param([string]$Path)

    if ([string]::IsNullOrWhiteSpace($Path)) {
        return $false
    }
    if (-not (Test-Path -LiteralPath $Path)) {
        return $false
    }

    Remove-Item -LiteralPath $Path -Recurse -Force -ErrorAction SilentlyContinue
    return (-not (Test-Path -LiteralPath $Path))
}

function Remove-DirectoryIfEmpty {
    param([string]$Path)

    if ([string]::IsNullOrWhiteSpace($Path)) {
        return
    }
    if (-not (Test-Path -LiteralPath $Path)) {
        return
    }

    $items = @(Get-ChildItem -LiteralPath $Path -Force -ErrorAction SilentlyContinue)
    if ($items.Count -eq 0) {
        Remove-Item -LiteralPath $Path -Force -ErrorAction SilentlyContinue
    }
}

function Remove-OrchestratedIssueArtifacts {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeName
    )

    if ([string]::IsNullOrWhiteSpace($IssueKey)) {
        return @{
            worktreesRemoved = 0
            metadataRemoved = 0
            logsRemoved = 0
            locksRemoved = 0
        }
    }

    $worktreesRemoved = 0
    $metadataRemoved = 0
    $logsRemoved = 0
    $locksRemoved = 0

    $metadataRoot = Get-OrchestratedWorktreeMetadataRoot -CoordinatorRepoRoot $RepoRoot -IssueKey $IssueKey
    if (Test-Path -LiteralPath $metadataRoot) {
        $metadataFiles = @(Get-ChildItem -LiteralPath $metadataRoot -Filter *.json -File -ErrorAction SilentlyContinue)
        foreach ($metadataFile in $metadataFiles) {
            $metadata = Read-OrchestratedWorktreeMetadata -MetadataPath $metadataFile.FullName
            if ($null -ne $metadata) {
                $targetRepoRoot = [string]$metadata.repoRoot
                $worktreePath = [string]$metadata.worktreePath
                if (-not [string]::IsNullOrWhiteSpace($targetRepoRoot) -and -not [string]::IsNullOrWhiteSpace($worktreePath)) {
                    if (Test-OrchestratedGitWorktreeRegistered -RepoRoot $targetRepoRoot -WorktreePath $worktreePath) {
                        Invoke-GitAtRepoRoot -RepoRoot $targetRepoRoot -CliArgs @("worktree", "remove", "--force", $worktreePath) -IgnoreExitCode | Out-Null
                    }
                    if (Remove-ItemIfExists -Path $worktreePath) {
                        $worktreesRemoved++
                    }
                }
            }

            if (Remove-ItemIfExists -Path $metadataFile.FullName) {
                $metadataRemoved++
            }
        }

        Remove-DirectoryIfEmpty -Path $metadataRoot
        $metadataParent = Split-Path -Parent $metadataRoot
        Remove-DirectoryIfEmpty -Path $metadataParent
        $metadataGrandParent = Split-Path -Parent $metadataParent
        Remove-DirectoryIfEmpty -Path $metadataGrandParent
    }

    $issueLogPath = Join-Path $RepoRoot ("openspec\logs\{0}.log.jsonl" -f $IssueKey.ToUpperInvariant())
    if (Remove-ItemIfExists -Path $issueLogPath) {
        $logsRemoved++
    }

    $issueLockPath = Get-IssueLockPath -RepoRoot $RepoRoot -IssueKey $IssueKey
    if (Remove-ItemIfExists -Path $issueLockPath) {
        $locksRemoved++
    }

    $managedWorktreeRoot = Get-OrchestratedManagedWorktreeRoot -WorkspaceRoot (Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot) -IssueKey $IssueKey
    Remove-DirectoryIfEmpty -Path $managedWorktreeRoot
    $tmpRoot = Split-Path -Parent $managedWorktreeRoot
    Remove-DirectoryIfEmpty -Path $tmpRoot

    return @{
        worktreesRemoved = $worktreesRemoved
        metadataRemoved = $metadataRemoved
        logsRemoved = $logsRemoved
        locksRemoved = $locksRemoved
    }
}

function Get-OrchestratedRepoCheckoutState {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $currentBranch = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "--abbrev-ref", "HEAD")
    $dirtyOutput = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("status", "--porcelain")
    $dirtyLines = @()
    if (-not [string]::IsNullOrWhiteSpace($dirtyOutput)) {
        $dirtyLines = @($dirtyOutput -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    }
    $effectiveDirty = @(Get-EffectiveDirtyLines -DirtyLines $dirtyLines)

    $reasons = New-Object System.Collections.Generic.List[string]
    $isDetached = ($currentBranch -eq "HEAD")
    if ($isDetached) { $reasons.Add("detached_head") }
    if ($effectiveDirty.Count -gt 0) { $reasons.Add("dirty_worktree") }
    if (-not $isDetached -and $currentBranch -ne $ChangeName) { $reasons.Add("branch_in_use") }

    return [pscustomobject]@{
        currentBranch = [string]$currentBranch
        isDetached = [bool]$isDetached
        effectiveDirty = @($effectiveDirty)
        requiresIsolation = [bool]($reasons.Count -gt 0)
        canPreparePrimaryCheckout = [bool](-not $isDetached -and $effectiveDirty.Count -eq 0)
        canUsePrimaryCheckout = [bool](-not $isDetached -and $effectiveDirty.Count -eq 0 -and $currentBranch -eq $ChangeName)
        reasons = @($reasons.ToArray())
    }
}

function Test-OrchestratedSafeCleanupPath {
    param([string]$RelativePath)

    if ([string]::IsNullOrWhiteSpace($RelativePath)) {
        return $false
    }

    $normalized = $RelativePath.Replace('/', '\').Trim()
    return (
        $normalized -match '(^|\\)(obj|bin)(\\|$)' -or
        $normalized -match '^\.tmp\\opsxj(\\|$)' -or
        $normalized -match '^DocuArchi\.Api\.opsxj-check(\\|$)'
    )
}

function Try-Cleanup-OrchestratedPrimaryCheckoutSafeArtifacts {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $checkoutState = Get-OrchestratedRepoCheckoutState -RepoRoot $RepoRoot -ChangeName $ChangeName
    if (-not ($checkoutState.reasons -contains "dirty_worktree")) {
        return $checkoutState
    }

    $currentBranch = [string]$checkoutState.currentBranch
    if ($currentBranch -ne "main" -and $currentBranch -ne $ChangeName) {
        return $checkoutState
    }

    $trackedPaths = New-Object System.Collections.Generic.List[string]
    $untrackedPaths = New-Object System.Collections.Generic.List[string]
    foreach ($line in @($checkoutState.effectiveDirty)) {
        if ($line -notmatch '^(?<status>.{2})\s+(?<path>.+)$') {
            return $checkoutState
        }

        $status = [string]$Matches["status"]
        $path = ([string]$Matches["path"]).Trim()
        if ($path.StartsWith('"') -and $path.EndsWith('"')) {
            $path = $path.Substring(1, $path.Length - 2)
        }

        if (-not (Test-OrchestratedSafeCleanupPath -RelativePath $path)) {
            return $checkoutState
        }

        if ($status -eq "??") {
            $untrackedPaths.Add($path)
        }
        else {
            $trackedPaths.Add($path)
        }
    }

    if ($trackedPaths.Count -eq 0 -and $untrackedPaths.Count -eq 0) {
        return $checkoutState
    }

    Push-Location $RepoRoot
    try {
        if ($trackedPaths.Count -gt 0) {
            Invoke-Git -CliArgs @("restore", "--source=HEAD", "--staged", "--worktree", "--") + @($trackedPaths.ToArray()) | Out-Null
        }

        foreach ($relativePath in $untrackedPaths) {
            $fullPath = Join-Path $RepoRoot $relativePath
            if (Test-Path -LiteralPath $fullPath) {
                Remove-Item -LiteralPath $fullPath -Recurse -Force -ErrorAction SilentlyContinue
            }
        }
    }
    finally {
        Pop-Location
    }

    return (Get-OrchestratedRepoCheckoutState -RepoRoot $RepoRoot -ChangeName $ChangeName)
}

function Try-Prepare-OrchestratedPrimaryCheckout {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    Push-Location $RepoRoot
    try {
        Ensure-ChangeBranch -BranchName $ChangeName | Out-Null
        $preparedState = Get-OrchestratedRepoCheckoutState -RepoRoot $RepoRoot -ChangeName $ChangeName
        if (-not $preparedState.canUsePrimaryCheckout) {
            throw "Primary checkout could not be prepared for branch '$ChangeName'."
        }

        return $preparedState
    }
    catch {
        return $null
    }
    finally {
        Pop-Location
    }
}

function Test-OrchestratedGitWorktreeRegistered {
    param(
        [string]$RepoRoot,
        [string]$WorktreePath
    )

    if ([string]::IsNullOrWhiteSpace($WorktreePath)) {
        return $false
    }

    $normalizedTarget = [System.IO.Path]::GetFullPath($WorktreePath).TrimEnd('\', '/')
    $raw = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("worktree", "list", "--porcelain") -IgnoreExitCode
    if ([string]::IsNullOrWhiteSpace($raw)) {
        return $false
    }

    $lines = @($raw -split "`r?`n")
    foreach ($line in $lines) {
        if ($line -notmatch "^worktree\s+(?<path>.+)$") { continue }
        $candidate = [System.IO.Path]::GetFullPath([string]$Matches["path"]).TrimEnd('\', '/')
        if ($candidate.Equals($normalizedTarget, [System.StringComparison]::OrdinalIgnoreCase)) {
            return $true
        }
    }

    return $false
}

function Ensure-OrchestratedRepoWorktree {
    param(
        [string]$WorkspaceRoot,
        [string]$RepoName,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$CoordinatorRepoRoot,
        [string]$TargetRepoRoot,
        [pscustomobject]$CheckoutState
    )

    $metadataPath = Get-OrchestratedWorktreeMetadataPath -CoordinatorRepoRoot $CoordinatorRepoRoot -IssueKey $IssueKey -RepoName $RepoName
    $metadata = Read-OrchestratedWorktreeMetadata -MetadataPath $metadataPath
    if ($null -ne $metadata -and -not [string]::IsNullOrWhiteSpace([string]$metadata.worktreePath)) {
        $existingPath = [string]$metadata.worktreePath
        if ((Test-Path -LiteralPath $existingPath) -and
            (Test-OrchestratedGitWorktreeRegistered -RepoRoot $TargetRepoRoot -WorktreePath $existingPath)) {
            Write-OrchestratedWorktreeMetadata -MetadataPath $metadataPath -Metadata @{
                issueKey = $IssueKey
                repo = $RepoName
                repoRoot = $TargetRepoRoot
                changeName = $ChangeName
                worktreePath = $existingPath
                createdUtc = [string]$metadata.createdUtc
                lastUsedUtc = [DateTime]::UtcNow.ToString("o")
                checkoutState = @{
                    currentBranch = [string]$CheckoutState.currentBranch
                    reasons = @($CheckoutState.reasons)
                }
            }
            return [pscustomobject]@{
                worktreePath = $existingPath
                metadataPath = $metadataPath
                reused = $true
                created = $false
            }
        }

        Invoke-GitAtRepoRoot -RepoRoot $TargetRepoRoot -CliArgs @("worktree", "prune") -IgnoreExitCode | Out-Null
    }

    $worktreeRoot = Get-OrchestratedManagedWorktreeRoot -WorkspaceRoot $WorkspaceRoot -IssueKey $IssueKey
    New-Item -ItemType Directory -Path $worktreeRoot -Force | Out-Null
    $worktreePath = Get-OrchestratedRepoWorktreePath -WorkspaceRoot $WorkspaceRoot -RepoName $RepoName -ChangeName $ChangeName -IssueKey $IssueKey
    if ((Test-Path -LiteralPath $worktreePath) -and
        (-not (Test-OrchestratedGitWorktreeRegistered -RepoRoot $TargetRepoRoot -WorktreePath $worktreePath))) {
        $worktreePath = "{0}-{1}" -f $worktreePath, ([DateTime]::UtcNow.ToString("yyyyMMddHHmmss"))
    }

    Invoke-GitAtRepoRoot -RepoRoot $TargetRepoRoot -CliArgs @("worktree", "add", "--detach", $worktreePath, "HEAD") | Out-Null
    Write-OrchestratedWorktreeMetadata -MetadataPath $metadataPath -Metadata @{
        issueKey = $IssueKey
        repo = $RepoName
        repoRoot = $TargetRepoRoot
        changeName = $ChangeName
        worktreePath = $worktreePath
        createdUtc = [DateTime]::UtcNow.ToString("o")
        lastUsedUtc = [DateTime]::UtcNow.ToString("o")
        checkoutState = @{
            currentBranch = [string]$CheckoutState.currentBranch
            reasons = @($CheckoutState.reasons)
        }
    }

    return [pscustomobject]@{
        worktreePath = $worktreePath
        metadataPath = $metadataPath
        reused = $false
        created = $true
    }
}

function Resolve-OrchestratedRepoExecutionContext {
    param(
        [string]$WorkspaceRoot,
        [string]$RepoName,
        [string]$ChangeName,
        [hashtable]$Issue,
        [string]$CoordinatorRepoRoot
    )

    # The coordinator can be a nested worktree below the workspace root. Its
    # active change branch must be reused for the final integration PR instead
    # of resolving the parent checkout and attempting to attach that same
    # branch in a second worktree.
    $targetRepoRoot = if ($RepoName -eq "DocuArchiCore" -and -not [string]::IsNullOrWhiteSpace($CoordinatorRepoRoot)) {
        $CoordinatorRepoRoot
    }
    else {
        Resolve-RepoRootForCatalogName -WorkspaceRoot $WorkspaceRoot -RepoName $RepoName
    }
    $checkoutState = Get-OrchestratedRepoCheckoutState -RepoRoot $targetRepoRoot -ChangeName $ChangeName
    if ($checkoutState.requiresIsolation) {
        $cleanupState = Try-Cleanup-OrchestratedPrimaryCheckoutSafeArtifacts -RepoRoot $targetRepoRoot -ChangeName $ChangeName
        if ($null -ne $cleanupState) {
            $checkoutState = $cleanupState
        }
    }
    if ($checkoutState.canUsePrimaryCheckout) {
        return [pscustomobject]@{
            repoRoot = $targetRepoRoot
            executionRoot = $targetRepoRoot
            mode = "primary"
            checkoutState = $checkoutState
            metadataPath = $null
            reused = $false
            created = $false
        }
    }

    if ($checkoutState.canPreparePrimaryCheckout) {
        $preparedState = Try-Prepare-OrchestratedPrimaryCheckout -RepoRoot $targetRepoRoot -ChangeName $ChangeName
        if ($null -ne $preparedState) {
            return [pscustomobject]@{
                repoRoot = $targetRepoRoot
                executionRoot = $targetRepoRoot
                mode = "primary"
                checkoutState = $preparedState
                metadataPath = $null
                reused = $false
                created = $false
            }
        }
    }

    $worktree = Ensure-OrchestratedRepoWorktree -WorkspaceRoot $WorkspaceRoot -RepoName $RepoName -ChangeName $ChangeName -IssueKey ([string]$Issue.key) -CoordinatorRepoRoot $CoordinatorRepoRoot -TargetRepoRoot $targetRepoRoot -CheckoutState $checkoutState
    return [pscustomobject]@{
        repoRoot = $targetRepoRoot
        executionRoot = [string]$worktree.worktreePath
        mode = "worktree"
        checkoutState = $checkoutState
        metadataPath = [string]$worktree.metadataPath
        reused = [bool]$worktree.reused
        created = [bool]$worktree.created
    }
}

function Get-FakePullRequestUrlForRepo {
    param([string]$RepoName)

    $repoSlug = (To-KebabCase $RepoName).Replace("-", "_").ToUpperInvariant()
    $repoSpecific = [Environment]::GetEnvironmentVariable("OPSXJ_TEST_FAKE_PR_URL_$repoSlug")
    if (-not [string]::IsNullOrWhiteSpace($repoSpecific)) {
        return $repoSpecific.Trim()
    }

    return [string]$env:OPSXJ_TEST_FAKE_PR_URL
}

function Ensure-RepoMarkerPullRequest {
    param(
        [string]$RepoRoot,
        [string]$RepoName,
        [string]$BranchName,
        [hashtable]$Issue,
        [string]$MarkerRelativePath,
        [string]$Mode = "legacy"
    )

    Push-Location $RepoRoot
    try {
        $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
        $remoteName = [string]$repoContext.remoteName
        $githubRepo = [string]$repoContext.githubRepo
        $baseBranch = [string]$repoContext.baseBranch
        $toolConfig = Get-ToolConfig
        $githubToken = [string]$toolConfig.githubToken
        $fakePrUrl = Get-FakePullRequestUrlForRepo -RepoName $RepoName

        Assert-GitHubPrerequisites -SkipGhAuth:([bool]$fakePrUrl) -RemoteName $remoteName -Mode $Mode

        $existing = Get-ExistingPullRequest -BranchName $BranchName -Repo $githubRepo
        if ($existing) {
            return @{
                created = $false
                url = [string]$existing.url
                title = [string]$existing.title
                branch = $BranchName
                committed = $false
            }
        }

        $commitTitle = "$($Issue.key): orchestrate $RepoName"
        if ($commitTitle.Length -gt 120) {
            $commitTitle = $commitTitle.Substring(0, 120)
        }
        $createdCommit = Ensure-CommitForPaths -Paths @($MarkerRelativePath) -CommitMessage $commitTitle

        if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -ne "1") {
            Invoke-Git -CliArgs @("push", $remoteName, ("HEAD:refs/heads/{0}" -f $BranchName)) | Out-Null
        }

        if ($fakePrUrl) {
            return @{
                created = $true
                url = $fakePrUrl
                title = $Issue.summary
                branch = $BranchName
                committed = $createdCommit
            }
        }

        $prTitle = $Issue.summary
        if (-not $prTitle) { $prTitle = "Issue $($Issue.key)" }
        $prBody = @(
            "Generated by opsxj:orchestrate:new from Jira issue $($Issue.key).",
            "",
            "- Jira: $($Issue.url)",
            "- Orchestrated repo marker: $MarkerRelativePath"
        ) -join "`n"

        if (-not [string]::IsNullOrWhiteSpace($githubToken)) {
            if ([string]::IsNullOrWhiteSpace($githubRepo)) {
                throw "GitHub repository could not be resolved for token-based PR creation."
            }
            $createdPr = Invoke-GitHubApi -Method "Post" -Uri "https://api.github.com/repos/$githubRepo/pulls" -Body @{
                title = $prTitle
                head = $BranchName
                base = $baseBranch
                body = $prBody
            } -Token $githubToken
            $prUrl = [string]$createdPr.html_url
        }
        else {
            $createArgs = @("pr", "create", "--base", $baseBranch, "--head", $BranchName, "--title", $prTitle, "--body", $prBody)
            if (-not [string]::IsNullOrWhiteSpace($githubRepo)) {
                $createArgs += @("--repo", $githubRepo)
            }
            $prUrl = Invoke-Gh -CliArgs $createArgs
        }

        if (-not $prUrl) {
            $createdPr = Get-ExistingPullRequest -BranchName $BranchName -Repo $githubRepo
            if ($createdPr) {
                $prUrl = [string]$createdPr.url
            }
        }
        if (-not $prUrl) {
            throw "Pull request was created but URL could not be resolved from GitHub."
        }

        return @{
            created = $true
            url = $prUrl
            title = $prTitle
            branch = $BranchName
            committed = $createdCommit
        }
    }
    finally {
        Pop-Location
    }
}

function Get-OrchestrationStatePath {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    return (Join-Path $RepoRoot ("openspec\changes\{0}\orchestration-state.json" -f $ChangeName))
}

function Get-OrchestrationStatePropertyValue {
    param(
        [object]$Object,
        [string]$Name,
        [object]$DefaultValue = $null
    )

    if ($null -eq $Object) { return $DefaultValue }
    $property = $Object.PSObject.Properties[$Name]
    if ($null -eq $property -or $null -eq $property.Value) { return $DefaultValue }
    Write-Output -NoEnumerate $property.Value
}

function New-RequiredLocalDeliveryPolicy {
    param([string]$RepoRoot)
    $worktreeListing = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @('worktree', 'list', '--porcelain')
    $primaryLine = ($worktreeListing -split "`r?`n")[0]
    $primaryRoot = [IO.Path]::GetFullPath(($primaryLine -replace '^worktree ', ''))
    $canonicalHelper = Join-Path $PSScriptRoot 'local-delivery.cjs'
    $canCanonicalize = (Test-Path -LiteralPath $canonicalHelper) -and ($null -ne (Get-Command node -ErrorAction SilentlyContinue))
    if ($canCanonicalize) {
        $canonicalRaw = (& node $canonicalHelper 'canonical-path' $primaryRoot | Out-String)
        if ($LASTEXITCODE -ne 0) { throw 'OPSXJ_LOCAL_DELIVERY_WORKSPACE_IDENTITY_INVALID: cannot resolve primary checkout.' }
        $primaryRoot = [string](($canonicalRaw | ConvertFrom-Json).path)
    }
    $commonDirectory = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @('rev-parse', '--git-common-dir')
    if (-not [IO.Path]::IsPathRooted($commonDirectory)) { $commonDirectory = Join-Path $RepoRoot $commonDirectory }
    $bindingDirectory = Join-Path ([IO.Path]::GetFullPath($commonDirectory)) 'opsxj/local-delivery'
    $bindingPath = Join-Path $bindingDirectory 'workspace.json'
    if (-not (Test-Path -LiteralPath $bindingPath)) {
        New-Item -ItemType Directory -Path $bindingDirectory -Force | Out-Null
        $binding = @{ schemaVersion = '1.0'; root = $primaryRoot }
        [IO.File]::WriteAllText($bindingPath, ($binding | ConvertTo-Json), (New-Object Text.UTF8Encoding($false)))
    }
    else {
        $binding = Get-Content -LiteralPath $bindingPath -Raw | ConvertFrom-Json
        $registeredRoot = [IO.Path]::GetFullPath([string]$binding.root)
        if ($canCanonicalize) {
            $registeredRaw = (& node $canonicalHelper 'canonical-path' $registeredRoot | Out-String)
            if ($LASTEXITCODE -ne 0) { throw 'OPSXJ_LOCAL_DELIVERY_WORKSPACE_IDENTITY_INVALID: cannot resolve registered checkout.' }
            $registeredRoot = [string](($registeredRaw | ConvertFrom-Json).path)
        }
        if ($registeredRoot -ne $primaryRoot) { throw 'OPSXJ_LOCAL_DELIVERY_WORKSPACE_MISMATCH: primary workspace binding changed.' }
    }
    return [pscustomobject]@{
        schemaVersion = "1.0"
        policy = "required"
        destination = "catalog_primary_checkouts"
        development = "pending"
        final = "pending"
    }
}

function Invoke-LocalDeliveryCheckpoint {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeRoot = "",
        [ValidateSet("development", "final")][string]$Stage = "final",
        [ValidateSet("deliver", "verify", "close-check")][string]$Operation = "verify",
        [switch]$AllowPending
    )
    $helperPath = Join-Path $PSScriptRoot "local-delivery.cjs"
    $result = $null
    if (Test-Path -LiteralPath $helperPath) {
        if ($Operation -eq "deliver") { $script:OpsxjLocalDeliveryAttempted = $true }
        $arguments = @($helperPath, $Operation, $RepoRoot, $IssueKey, $Stage)
        if (-not [string]::IsNullOrWhiteSpace($ChangeRoot)) { $arguments += $ChangeRoot }
        $raw = (& node @arguments | Out-String)
        $checkpointExitCode = $LASTEXITCODE
        try { $result = $raw | ConvertFrom-Json } catch { $result = $null }
        if ($checkpointExitCode -eq 0 -and $null -ne $result -and ([string]$result.state -eq "verified" -or ($Operation -eq "close-check" -and [string]$result.state -eq "not_required"))) { return $result }
    }
    if ($null -eq $result) {
        $result = [pscustomobject]@{ state = "local_delivery_pending"; errorCode = "OPSXJ_LOCAL_DELIVERY_HELPER_UNAVAILABLE" }
    }
    if ($AllowPending) { return $result }
    throw ("OPSXJ_LOCAL_DELIVERY_PENDING: local_delivery_pending [{0}]. Next action: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:local-delivery -- {1} -Stage {2} -NonInteractive. Preserve local backups when resolving conflicts." -f [string]$result.errorCode, $IssueKey, $Stage)
}

function Add-OrchestrationStateCompatibilityShape {
    param(
        [object]$State,
        [string]$StatePath = ""
    )

    if ($null -eq $State) {
        throw "OPSXJ_STATE_INVALID: orchestration state is empty. Next action: regenerate the state with opsxj:orchestrate:new."
    }

    $schemaVersion = [string](Get-OrchestrationStatePropertyValue -Object $State -Name "schemaVersion")
    if ($schemaVersion -eq "1.0") {
        if ($null -eq $State.PSObject.Properties["dependencyResolution"]) {
            $State | Add-Member -NotePropertyName "dependencyResolution" -NotePropertyValue ([pscustomobject]@{
                    schemaVersion = "1.0"
                    resolvedAtUtc = ""
                    source = "legacy_state_1_0"
                    entries = @()
                })
        }
        $State.schemaVersion = "1.1"
        return $State
    }

    if ($schemaVersion -ne "1.1") {
        throw "OPSXJ_STATE_SCHEMA_UNSUPPORTED: expected schemaVersion '1.0' or '1.1' at '$StatePath'. Next action: migrate or regenerate orchestration-state.json."
    }

    $localDelivery = Get-OrchestrationStatePropertyValue -Object $State -Name "localDelivery"
    if ($null -ne $localDelivery -and ([string]$localDelivery.schemaVersion -ne "1.0" -or [string]$localDelivery.policy -ne "required")) {
        throw "OPSXJ_LOCAL_DELIVERY_POLICY_INVALID: local delivery cannot be disabled."
    }

    return $State
}

function Assert-DependencyResolution {
    param(
        [object]$DependencyResolution,
        [string]$StatePath = ""
    )

    if ($null -eq $DependencyResolution) {
        throw "OPSXJ_STATE_INVALID: dependencyResolution is missing at '$StatePath'. Next action: regenerate orchestration-state.json."
    }

    foreach ($requiredProperty in @("schemaVersion", "resolvedAtUtc", "source", "entries")) {
        if ($null -eq (Get-OrchestrationStatePropertyValue -Object $DependencyResolution -Name $requiredProperty)) {
            throw "OPSXJ_STATE_INVALID: dependencyResolution is missing '$requiredProperty' at '$StatePath'. Next action: repair orchestration-state.json."
        }
    }

    if ([string](Get-OrchestrationStatePropertyValue -Object $DependencyResolution -Name "schemaVersion") -ne "1.0") {
        throw "OPSXJ_STATE_INVALID: dependencyResolution has unsupported schemaVersion at '$StatePath'. Next action: regenerate orchestration-state.json."
    }

    foreach ($entry in @($DependencyResolution.entries)) {
        foreach ($requiredProperty in @("repo", "purpose", "selection", "remote", "sha", "pr", "reasonCode")) {
            if ($null -eq (Get-OrchestrationStatePropertyValue -Object $entry -Name $requiredProperty)) {
                throw "OPSXJ_STATE_INVALID: dependencyResolution entry is missing '$requiredProperty' at '$StatePath'. Next action: repair orchestration-state.json."
            }
        }

        $selection = [string](Get-OrchestrationStatePropertyValue -Object $entry -Name "selection")
        if ($selection -notin @("merged_base", "declared_pr")) {
            throw "OPSXJ_STATE_INVALID: dependencyResolution entry has unsupported selection '$selection' at '$StatePath'. Next action: repair orchestration-state.json."
        }
        if ([string](Get-OrchestrationStatePropertyValue -Object $entry -Name "sha") -notmatch "^[0-9a-fA-F]{40}$") {
            throw "OPSXJ_STATE_INVALID: dependencyResolution entry has invalid SHA at '$StatePath'. Next action: repair orchestration-state.json."
        }
    }
}

function Assert-OrchestrationState {
    param(
        [object]$State,
        [string]$StatePath = ""
    )

    if ($null -eq $State) {
        throw "OPSXJ_STATE_INVALID: orchestration state is empty. Next action: regenerate the state with opsxj:orchestrate:new."
    }

    $schemaVersion = [string](Get-OrchestrationStatePropertyValue -Object $State -Name "schemaVersion")
    if ($schemaVersion -ne "1.1") {
        throw "OPSXJ_STATE_SCHEMA_UNSUPPORTED: expected schemaVersion '1.1' at '$StatePath'. Next action: migrate or regenerate orchestration-state.json."
    }

    foreach ($requiredProperty in @("issueKey", "changeName", "phase", "updatedAtUtc", "repos", "archive")) {
        $value = Get-OrchestrationStatePropertyValue -Object $State -Name $requiredProperty
        if ($null -eq $value -or (($value -is [string]) -and [string]::IsNullOrWhiteSpace([string]$value))) {
            throw "OPSXJ_STATE_INVALID: required property '$requiredProperty' is missing at '$StatePath'. Next action: repair orchestration-state.json."
        }
    }

    $allowedRepoStates = @("planned", "pr_created", "waiting_dependencies", "ci_pending", "ci_failed", "ready_to_merge", "merged", "blocked", "not_required")
    foreach ($repo in @($State.repos)) {
        $repoName = [string](Get-OrchestrationStatePropertyValue -Object $repo -Name "name")
        if ([string]::IsNullOrWhiteSpace($repoName)) {
            throw "OPSXJ_STATE_INVALID: a repo without name was found at '$StatePath'. Next action: repair orchestration-state.json."
        }

        foreach ($requiredProperty in @("impact", "impactType", "dependsOn", "branch", "pr", "validation", "merge")) {
            if ($null -eq (Get-OrchestrationStatePropertyValue -Object $repo -Name $requiredProperty)) {
                throw "OPSXJ_STATE_INVALID: repo '$repoName' is missing '$requiredProperty' at '$StatePath'. Next action: repair orchestration-state.json."
            }
        }

        $prState = [string](Get-OrchestrationStatePropertyValue -Object (Get-OrchestrationStatePropertyValue -Object $repo -Name "pr") -Name "state")
        if ($allowedRepoStates -notcontains $prState) {
            throw "OPSXJ_STATE_INVALID: repo '$repoName' has unsupported PR state '$prState'. Next action: repair orchestration-state.json."
        }
    }

    $archive = Get-OrchestrationStatePropertyValue -Object $State -Name "archive"
    foreach ($requiredProperty in @("state", "prUrl", "commitSha")) {
        if ($null -eq (Get-OrchestrationStatePropertyValue -Object $archive -Name $requiredProperty)) {
            throw "OPSXJ_STATE_INVALID: archive is missing '$requiredProperty' at '$StatePath'. Next action: repair orchestration-state.json."
        }
    }

    $archiveState = [string](Get-OrchestrationStatePropertyValue -Object $archive -Name "state")
    $allowedArchiveStates = @("not_started", "prepared", "archive_pr_pending", "ci_pending", "ready_to_merge", "remote_verification_pending", "completed")
    if ($allowedArchiveStates -notcontains $archiveState) {
        throw "OPSXJ_STATE_INVALID: archive has unsupported state '$archiveState' at '$StatePath'. Next action: repair orchestration-state.json."
    }
    if ($archiveState -ne "not_started") {
        foreach ($requiredProperty in @("worktreePath", "branch", "prNumber", "archiveCommitSha", "preparedAtUtc", "remoteVerifiedAtUtc")) {
            if ($null -eq (Get-OrchestrationStatePropertyValue -Object $archive -Name $requiredProperty)) {
                throw "OPSXJ_STATE_INVALID: archive is missing '$requiredProperty' at '$StatePath'. Next action: repair orchestration-state.json."
            }
        }
    }

    Assert-DependencyResolution -DependencyResolution (Get-OrchestrationStatePropertyValue -Object $State -Name "dependencyResolution") -StatePath $StatePath
}

function Read-OrchestrationState {
    param([string]$StatePath)

    if (-not (Test-Path -LiteralPath $StatePath)) {
        return $null
    }

    try {
        $raw = Get-Content -LiteralPath $StatePath -Raw -ErrorAction Stop
        $state = $raw | ConvertFrom-Json -ErrorAction Stop
    }
    catch {
        throw "OPSXJ_STATE_INVALID: invalid JSON at '$StatePath'. Next action: repair or remove the state before re-running orchestrate:new."
    }

    $compatibleState = Add-OrchestrationStateCompatibilityShape -State $state -StatePath $StatePath
    Assert-OrchestrationState -State $compatibleState -StatePath $StatePath
    return $compatibleState
}

function Write-OrchestrationStateAtomically {
    param(
        [string]$StatePath,
        [object]$State
    )

    Assert-OrchestrationState -State $State -StatePath $StatePath
    $directory = Split-Path -Parent $StatePath
    if (-not (Test-Path -LiteralPath $directory)) {
        New-Item -ItemType Directory -Path $directory -Force | Out-Null
    }

    $tempPath = Join-Path $directory (([System.IO.Path]::GetRandomFileName()) + ".tmp")
    $backupPath = $tempPath + ".bak"
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    try {
        $json = $State | ConvertTo-Json -Depth 12
        [System.IO.File]::WriteAllText($tempPath, $json, $utf8NoBom)
        if (Test-Path -LiteralPath $StatePath) {
            [System.IO.File]::Replace($tempPath, $StatePath, $backupPath, $true)
        }
        else {
            [System.IO.File]::Move($tempPath, $StatePath)
        }
    }
    finally {
        if (Test-Path -LiteralPath $tempPath) {
            Remove-Item -LiteralPath $tempPath -Force -ErrorAction SilentlyContinue
        }
        if (Test-Path -LiteralPath $backupPath) {
            Remove-Item -LiteralPath $backupPath -Force -ErrorAction SilentlyContinue
        }
    }
}

function Update-OrchestrationState {
    param(
        [string]$StatePath,
        [scriptblock]$Mutation
    )

    $state = Read-OrchestrationState -StatePath $StatePath
    if ($null -eq $state) {
        throw "OPSXJ_STATE_NOT_FOUND: orchestration state was not found at '$StatePath'. Next action: run opsxj:orchestrate:new."
    }

    & $Mutation $state
    $state.updatedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
    Write-OrchestrationStateAtomically -StatePath $StatePath -State $state
    return $state
}

function Get-OrchestrationTopologyTemplateFromText {
    param(
        [string]$Text,
        [string]$SourcePath = ""
    )

    $template = "none"
    if ($Text -match '(?im)^\s*Topology template\s*:\s*(?<value>.+?)\s*$') {
        $template = (Normalize-PrCompositionValue -Value $Matches["value"]).ToLowerInvariant()
    }

    if ($template -notin @("none", "dto-service-api-core")) {
        throw "OPSXJ_TOPOLOGY_TEMPLATE_INVALID: '$template' is not supported. Next action: use 'none' or 'dto-service-api-core' in design.md."
    }
    return $template
}

function Get-OrchestrationTopologyTemplate {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $designPath = Join-Path $RepoRoot ("openspec\changes\{0}\design.md" -f $ChangeName)
    if (-not (Test-Path -LiteralPath $designPath)) { return "none" }

    return (Get-OrchestrationTopologyTemplateFromText -Text (Get-Content -LiteralPath $designPath -Raw) -SourcePath $designPath)
}

function Get-OrchestrationDependenciesFromPlan {
    param(
        [object]$Composition,
        [array]$Entries,
        [string]$TopologyTemplate
    )

    $entryLookup = @{}
    foreach ($entry in @($Entries)) {
        $entryLookup[([string]$entry.repo).ToLowerInvariant()] = [string]$entry.repo
    }

    $planRows = @($Composition.plan | Where-Object {
            $repo = ([string]$_.repo).Trim().ToLowerInvariant()
            $repo -notin @("", "pending")
        })
    $hasExplicitDependencies = @($planRows | Where-Object {
            @(Split-PrCompositionDependencies -Value ([string]$_.dependsOn)).Count -gt 0
        }).Count -gt 0
    if ($TopologyTemplate -ne "none" -and $hasExplicitDependencies) {
        throw "OPSXJ_TOPOLOGY_PLAN_CONFLICT: PR Plan declares dependencies and topology '$TopologyTemplate'. Next action: keep only the explicit PR Plan or set Topology template to none."
    }

    $dependenciesByRepo = @{}
    foreach ($row in $planRows) {
        $repoName = [string]$row.repo
        if (-not $entryLookup.ContainsKey($repoName.Trim().ToLowerInvariant())) {
            throw "OPSXJ_PR_PLAN_REPO_INVALID: '$repoName' is not in sync.md. Next action: correct the PR Plan or the selected repositories."
        }
        $resolvedDependencies = New-Object System.Collections.Generic.List[string]
        foreach ($dependency in @(Split-PrCompositionDependencies -Value ([string]$row.dependsOn))) {
            $key = $dependency.ToLowerInvariant()
            if ($entryLookup.ContainsKey($key)) {
                [void]$resolvedDependencies.Add($entryLookup[$key])
            }
            elseif ($dependency -notmatch "\s") {
                throw "OPSXJ_PR_PLAN_DEPENDENCY_INVALID: '$dependency' for '$repoName' is not in sync.md. Next action: correct the PR Plan."
            }
        }
        $dependenciesByRepo[$repoName.ToLowerInvariant()] = @($resolvedDependencies.ToArray())
    }

    if ($TopologyTemplate -eq "dto-service-api-core") {
        $templateEdges = @(
            @{ repo = "MiApp.DTOs"; dependsOn = @() },
            @{ repo = "MiApp.Services"; dependsOn = @("MiApp.DTOs") },
            @{ repo = "DocuArchi.Api"; dependsOn = @("MiApp.Services") },
            @{ repo = "DocuArchiCore"; dependsOn = @("DocuArchi.Api") }
        )
        foreach ($edge in $templateEdges) {
            $repoKey = ([string]$edge.repo).ToLowerInvariant()
            if (-not $entryLookup.ContainsKey($repoKey)) { continue }
            $dependenciesByRepo[$repoKey] = @($edge.dependsOn | Where-Object { $entryLookup.ContainsKey(([string]$_).ToLowerInvariant()) })
        }
    }

    return $dependenciesByRepo
}

function Get-DependencyResolutionDeclarationsFromText {
    param(
        [string]$Raw,
        [string]$SourcePath = ""
    )

    $declarations = New-Object System.Collections.Generic.List[object]
    if ([string]::IsNullOrWhiteSpace($Raw)) {
        return @($declarations.ToArray())
    }

    $inSection = $false
    foreach ($line in @($Raw -split "`r?`n")) {
        $text = [string]$line
        if (-not $inSection) {
            if ($text -match '(?im)^\s*##\s+Dependency Resolution\s*$') {
                $inSection = $true
            }
            continue
        }
        if ($text -match '^\s*##\s+') { break }
        if ($text -notmatch '^\s*\|') { continue }

        $cells = @($text.Trim().Trim("|").Split("|") | ForEach-Object { Normalize-PrCompositionValue -Value $_ })
        if ($cells.Count -lt 4) { continue }
        if ($cells[0] -match '(?i)^repo$' -or $cells[0] -match '^-+$') { continue }

        [void]$declarations.Add([pscustomobject]@{
                repo = [string]$cells[0]
                selection = ([string]$cells[1]).Trim().ToLowerInvariant()
                pr = [string]$cells[2]
                sha = [string]$cells[3]
                sourcePath = $SourcePath
            })
    }

    return @($declarations.ToArray())
}

function Get-DependencyResolutionCatalog {
    param([string]$RepoRoot)

    $catalogPath = Join-Path $RepoRoot "openspec\context\repo-catalog.json"
    if (-not (Test-Path -LiteralPath $catalogPath)) {
        throw "OPSXJ_DEPENDENCY_CATALOG_MISSING: '$catalogPath' is required. Next action: restore the versioned repo catalog before orchestrating."
    }

    try {
        $catalog = Get-Content -LiteralPath $catalogPath -Raw | ConvertFrom-Json -ErrorAction Stop
    }
    catch {
        throw "OPSXJ_DEPENDENCY_CATALOG_INVALID: '$catalogPath' is not valid JSON. Next action: repair repo-catalog.json."
    }

    $byName = @{}
    foreach ($entry in @($catalog.repos)) {
        $name = [string]$entry.name
        $canonicalName = [string]$entry.canonicalName
        $remoteUrl = [string]$entry.remoteUrl
        if ([string]::IsNullOrWhiteSpace($name) -or
            [string]::IsNullOrWhiteSpace($canonicalName) -or
            $name -ne $canonicalName -or
            [string]::IsNullOrWhiteSpace($remoteUrl)) {
            throw "OPSXJ_DEPENDENCY_CATALOG_INVALID: a repository entry is missing canonical identity or remote. Next action: repair repo-catalog.json."
        }
        $byName[$canonicalName.ToLowerInvariant()] = $entry
    }

    return [pscustomobject]@{
        path = $catalogPath
        entries = $byName
    }
}

function Get-DependencyResolutionBaseBranch {
    param([object]$CatalogEntry)

    $branches = @($CatalogEntry.allowedBaseBranches | Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) } | Select-Object -Unique)
    if ($branches -contains "main") {
        return "main"
    }
    if ($branches.Count -ne 1) {
        throw "OPSXJ_DEPENDENCY_BASE_BRANCH_INVALID: '$($CatalogEntry.canonicalName)' has no deterministic authorized base branch. Next action: declare main or exactly one allowed base branch in repo-catalog.json."
    }
    return [string]$branches[0]
}

function Assert-DependencyResolutionSha {
    param(
        [string]$Sha,
        [string]$RepoName,
        [string]$Context
    )

    if ([string]$Sha -notmatch '^[0-9a-fA-F]{40}$') {
        throw "OPSXJ_DEPENDENCY_SHA_INVALID: '$RepoName' returned no valid 40-character SHA for $Context. Next action: verify the declared PR or authorized base branch."
    }
    return $Sha.ToLowerInvariant()
}

function Resolve-DependencyResolution {
    param(
        [string]$RepoRoot,
        [hashtable]$DependenciesByRepo,
        [string[]]$SelectedRepos,
        [string]$TicketText
    )

    $dependencyNames = New-Object System.Collections.Generic.List[string]
    foreach ($repoName in @($SelectedRepos)) {
        $key = ([string]$repoName).ToLowerInvariant()
        if (-not $DependenciesByRepo.ContainsKey($key)) { continue }
        foreach ($dependency in @($DependenciesByRepo[$key])) {
            $name = [string]$dependency
            if (-not [string]::IsNullOrWhiteSpace($name) -and -not $dependencyNames.Contains($name)) {
                [void]$dependencyNames.Add($name)
            }
        }
    }

    $declarationsByRepo = @{}
    foreach ($declaration in @(Get-DependencyResolutionDeclarationsFromText -Raw $TicketText -SourcePath "Jira ticket")) {
        $key = ([string]$declaration.repo).ToLowerInvariant()
        if ([string]::IsNullOrWhiteSpace($key)) {
            throw "OPSXJ_DEPENDENCY_DECLARATION_INVALID: a dependency declaration has no repository. Next action: correct the Dependency Resolution table."
        }
        if ($declarationsByRepo.ContainsKey($key)) {
            throw "OPSXJ_DEPENDENCY_AMBIGUOUS_PR: '$($declaration.repo)' has more than one declared dependency row. Next action: keep exactly one declared PR or merged base selection per repository."
        }
        $declarationsByRepo[$key] = $declaration
    }

    $catalog = $null
    if ($dependencyNames.Count -gt 0 -or $declarationsByRepo.Count -gt 0) {
        $catalog = Get-DependencyResolutionCatalog -RepoRoot $RepoRoot
        $requiredDependencies = @{}
        foreach ($dependencyName in @($dependencyNames)) {
            $requiredDependencies[$dependencyName.ToLowerInvariant()] = $true
        }
        foreach ($declarationKey in @($declarationsByRepo.Keys)) {
            if (-not $catalog.entries.ContainsKey($declarationKey)) {
                throw "OPSXJ_DEPENDENCY_REPO_INVALID: '$($declarationsByRepo[$declarationKey].repo)' is not a canonical repository in repo-catalog.json. Next action: correct the Dependency Resolution table."
            }
            if (-not $requiredDependencies.ContainsKey($declarationKey)) {
                throw "OPSXJ_DEPENDENCY_DECLARATION_UNUSED: '$($declarationsByRepo[$declarationKey].repo)' is not required by the resolved PR Plan. Next action: remove the declaration or declare the repository as a dependency."
            }
        }
    }

    if ($dependencyNames.Count -eq 0) {
        return [pscustomobject]@{
            schemaVersion = "1.0"
            resolvedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
            source = "opsxj:orchestrate:new"
            entries = @()
        }
    }

    $toolConfig = Get-ToolConfig
    $token = [string]$toolConfig.githubToken
    if ([string]::IsNullOrWhiteSpace($token)) {
        throw "OPSXJ_DEPENDENCY_AUTH_REQUIRED: GitHub read credentials are required. Next action: configure GITHUB_TOKEN and retry."
    }

    $entries = New-Object System.Collections.Generic.List[object]
    foreach ($dependencyName in @($dependencyNames | Sort-Object)) {
        $key = $dependencyName.ToLowerInvariant()
        if (-not $catalog.entries.ContainsKey($key)) {
            throw "OPSXJ_DEPENDENCY_REPO_INVALID: '$dependencyName' is not a canonical repository in repo-catalog.json. Next action: correct the PR Plan or catalog."
        }

        $catalogEntry = $catalog.entries[$key]
        $remote = [string]$catalogEntry.remoteUrl
        $githubRepo = Convert-RemoteUrlToGitHubRepo -RemoteUrl $remote
        if ([string]::IsNullOrWhiteSpace($githubRepo)) {
            throw "OPSXJ_DEPENDENCY_REMOTE_INVALID: '$dependencyName' has an unauthorized GitHub remote '$remote'. Next action: repair repo-catalog.json."
        }

        $declaration = if ($declarationsByRepo.ContainsKey($key)) { $declarationsByRepo[$key] } else { $null }
        $selection = if ($null -eq $declaration -or [string]::IsNullOrWhiteSpace([string]$declaration.selection)) { "merged_base" } else { [string]$declaration.selection }
        if ($selection -notin @("merged_base", "declared_pr")) {
            throw "OPSXJ_DEPENDENCY_SELECTION_INVALID: '$dependencyName' uses '$selection'. Next action: use merged_base or declared_pr in the Dependency Resolution table."
        }

        try {
            if ($selection -eq "declared_pr") {
                $prText = if ($null -eq $declaration) { "" } else { ([string]$declaration.pr).Trim() }
                if ($prText -notmatch '^\d+$') {
                    throw "OPSXJ_DEPENDENCY_PR_INVALID: '$dependencyName' requires exactly one numeric PR in the Dependency Resolution table. Next action: declare one PR number."
                }
                $prNumber = [int]$prText
                $prResponse = Invoke-GitHubApi -Method "Get" -Uri "https://api.github.com/repos/$githubRepo/pulls/$prNumber" -Body $null -Token $token
                $prState = if ([bool]$prResponse.merged) { "merged" } else { ([string]$prResponse.state).ToLowerInvariant() }
                if ($prState -notin @("open", "merged")) {
                    throw "OPSXJ_DEPENDENCY_PR_STATE_INVALID: '$dependencyName' PR #$prNumber is '$prState'. Next action: declare an open or merged PR."
                }
                $sha = Assert-DependencyResolutionSha -Sha ([string]$prResponse.head.sha) -RepoName $dependencyName -Context "declared PR #$prNumber"
                if ($null -ne $declaration -and -not [string]::IsNullOrWhiteSpace([string]$declaration.sha) -and ([string]$declaration.sha).ToLowerInvariant() -ne $sha) {
                    throw "OPSXJ_DEPENDENCY_SHA_MISMATCH: '$dependencyName' declared SHA does not match PR #$prNumber. Next action: update the ticket with the verified PR head SHA."
                }
                $commitResponse = Invoke-GitHubApi -Method "Get" -Uri "https://api.github.com/repos/$githubRepo/commits/$sha" -Body $null -Token $token
                $sha = Assert-DependencyResolutionSha -Sha ([string]$commitResponse.sha) -RepoName $dependencyName -Context "declared PR commit"
                $pr = [pscustomobject]@{ number = $prNumber; url = [string]$prResponse.html_url; headSha = $sha; state = $prState }
                $purpose = "development_dependency"
                $reasonCode = "DECLARED_TICKET_DEPENDENCY"
            }
            else {
                $baseBranch = Get-DependencyResolutionBaseBranch -CatalogEntry $catalogEntry
                $commitResponse = Invoke-GitHubApi -Method "Get" -Uri "https://api.github.com/repos/$githubRepo/commits/$baseBranch" -Body $null -Token $token
                $sha = Assert-DependencyResolutionSha -Sha ([string]$commitResponse.sha) -RepoName $dependencyName -Context "merged base '$baseBranch'"
                $pr = [pscustomobject]@{ number = $null; url = ""; headSha = ""; state = "merged" }
                $purpose = "development_dependency"
                $reasonCode = "MERGED_BASELINE"
            }
        }
        catch {
            $message = $_.Exception.Message
            if ($message -match '^OPSXJ_DEPENDENCY_') { throw }
            throw "OPSXJ_DEPENDENCY_READ_FAILED: '$dependencyName' could not be resolved from '$githubRepo'. Next action: verify GitHub read permission, remote accessibility, and the declared SHA. $message"
        }

        [void]$entries.Add([pscustomobject]@{
                repo = [string]$catalogEntry.canonicalName
                purpose = $purpose
                selection = $selection
                remote = $remote
                sha = $sha
                pr = $pr
                reasonCode = $reasonCode
            })
    }

    return [pscustomobject]@{
        schemaVersion = "1.0"
        resolvedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
        source = "opsxj:orchestrate:new"
        entries = @($entries.ToArray())
    }
}

function Get-PullRequestNumberFromUrl {
    param([string]$Url)

    if ([string]$Url -match '/pull/(?<number>\d+)(?:/)?$') {
        return [int]$Matches["number"]
    }
    return $null
}

function New-OrchestrationStateFromPlan {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [hashtable]$Issue,
        [string]$CoordinatorPrUrl,
        [hashtable]$RepoUpdates = @{},
        [object]$DependencyResolution = $null
    )

    $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName)
    $composition = Get-ChangePrCompositionStrategy -RepoRoot $RepoRoot -ChangeName $ChangeName
    $template = Get-OrchestrationTopologyTemplate -RepoRoot $RepoRoot -ChangeName $ChangeName
    $dependenciesByRepo = Get-OrchestrationDependenciesFromPlan -Composition $composition -Entries $entries -TopologyTemplate $template
    $planByRepo = @{}
    foreach ($row in @($composition.plan)) {
        $repoName = ([string]$row.repo).Trim()
        if ($repoName -and $repoName.ToLowerInvariant() -ne "pending") {
            $planByRepo[$repoName.ToLowerInvariant()] = $row
        }
    }

    $repos = New-Object System.Collections.Generic.List[object]
    foreach ($entry in $entries) {
        $repoName = [string]$entry.repo
        $repoKey = $repoName.ToLowerInvariant()
        $update = if ($RepoUpdates.ContainsKey($repoName)) { $RepoUpdates[$repoName] } else { $null }
        $impact = if ($null -ne $update -and $null -ne $update.impact) { [string]$update.impact } else { [string]$entry.impact }
        $impactType = if ($null -ne $update -and $null -ne $update.impactType) { [string]$update.impactType } else { [string]$entry.impactType }
        $reason = if ($null -ne $update -and $null -ne $update.reason) { [string]$update.reason } else { [string]$entry.reason }
        $opsNew = if ($null -ne $update -and $null -ne $update.opsNew) { [string]$update.opsNew } else { [string]$entry.opsNew }
        $opsArchive = if ($null -ne $update -and $null -ne $update.opsArchive) { [string]$update.opsArchive } else { [string]$entry.opsArchive }
        $status = if ($null -ne $update -and $null -ne $update.status) { [string]$update.status } else { [string]$entry.status }
        $dependencies = if ($dependenciesByRepo.ContainsKey($repoKey)) { @($dependenciesByRepo[$repoKey]) } else { @() }
        $planRow = if ($planByRepo.ContainsKey($repoKey)) { $planByRepo[$repoKey] } else { $null }
        $validationMode = if ($null -ne $planRow -and -not [string]::IsNullOrWhiteSpace([string]$planRow.validationMode) -and [string]$planRow.validationMode -ne "pending") { [string]$planRow.validationMode } else { "not_required" }
        $prUrl = if ($null -ne $update -and $null -ne $update.pr) { [string]$update.pr } else { [string]$entry.pr }
        if ($repoName -eq "DocuArchiCore" -and -not [string]::IsNullOrWhiteSpace($CoordinatorPrUrl)) {
            $prUrl = $CoordinatorPrUrl
        }
        $hasPullRequest = -not [string]::IsNullOrWhiteSpace($prUrl) -and $prUrl.ToLowerInvariant() -notin @("pending", "n/a", "na", "-")
        $prState = if ($impactType -in @("traceability_only", "no_code_change")) { "not_required" } elseif ($hasPullRequest) { "pr_created" } elseif ($dependencies.Count -gt 0) { "waiting_dependencies" } else { "planned" }

        [void]$repos.Add([pscustomobject]@{
                name = $repoName
                impact = $impact
                impactType = $impactType
                reason = $reason
                dependsOn = @($dependencies)
                branch = $ChangeName
                pr = [pscustomobject]@{ url = if ($hasPullRequest) { $prUrl } else { "n/a" }; number = Get-PullRequestNumberFromUrl -Url $prUrl; state = $prState }
                validation = [pscustomobject]@{ mode = $validationMode; runId = ""; conclusion = "pending"; dependencySha = ""; lastCheckedAtUtc = ""; errorCode = ""; nextAction = "" }
                merge = [pscustomobject]@{ sha = ""; mergedAtUtc = "" }
                opsNew = $opsNew
                opsArchive = $opsArchive
                status = $status
            })
    }

    if ($null -eq $DependencyResolution) {
        $DependencyResolution = [pscustomobject]@{
            schemaVersion = "1.0"
            resolvedAtUtc = ""
            source = "opsxj:orchestrate:new"
            entries = @()
        }
    }

    return [pscustomobject]@{
        schemaVersion = "1.1"
        issueKey = [string]$Issue.key
        changeName = $ChangeName
        phase = "planning"
        flowRunId = [guid]::NewGuid().ToString("N")
        topologyTemplate = $template
        createdAtUtc = (Get-Date).ToUniversalTime().ToString("o")
        updatedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
        repos = @($repos.ToArray())
        dependencyResolution = $DependencyResolution
        localDelivery = New-RequiredLocalDeliveryPolicy -RepoRoot $RepoRoot
        archive = [pscustomobject]@{
            state = "not_started"
            worktreePath = ""
            branch = ""
            prUrl = ""
            prNumber = ""
            commitSha = ""
            archiveCommitSha = ""
            preparedAtUtc = ""
            remoteVerifiedAtUtc = ""
        }
    }
}

function Update-DependencyResolutionProjection {
    param(
        [string]$SyncPath,
        [object]$DependencyResolution
    )

    if (-not (Test-Path -LiteralPath $SyncPath)) {
        throw "sync.md not found: $SyncPath"
    }

    $rows = New-Object System.Collections.Generic.List[string]
    [void]$rows.Add("## Dependency Resolution")
    [void]$rows.Add("")
    [void]$rows.Add(("Schema version: {0}" -f [string]$DependencyResolution.schemaVersion))
    [void]$rows.Add(("Source: {0}" -f [string]$DependencyResolution.source))
    [void]$rows.Add("")
    [void]$rows.Add("| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |")
    [void]$rows.Add("| --- | --- | --- | --- | --- | --- | --- | --- |")

    $entries = @($DependencyResolution.entries | Sort-Object { [string]$_.repo })
    if ($entries.Count -eq 0) {
        [void]$rows.Add("| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |")
    }
    else {
        foreach ($entry in $entries) {
            $pr = Get-OrchestrationStatePropertyValue -Object $entry -Name "pr" -DefaultValue $null
            $prNumber = [string](Get-OrchestrationStatePropertyValue -Object $pr -Name "number" -DefaultValue "n/a")
            $prState = [string](Get-OrchestrationStatePropertyValue -Object $pr -Name "state" -DefaultValue "n/a")
            [void]$rows.Add(("| {0} | {1} | {2} | {3} | {4} | {5} | {6} | {7} |" -f [string]$entry.repo, [string]$entry.purpose, [string]$entry.selection, [string]$entry.remote, [string]$entry.sha, $prNumber, $prState, [string]$entry.reasonCode))
        }
    }

    $content = Get-Content -LiteralPath $SyncPath -Raw
    $withoutProjection = [regex]::Replace($content, "(?ms)^## Dependency Resolution\s*.*?(?=^##\s|\z)", "").TrimEnd()
    $updatedContent = $withoutProjection + [Environment]::NewLine + [Environment]::NewLine + ($rows -join [Environment]::NewLine) + [Environment]::NewLine
    if ($updatedContent -eq $content) {
        return $false
    }

    [System.IO.File]::WriteAllText($SyncPath, $updatedContent, (New-Object System.Text.UTF8Encoding($false)))
    return $true
}

function Update-SyncFromOrchestrationState {
    param(
        [string]$SyncPath,
        [object]$State
    )

    Assert-OrchestrationState -State $State
    $repoUpdates = @{}
    foreach ($repo in @($State.repos)) {
        $repoUpdates[[string]$repo.name] = @{
            impact = [string]$repo.impact
            impactType = [string]$repo.impactType
            reason = [string]$repo.reason
            opsNew = [string]$repo.opsNew
            pr = [string]$repo.pr.url
            opsArchive = [string]$repo.opsArchive
            status = [string]$repo.status
        }
    }

    $rowsUpdated = Update-SyncRows -SyncPath $SyncPath -RepoUpdates $repoUpdates
    $resolutionUpdated = Update-DependencyResolutionProjection -SyncPath $SyncPath -DependencyResolution $State.dependencyResolution
    return ($rowsUpdated -or $resolutionUpdated)
}

function Update-SyncRows {
    param(
        [string]$SyncPath,
        [hashtable]$RepoUpdates
    )

    if (-not (Test-Path -LiteralPath $SyncPath)) {
        throw "sync.md not found: $SyncPath"
    }
    if ($null -eq $RepoUpdates -or $RepoUpdates.Count -eq 0) {
        return $false
    }

    $lines = @(Get-Content -Path $SyncPath)
    $changed = $false
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $line = $lines[$i]
        $row = ConvertFrom-SyncRow -Line $line
        if ($null -eq $row) {
            continue
        }

        $repoName = [string]$row.repo
        if (-not $RepoUpdates.ContainsKey($repoName)) {
            continue
        }

        $update = $RepoUpdates[$repoName]
        $impact = if ($null -ne $update.impact) { [string]$update.impact } else { [string]$row.impact }
        $impactType = if ($null -ne $update.impactType) { [string]$update.impactType } else { [string]$row.impactType }
        if ([string]::IsNullOrWhiteSpace($impactType)) {
            $impactType = if ($impact -eq "yes") { "implementation_required" } else { "no_code_change" }
        }
        $reason = if ($null -ne $update.reason) { [string]$update.reason } else { [string]$row.reason }
        $opsNew = if ($null -ne $update.opsNew) { [string]$update.opsNew } else { [string]$row.opsNew }
        $pr = if ($null -ne $update.pr) { [string]$update.pr } else { [string]$row.pr }
        $opsArchive = if ($null -ne $update.opsArchive) { [string]$update.opsArchive } else { [string]$row.opsArchive }
        $status = if ($null -ne $update.status) { [string]$update.status } else { [string]$row.status }

        $newLine = Format-SyncRow -Repo $repoName -Impact $impact -ImpactType $impactType -Reason $reason -OpsNew $opsNew -Pr $pr -OpsArchive $opsArchive -Status $status
        if ($newLine -ne $line) {
            $lines[$i] = $newLine
            $changed = $true
        }
    }

    if ($changed) {
        $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
        [System.IO.File]::WriteAllText($SyncPath, ($lines -join "`n"), $utf8NoBom)
    }

    return $changed
}

function Invoke-OrchestratedRepoNew {
    param(
        [string]$WorkspaceRoot,
        [string]$RepoName,
        [string]$ChangeName,
        [hashtable]$Issue,
        [string]$CoordinatorRepoRoot,
        [string]$Mode = "legacy"
    )

    $repoExecution = Resolve-OrchestratedRepoExecutionContext -WorkspaceRoot $WorkspaceRoot -RepoName $RepoName -ChangeName $ChangeName -Issue $Issue -CoordinatorRepoRoot $CoordinatorRepoRoot
    $targetRepoRoot = [string]$repoExecution.repoRoot
    $executionRoot = [string]$repoExecution.executionRoot
    $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $targetRepoRoot
    $existing = Get-ExistingPullRequest -BranchName $ChangeName -Repo $repoContext.githubRepo
    if ($existing) {
        return @{
            repo = $RepoName
            branch = $ChangeName
            url = [string]$existing.url
            created = $false
            committed = $false
            repoRoot = $targetRepoRoot
            executionRoot = $executionRoot
            executionMode = [string]$repoExecution.mode
            checkoutState = $repoExecution.checkoutState
            metadataPath = [string]$repoExecution.metadataPath
            marker = Get-OrchestratedRepoMarkerRelativePath -RepoName $RepoName -ChangeName $ChangeName
        }
    }

    $markerRelativePath = Write-OrchestratedRepoMarker -RepoRoot $executionRoot -RepoName $RepoName -ChangeName $ChangeName -Issue $Issue -CoordinatorRepoRoot $CoordinatorRepoRoot
    $pr = Ensure-RepoMarkerPullRequest -RepoRoot $executionRoot -RepoName $RepoName -BranchName $ChangeName -Issue $Issue -MarkerRelativePath $markerRelativePath -Mode $Mode

    return @{
        repo = $RepoName
        branch = $pr.branch
        url = $pr.url
        created = [bool]$pr.created
        committed = [bool]$pr.committed
        repoRoot = $targetRepoRoot
        executionRoot = $executionRoot
        executionMode = [string]$repoExecution.mode
        checkoutState = $repoExecution.checkoutState
        metadataPath = [string]$repoExecution.metadataPath
        marker = $markerRelativePath
    }
}

function Get-OrchestratedRepoBaseRef {
    param(
        [string]$BaseBranch,
        [string]$ExcludeBranch
    )

    $candidates = New-Object System.Collections.Generic.List[string]
    if (-not [string]::IsNullOrWhiteSpace($BaseBranch)) {
        [void]$candidates.Add("refs/remotes/origin/$BaseBranch")
        [void]$candidates.Add("refs/heads/$BaseBranch")
    }
    foreach ($fallback in @("main", "master")) {
        [void]$candidates.Add("refs/remotes/origin/$fallback")
        [void]$candidates.Add("refs/heads/$fallback")
    }

    foreach ($candidate in @($candidates.ToArray() | Select-Object -Unique)) {
        if (-not [string]::IsNullOrWhiteSpace($ExcludeBranch) -and
            $candidate -in @("refs/heads/$ExcludeBranch", "refs/remotes/origin/$ExcludeBranch")) {
            continue
        }
        Invoke-Git -CliArgs @("show-ref", "--verify", "--quiet", $candidate) -IgnoreExitCode | Out-Null
        if ($LASTEXITCODE -eq 0) {
            return $candidate
        }
    }

    return $BaseBranch
}

function Get-OrchestratedRepoPublishState {
    param(
        [string]$RepoRoot,
        [string]$RepoName,
        [string]$ChangeName
    )

    Push-Location $RepoRoot
    try {
        $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
        $branchName = Ensure-ChangeBranch -BranchName $ChangeName
        $existingPr = Get-ExistingPullRequest -BranchName $ChangeName -Repo $repoContext.githubRepo

        $dirtyOutput = Invoke-Git -CliArgs @("status", "--porcelain")
        $dirtyLines = @()
        if (-not [string]::IsNullOrWhiteSpace($dirtyOutput)) {
            $dirtyLines = @($dirtyOutput -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
        }
        $effectiveDirty = @(Get-EffectiveDirtyLines -DirtyLines $dirtyLines)
        $hasWorkingChanges = ($effectiveDirty.Count -gt 0)

        $baseRef = Get-OrchestratedRepoBaseRef -BaseBranch ([string]$repoContext.baseBranch) -ExcludeBranch $branchName
        $committedDiff = Invoke-Git -CliArgs @("diff", "--name-only", "$baseRef...HEAD") -IgnoreExitCode
        $hasCommittedDiff = -not [string]::IsNullOrWhiteSpace($committedDiff)

        return [pscustomobject]@{
            repo = $RepoName
            branch = $branchName
            githubRepo = [string]$repoContext.githubRepo
            remoteName = [string]$repoContext.remoteName
            baseBranch = [string]$repoContext.baseBranch
            existingPr = $existingPr
            effectiveDirty = @($effectiveDirty)
            hasWorkingChanges = [bool]$hasWorkingChanges
            hasCommittedDiff = [bool]$hasCommittedDiff
            hasChanges = [bool]($hasWorkingChanges -or $hasCommittedDiff)
        }
    }
    finally {
        Pop-Location
    }
}

function Ensure-OrchestratedRepoPublishPullRequest {
    param(
        [string]$RepoRoot,
        [string]$RepoName,
        [string]$BranchName,
        [hashtable]$Issue,
        [string]$Mode = "legacy"
    )

    Push-Location $RepoRoot
    try {
        $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
        $remoteName = [string]$repoContext.remoteName
        $githubRepo = [string]$repoContext.githubRepo
        $baseBranch = [string]$repoContext.baseBranch
        $toolConfig = Get-ToolConfig
        $githubToken = [string]$toolConfig.githubToken
        $fakePrUrl = Get-FakePullRequestUrlForRepo -RepoName $RepoName

        Assert-GitHubPrerequisites -SkipGhAuth:([bool]$fakePrUrl) -RemoteName $remoteName -Mode $Mode

        $existing = Get-ExistingPullRequest -BranchName $BranchName -Repo $githubRepo
        if ($existing) {
            return @{
                created = $false
                url = [string]$existing.url
                title = [string]$existing.title
                branch = $BranchName
                committed = $false
            }
        }

        $commitTitle = "$($Issue.key): publish $RepoName"
        if ($commitTitle.Length -gt 120) {
            $commitTitle = $commitTitle.Substring(0, 120)
        }
        $createdCommit = Ensure-CommitForWorkingTree -CommitMessage $commitTitle

        if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -ne "1") {
            Invoke-Git -CliArgs @("push", $remoteName, ("HEAD:refs/heads/{0}" -f $BranchName)) | Out-Null
        }

        if ($fakePrUrl) {
            return @{
                created = $true
                url = $fakePrUrl
                title = $Issue.summary
                branch = $BranchName
                committed = $createdCommit
            }
        }

        $prTitle = $Issue.summary
        if (-not $prTitle) { $prTitle = "Issue $($Issue.key)" }
        $prBody = @(
            "Generated by opsxj:orchestrate:publish from Jira issue $($Issue.key).",
            "",
            "- Jira: $($Issue.url)",
            "- Satellite repo: $RepoName"
        ) -join "`n"

        if (-not [string]::IsNullOrWhiteSpace($githubToken)) {
            if ([string]::IsNullOrWhiteSpace($githubRepo)) {
                throw "GitHub repository could not be resolved for token-based PR creation."
            }
            $createdPr = Invoke-GitHubApi -Method "Post" -Uri "https://api.github.com/repos/$githubRepo/pulls" -Body @{
                title = $prTitle
                head = $BranchName
                base = $baseBranch
                body = $prBody
            } -Token $githubToken
            $prUrl = [string]$createdPr.html_url
        }
        else {
            $createArgs = @("pr", "create", "--base", $baseBranch, "--head", $BranchName, "--title", $prTitle, "--body", $prBody)
            if (-not [string]::IsNullOrWhiteSpace($githubRepo)) {
                $createArgs += @("--repo", $githubRepo)
            }
            $prUrl = Invoke-Gh -CliArgs $createArgs
        }

        if (-not $prUrl) {
            $createdPr = Get-ExistingPullRequest -BranchName $BranchName -Repo $githubRepo
            if ($createdPr) {
                $prUrl = [string]$createdPr.url
            }
        }
        if (-not $prUrl) {
            throw "Pull request was created but URL could not be resolved from GitHub."
        }

        return @{
            created = $true
            url = $prUrl
            title = $prTitle
            branch = $BranchName
            committed = $createdCommit
        }
    }
    finally {
        Pop-Location
    }
}

function Invoke-OrchestratedRepoPublish {
    param(
        [string]$WorkspaceRoot,
        [string]$RepoName,
        [string]$ChangeName,
        [hashtable]$Issue,
        [string]$CoordinatorRepoRoot,
        [string]$Mode = "legacy"
    )

    $repoExecution = Resolve-OrchestratedRepoExecutionContext -WorkspaceRoot $WorkspaceRoot -RepoName $RepoName -ChangeName $ChangeName -Issue $Issue -CoordinatorRepoRoot $CoordinatorRepoRoot
    $targetRepoRoot = [string]$repoExecution.repoRoot
    $executionRoot = [string]$repoExecution.executionRoot
    $publishState = Get-OrchestratedRepoPublishState -RepoRoot $executionRoot -RepoName $RepoName -ChangeName $ChangeName
    if ($publishState.existingPr) {
        return @{
            repo = $RepoName
            branch = $publishState.branch
            url = [string]$publishState.existingPr.url
            created = $false
            committed = $false
            hasChanges = [bool]$publishState.hasChanges
            published = $true
            executionRoot = $executionRoot
            executionMode = [string]$repoExecution.mode
                metadataPath = [string]$repoExecution.metadataPath
                baseBranch = [string]$publishState.baseBranch
                effectiveDirty = @($publishState.effectiveDirty)
                hasWorkingChanges = [bool]$publishState.hasWorkingChanges
                hasCommittedDiff = [bool]$publishState.hasCommittedDiff
            }
        }

    if (-not $publishState.hasChanges) {
        return @{
            repo = $RepoName
            branch = $publishState.branch
            url = "n/a"
            created = $false
            committed = $false
            hasChanges = $false
            published = $false
            executionRoot = $executionRoot
            executionMode = [string]$repoExecution.mode
            metadataPath = [string]$repoExecution.metadataPath
        }
    }

    $pr = Ensure-OrchestratedRepoPublishPullRequest -RepoRoot $executionRoot -RepoName $RepoName -BranchName $ChangeName -Issue $Issue -Mode $Mode
    return @{
        repo = $RepoName
        branch = $pr.branch
        url = $pr.url
        created = [bool]$pr.created
        committed = [bool]$pr.committed
        hasChanges = $true
        published = $true
        executionRoot = $executionRoot
        executionMode = [string]$repoExecution.mode
        metadataPath = [string]$repoExecution.metadataPath
    }
}

function Assert-ChangeMergedInGit {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$PrReference,
        [string]$Repo
    )

    Push-Location $RepoRoot
    try {
        $toolConfig = Get-ToolConfig
        $remoteName = $toolConfig.gitRemoteName
        if (-not $remoteName) { $remoteName = "origin" }
        $baseBranch = Get-DefaultBaseBranch -RemoteName $remoteName -ConfiguredBaseBranch $toolConfig.gitBaseBranch
        # Refresh refs to avoid false positives from stale local branches.
        # Test-only escape hatch to avoid remote/network requirements in local scripted tests.
        if ($env:OPSXJ_TEST_SKIP_REMOTE_FETCH -ne "1") {
            & git fetch $remoteName $baseBranch $ChangeName --prune | Out-Null
        }

        $remoteChangeRef = "refs/remotes/$remoteName/$ChangeName"
        $remoteBaseRef = "refs/remotes/$remoteName/$baseBranch"
        $localChangeRef = "refs/heads/$ChangeName"
        $localBaseRef = "refs/heads/$baseBranch"

        if ([string]::IsNullOrWhiteSpace($PrReference)) {
            $PrReference = Resolve-ChangePullRequestReferenceForRepo -RepoRoot $RepoRoot -ChangeName $ChangeName -Repo $Repo
        }
        if ([string]::IsNullOrWhiteSpace($Repo)) {
            try {
                $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
                $Repo = [string]$repoContext.githubRepo
            }
            catch {
                $Repo = ""
            }
        }

        & git show-ref --verify --quiet $remoteChangeRef
        $hasRemoteChange = ($LASTEXITCODE -eq 0)
        & git show-ref --verify --quiet $remoteBaseRef
        $hasRemoteBase = ($LASTEXITCODE -eq 0)

        $changeRef = if ($hasRemoteChange) { $remoteChangeRef } else { $localChangeRef }
        $baseRef = if ($hasRemoteBase) { $remoteBaseRef } else { $localBaseRef }

        & git show-ref --verify --quiet $changeRef
        if ($LASTEXITCODE -ne 0) {
            if (Test-PullRequestMergedForGitFallback -PrReference $PrReference -Repo $Repo) {
                return $baseBranch
            }
            throw "Change branch '$ChangeName' does not exist (checked '$changeRef')."
        }

        & git show-ref --verify --quiet $baseRef
        if ($LASTEXITCODE -ne 0) {
            throw "Base branch '$baseBranch' does not exist (checked '$baseRef')."
        }

        & git merge-base --is-ancestor $changeRef $baseRef
        if ($LASTEXITCODE -ne 0) {
            if (Test-PullRequestMergedForGitFallback -PrReference $PrReference -Repo $Repo) {
                return $baseBranch
            }
            throw "Change branch '$ChangeName' is not merged into '$baseBranch' (checked '$changeRef' -> '$baseRef')."
        }

        return $baseBranch
    }
    finally {
        Pop-Location
    }
}

function Test-PullRequestMergedForGitFallback {
    param(
        [string]$PrReference,
        [string]$Repo
    )

    if ([string]::IsNullOrWhiteSpace($PrReference)) {
        return $false
    }

    try {
        $status = Get-PullRequestMergeStatus -PrReference $PrReference -Repo $Repo
        return [bool]$status.merged
    }
    catch {
        return $false
    }
}

function Resolve-ChangePullRequestReferenceForRepo {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$Repo
    )

    try {
        $syncPath = Get-ChangeSyncPath -RepoRoot $RepoRoot -ChangeName $ChangeName
        if (-not (Test-Path -LiteralPath $syncPath)) {
            return ""
        }

        $repoName = Split-Path -Leaf $RepoRoot
        $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName)
        foreach ($entry in $entries) {
            $entryRepo = [string]$entry.repo
            $entryPr = [string]$entry.pr
            if ([string]::IsNullOrWhiteSpace($entryPr)) { continue }
            if ($entryRepo -ieq $repoName) {
                return $entryPr
            }

            $prRef = Parse-GitHubPullRequestReference -PrReference $entryPr
            if ($prRef -and -not [string]::IsNullOrWhiteSpace($Repo) -and ([string]$prRef.repo) -ieq $Repo) {
                return $entryPr
            }
        }
    }
    catch {
        return ""
    }

    return ""
}

function Get-JiraAuthContext {
    $toolConfig = Get-ToolConfig
    $baseUrl = [string]$toolConfig.jiraBaseUrl
    $email = [string]$toolConfig.jiraEmail
    $token = [string]$toolConfig.jiraApiToken

    if (-not $baseUrl -or -not $email -or -not $token) {
        throw "Set JIRA_BASE_URL, JIRA_EMAIL and JIRA_API_TOKEN to update Jira issue status."
    }

    $baseUrl = $baseUrl.TrimEnd("/")
    $rawAuth = "$email`:$token"
    $authBytes = [System.Text.Encoding]::UTF8.GetBytes($rawAuth)
    $basic = [Convert]::ToBase64String($authBytes)

    return @{
        baseUrl = $baseUrl
        headers = @{
            "Authorization" = "Basic $basic"
            "Accept" = "application/json"
            "Content-Type" = "application/json"
        }
    }
}

function Get-JiraDoneTransition {
    param(
        [array]$Transitions
    )

    $doneNames = @(
        "done", "terminado", "terminada", "hecho", "closed", "cerrado", "cerrada",
        "resolved", "resuelto", "completado", "completada", "finalizado", "finalizada"
    )

    foreach ($t in $Transitions) {
        $toName = [string]$t.to.name
        if (-not $toName) { continue }
        $normalized = ($toName.Trim().ToLowerInvariant().Normalize([Text.NormalizationForm]::FormD) -replace '\p{Mn}', '')
        if ($doneNames -contains $normalized) {
            return $t
        }
    }

    return $null
}

function Get-JiraBlockedTransition {
    param([array]$Transitions)

    $blockedNames = @("bloqueado", "bloqueada", "blocked", "pendiente", "pending", "por hacer", "to do")
    foreach ($t in $Transitions) {
        $toName = [string]$t.to.name
        if ($toName -and $blockedNames -contains $toName.Trim().ToLowerInvariant()) { return $t }
    }
    return $null
}

function Set-JiraIssueToBlocked {
    param([string]$IssueKey)

    $ctx = Get-JiraAuthContext
    $transitionsUri = "$($ctx.baseUrl)/rest/api/3/issue/$IssueKey/transitions"
    try { $transitionsResponse = Invoke-JiraRestMethod -Method "Get" -Uri $transitionsUri -Headers $ctx.headers -Body "" }
    catch { throw "Jira transitions query failed for '$IssueKey'. $($_.Exception.Message)" }

    $transitions = @($transitionsResponse.transitions)
    $blockedTransition = Get-JiraBlockedTransition -Transitions $transitions
    if (-not $blockedTransition) {
        $available = $transitions | ForEach-Object { [string]$_.to.name } | Where-Object { $_ } | Sort-Object -Unique
        throw "No blocked/pending transition found for '$IssueKey'. Available states: $($available -join ', ')"
    }

    $payload = @{ transition = @{ id = [string]$blockedTransition.id } } | ConvertTo-Json -Depth 5
    try { Invoke-JiraRestMethod -Method "Post" -Uri $transitionsUri -Headers $ctx.headers -Body $payload | Out-Null }
    catch { throw "Jira transition to blocked/pending failed for '$IssueKey'. $($_.Exception.Message)" }
    return [string]$blockedTransition.to.name
}

function Get-JiraReviewTransition {
    param(
        [array]$Transitions
    )

    $reviewNames = @(
        "en revision", "en revisión", "in review", "review", "code review", "revision", "revisión"
    )

    foreach ($t in $Transitions) {
        $toName = [string]$t.to.name
        if (-not $toName) { continue }
        $normalized = ($toName.Trim().ToLowerInvariant().Normalize([Text.NormalizationForm]::FormD) -replace '\p{Mn}', '')
        if ($reviewNames -contains $normalized) {
            return $t
        }
    }

    return $null
}

function Get-JiraInProgressTransition {
    param(
        [array]$Transitions
    )

    $inProgressNames = @(
        "en curso", "in progress", "doing", "desarrollo", "development"
    )

    foreach ($t in $Transitions) {
        $toName = [string]$t.to.name
        if (-not $toName) { continue }
        $normalized = $toName.Trim().ToLowerInvariant()
        if ($inProgressNames -contains $normalized) {
            return $t
        }
    }

    return $null
}

function Test-JiraStateMatch {
    param(
        [string]$State,
        [string[]]$Candidates
    )

    if ([string]::IsNullOrWhiteSpace($State)) {
        return $false
    }

    $normalizedState = $State.Trim().ToLowerInvariant()
    return $Candidates -contains $normalizedState
}

function Set-JiraIssueToInProgress {
    param([string]$IssueKey)

    $ctx = Get-JiraAuthContext
    $transitionsUri = "$($ctx.baseUrl)/rest/api/3/issue/$IssueKey/transitions"

    try {
        $transitionsResponse = Invoke-JiraRestMethod -Method "Get" -Uri $transitionsUri -Headers $ctx.headers -Body ""
    }
    catch {
        throw "Jira transitions query failed for '$IssueKey'. $($_.Exception.Message)"
    }

    $transitions = @($transitionsResponse.transitions)
    if ($transitions.Count -eq 0) {
        throw "No transitions available for Jira issue '$IssueKey'."
    }

    $inProgressTransition = Get-JiraInProgressTransition -Transitions $transitions
    if (-not $inProgressTransition) {
        $available = $transitions | ForEach-Object { [string]$_.to.name } | Where-Object { $_ } | Sort-Object -Unique
        throw "No in-progress transition found for '$IssueKey'. Available states: $($available -join ', ')"
    }

    $payload = @{
        transition = @{
            id = [string]$inProgressTransition.id
        }
    } | ConvertTo-Json -Depth 5

    try {
        Invoke-JiraRestMethod -Method "Post" -Uri $transitionsUri -Headers $ctx.headers -Body $payload | Out-Null
    }
    catch {
        throw "Jira transition to in progress failed for '$IssueKey'. $($_.Exception.Message)"
    }

    return [string]$inProgressTransition.to.name
}

function Set-JiraIssueToReview {
    param([string]$IssueKey)

    $ctx = Get-JiraAuthContext
    $transitionsUri = "$($ctx.baseUrl)/rest/api/3/issue/$IssueKey/transitions"

    try {
        $transitionsResponse = Invoke-JiraRestMethod -Method "Get" -Uri $transitionsUri -Headers $ctx.headers -Body ""
    }
    catch {
        throw "Jira transitions query failed for '$IssueKey'. $($_.Exception.Message)"
    }

    $transitions = @($transitionsResponse.transitions)
    if ($transitions.Count -eq 0) {
        throw "No transitions available for Jira issue '$IssueKey'."
    }

    $reviewTransition = Get-JiraReviewTransition -Transitions $transitions
    if (-not $reviewTransition) {
        $available = $transitions | ForEach-Object { [string]$_.to.name } | Where-Object { $_ } | Sort-Object -Unique
        throw "No review transition found for '$IssueKey'. Available states: $($available -join ', ')"
    }

    $payload = @{
        transition = @{
            id = [string]$reviewTransition.id
        }
    } | ConvertTo-Json -Depth 5

    try {
        Invoke-JiraRestMethod -Method "Post" -Uri $transitionsUri -Headers $ctx.headers -Body $payload | Out-Null
    }
    catch {
        throw "Jira transition to review failed for '$IssueKey'. $($_.Exception.Message)"
    }

    return [string]$reviewTransition.to.name
}

function Add-JiraIssueComment {
    param(
        [string]$IssueKey,
        [string]$CommentText
    )

    if ([string]::IsNullOrWhiteSpace($CommentText)) {
        throw "Jira comment text cannot be empty."
    }

    $ctx = Get-JiraAuthContext
    $commentUri = "$($ctx.baseUrl)/rest/api/3/issue/$IssueKey/comment"
    $payload = @{
        body = @{
            type = "doc"
            version = 1
            content = @(
                @{
                    type = "paragraph"
                    content = @(
                        @{
                            type = "text"
                            text = $CommentText
                        }
                    )
                }
            )
        }
    } | ConvertTo-Json -Depth 8

    try {
        Invoke-JiraRestMethod -Method "Post" -Uri $commentUri -Headers $ctx.headers -Body $payload | Out-Null
    }
    catch {
        throw "Jira comment creation failed for '$IssueKey'. $($_.Exception.Message)"
    }
}

function Set-JiraIssueToDone {
    param([string]$IssueKey)

    $ctx = Get-JiraAuthContext
    $transitionsUri = "$($ctx.baseUrl)/rest/api/3/issue/$IssueKey/transitions"

    try {
        $transitionsResponse = Invoke-JiraRestMethod -Method "Get" -Uri $transitionsUri -Headers $ctx.headers -Body ""
    }
    catch {
        throw "Jira transitions query failed for '$IssueKey'. $($_.Exception.Message)"
    }

    $transitions = @($transitionsResponse.transitions)
    if ($transitions.Count -eq 0) {
        throw "No transitions available for Jira issue '$IssueKey'."
    }

    $doneTransition = Get-JiraDoneTransition -Transitions $transitions
    if (-not $doneTransition) {
        $available = $transitions | ForEach-Object { [string]$_.to.name } | Where-Object { $_ } | Sort-Object -Unique
        throw "No Done transition found for '$IssueKey'. Available states: $($available -join ', ')"
    }

    $payload = @{
        transition = @{
            id = [string]$doneTransition.id
        }
    } | ConvertTo-Json -Depth 5

    try {
        Invoke-JiraRestMethod -Method "Post" -Uri $transitionsUri -Headers $ctx.headers -Body $payload | Out-Null
    }
    catch {
        throw "Jira transition to Done failed for '$IssueKey'. $($_.Exception.Message)"
    }

    return [string]$doneTransition.to.name
}

function Read-AdfNodeText {
    param($Node)
    if ($null -eq $Node) { return "" }
    if ($Node -is [string]) { return $Node }

    $parts = New-Object System.Collections.Generic.List[string]

    if ($Node.text) {
        $parts.Add([string]$Node.text)
    }

    if ($Node.content -is [System.Collections.IEnumerable]) {
        foreach ($child in $Node.content) {
            $childText = Read-AdfNodeText -Node $child
            if ($childText) {
                $parts.Add($childText)
            }
        }
    }

    if ($Node.type -in @("paragraph", "heading", "bulletList", "orderedList", "listItem")) {
        $parts.Add("`n")
    }

    return ($parts -join " ").Trim()
}

function Get-JiraIssueData {
    param([string]$IssueKey)

    $toolConfig = Get-ToolConfig
    $baseUrl = $toolConfig.jiraBaseUrl
    $email = $toolConfig.jiraEmail
    $token = $toolConfig.jiraApiToken

    if (-not $baseUrl -or -not $email -or -not $token) {
        throw "Set JIRA_BASE_URL, JIRA_EMAIL and JIRA_API_TOKEN environment variables."
    }

    $baseUrl = $baseUrl.TrimEnd("/")
    $uri = "$baseUrl/rest/api/3/issue/${IssueKey}?fields=summary,description,status"

    $rawAuth = "$email`:$token"
    $authBytes = [System.Text.Encoding]::UTF8.GetBytes($rawAuth)
    $basic = [Convert]::ToBase64String($authBytes)

    $headers = @{
        "Authorization" = "Basic $basic"
        "Accept"        = "application/json"
    }

    try {
        $response = Invoke-JiraRestMethod -Method "Get" -Uri $uri -Headers $headers -Body ""
    }
    catch {
        $statusCode = ""
        try {
            if ($_.Exception.Response -and $_.Exception.Response.StatusCode) {
                $statusCode = [int]$_.Exception.Response.StatusCode
            }
        }
        catch {
            $statusCode = ""
        }
        throw "Jira request failed for '$IssueKey' (status: $statusCode, uri: $uri). $($_.Exception.Message)"
    }

    $summary = [string]$response.fields.summary
    if (-not $summary) { $summary = "" }

    $description = Read-AdfNodeText -Node $response.fields.description
    if (-not $description) { $description = "" }

    return @{
        key         = $IssueKey
        summary     = $summary.Trim()
        description = $description.Trim()
        status      = [string]$response.fields.status.name
        url         = "$baseUrl/browse/$IssueKey"
    }
}

function Assert-IssueHasText {
    param([hashtable]$Issue)

    $summary = [string]$Issue.summary
    $description = [string]$Issue.description
    if ([string]::IsNullOrWhiteSpace($summary) -and [string]::IsNullOrWhiteSpace($description)) {
        throw "El ticket no tiene texto, no puede archivarse."
    }
}

function Get-SyncImpactEntries {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $syncPath = Get-ChangeSyncPath -RepoRoot $RepoRoot -ChangeName $ChangeName
    if (-not (Test-Path $syncPath)) {
        return @()
    }

    $entries = New-Object System.Collections.ArrayList
    $lines = Get-Content -Path $syncPath
    $hasImpactMatrixSection = @($lines | Where-Object { $_ -match '^##\s+Impact Matrix\s*$' }).Count -gt 0
    $inImpactMatrixSection = -not $hasImpactMatrixSection
    foreach ($line in $lines) {
        if ($hasImpactMatrixSection -and $line -match '^##\s+Impact Matrix\s*$') {
            $inImpactMatrixSection = $true
            continue
        }
        if ($hasImpactMatrixSection -and $inImpactMatrixSection -and $line -match '^##\s+') {
            break
        }
        if (-not $inImpactMatrixSection) { continue }

        $row = ConvertFrom-SyncRow -Line $line
        if ($null -eq $row) { continue }
        $repo = [string]$row.repo
        if ($repo -eq "Repo") { continue }
        if ($repo.Trim() -match "^-+$") { continue }
        $impact = ([string]$row.impact).Trim().ToLowerInvariant()
        if ($impact -notin @("yes", "no")) { continue }
        [void]$entries.Add([pscustomobject]@{
                repo = $repo.Trim()
                impact = $impact
                impactType = ([string]$row.impactType).ToLowerInvariant()
                reason = [string]$row.reason
                pr = [string]$row.pr
                status = [string]$row.status
                opsNew = [string]$row.opsNew
                opsArchive = [string]$row.opsArchive
            })
    }

    return @($entries.ToArray())
}

function Get-PublishAuthorizedImpactEntries {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $statePath = Get-OrchestrationStatePath -RepoRoot $RepoRoot -ChangeName $ChangeName
    $state = Read-OrchestrationState -StatePath $statePath
    if ($null -eq $state) {
        throw "OPSXJ_PUBLISH_IMPACT_STATE_REQUIRED: orchestration-state.json is required before satellite publication. Next action: run opsxj:orchestrate:new again or repair the persisted state."
    }
    if ([string]$state.changeName -ne $ChangeName) {
        throw "OPSXJ_PUBLISH_IMPACT_STATE_IDENTITY_INVALID: orchestration-state.json does not belong to '$ChangeName'. Next action: repair the state before publishing."
    }

    $syncEntries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName)
    if ($syncEntries.Count -eq 0) {
        throw "OPSXJ_PUBLISH_IMPACT_SYNC_REQUIRED: sync.md does not contain impact rows for '$ChangeName'. Next action: regenerate the impact plan before publishing."
    }

    $syncByRepo = @{}
    foreach ($entry in $syncEntries) {
        $repoKey = ([string]$entry.repo).Trim().ToLowerInvariant()
        if ([string]::IsNullOrWhiteSpace($repoKey)) { continue }
        if ($syncByRepo.ContainsKey($repoKey)) {
            throw "OPSXJ_PUBLISH_IMPACT_SYNC_DUPLICATE: sync.md declares '$($entry.repo)' more than once. Next action: keep one canonical row before publishing."
        }
        $syncByRepo[$repoKey] = $entry
    }

    $stateByRepo = @{}
    foreach ($stateRepo in @($state.repos)) {
        $repoKey = ([string]$stateRepo.name).Trim().ToLowerInvariant()
        if ([string]::IsNullOrWhiteSpace($repoKey)) {
            throw "OPSXJ_PUBLISH_IMPACT_STATE_INVALID: orchestration-state.json contains a repo without a name. Next action: repair the persisted state before publishing."
        }
        if ($stateByRepo.ContainsKey($repoKey)) {
            throw "OPSXJ_PUBLISH_IMPACT_STATE_DUPLICATE: orchestration-state.json declares '$($stateRepo.name)' more than once. Next action: repair the persisted state before publishing."
        }
        $stateByRepo[$repoKey] = $stateRepo
    }

    foreach ($repoKey in $stateByRepo.Keys) {
        if (-not $syncByRepo.ContainsKey($repoKey)) {
            throw "OPSXJ_PUBLISH_IMPACT_SYNC_MISSING: sync.md is missing '$($stateByRepo[$repoKey].name)' from orchestration-state.json. Next action: regenerate sync.md before publishing."
        }
    }

    $authorizedEntries = New-Object System.Collections.Generic.List[object]
    foreach ($entry in $syncEntries) {
        $repoKey = ([string]$entry.repo).Trim().ToLowerInvariant()
        if (-not $stateByRepo.ContainsKey($repoKey)) {
            throw "OPSXJ_PUBLISH_IMPACT_STATE_MISSING: orchestration-state.json does not declare '$($entry.repo)'. Next action: regenerate the state before publishing."
        }

        $stateRepo = $stateByRepo[$repoKey]
        $stateImpact = ([string]$stateRepo.impact).Trim().ToLowerInvariant()
        $stateImpactType = ([string]$stateRepo.impactType).Trim().ToLowerInvariant()
        $syncImpact = ([string]$entry.impact).Trim().ToLowerInvariant()
        $syncImpactType = ([string]$entry.impactType).Trim().ToLowerInvariant()
        if ($stateImpactType -notin @("implementation_required", "traceability_only", "no_code_change")) {
            throw "OPSXJ_PUBLISH_IMPACT_TYPE_INVALID: '$($stateRepo.name)' has unsupported declared impactType '$($stateRepo.impactType)'. Next action: repair the persisted state before publishing."
        }
        if ($syncImpact -ne $stateImpact) {
            throw "OPSXJ_PUBLISH_IMPACT_MISMATCH: '$($entry.repo)' has impact '$syncImpact' in sync.md but '$stateImpact' in orchestration-state.json. Next action: create a new ticket for a scope change or restore the declared plan."
        }
        if ($syncImpactType -ne $stateImpactType) {
            throw "OPSXJ_PUBLISH_IMPACT_TYPE_MISMATCH: '$($entry.repo)' cannot change from declared '$stateImpactType' to '$syncImpactType' during publish. Next action: create a new ticket for a scope change or restore sync.md."
        }

        [void]$authorizedEntries.Add([pscustomobject]@{
                repo = [string]$entry.repo
                impact = $syncImpact
                impactType = $stateImpactType
                reason = [string]$entry.reason
                pr = [string]$entry.pr
                declaredPr = [string]$stateRepo.pr.url
                status = [string]$entry.status
                opsNew = [string]$entry.opsNew
                opsArchive = [string]$entry.opsArchive
            })
    }

    return @($authorizedEntries.ToArray())
}

function Assert-SyncHasConcreteRepos {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $syncPath = Get-ChangeSyncPath -RepoRoot $RepoRoot -ChangeName $ChangeName
    if (-not (Test-Path $syncPath)) {
        throw "sync.md not found for '$ChangeName'."
    }

    $raw = Get-Content -Path $syncPath -Raw
    if ($raw -match '\$repo(Name)?|\$impact(Type)?|\$reason|\$opsNew|\$opsArchive|\$status|\$pr') {
        throw "sync.md contains unresolved placeholder rows. Regenerate or repair sync.md before archive."
    }
}

function Get-PullRequestMergeStatus {
    param(
        [string]$PrReference,
        [string]$Repo
    )

    if ([string]::IsNullOrWhiteSpace($PrReference)) {
        return @{
            merged = $false
            state = "missing"
            url = ""
        }
    }

    $trimmed = $PrReference.Trim()
    if ($trimmed -eq "pushed") {
        return @{
            merged = $true
            state = "pushed"
            url = "pushed"
        }
    }

    if ($trimmed -in @("pending", "n/a", "na", "-", "")) {
        return @{
            merged = $false
            state = $trimmed
            url = $trimmed
        }
    }

    $toolConfig = Get-ToolConfig
    $githubToken = [string]$toolConfig.githubToken

    if (-not [string]::IsNullOrWhiteSpace($githubToken)) {
        $prRef = Parse-GitHubPullRequestReference -PrReference $trimmed
        $repoRef = $null
        $prNumber = $null
        if ($prRef) {
            $repoRef = [string]$prRef.repo
            $prNumber = [int]$prRef.number
        }
        if ([string]::IsNullOrWhiteSpace($repoRef)) {
            $repoRef = [string]$Repo
        }
        if (-not [string]::IsNullOrWhiteSpace($repoRef) -and $prNumber) {
            $uri = "https://api.github.com/repos/$repoRef/pulls/$prNumber"
            $obj = Invoke-GitHubApi -Method "Get" -Uri $uri -Token $githubToken -Body $null
            $isMerged = [bool]$obj.merged -or (-not [string]::IsNullOrWhiteSpace([string]$obj.merged_at))
            return @{
                merged = [bool]$isMerged
                state = [string]$obj.state
                url = [string]$obj.html_url
            }
        }
    }

    $args = @("pr", "view", $trimmed, "--json", "state,mergedAt,url")
    if (-not [string]::IsNullOrWhiteSpace($Repo)) {
        $args += @("--repo", $Repo)
    }
    $json = Invoke-Gh -CliArgs $args
    $obj = $json | ConvertFrom-Json
    $isMerged = (-not [string]::IsNullOrWhiteSpace([string]$obj.mergedAt)) -or ([string]$obj.state -eq "MERGED")
    return @{
        merged = [bool]$isMerged
        state = [string]$obj.state
        url = [string]$obj.url
    }
}

function Assert-AllImpactedPullRequestsMerged {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName)
    if ($entries.Count -eq 0) {
        return @()
    }

    $pending = New-Object System.Collections.Generic.List[string]
    foreach ($entry in $entries) {
        if ($entry.impact -ne "yes") { continue }
        if ($entry.impactType -eq "traceability_only" -or $entry.impactType -eq "no_code_change") { continue }
        $status = Get-PullRequestMergeStatus -PrReference $entry.pr -Repo ""
        if (-not $status.merged) {
            $pending.Add("$($entry.repo): $($entry.pr) [$($status.state)]")
        }
    }

    if ($pending.Count -gt 0) {
        throw "No se puede archivar: existen PRs sin merge. $($pending -join '; ')"
    }

    return $entries
}

function Assert-OrchestratedReposReadyForArchive {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    Assert-SyncHasConcreteRepos -RepoRoot $RepoRoot -ChangeName $ChangeName

    $workspaceRoot = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
    $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName)
    if ($entries.Count -eq 0) {
        return @()
    }

    $catalog = Get-ImpactRepoCatalog
    $catalogLookup = @{}
    foreach ($repo in $catalog) {
        $catalogLookup[$repo.ToLowerInvariant()] = $repo
    }

    $ready = New-Object System.Collections.Generic.List[object]
    $pending = New-Object System.Collections.Generic.List[string]
    foreach ($entry in $entries) {
        if ($entry.impact -ne "yes") { continue }

        $repoName = [string]$entry.repo
        if (-not $catalogLookup.ContainsKey($repoName.ToLowerInvariant())) {
            $pending.Add(("{0}: repo fuera del catalogo" -f $repoName))
            continue
        }

        $canonicalRepo = $catalogLookup[$repoName.ToLowerInvariant()]
        try {
            $targetRepoRoot = Resolve-RepoRootForCatalogName -WorkspaceRoot $workspaceRoot -RepoName $canonicalRepo
        }
        catch {
            $pending.Add(("{0}: {1}" -f $canonicalRepo, $_.Exception.Message))
            continue
        }

        $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $targetRepoRoot
        $prStatus = @{
            merged = $true
            state = "not_required"
            url = [string]$entry.pr
        }
        if ($entry.impactType -ne "traceability_only" -and $entry.impactType -ne "no_code_change") {
            $prStatus = Get-PullRequestMergeStatus -PrReference $entry.pr -Repo $repoContext.githubRepo
            if (-not $prStatus.merged) {
                $pending.Add(("{0}: {1} [{2}]" -f $canonicalRepo, $entry.pr, $prStatus.state))
                continue
            }
        }

        $baseBranch = [string]$repoContext.baseBranch
        if ($entry.impactType -ne "traceability_only" -and $entry.impactType -ne "no_code_change") {
            try {
                $baseBranch = Assert-ChangeMergedInGit -RepoRoot $targetRepoRoot -ChangeName $ChangeName -PrReference ([string]$entry.pr) -Repo ([string]$repoContext.githubRepo)
            }
            catch {
                # In orchestrated archive, a merged PR is the source of truth.
                # Satellite branches may already be deleted or no longer be direct ancestors.
            }
        }

        $ready.Add([pscustomobject]@{
                repo = $canonicalRepo
                repoRoot = $targetRepoRoot
                baseBranch = $baseBranch
                pr = [string]$entry.pr
                prUrl = [string]$prStatus.url
                impactType = [string]$entry.impactType
            })
    }

    if ($pending.Count -gt 0) {
        throw "No se puede archivar en modo orquestado: existen repos/PRs sin merge. $($pending -join '; ')"
    }

    return @($ready.ToArray())
}

function Push-OrchestratorArchive {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $repoName = Split-Path $RepoRoot -Leaf
    if ($repoName -ne "DocuArchiCore") {
        return @{
            pushed = $false
            reason = "not-orchestrator"
        }
    }

    Push-Location $RepoRoot
    try {
        $addTargets = @("openspec/changes")
        $specsRoot = Join-Path $RepoRoot "openspec\specs"
        if (Test-Path $specsRoot) {
            $addTargets += "openspec/specs"
        }

        Invoke-Git -CliArgs (@("add", "--") + $addTargets) | Out-Null
        $staged = Invoke-Git -CliArgs (@("diff", "--cached", "--name-only", "--") + $addTargets)
        if ([string]::IsNullOrWhiteSpace($staged)) {
            return @{
                pushed = $false
                reason = "no-changes"
            }
        }

        Invoke-Git -CliArgs @("commit", "-m", "opsxj: archive $ChangeName") | Out-Null
        $branch = Invoke-Git -CliArgs @("rev-parse", "--abbrev-ref", "HEAD")
        $toolConfig = Get-ToolConfig
        $remoteName = $toolConfig.gitRemoteName
        if ([string]::IsNullOrWhiteSpace($remoteName)) { $remoteName = "origin" }
        if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -eq "1") {
            return @{
                pushed = $false
                reason = "test-skip-push"
                branch = $branch
                remote = $remoteName
            }
        }
        Invoke-Git -CliArgs @("push", $remoteName, $branch) | Out-Null
        return @{
            pushed = $true
            branch = $branch
            remote = $remoteName
        }
    }
    finally {
        Pop-Location
    }
}

function Get-OpenPullRequest {
    param(
        [string]$BranchName,
        [string]$Repo
    )

    $toolConfig = Get-ToolConfig
    $githubToken = [string]$toolConfig.githubToken

    if (-not [string]::IsNullOrWhiteSpace($githubToken) -and -not [string]::IsNullOrWhiteSpace($Repo)) {
        try {
            $owner = ($Repo -split "/", 2)[0]
            $head = [uri]::EscapeDataString("${owner}:$BranchName")
            $uri = "https://api.github.com/repos/$Repo/pulls?state=open&head=$head&per_page=1"
            $items = @(Invoke-GitHubApi -Method "Get" -Uri $uri -Token $githubToken -Body $null)
            foreach ($item in $items) {
                $url = [string]$item.html_url
                if ([string]::IsNullOrWhiteSpace($url)) {
                    continue
                }

                return [pscustomobject]@{
                    number = [string]$item.number
                    title = [string]$item.title
                    url = $url
                }
            }
        }
        catch {
            return $null
        }
    }

    try {
        $args = @("pr", "list", "--head", $BranchName, "--state", "open", "--json", "number,title,url")
        if (-not [string]::IsNullOrWhiteSpace($Repo)) {
            $args += @("--repo", $Repo)
        }

        $json = Invoke-Gh -CliArgs $args
        if (-not $json) { return $null }

        $items = @($json | ConvertFrom-Json)
        foreach ($item in $items) {
            $url = [string]$item.url
            if ([string]::IsNullOrWhiteSpace($url)) {
                continue
            }

            return $item
        }
    }
    catch {
        return $null
    }

    return $null
}

function Finalize-OrchestratorArchiveToMain {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$Mode = "legacy"
    )

    $repoName = Split-Path $RepoRoot -Leaf
    if ($repoName -ne "DocuArchiCore") {
        return @{
            finalized = $false
            reason = "not-orchestrator"
        }
    }

    Push-Location $RepoRoot
    try {
        $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
        $remoteName = [string]$repoContext.remoteName
        $githubRepo = [string]$repoContext.githubRepo
        $baseBranch = [string]$repoContext.baseBranch
        $currentBranch = Invoke-Git -CliArgs @("rev-parse", "--abbrev-ref", "HEAD")

        if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -eq "1") {
            return @{
                finalized = $false
                reason = "test-skip-finalize"
                branch = $currentBranch
                baseBranch = $baseBranch
            }
        }

        $hasDiff = $false
        Invoke-Git -CliArgs @("diff", "--quiet", "$remoteName/$baseBranch..HEAD") -IgnoreExitCode | Out-Null
        if ($LASTEXITCODE -ne 0) {
            $hasDiff = $true
        }
        if (-not $hasDiff) {
            return @{
                finalized = $false
                reason = "no-diff"
                branch = $currentBranch
                baseBranch = $baseBranch
            }
        }

        $openPr = Get-OpenPullRequest -BranchName $currentBranch -Repo $githubRepo
        if ($null -eq $openPr) {
            $title = "$IssueKey archive closeout"
            $body = @(
                "Generated by opsxj:orchestrate:archive.",
                "",
                "- Jira: $IssueKey",
                "- Archive closeout for branch: $currentBranch"
            ) -join "`n"

            $createArgs = @("pr", "create", "--base", $baseBranch, "--head", $currentBranch, "--title", $title, "--body", $body)
            if (-not [string]::IsNullOrWhiteSpace($githubRepo)) {
                $createArgs += @("--repo", $githubRepo)
            }
            $prUrl = Invoke-Gh -CliArgs $createArgs
            $openPr = Get-OpenPullRequest -BranchName $currentBranch -Repo $githubRepo
            if ($null -eq $openPr -and -not [string]::IsNullOrWhiteSpace($prUrl)) {
                return @{
                    finalized = $false
                    reason = "created-pr"
                    url = $prUrl.Trim()
                }
            }
        }

        if ($null -ne $openPr) {
            $mergeArgs = @("pr", "merge", [string]$openPr.number, "--merge", "--delete-branch=false")
            if (-not [string]::IsNullOrWhiteSpace($githubRepo)) {
                $mergeArgs += @("--repo", $githubRepo)
            }
            Invoke-Gh -CliArgs $mergeArgs | Out-Null
            return @{
                finalized = $true
                number = [string]$openPr.number
                url = [string]$openPr.url
                branch = $currentBranch
                baseBranch = $baseBranch
            }
        }

        return @{
            finalized = $false
            reason = "pr-unresolved"
            branch = $currentBranch
            baseBranch = $baseBranch
        }
    }
    finally {
        Pop-Location
    }
}

function Test-IsArchiveCloseoutPrEnabled {
    $raw = [string]$env:OPSXJ_ENABLE_ARCHIVE_CLOSEOUT_PR
    if ([string]::IsNullOrWhiteSpace($raw)) {
        return $false
    }

    switch ($raw.Trim().ToLowerInvariant()) {
        "1" { return $true }
        "true" { return $true }
        "yes" { return $true }
        "on" { return $true }
        default { return $false }
    }
}

function Write-ChangeArtifacts {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [hashtable]$Issue,
        [string[]]$SelectedRepos,
        [string[]]$MigrationReadOnlyRepoPaths,
        [string]$MigrationFunctionName
    )

    $changeRoot = Join-Path $RepoRoot "openspec\\changes\\$ChangeName"
    $proposalPath = Join-Path $changeRoot "proposal.md"
    $designPath = Join-Path $changeRoot "design.md"
    $tasksPath = Join-Path $changeRoot "tasks.md"
    $syncPath = Join-Path $changeRoot "sync.md"

    $capability = "jira-" + (To-KebabCase $Issue.key)
    $specDir = Join-Path $changeRoot ("specs\\" + $capability)
    $specPath = Join-Path $specDir "spec.md"
    New-Item -ItemType Directory -Path $specDir -Force | Out-Null

    $proposal = @(
        "## Why",
        "",
        "Se requiere acelerar la creacion de cambios OpenSpec basados en Jira para reducir trabajo manual y mantener consistencia.",
        "",
        "## What Changes",
        "",
        "- Crear artefactos base del cambio a partir del issue $($Issue.key).",
        "- Usar summary y description de Jira como contexto inicial de propuesta.",
        "- Dejar el cambio listo para refinamiento en design.md, tasks.md y specs/.",
        "",
        "## Capabilities",
        "",
        "### New Capabilities",
        "- ${capability}: Inicio de cambio OpenSpec originado en Jira issue $($Issue.key).",
        "",
        "### Modified Capabilities",
        "- None.",
        "",
        "## Impact",
        "",
        "- Jira issue: $($Issue.url)",
        "- OpenSpec change path: openspec/changes/$ChangeName/",
        "- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md",
        "- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).",
        "- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md"
    ) -join "`n"

    $design = @(
        "## Context",
        "",
        "- Jira issue key: $($Issue.key)",
        "- Jira summary: $($Issue.summary)",
        "- Jira URL: $($Issue.url)",
        "",
        "## Context Reference",
        "",
        "<!-- code-readability-policy: v1 -->",
        "<!-- documentation-local-policy: v1 -->",
        "<!-- documentation-radiography-policy: v1 -->",
        "- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)",
        "- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.",
        "- Calidad documental obligatoria radiografia-v1 de esa norma: secuencia propia por API, clases con atributos/operaciones reales, filtros/helpers HTTP y visor con SVG/PNG. Declarar qualityPolicy en cada documentation-local.json y qualityReview en diagram-contract.json; publish bloquea omisiones.",
        "- openspec/context/multi-repo-context.md",
        "- openspec/context/OPSXJ_BACKEND_RULES.md",
        "- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md",
        "",
        "## Problem Statement",
        "",
        $Issue.description,
        "",
        "## Approach",
        "",
        "- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.",
        "- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.",
        "- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.",
        "- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.",
        "- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.",
        "- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.",
        "- Definir alcance y no-alcance antes de implementar.",
        "- Validar con openspec.cmd validate $ChangeName.",
        "",
        (Get-PrCompositionStrategyTemplate)
    ) -join "`n"

    $tasks = @(
        "## 1. Discovery",
        "",
        "- [ ] 1.1 Revisar el issue Jira $($Issue.key) y confirmar alcance.",
        "- [ ] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.",
        "- [ ] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo.",
        "",
        "## 2. Validacion Arquitectonica Inicial",
        "",
        "- [ ] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.",
        "- [ ] 2.2 Confirmar repos impactados y responsabilidad por repo.",
        "- [ ] 2.3 Confirmar rutas destino antes de crear archivos.",
        "- [ ] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.",
        "- [ ] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.",
        "",
        "## 3. Especificacion",
        "",
        "- [ ] 3.1 Completar specs/$capability/spec.md con requisitos finales.",
        "- [ ] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.",
        "- [ ] 3.3 Verificar escenarios testables por requisito.",
        "",
        "## 4. Implementacion Por Repo",
        "",
        "- [ ] 4.1 Controller solo en DocuArchi.Api si aplica.",
        "- [ ] 4.2 DTOs solo en MiApp.DTOs si aplica.",
        "- [ ] 4.3 Models solo en MiApp.Models si aplica.",
        "- [ ] 4.4 Services/UseCases solo en MiApp.Services si aplica.",
        "- [ ] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.",
        "- [ ] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.",
        "- [ ] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.",
        "- [ ] 4.8 Aplicar LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol (verbo y objeto/finalidad), Async y XML util en metodos publicos/privados, interfaces y constructores incluidos primarios. summary explica comportamiento, param coincide con cada parametro real y returns describe resultados. Excepciones de nombre justificadas por compatibilidad; sin renombrado general historico.",
        "",
        "## 5. Documentacion Tecnica",
        "",
        "- [ ] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.",
        "- [ ] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.",
        "- [ ] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.",
        "- [ ] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.",
        "- [ ] 5.5 Aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md al cierre: contrastar documentacion existente con codigo, declarar alcance y diagramas requeridos en documentation-local.json de cada carpeta, inventario/casos de uso en diagram-contract.json y politica local-documentation.json del cambio. No reconstruir documentacion por duplicado ni modificar CI.",
        "- [ ] 5.6 Obligatorio radiografia-v1: crear 04-Funciones-Resumen.md con Repo, Ruta, Funcion y Responsabilidad. Mostrar atributos/propiedades y operaciones reales en clases, con members ligados a simbolos y propietario. Una secuencia principal por verbo/ruta, con endpoint y viewRole endpoint, accion real y diagramas adicionales registrados en requiredDiagrams.",
        "- [ ] 5.7 Contrastar orden, parametros, retornos y errores con codigo: incluir filtros, middleware y helpers consumidos, distinguir callbacks MVC de llamadas del controlador, excepciones condicionales, cortocircuitos sin continuar la accion y serializacion posterior. Revisar colaboradores en qualityReview.endpoints; no esconder codigo como concepto ni afirmar radiografia completa con llamadas agrupadas sin justificar alcance.",
        "- [ ] 5.8 Entregar Diagramas/Visor.html con zoom y todas las vistas SVG/PNG legibles. Registrar revision semantica/visual vigente en Evidencias/Revision-Calidad-Documental.md y qualityReview.visualReview con SHA256. Declarar qualityPolicy radiografia-v1 en cada documentation-local.json; el gate local bloquea omisiones antes de publish.",
        "- [ ] 5.9 Documentar JSON entrante/saliente, errores y su identificacion en codigo. Si se declara E2E ejecutado, aportar comandos, entradas/salidas reales y tablas antes/despues cuando aplique, con hashes en qualityReview.e2e: un ejemplo, mock o supuesto no es E2E real. Si no se ejecuto, declararlo con motivo. Incluir SQL de creacion/migracion cuando corresponda en qualityReview.sql, o justificar no aplicabilidad.",
        "",
        "## 6. Pruebas",
        "",
        "- [ ] 6.1 Ejecutar build.",
        "- [ ] 6.2 Ejecutar tests unitarios/focales.",
        "- [ ] 6.3 Ejecutar contract tests si toca API/DTO/JSON.",
        "- [ ] 6.4 Ejecutar DI tests si toca composicion.",
        "- [ ] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.",
        "- [ ] 6.6 Ejecutar npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json> sobre repositorios/base del cambio; inspeccionar inventario y exclusiones, corregir nombres genericos y XML ausente/vacio/inconsistente. No confundir estructura valida con significado correcto.",
        "",
        "## 7. Revision Arquitectonica Antes De Publish",
        "",
        "- [ ] 7.1 Ejecutar revision contra backend-architecture-review.",
        "- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.",
        "- [ ] 7.3 Declarar apiErrorReview.scope y reason; para APIs nuevas o cambios de errores aportar evidencia de codigo, pruebas ejecutadas y resultados por ERR-01..08 con SHA256. Un PASS textual no acredita implementacion.",
        "- [ ] 7.4 Corregir hallazgos bloqueantes antes de orchestrate:publish.",
        "- [ ] 7.5 Revisar significado en espanol, comportamiento, errores y efectos por miembro afectado; registrar reviewedBy, reviewedAtUtc, id, sourceHash, status y explanation en architecture-review.json.codeReadabilityReview; justificar nombres impuestos por framework/dependencia/contrato. Ejecutar validador con -Verify antes de publish. Traspasar explicitamente LEG-01..08 y AGENTS.md a repos hermanos.",
        "- [ ] 7.6 Ejecutar validacion documental final solo local: npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath <documentation-local.json>. Corregir diagramas/simbolos/firmas/inventario/casos y pendientes; conservar reporte vigente por hashes. La prueba estructural no demuestra fidelidad completa del comportamiento. Sin tareas nuevas en CI.",
        "",
        "## 8. Publicacion",
        "",
        "- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->",
        "- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->"
    ) -join "`n"

    $spec = @(
        "## ADDED Requirements",
        "",
        "### Requirement: Traceability to Jira issue",
        "The system MUST keep traceability between this OpenSpec change and Jira issue $($Issue.key).",
        "",
        "#### Scenario: Change references Jira issue",
        "- **WHEN** a reviewer opens the change artifacts",
        "- **THEN** proposal and design identify Jira issue $($Issue.key)",
        "",
        "### Requirement: Backend update rules baseline",
        "Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.",
        "",
        "#### Scenario: Missing implementation constraints",
        "- **WHEN** proposal/design/tasks are reviewed",
        "- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements",
        "",
        "### Requirement: Legibilidad de metodos afectados",
        "Los metodos C# nuevos o modificados MUST cumplir LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol, XML util y revision semantica con evidencia vigente; incluir la norma en traspasos a repos hermanos.",
        "",
        "#### Scenario: Validacion previa a publicacion",
        "- **WHEN** se revisa la implementacion para publicar",
        "- **THEN** se valida codigo afectado y codeReadabilityReview por miembro/hash, sin aprobar significado solo por etiquetas XML ni renombrar codigo historico intacto",
        "",
        "### Requirement: Validacion documental local al cierre",
        "El cierre MUST aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md contra codigo, diagramas requeridos, inventario y casos de uso existentes, conservando CI sin tareas nuevas.",
        "",
        "#### Scenario: Documentacion incompleta antes de publicar",
        "- **WHEN** falta un diagrama, simbolo, firma, inventario o evidencia local vigente",
        "- **THEN** corregir la documentacion y ejecutar el control local antes de publicar; no declarar fidelidad completa solo por correspondencia estructural"
    ) -join "`n"

    $templatePath = Join-Path $RepoRoot "openspec\\context\\REPO_IMPACT_TEMPLATE.md"
    if (Test-Path $templatePath) {
        $sync = Get-Content -Path $templatePath -Raw
        $sync = $sync.Replace("ABC-123", $Issue.key)
        $sync = $sync.Replace("<short summary>", $Issue.summary)
        $sync = $sync.Replace("<change-name>", $ChangeName)
    }
    else {
        $sync = @(
            "## Repo Impact Plan",
            "",
            ("Ticket: {0}  " -f $Issue.key),
            ("Summary: {0}  " -f $Issue.summary),
            ("Change: openspec/changes/{0}/" -f $ChangeName),
            "",
            "## Impact Matrix",
            "",
            "| Repo | Impacta? | Tipo impacto | Motivo | opsxj:new | PR | opsxj:archive | Estado |",
            "|---|---|---|---|---|---|---|---|",
            "| `DocuArchi.Api` | `pending` | `pending` | `pending` | `pending` | `pending` | `pending` | `todo` |",
            "| `DocuArchiCore` | `pending` | `pending` | `pending` | `pending` | `pending` | `pending` | `todo` |",
            "| `DocuArchiCore.Abstractions` | `pending` | `pending` | `pending` | `pending` | `pending` | `pending` | `todo` |",
            "| `DocuArchiCore.Web` | `pending` | `pending` | `pending` | `pending` | `pending` | `pending` | `todo` |",
            "| `MiApp.DTOs` | `pending` | `pending` | `pending` | `pending` | `pending` | `pending` | `todo` |",
            "| `MiApp.Services` | `pending` | `pending` | `pending` | `pending` | `pending` | `pending` | `todo` |",
            "| `MiApp.Repository` | `pending` | `pending` | `pending` | `pending` | `pending` | `pending` | `todo` |",
            "| `MiApp.Models` | `pending` | `pending` | `pending` | `pending` | `pending` | `pending` | `todo` |",
            "",
            "## Rule",
            "",
            '- Mark impacted repos first (`Impacta?` = `yes/no`) and classify `Tipo impacto`.',
            '- `implementation_required` exige branch, commit, PR y merge para ese repo.',
            '- `traceability_only` mantiene trazabilidad central sin obligar PR vacio.',
            '- `no_code_change` deja el repo explicitamente fuera de cambios.'
        ) -join "`n"
    }
    $sync += "`n`n## Legibilidad en traspasos`n`n- Incluir AGENTS.md y Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) en cada traspaso a repos hermanos; no se heredan automaticamente. Exigir nombres descriptivos en espanol, XML util, validacion del codigo y codeReadabilityReview vigente por miembro.`n"
    $sync += "`n- Para documentacion aplicar Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08); el coordinador valida localmente las fuentes del alcance al cierre, sin tareas nuevas en CI.`n"
    $sync = Apply-ImpactSelectionToSync -SyncText $sync -SelectedRepos $SelectedRepos
    if ($MigrationReadOnlyRepoPaths -and $MigrationReadOnlyRepoPaths.Count -gt 0) {
        $title = "## Migration Read-Only Repositories"
        if (-not [string]::IsNullOrWhiteSpace($MigrationFunctionName)) {
            $title = "## Migration Read-Only Repositories (`MIGRACION-NET $MigrationFunctionName`)"
        }
        $migrationNotes = @("", $title, "")
        foreach ($path in $MigrationReadOnlyRepoPaths) {
            $migrationNotes += ('- `solo consulta`: `{0}`' -f $path)
        }
        $sync = $sync + ("`n" + ($migrationNotes -join "`n"))
    }

    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    # A second orchestrate:new run must preserve human refinements and the
    # persisted orchestration state. Missing artifacts are still generated so
    # partially-created changes remain recoverable.
    foreach ($artifact in @(
            @{ path = $proposalPath; content = $proposal },
            @{ path = $designPath; content = $design },
            @{ path = $tasksPath; content = $tasks },
            @{ path = $specPath; content = $spec },
            @{ path = $syncPath; content = $sync }
        )) {
        if (-not (Test-Path -LiteralPath ([string]$artifact.path))) {
            [System.IO.File]::WriteAllText([string]$artifact.path, [string]$artifact.content, $utf8NoBom)
        }
    }
}

function Get-ChangeTasksPath {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )
    return (Join-Path $RepoRoot ("openspec\changes\{0}\tasks.md" -f $ChangeName))
}

function Resolve-OpenSpecChangeLocation {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $activeRoot = Join-Path $RepoRoot ("openspec\changes\{0}" -f $ChangeName)
    if (Test-Path -LiteralPath $activeRoot) {
        return [pscustomobject]@{
            changeRoot = $activeRoot
            lifecycle = "active"
            archivePath = ""
        }
    }

    $archiveRoot = Join-Path $RepoRoot "openspec\changes\archive"
    if (Test-Path -LiteralPath $archiveRoot) {
        $matches = @(Get-ChildItem -LiteralPath $archiveRoot -Directory -ErrorAction SilentlyContinue | Where-Object {
                $_.Name -like "*-$ChangeName"
            } | Sort-Object Name -Descending)
        if ($matches.Count -gt 0) {
            return [pscustomobject]@{
                changeRoot = $matches[0].FullName
                lifecycle = "archived"
                archivePath = $matches[0].FullName
            }
        }
    }

    return [pscustomobject]@{
        changeRoot = $activeRoot
        lifecycle = "missing"
        archivePath = ""
    }
}

function Get-ChangeTasksPathForRead {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $location = Resolve-OpenSpecChangeLocation -RepoRoot $RepoRoot -ChangeName $ChangeName
    return (Join-Path $location.changeRoot "tasks.md")
}

function Get-OpenSpecPendingTasks {
    param(
        [string]$RepoRoot,
        [string]$ChangeName
    )

    $tasksPath = Get-ChangeTasksPathForRead -RepoRoot $RepoRoot -ChangeName $ChangeName
    if (-not (Test-Path -LiteralPath $tasksPath)) {
        throw "tasks.md not found for change '$ChangeName' at '$tasksPath'."
    }

    $pending = New-Object System.Collections.Generic.List[string]
    $lines = Get-Content -LiteralPath $tasksPath
    for ($i = 0; $i -lt $lines.Count; $i++) {
        $line = [string]$lines[$i]
        if ($line -match '^\s*-\s\[\s\]\s+') {
            [void]$pending.Add(("{0}: {1}" -f ($i + 1), $line.Trim()))
        }
    }

    return @($pending)
}

function Test-BoolText {
    param([string]$Value)

    if ([string]::IsNullOrWhiteSpace($Value)) { return $false }
    switch ($Value.Trim().ToLowerInvariant()) {
        "1" { return $true }
        "true" { return $true }
        "yes" { return $true }
        "on" { return $true }
        default { return $false }
    }
}

function New-OpsxjTimingContext {
    return [pscustomobject]@{
        startedUtc = (Get-Date).ToUniversalTime()
        phases = [ordered]@{}
    }
}

function Add-OpsxjTimingPhase {
    param(
        [object]$Timing,
        [string]$Name,
        [datetime]$StartedUtc
    )

    if ($null -eq $Timing -or [string]::IsNullOrWhiteSpace($Name)) { return }
    $elapsed = [int64]([datetime]::UtcNow - $StartedUtc).TotalMilliseconds
    $Timing.phases[$Name] = $elapsed
}

function Get-SafeArchiveWorktreePath {
    param(
        [string]$RepoRoot,
        [string]$WorktreePath
    )

    if ([string]::IsNullOrWhiteSpace($WorktreePath)) { return "" }
    try {
        $workspaceRoot = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
        $managedRoot = [System.IO.Path]::GetFullPath((Join-Path $workspaceRoot ".tmp\opsxj-archive")).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar)
        $candidate = [System.IO.Path]::GetFullPath($WorktreePath).TrimEnd([System.IO.Path]::DirectorySeparatorChar, [System.IO.Path]::AltDirectorySeparatorChar)
        if ($candidate -eq $managedRoot) { return "" }
        if (-not $candidate.StartsWith(($managedRoot + [System.IO.Path]::DirectorySeparatorChar), [System.StringComparison]::OrdinalIgnoreCase)) { return "" }
        return $candidate
    }
    catch {
        return ""
    }
}

function New-FlowMetricPhase {
    param(
        [string]$State,
        [string]$StartedAtUtc,
        [string]$CompletedAtUtc,
        [int64]$DurationMs,
        [string]$Source = "opsxj"
    )

    return [pscustomobject]@{
        state = $State
        startedAtUtc = $StartedAtUtc
        completedAtUtc = $CompletedAtUtc
        durationMs = $DurationMs
        source = $Source
    }
}

function New-ArchiveFlowMetrics {
    param(
        [string]$IssueKey,
        [string]$ChangeName,
        [object]$OrchestrationState,
        [datetime]$ArchiveStartedUtc
    )

    $capturedUtc = [datetime]::UtcNow
    $capturedText = $capturedUtc.ToString("o")
    $startedText = if ($OrchestrationState -and -not [string]::IsNullOrWhiteSpace([string]$OrchestrationState.createdAtUtc)) {
        [string]$OrchestrationState.createdAtUtc
    }
    elseif ($OrchestrationState -and -not [string]::IsNullOrWhiteSpace([string]$OrchestrationState.updatedAtUtc)) {
        [string]$OrchestrationState.updatedAtUtc
    }
    else {
        $ArchiveStartedUtc.ToString("o")
    }
    $archiveStartedText = $ArchiveStartedUtc.ToString("o")
    $archiveDuration = [int64]($capturedUtc - $ArchiveStartedUtc).TotalMilliseconds

    return [pscustomobject]@{
        schemaVersion = 1
        flowRunId = if ($OrchestrationState) { [string]$OrchestrationState.flowRunId } else { [guid]::NewGuid().ToString("N") }
        issueKey = $IssueKey
        changeName = $ChangeName
        capturedAtUtc = $capturedText
        phases = [pscustomobject]@{
            planning = New-FlowMetricPhase -State "observed" -StartedAtUtc $startedText -CompletedAtUtc $capturedText -DurationMs 0 -Source "orchestration-state"
            publication = New-FlowMetricPhase -State "observed" -StartedAtUtc $startedText -CompletedAtUtc $capturedText -DurationMs 0 -Source "orchestration-state"
            dependencyWait = New-FlowMetricPhase -State "not_measured" -StartedAtUtc "" -CompletedAtUtc "" -DurationMs 0 -Source "not_available"
            ci = New-FlowMetricPhase -State "pending" -StartedAtUtc $capturedText -CompletedAtUtc "" -DurationMs 0 -Source "github_checks"
            merge = New-FlowMetricPhase -State "pending" -StartedAtUtc "" -CompletedAtUtc "" -DurationMs 0 -Source "github_pull_request"
            evidence = New-FlowMetricPhase -State "completed" -StartedAtUtc $capturedText -CompletedAtUtc $capturedText -DurationMs 0 -Source "validation-evidence.json"
            archive = New-FlowMetricPhase -State "prepared" -StartedAtUtc $archiveStartedText -CompletedAtUtc $capturedText -DurationMs $archiveDuration -Source "opsxj"
            jira = New-FlowMetricPhase -State "pending_remote_verification" -StartedAtUtc "" -CompletedAtUtc "" -DurationMs 0 -Source "jira"
        }
    }
}

function Read-FlowMetrics {
    param([string]$ChangeRoot)

    $path = Join-Path $ChangeRoot "flow-metrics.json"
    if (-not (Test-Path -LiteralPath $path)) {
        return [pscustomobject]@{ exists = $false; path = $path; error = ""; data = $null }
    }
    try {
        return [pscustomobject]@{ exists = $true; path = $path; error = ""; data = (Get-Content -LiteralPath $path -Raw | ConvertFrom-Json) }
    }
    catch {
        return [pscustomobject]@{ exists = $true; path = $path; error = $_.Exception.Message; data = $null }
    }
}

function Complete-OpsxjTiming {
    param(
        [object]$Timing,
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$FlowName,
        [string]$Mode = "legacy"
    )

    if ($null -eq $Timing) { return }
    $Timing.phases["totalMs"] = [int64]([datetime]::UtcNow - [datetime]$Timing.startedUtc).TotalMilliseconds

    Write-Output "Timing summary"
    foreach ($key in @($Timing.phases.Keys)) {
        $ms = [int64]$Timing.phases[$key]
        Write-Output ("- {0}: {1:n1}s" -f $key, ($ms / 1000.0))
    }

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "timing_summary" -Status "ok" -Message ("Timing summary for {0}." -f $FlowName) -Data @{ flow = $FlowName; phases = $Timing.phases } -Mode $Mode
}

function Assert-TasksCompletedForFlow {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$Mode,
        [string]$FlowName,
        [switch]$ForceIncompleteTasks
    )

    $allPendingItems = @(Get-OpenSpecPendingTasks -RepoRoot $RepoRoot -ChangeName $ChangeName)
    # Publication and handoff are terminal actions. Requiring them before
    # publish or archive creates a circular gate that previously required the
    # unsafe -ForceIncompleteTasks override. Only tasks explicitly marked by
    # the generated template are deferred; every other pending task still
    # blocks.
    $deferredItems = @()
    if ($FlowName -in @("opsxj:orchestrate:publish", "opsxj:orchestrate:archive", "opsxj:archive")) {
        $deferredItems = @($allPendingItems | Where-Object { $_ -match '<!--\s*opsxj:post-publish\s*-->' })
    }
    $pendingItems = @($allPendingItems | Where-Object { $_ -notin $deferredItems })
    $pendingCount = $pendingItems.Count
    if ($pendingCount -eq 0) {
        $message = if ($deferredItems.Count -gt 0) { "tasks.md validation passed; post-publish tasks are deferred." } else { "tasks.md validation passed." }
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "tasks_validation" -Status "ok" -Message $message -Data @{ change = $ChangeName; pendingCount = 0; pendingItems = @(); deferredPostPublishItems = @($deferredItems); forceOverride = [bool]$ForceIncompleteTasks; flow = $FlowName } -Mode $Mode
        return
    }

    if ($ForceIncompleteTasks) {
        Write-Output ("Warning: tasks.md has {0} pending task(s). Continuing due to -ForceIncompleteTasks." -f $pendingCount)
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "tasks_validation" -Status "warning" -Message "tasks.md has pending tasks but override was used." -Data @{ change = $ChangeName; pendingCount = $pendingCount; pendingItems = @($pendingItems); forceOverride = $true; flow = $FlowName } -Mode $Mode
        return
    }

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "tasks_validation" -Status "error" -Message "tasks.md has pending tasks." -Data @{ change = $ChangeName; pendingCount = $pendingCount; pendingItems = @($pendingItems); forceOverride = $false; flow = $FlowName } -Mode $Mode
    throw "Policy enforced: incomplete tasks in tasks.md. Complete tasks before $FlowName."
}

function Assert-OpenSpecReviewGate {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$Mode,
        [string]$FlowName,
        [switch]$ForceIncompleteTasks
    )

    $changeRoot = Join-Path $RepoRoot ("openspec\changes\{0}" -f $ChangeName)
    $proposalPath = Join-Path $changeRoot "proposal.md"
    $designPath = Join-Path $changeRoot "design.md"
    $tasksPath = Join-Path $changeRoot "tasks.md"
    $syncPath = Join-Path $changeRoot "sync.md"
    $specPath = Join-Path $changeRoot ("specs\jira-{0}\spec.md" -f (To-KebabCase $IssueKey))

    $missing = @()
    foreach ($path in @($proposalPath, $designPath, $tasksPath, $syncPath, $specPath)) {
        if (-not (Test-Path -LiteralPath $path)) {
            $missing += $path
        }
    }

    if ($missing.Count -gt 0) {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "openspec_review_gate" -Status "error" -Message "OpenSpec review gate failed: missing artifacts." -Data @{ change = $ChangeName; flow = $FlowName; missingArtifacts = @($missing) } -Mode $Mode
        throw "Policy enforced: OpenSpec artifacts must be reviewed before publish/archive. Missing artifacts detected."
    }

    $confirmed = Test-BoolText -Value ([string]$env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED)
    $reviewedBy = [string]$env:OPSXJ_OPENSPEC_REVIEWED_BY
    if ([string]::IsNullOrWhiteSpace($reviewedBy)) {
        $reviewedBy = [string]$env:USERNAME
    }
    $reviewedAt = (Get-Date).ToUniversalTime().ToString("o")

    if (-not $confirmed) {
        $checklist = @(
            "- proposal.md revisado",
            "- design.md revisado",
            "- specs/*/spec.md revisado",
            "- tasks.md actualizado y completo",
            "- sync.md consistente con repos impactados"
        ) -join "`n"

        if ($ForceIncompleteTasks) {
            Write-Output "Warning: OpenSpec review confirmation not provided. Continuing due to -ForceIncompleteTasks."
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "openspec_review_gate" -Status "warning" -Message "OpenSpec review gate bypassed by override." -Data @{ change = $ChangeName; flow = $FlowName; reviewedBy = $reviewedBy; reviewedAt = $reviewedAt; confirmed = $false; forceOverride = $true } -Mode $Mode
            return
        }

        Write-Output "OpenSpec review checklist:"
        Write-Output $checklist
        Write-Output "Set OPSXJ_OPENSPEC_REVIEW_CONFIRMED=1 (and optional OPSXJ_OPENSPEC_REVIEWED_BY) to confirm review."
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "openspec_review_gate" -Status "error" -Message "OpenSpec review confirmation missing." -Data @{ change = $ChangeName; flow = $FlowName; reviewedBy = $reviewedBy; reviewedAt = $reviewedAt; confirmed = $false; forceOverride = $false } -Mode $Mode
        throw "Policy enforced: OpenSpec artifacts must be reviewed before publish/archive."
    }

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "openspec_review_gate" -Status "ok" -Message "OpenSpec review gate confirmed." -Data @{ change = $ChangeName; flow = $FlowName; reviewedBy = $reviewedBy; reviewedAt = $reviewedAt; confirmed = $true; forceOverride = [bool]$ForceIncompleteTasks } -Mode $Mode
}

function Get-ArchitectureReviewGateMode {
    $raw = [string]$env:OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE
    if ([string]::IsNullOrWhiteSpace($raw)) {
        return "required"
    }

    $value = $raw.Trim().ToLowerInvariant()
    if ($value -in @("required", "advisory", "off")) {
        return $value
    }

    throw "Invalid OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE '$raw'. Allowed values: required, advisory, off."
}

function Test-ArchitectureReviewHasBlockingFindings {
    param([object]$Findings)

    if ($null -eq $Findings) { return $false }
    foreach ($finding in @($Findings)) {
        if ($null -eq $finding) { continue }

        $blocking = $false
        if ($finding.PSObject.Properties.Name -contains "blocking") {
            $blocking = Test-BoolText -Value ([string]$finding.blocking)
        }
        if ($blocking) { return $true }

        $severity = ""
        if ($finding.PSObject.Properties.Name -contains "severity") {
            $severity = ([string]$finding.severity).Trim().ToLowerInvariant()
        }
        if ($severity -in @("blocker", "blocking", "critical", "error")) {
            return $true
        }
    }

    return $false
}

function Test-ArchitectureReviewEvidenceCommit {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$ReviewedCommitSha,
        [string]$CurrentHead
    )

    if ([string]::IsNullOrWhiteSpace($ReviewedCommitSha) -or [string]::IsNullOrWhiteSpace($CurrentHead)) {
        return $false
    }

    $expectedPath = ("openspec/changes/{0}/architecture-review.json" -f $ChangeName)
    $parent = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "$CurrentHead^") -IgnoreExitCode
    if (-not [string]::IsNullOrWhiteSpace($parent) -and $parent.Trim() -eq $ReviewedCommitSha.Trim()) {
        $changedFilesRaw = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("diff-tree", "--no-commit-id", "--name-only", "-r", $CurrentHead)
        $changedFiles = @($changedFilesRaw -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
        if ($changedFiles.Count -eq 1 -and ([string]$changedFiles[0]).Replace("\", "/") -eq $expectedPath) {
            return $true
        }
    }

    # A squash merge replaces the reviewed commit SHA. It remains safe to
    # accept it only when the target tree differs from the reviewed tree by
    # the review evidence itself, proving no implementation changed after the
    # recorded review.
    $reviewedCommit = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "$ReviewedCommitSha^{commit}") -IgnoreExitCode
    if ([string]::IsNullOrWhiteSpace($reviewedCommit) -or $LASTEXITCODE -ne 0) {
        return $false
    }
    $changedFilesRaw = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("diff", "--name-only", $ReviewedCommitSha, $CurrentHead) -IgnoreExitCode
    if ($LASTEXITCODE -ne 0) {
        return $false
    }
    $changedFiles = @($changedFilesRaw -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    return ($changedFiles.Count -eq 1 -and ([string]$changedFiles[0]).Replace("\", "/") -eq $expectedPath)
}

function Test-ArchitectureReviewCoordinatorMetadataCommits {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$ReviewedCommitSha,
        [string]$CurrentHead
    )

    if ([string]::IsNullOrWhiteSpace($ReviewedCommitSha) -or [string]::IsNullOrWhiteSpace($CurrentHead)) {
        return $false
    }

    # Publish reconciliation changes only operational metadata. Accepting this
    # narrow set avoids invalidating the architecture review between a PR
    # publication cycle and the following controlled auto-merge cycle, while
    # continuing to reject every functional or documentation change.
    $reviewedCommit = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "$ReviewedCommitSha^{commit}") -IgnoreExitCode
    if ([string]::IsNullOrWhiteSpace($reviewedCommit) -or $LASTEXITCODE -ne 0) {
        return $false
    }

    $changedFilesRaw = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("diff", "--name-only", $ReviewedCommitSha, $CurrentHead) -IgnoreExitCode
    if ($LASTEXITCODE -ne 0) {
        return $false
    }

    $allowedPaths = @(
        ("openspec/changes/{0}/architecture-review.json" -f $ChangeName),
        ("openspec/changes/{0}/orchestration-state.json" -f $ChangeName),
        ("openspec/changes/{0}/sync.md" -f $ChangeName),
        ("openspec/changes/{0}/validation-evidence.json" -f $ChangeName)
    )
    $changedFiles = @($changedFilesRaw -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | ForEach-Object { ([string]$_).Replace("\", "/") })
    return ($changedFiles.Count -gt 0 -and @($changedFiles | Where-Object { $_ -notin $allowedPaths }).Count -eq 0)
}

function Get-ApiErrorEvidenceHash {
    param([string]$Path)
    # Avoid module auto-loading differences when Windows PowerShell is launched from pwsh in CI.
    $stream = [IO.File]::OpenRead($Path)
    $algorithm = [Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($algorithm.ComputeHash($stream)).Replace('-', '') }
    finally { $algorithm.Dispose(); $stream.Dispose() }
}

function Test-ApiErrorEvidenceFile {
    param([string]$RepoRoot, $Evidence)
    if ($null -eq $Evidence -or [string]::IsNullOrWhiteSpace([string]$Evidence.path) -or
        [string]$Evidence.sha256 -notmatch '^[a-fA-F0-9]{64}$') { return $false }
    try {
        $path = [string]$Evidence.path
        if (-not [IO.Path]::IsPathRooted($path)) { $path = Join-Path $RepoRoot $path }
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { return $false }
        return (Get-ApiErrorEvidenceHash -Path $path) -eq [string]$Evidence.sha256
    } catch { return $false }
}

function Test-ApiErrorImplementationReview {
    param([string]$RepoRoot, $Review)
    # Validate evidence integrity; semantic acceptance remains the reviewer's responsibility.
    $contract = $Review.apiErrorReview
    if ($null -eq $contract) { return 'apiErrorReview is required: declare scope and implementation evidence (ERR-01..08).' }
    if ([string]$contract.scope -notin @('new_api', 'existing_api_errors', 'not_applicable')) {
        return 'apiErrorReview.scope must be new_api, existing_api_errors or not_applicable.'
    }
    if ([string]::IsNullOrWhiteSpace([string]$contract.reason)) { 'apiErrorReview.reason must describe the reviewed scope.' }
    if ($contract.scope -eq 'not_applicable') { return }
    $requirements = @($contract.requirements)
    if ($requirements.Count -ne 8) { 'apiErrorReview requires exactly eight ERR-01..08 entries.' }
    foreach ($number in 1..8) {
        $id = 'ERR-{0:00}' -f $number
        $entries = @($requirements | Where-Object { $_.id -eq $id })
        if ($entries.Count -ne 1) { "$id requires one unique review entry."; continue }
        $entry = $entries[0]
        if ($id -eq 'ERR-07' -and $contract.scope -eq 'new_api' -and $entry.status -eq 'not_applicable' -and
            -not [string]::IsNullOrWhiteSpace([string]$entry.explanation)) { continue }
        if ($entry.status -ne 'passed' -or [string]::IsNullOrWhiteSpace([string]$entry.explanation)) {
            "$id requires passed status and an explanation of the observed behavior."
        }
        foreach ($kind in @('code', 'test', 'result')) {
            if (-not (Test-ApiErrorEvidenceFile -RepoRoot $RepoRoot -Evidence $entry.$kind)) {
                "$id.$kind requires an existing file and matching SHA256."
            }
        }
        if ([string]::IsNullOrWhiteSpace([string]$entry.testCommand) -or $entry.testOutcome -ne 'passed') {
            "$id requires the executed testCommand and passed testOutcome."
        }
    }
}

function Test-LegibilidadCodigoImplementado {
    <# Reanaliza repositorios del impacto sin preparar checkouts ni confiar en reportes anteriores. #>
    param([string]$RepoRoot, [string]$ChangeName, [string]$IssueKey, $Review)

    $designPath = Join-Path $RepoRoot "openspec/changes/$ChangeName/design.md"
    if (-not (Test-Path -LiteralPath $designPath) -or (Get-Content -LiteralPath $designPath -Raw) -notmatch 'code-readability-policy:\s*v1') { return }
    try {
        $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName | Where-Object { $_.impact -eq 'yes' -and $_.impactType -eq 'implementation_required' })
        if ($entries.Count -eq 0) { throw 'No hay repositorios de implementacion declarados para inspeccionar.' }
        $workspaceRoot = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
        $repositories = @()
        $hasProductionSource = $false
        $toolConfig = Get-ToolConfig
        foreach ($entry in $entries) {
            $repoName = [string]$entry.repo
            $checkout = if ($repoName -eq 'DocuArchiCore') { $RepoRoot } else { Resolve-RepoRootForCatalogName -WorkspaceRoot $workspaceRoot -RepoName $repoName }
            $branch = Invoke-GitAtRepoRoot -RepoRoot $checkout -CliArgs @('branch', '--show-current')
            if ($branch.Trim() -ne $ChangeName) {
                $managed = Get-OrchestratedRepoWorktreePath -WorkspaceRoot $workspaceRoot -RepoName $repoName -ChangeName $ChangeName -IssueKey $IssueKey
                if (-not (Test-Path -LiteralPath $managed)) { throw "No se encontro checkout del cambio para $repoName; preparar su implementacion antes de publicar." }
                $checkout = $managed
                $branch = Invoke-GitAtRepoRoot -RepoRoot $checkout -CliArgs @('branch', '--show-current')
                if ($branch.Trim() -ne $ChangeName) { throw "El worktree de $repoName no corresponde a $ChangeName." }
            }
            Push-Location $checkout
            try { $baseRef = Get-OrchestratedRepoBaseRef -BaseBranch ([string]$toolConfig.gitBaseBranch) -ExcludeBranch $ChangeName }
            finally { Pop-Location }
            if ([string]::IsNullOrWhiteSpace($baseRef)) { throw "No se encontro rama base local para $repoName." }
            $baseSha = Invoke-GitAtRepoRoot -RepoRoot $checkout -CliArgs @('merge-base', $baseRef, 'HEAD')
            $changed = Invoke-GitAtRepoRoot -RepoRoot $checkout -CliArgs @('diff', '--name-only', '--no-renames', $baseSha.Trim(), '--', '*.cs')
            $untracked = Invoke-GitAtRepoRoot -RepoRoot $checkout -CliArgs @('ls-files', '--others', '--exclude-standard', '--', '*.cs')
            foreach ($path in @(($changed + "`n" + $untracked) -split "`r?`n")) {
                if ($path -and $path -notmatch '(?i)(^|/)(tests?|tools|bin|obj|generated|[^/]+\.Tests)/|\.(g|generated|designer)\.cs$' -and (Test-Path -LiteralPath (Join-Path $checkout $path))) { $hasProductionSource = $true }
            }
            $repositories += @{ name = $repoName; root = $checkout; baseRef = $baseRef }
        }
        # Los cambios sin fuentes productivas no necesitan SDK ni evidencia semantica vacia.
        if (-not $hasProductionSource) { return }
        $validator = Join-Path $PSScriptRoot 'code-readability-review.ps1'
        if (-not (Test-Path -LiteralPath $validator)) { throw 'Falta code-readability-review.ps1 en el coordinador.' }
        $requestPath = [IO.Path]::GetTempFileName()
        try {
            $request = @{ repositories = @($repositories); review = $Review.codeReadabilityReview } | ConvertTo-Json -Depth 30
            [IO.File]::WriteAllText($requestPath, $request, (New-Object Text.UTF8Encoding($false)))
            $output = & powershell -NoProfile -ExecutionPolicy Bypass -File $validator -RequestPath $requestPath -Verify 2>&1
            if ($LASTEXITCODE -ne 0) { 'LEG-01..08: ' + (($output | ForEach-Object { "$_" }) -join "`n") }
        }
        finally { Remove-Item -LiteralPath $requestPath -Force -ErrorAction SilentlyContinue }
    }
    catch { 'LEG-01..08: ' + $_.Exception.Message }
}

function Assert-ArchitectureReviewGate {
    param(
        [string]$RepoRoot,
        [string]$ChangeName,
        [string]$IssueKey,
        [string]$Mode,
        [string]$FlowName
    )

    $changeRoot = Join-Path $RepoRoot ("openspec\changes\{0}" -f $ChangeName)
    $localDocDesign = Join-Path $changeRoot 'design.md'
    $designText = if (Test-Path -LiteralPath $localDocDesign) { Get-Content -LiteralPath $localDocDesign -Raw } else { '' }
    $requiresRadiography = $designText -match 'documentation-radiography-policy:\s*v1'
    if ($requiresRadiography) {
        if ($designText -notmatch 'documentation-local-policy:\s*v1') { throw 'DOC_QUALITY_POLICY_REQUIRED: radiografia-v1 requiere documentation-local-policy: v1.' }
        $module = Join-Path $RepoRoot 'Tools/jira-open/documentation-local.ps1'
        if (-not (Test-Path -LiteralPath $module)) { throw 'DOC_LOCAL_RUNNER: falta documentation-local.ps1.' }
        . $module
        $qualityErrors = @(Test-DocumentacionLocalCambio -RepoRoot $RepoRoot -ChangeName $ChangeName -IssueKey $IssueKey)
        if ($qualityErrors.Count -gt 0) { throw ('DOC_QUALITY_GATE: documentacion obligatoria antes de publicar. ' + ($qualityErrors -join ' ')) }
    }
    $gateMode = Get-ArchitectureReviewGateMode
    if ($gateMode -eq "off") {
        Write-Output "Warning: backend architecture review gate is off by OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE."
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "architecture_review_gate" -Status "warning" -Message "Architecture review gate disabled." -Data @{ change = $ChangeName; flow = $FlowName; gateMode = $gateMode } -Mode $Mode
        return
    }

    $changeRoot = Join-Path $RepoRoot ("openspec\changes\{0}" -f $ChangeName)
    $reviewPath = Join-Path $changeRoot "architecture-review.json"
    $errors = New-Object System.Collections.Generic.List[string]
    $localDocDesign = Join-Path $changeRoot 'design.md'
    if (-not $requiresRadiography -and $designText -match 'documentation-local-policy:\s*v1') {
        $module = Join-Path $RepoRoot 'Tools/jira-open/documentation-local.ps1'
        if (-not (Test-Path -LiteralPath $module)) { [void]$errors.Add('DOC_LOCAL_RUNNER: falta documentation-local.ps1.') }
        else {
            . $module
            foreach ($finding in @(Test-DocumentacionLocalCambio -RepoRoot $RepoRoot -ChangeName $ChangeName -IssueKey $IssueKey)) { [void]$errors.Add([string]$finding) }
        }
    }

    if (-not (Test-Path -LiteralPath $reviewPath)) {
        [void]$errors.Add("architecture-review.json is missing.")
    }
    else {
        try {
            $review = Get-Content -Path $reviewPath -Raw | ConvertFrom-Json
        }
        catch {
            [void]$errors.Add("architecture-review.json is not valid JSON.")
            $review = $null
        }

        if ($null -ne $review) {
            foreach ($error in @(Test-ApiErrorImplementationReview -RepoRoot $RepoRoot -Review $review)) {
                [void]$errors.Add($error)
            }
            foreach ($error in @(Test-LegibilidadCodigoImplementado -RepoRoot $RepoRoot -ChangeName $ChangeName -IssueKey $IssueKey -Review $review)) {
                [void]$errors.Add($error)
            }
            if ([string]$review.skill -ne "backend-architecture-review") {
                [void]$errors.Add("skill must be backend-architecture-review.")
            }
            if ([string]::IsNullOrWhiteSpace([string]$review.reviewedAtUtc)) {
                [void]$errors.Add("reviewedAtUtc is required.")
            }
            if ([string]::IsNullOrWhiteSpace([string]$review.commitSha)) {
                [void]$errors.Add("commitSha is required.")
            }
            if ([string]$review.status -ne "passed") {
                [void]$errors.Add("status must be passed.")
            }

            $currentHead = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "HEAD")
            if (-not [string]::IsNullOrWhiteSpace([string]$review.commitSha) -and ([string]$review.commitSha).Trim() -ne $currentHead.Trim()) {
                $isEvidenceCommit = Test-ArchitectureReviewEvidenceCommit -RepoRoot $RepoRoot -ChangeName $ChangeName -ReviewedCommitSha ([string]$review.commitSha) -CurrentHead $currentHead
                $isCoordinatorMetadataOnly = $false
                if (-not $isEvidenceCommit) {
                    $isCoordinatorMetadataOnly = Test-ArchitectureReviewCoordinatorMetadataCommits -RepoRoot $RepoRoot -ChangeName $ChangeName -ReviewedCommitSha ([string]$review.commitSha) -CurrentHead $currentHead
                }
                if (-not $isEvidenceCommit -and -not $isCoordinatorMetadataOnly) {
                    [void]$errors.Add("commitSha does not match current HEAD, review evidence, or coordinator metadata-only commits.")
                }
            }

            $requiredE2E = $false
            if ($review.PSObject.Properties.Name -contains "requiredE2E") {
                $requiredE2E = Test-BoolText -Value ([string]$review.requiredE2E)
            }
            if ($requiredE2E -and [string]::IsNullOrWhiteSpace([string]$review.e2eEvidence)) {
                [void]$errors.Add("requiredE2E is true but e2eEvidence is empty.")
            }

            if (Test-ArchitectureReviewHasBlockingFindings -Findings $review.findings) {
                [void]$errors.Add("architecture review contains blocking findings.")
            }
        }
    }

    if ($errors.Count -gt 0) {
        $message = "Policy enforced: backend architecture review is required before opsxj:orchestrate:publish."
        $details = ($errors.ToArray() -join " ")
        if ($gateMode -eq "advisory") {
            Write-Output ("Warning: {0} {1}" -f $message, $details)
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "architecture_review_gate" -Status "warning" -Message $message -Data @{ change = $ChangeName; flow = $FlowName; gateMode = $gateMode; errors = @($errors.ToArray()) } -Mode $Mode
            return
        }

        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "architecture_review_gate" -Status "error" -Message $message -Data @{ change = $ChangeName; flow = $FlowName; gateMode = $gateMode; errors = @($errors.ToArray()) } -Mode $Mode
        throw ("{0} {1}" -f $message, $details)
    }

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "architecture_review_gate" -Status "ok" -Message "Architecture review gate passed." -Data @{ change = $ChangeName; flow = $FlowName; gateMode = $gateMode; reviewPath = $reviewPath } -Mode $Mode
}

function Resolve-ChangeNameFromIssueKey {
    param(
        [string]$RepoRoot,
        [string]$IssueKey
    )
    $changesRoot = Join-Path $RepoRoot "openspec\\changes"
    $prefix = (To-KebabCase $IssueKey) + "-"
    $changeMatches = New-Object System.Collections.Generic.List[string]

    $activeMatches = Get-ChildItem -Path $changesRoot -Directory -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -like "$prefix*" } |
        ForEach-Object { $_.Name }
    foreach ($name in $activeMatches) {
        [void]$changeMatches.Add([string]$name)
    }

    $archiveRoots = @(
        (Join-Path $RepoRoot "openspec\\archive"),
        (Join-Path $RepoRoot "openspec\\changes\\archive")
    )
    foreach ($archiveRoot in $archiveRoots) {
        if (-not (Test-Path $archiveRoot)) { continue }
        $archivedNames = Get-ChildItem -Path $archiveRoot -Directory -ErrorAction SilentlyContinue |
            Where-Object { $_.Name -match ('^\d{4}-\d{2}-\d{2}-(' + [regex]::Escape($prefix) + '.*)$') } |
            ForEach-Object { $_.Name -replace '^\d{4}-\d{2}-\d{2}-', '' }
        foreach ($name in $archivedNames) {
            if (-not [string]::IsNullOrWhiteSpace($name)) {
                [void]$changeMatches.Add([string]$name)
            }
        }
    }

    $changeMatches = @($changeMatches | Sort-Object -Unique)

    if ($changeMatches.Count -eq 0) {
        throw "No change found for issue key '$IssueKey'. Expected prefix '$prefix'."
    }
    if ($changeMatches.Count -gt 1) {
        throw "Multiple changes found for '$IssueKey': $($changeMatches -join ', '). Use explicit change name."
    }

    return [string]$changeMatches[0]
}

function Invoke-OrchestrateNew {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [switch]$SelectRepos,
        [switch]$Reopen,
        [string]$Mode = "legacy"
    )

    if ((Split-Path -Leaf $RepoRoot) -ne "DocuArchiCore") {
        throw "opsxj:orchestrate:new must run from the DocuArchiCore orchestrator repository."
    }

    $issue = Get-JiraIssueData -IssueKey $IssueKey.ToUpperInvariant()
    $existingChangeName = $null
    try {
        $existingChangeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $issue.key
    }
    catch {
        # The initial run has no active change yet. Any existing state is read
        # before Invoke-New so corrupt JSON never permits a sync.md rewrite.
        $existingChangeName = $null
    }
    if (-not [string]::IsNullOrWhiteSpace($existingChangeName)) {
        $existingStatePath = Get-OrchestrationStatePath -RepoRoot $RepoRoot -ChangeName $existingChangeName
        if (Test-Path -LiteralPath $existingStatePath) {
            Read-OrchestrationState -StatePath $existingStatePath | Out-Null
        }
    }

    $repoCatalog = Get-ImpactRepoCatalog
    $catalogLookup = @{}
    foreach ($repo in $repoCatalog) {
        $catalogLookup[$repo.ToLowerInvariant()] = $repo
    }
    $resolvedRepos = @(Resolve-ImpactReposForIssue -Issue $issue -RepoCatalog $repoCatalog -SelectRepos:$SelectRepos)
    $selectedRepos = @(
        $resolvedRepos |
            Where-Object {
                $candidate = [string]$_
                -not [string]::IsNullOrWhiteSpace($candidate) -and $catalogLookup.ContainsKey($candidate.ToLowerInvariant())
            } |
            ForEach-Object { $catalogLookup[([string]$_).ToLowerInvariant()] } |
            Select-Object -Unique
    )
    if ($selectedRepos -notcontains "DocuArchiCore") {
        $selectedRepos = @("DocuArchiCore") + @($selectedRepos | Where-Object { $_ -ne "DocuArchiCore" })
    }
    $impactPlan = Resolve-OrchestratedImpactTypes -SelectedRepos $selectedRepos -RepoCatalog $repoCatalog

    # The Jira description is the only source available before Invoke-New
    # generates design.md. Reject an invalid graph before artifacts, Jira
    # transitions or a coordinator PR can be created.
    $issueComposition = Get-PrCompositionStrategyFromText -Raw ([string]$issue.description) -SourcePath "Jira issue $($issue.key)"
    $issueTopology = Get-OrchestrationTopologyTemplateFromText -Text ([string]$issue.description) -SourcePath "Jira issue $($issue.key)"
    $issuePlanEntries = @($selectedRepos | ForEach-Object { [pscustomobject]@{ repo = [string]$_ } })
    Get-OrchestrationDependenciesFromPlan -Composition $issueComposition -Entries $issuePlanEntries -TopologyTemplate $issueTopology | Out-Null

    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestrate_repo_detection" -Status "ok" -Message "Orchestrated impacted repositories resolved." -Data @{ repos = @($selectedRepos) } -Mode $Mode

    Invoke-WorkspaceGuardGate -RepoRoot $RepoRoot -IssueKey $issue.key -FlowName "opsxj:orchestrate:new" -GuardMode "advisory" -Mode $Mode | Out-Null

    Invoke-New -RepoRoot $RepoRoot -IssueKey $IssueKey -SelectRepos:$SelectRepos -Reopen:$Reopen -DeferPublication -Mode $Mode | Out-Null
    $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $issue.key
    $statePath = Get-OrchestrationStatePath -RepoRoot $RepoRoot -ChangeName $changeName

    $state = Read-OrchestrationState -StatePath $statePath
    $stateChanged = $false
    if ($null -eq $state) {
        # Resolve every declared dependency from the catalog and GitHub before
        # mutating state, publishing a coordinator PR or transitioning Jira.
        $stateEntries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $changeName)
        $stateComposition = Get-ChangePrCompositionStrategy -RepoRoot $RepoRoot -ChangeName $changeName
        $stateTopology = Get-OrchestrationTopologyTemplate -RepoRoot $RepoRoot -ChangeName $changeName
        $dependenciesByRepo = Get-OrchestrationDependenciesFromPlan -Composition $stateComposition -Entries $stateEntries -TopologyTemplate $stateTopology
        $dependencyResolution = Resolve-DependencyResolution -RepoRoot $RepoRoot -DependenciesByRepo $dependenciesByRepo -SelectedRepos $selectedRepos -TicketText ([string]$issue.description)

        $repoUpdates = @{
            "DocuArchiCore" = @{
                impact = "yes"
                impactType = "implementation_required"
                reason = "orquestador openspec central"
                opsNew = "pending"
                pr = "n/a"
                opsArchive = "pending"
                status = "todo"
            }
        }

        foreach ($repoName in ($selectedRepos | Where-Object { $_ -ne "DocuArchiCore" })) {
            $impactEntry = $impactPlan[$repoName]
            $impactType = [string]$impactEntry.impactType
            $repoUpdates[$repoName] = @{
                impact = [string]$impactEntry.impact
                impactType = $impactType
                reason = [string]$impactEntry.reason
                opsNew = "pending"
                pr = "n/a"
                opsArchive = "pending"
                status = if ($impactType -eq "implementation_required") { "todo" } elseif ($impactType -eq "traceability_only") { "tracked" } else { "n_a" }
            }
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestrate_repo_deferred" -Status "ok" -Message "Satellite repo deferred for orchestrated publish." -Data @{ repo = $repoName; impactType = $impactType; executionMode = "deferred"; executionRoot = "" } -Mode $Mode
        }

        $state = New-OrchestrationStateFromPlan -RepoRoot $RepoRoot -ChangeName $changeName -Issue $issue -CoordinatorPrUrl "" -RepoUpdates $repoUpdates -DependencyResolution $dependencyResolution
        Write-OrchestrationStateAtomically -StatePath $statePath -State $state
        $stateChanged = $true
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestration_state_created" -Status "ok" -Message "Persisted orchestration state was created." -Data @{ change = $changeName; flowRunId = [string]$state.flowRunId; topologyTemplate = [string]$state.topologyTemplate } -Mode $Mode
    }
    elseif ([string]$state.issueKey -ne [string]$issue.key -or [string]$state.changeName -ne $changeName) {
        throw "OPSXJ_STATE_IDENTITY_INVALID: state at '$statePath' does not match '$($issue.key)/$changeName'. Next action: repair or regenerate orchestration-state.json."
    }
    if ($null -ne $state.PSObject.Properties['localDelivery']) {
        New-RequiredLocalDeliveryPolicy -RepoRoot $RepoRoot | Out-Null
    }

    if ($stateChanged) {
        $syncPath = Join-Path $RepoRoot "openspec\changes\$changeName\sync.md"
        Update-SyncFromOrchestrationState -SyncPath $syncPath -State $state | Out-Null
        Invoke-OpenSpec -RepoRoot $RepoRoot -CliArgs @("validate", $changeName)
    }

    $coordinatorPr = Ensure-GitHubPullRequest -RepoRoot $RepoRoot -ChangeName $changeName -Issue $issue -Mode $Mode
    if (-not $coordinatorPr) {
        throw "Coordinator PR could not be resolved after orchestration state creation for '$changeName'."
    }
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "pr_create" -Status "ok" -Message "Coordinator PR ensured after immutable dependency resolution." -Data @{ url = $coordinatorPr.url; branch = $coordinatorPr.branch; created = [bool]$coordinatorPr.created } -Mode $Mode

    $currentJiraState = [string]$issue.status
    $reviewStates = @("en revision", "en revisión", "in review", "review", "code review", "revision", "revisión")
    $doneStates = @("done", "terminado", "terminada", "hecho", "closed", "cerrado", "cerrada", "resolved", "resuelto", "completado", "completada", "finalizado", "finalizada")
    if (-not (Test-JiraStateMatch -State $currentJiraState -Candidates ($reviewStates + $doneStates))) {
        $inProgressState = Set-JiraIssueToInProgress -IssueKey $issue.key
        $currentJiraState = $inProgressState
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_transition_in_progress" -Status "ok" -Message "Jira issue transitioned after immutable orchestration state creation." -Data @{ state = $inProgressState; change = $changeName } -Mode $Mode
    }

    if (-not (Test-JiraStateMatch -State $currentJiraState -Candidates ($reviewStates + $doneStates))) {
        $reviewState = Set-JiraIssueToReview -IssueKey $issue.key
        $currentJiraState = $reviewState
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_transition_review" -Status "ok" -Message "Jira issue transitioned to review after coordinator PR availability." -Data @{ state = $reviewState; url = $coordinatorPr.url; created = [bool]$coordinatorPr.created } -Mode $Mode
    }

    if ($coordinatorPr.created) {
        $commentText = @(
            "PR creado: $($coordinatorPr.url)",
            "Merge requerido: manual.",
            "El ticket no debe archivarse ni cerrarse hasta que todos los PR asociados esten en estado MERGED."
        ) -join " "
        Add-JiraIssueComment -IssueKey $issue.key -CommentText $commentText
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_comment_pr" -Status "ok" -Message "Jira comment added after coordinator PR creation." -Data @{ url = $coordinatorPr.url } -Mode $Mode
    }

    Invoke-DocsReviewAdvisory -RepoRoot $RepoRoot -IssueKey $issue.key -FlowName "opsxj:orchestrate:new" -Mode $Mode

    Write-Output "Created/updated OpenSpec change: $changeName"
    Write-Output "Path: openspec/changes/$changeName"
    Write-Output "Branch: $($coordinatorPr.branch)"
    if ($coordinatorPr.created) {
        Write-Output "Pull request created: $($coordinatorPr.url)"
    }
    else {
        Write-Output "Pull request already exists: $($coordinatorPr.url)"
    }
    Write-Output "Orchestrated repos: $($selectedRepos -join ', ')"
    Write-Output "Local delivery: required before managed API testing and final Jira closure."
    Write-Output ("Development checkpoint: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:local-delivery -- {0} -Stage development -NonInteractive" -f $issue.key)
    foreach ($repoName in ($selectedRepos | Where-Object { $_ -ne "DocuArchiCore" })) {
        $impactEntry = $impactPlan[$repoName]
        if ($null -eq $impactEntry) { continue }
        Write-Output ("Satellite repo deferred [{0}]: {1}" -f $repoName, [string]$impactEntry.impactType)
    }
    Write-Output "Next action: npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -NonInteractive"
}

function Ensure-OrchestrationResumeValidationShape {
    param([object]$Repo)

    if ($null -eq $Repo.validation) {
        $Repo | Add-Member -MemberType NoteProperty -Name validation -Value ([pscustomobject]@{}) -Force
    }
    foreach ($property in @{
            mode = "not_required"
            runId = ""
            conclusion = "pending"
            dependencySha = ""
            lastCheckedAtUtc = ""
            errorCode = ""
            nextAction = ""
        }.GetEnumerator()) {
        if ($null -eq $Repo.validation.PSObject.Properties[$property.Key]) {
            $Repo.validation | Add-Member -MemberType NoteProperty -Name $property.Key -Value $property.Value
        }
    }
}

function Get-OrchestrationReposInDependencyOrder {
    param([array]$Repos)

    $byName = @{}
    foreach ($repo in @($Repos)) {
        $byName[([string]$repo.name).ToLowerInvariant()] = $repo
    }

    $remaining = New-Object System.Collections.Generic.List[object]
    foreach ($repo in @($Repos)) { [void]$remaining.Add($repo) }
    $ordered = New-Object System.Collections.Generic.List[object]
    $completed = @{}
    while ($remaining.Count -gt 0) {
        $advanced = $false
        foreach ($repo in @($remaining.ToArray())) {
            $dependencies = @($repo.dependsOn | Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) })
            $ready = $true
            foreach ($dependency in $dependencies) {
                $dependencyKey = ([string]$dependency).ToLowerInvariant()
                if ($byName.ContainsKey($dependencyKey) -and -not $completed.ContainsKey($dependencyKey)) {
                    $ready = $false
                    break
                }
            }
            if ($ready) {
                [void]$ordered.Add($repo)
                $completed[([string]$repo.name).ToLowerInvariant()] = $true
                [void]$remaining.Remove($repo)
                $advanced = $true
            }
        }
        if (-not $advanced) {
            $cycle = @($remaining | ForEach-Object { [string]$_.name }) -join ", "
            throw "OPSXJ_DEPENDENCY_CYCLE: orchestration-state.json contains unresolved dependencies ($cycle). Next action: repair the PR Plan and regenerate the state."
        }
    }

    return @($ordered.ToArray())
}

function Get-OrchestrationDependencyFingerprint {
    param(
        [object]$Repo,
        [hashtable]$ReposByName
    )

    $parts = New-Object System.Collections.Generic.List[string]
    foreach ($dependency in @($Repo.dependsOn | Sort-Object)) {
        $key = ([string]$dependency).ToLowerInvariant()
        if (-not $ReposByName.ContainsKey($key)) { continue }
        $dependencyRepo = $ReposByName[$key]
        $sha = [string]$dependencyRepo.merge.sha
        if (-not [string]::IsNullOrWhiteSpace($sha)) {
            [void]$parts.Add(("{0}={1}" -f [string]$dependencyRepo.name, $sha))
        }
    }
    return (@($parts.ToArray() | Sort-Object) -join ";")
}

function Get-OrchestrationDependencyReadiness {
    param(
        [object]$Repo,
        [hashtable]$ReposByName
    )

    $pending = New-Object System.Collections.Generic.List[string]
    foreach ($dependency in @($Repo.dependsOn)) {
        $key = ([string]$dependency).ToLowerInvariant()
        if (-not $ReposByName.ContainsKey($key)) {
            [void]$pending.Add(("{0}: missing from state" -f $dependency))
            continue
        }
        $dependencyRepo = $ReposByName[$key]
        $impactType = ([string]$dependencyRepo.impactType).ToLowerInvariant()
        if ($impactType -in @("traceability_only", "no_code_change")) { continue }
        if ([string]$dependencyRepo.pr.state -ne "merged" -or [string]::IsNullOrWhiteSpace([string]$dependencyRepo.merge.sha)) {
            [void]$pending.Add(("{0}: {1}" -f [string]$dependencyRepo.name, [string]$dependencyRepo.pr.state))
        }
    }
    return [pscustomobject]@{
        ready = ($pending.Count -eq 0)
        pending = @($pending.ToArray())
    }
}

function Get-OrchestrationCheckRunId {
    param([array]$Checks)

    foreach ($check in @($Checks)) {
        if ($null -eq $check) { continue }

        # REST check-runs uses details_url while GraphQL uses detailsUrl.
        # Keep both shapes because a resumed publication can use either
        # transport depending on the available credential.
        $urls = New-Object System.Collections.Generic.List[string]
        foreach ($propertyName in @("detailsUrl", "details_url", "url")) {
            $property = $check.PSObject.Properties[$propertyName]
            if ($null -ne $property -and -not [string]::IsNullOrWhiteSpace([string]$property.Value)) {
                [void]$urls.Add([string]$property.Value)
            }
        }

        foreach ($detailsUrl in @($urls.ToArray())) {
            if ($detailsUrl -match "/runs/(?<runId>\d+)") {
                return [string]$Matches["runId"]
            }
        }
    }
    return ""
}

function Get-OrchestrationCheckSummary {
    param(
        [array]$Checks,
        [string]$ValidationMode = "",
        [string[]]$RequiredCheckNames = @()
    )

    $items = @($Checks)
    if ($items.Count -eq 0) {
        return [pscustomobject]@{ outcome = "missing"; conclusion = "pending"; nextAction = "Wait for required GitHub checks before merging." }
    }

    $pending = @($items | Where-Object { ([string]$_.status).ToLowerInvariant() -ne "completed" -or [string]::IsNullOrWhiteSpace([string]$_.conclusion) })
    if ($pending.Count -gt 0) {
        return [pscustomobject]@{ outcome = "pending"; conclusion = "pending"; nextAction = "Wait for required GitHub checks to complete." }
    }

    $immutableChecks = @($items | Where-Object { [string]$_.name -match '^Detect immutable validation plan$|^Validate immutable unit(?: / Validate immutable multi-repo unit)?$|^Immutable validation gate$' })
    $immutableGatePassed = @($items | Where-Object { [string]$_.name -eq 'Immutable validation gate' -and ([string]$_.status).ToLowerInvariant() -eq 'completed' -and ([string]$_.conclusion).ToLowerInvariant() -eq 'success' }).Count -eq 1
    $notSuccessful = @($items | Where-Object {
            $conclusion = ([string]$_.conclusion).ToLowerInvariant()
            if ($conclusion -eq "success") { return $false }
            # The immutable gate verifies either this run's heavy validation or
            # a compatible attestation. Its known conditional jobs may be skipped.
            if ($conclusion -eq 'skipped' -and $immutableGatePassed -and [string]$_.name -match '^Validate immutable unit(?: / Validate immutable multi-repo unit)?$|^Validate submitted Email diagrams and semantic source references$') { return $false }
            # GitHub reports a job skipped by an `if` condition as successful
            # overall. Some APIs surface it as skipped; that is acceptable only
            # for the known non-applicable docs-only heavy validation.
            return -not ($conclusion -eq "skipped" -and $ValidationMode -eq "docs_only" -and [string]$_.name -match "(?i)(multi.?repo|^validate immutable unit$)")
        })
    if ($notSuccessful.Count -gt 0) {
        return [pscustomobject]@{ outcome = "failed"; conclusion = "failed"; nextAction = "Repair or explicitly resolve failed/skipped required GitHub checks." }
    }

    if ($immutableChecks.Count -gt 0 -and -not $immutableGatePassed) {
        return [pscustomobject]@{ outcome = 'missing'; conclusion = 'pending'; nextAction = "Wait for required GitHub check 'Immutable validation gate' to be reported before merging." }
    }

    foreach ($requiredName in @($RequiredCheckNames | Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) })) {
        $matching = @($items | Where-Object { [string]$_.name -eq [string]$requiredName })
        if ($matching.Count -eq 0) {
            return [pscustomobject]@{ outcome = "missing"; conclusion = "pending"; nextAction = "Wait for required GitHub check '$requiredName' to be reported before merging." }
        }
        if (@($matching | Where-Object { ([string]$_.conclusion).ToLowerInvariant() -ne "success" }).Count -gt 0) {
            return [pscustomobject]@{ outcome = "failed"; conclusion = "failed"; nextAction = "Repair required GitHub check '$requiredName' before merging." }
        }
    }

    return [pscustomobject]@{ outcome = "passed"; conclusion = "success"; nextAction = "PR is ready to merge." }
}

function Get-OrchestrationPullRequestRemoteSnapshot {
    param(
        [string]$PrReference,
        [string]$Repo
    )

    if ([string]::IsNullOrWhiteSpace($PrReference) -or $PrReference.Trim().ToLowerInvariant() -in @("pending", "n/a", "na", "-")) {
        return [pscustomobject]@{ exists = $false; remoteError = ""; errorCode = ""; state = "missing"; merged = $false; url = ""; number = $null; mergeSha = ""; mergedAtUtc = ""; headSha = ""; checks = @() }
    }

    try {
        $reference = Parse-GitHubPullRequestReference -PrReference $PrReference
        if ($null -eq $reference) {
            throw "OPSXJ_PR_REFERENCE_INVALID: the persisted PR reference is invalid."
        }
        $repoRef = if (-not [string]::IsNullOrWhiteSpace([string]$reference.repo)) { [string]$reference.repo } else { $Repo }
        if ([string]::IsNullOrWhiteSpace($repoRef)) {
            throw "OPSXJ_PR_REFERENCE_INVALID: the persisted PR repository is missing."
        }

        $toolConfig = Get-ToolConfig
        $githubToken = [string]$toolConfig.githubToken
        $checks = @()
        if (-not [string]::IsNullOrWhiteSpace($githubToken)) {
            try {
                $pr = Invoke-GitHubApi -Method "Get" -Uri "https://api.github.com/repos/$repoRef/pulls/$($reference.number)" -Token $githubToken -Body $null
                $headSha = [string]$pr.head.sha
                if (-not [string]::IsNullOrWhiteSpace($headSha)) {
                    $checkResponse = Invoke-GitHubApi -Method "Get" -Uri "https://api.github.com/repos/$repoRef/commits/$headSha/check-runs?per_page=100" -Token $githubToken -Body $null
                    $checks = @($checkResponse.check_runs | ForEach-Object {
                            [pscustomobject]@{
                                name = [string]$_.name
                                status = [string]$_.status
                                conclusion = [string]$_.conclusion
                                detailsUrl = [string]$_.details_url
                            }
                        })
                }
                if ($checks.Count -eq 0 -and -not [bool]$pr.merged -and [string]::IsNullOrWhiteSpace([string]$pr.merged_at)) {
                    # Visibility changes or narrower API credentials can expose
                    # an empty rollup. Try the authenticated CLI before blocking.
                    throw 'OPSXJ_GITHUB_CHECKS_EMPTY'
                }
                return [pscustomobject]@{
                    exists = $true
                    remoteError = ""
                    errorCode = ""
                    state = [string]$pr.state
                    merged = ([bool]$pr.merged -or -not [string]::IsNullOrWhiteSpace([string]$pr.merged_at))
                    url = [string]$pr.html_url
                    number = [int]$reference.number
                    mergeSha = [string]$pr.merge_commit_sha
                    mergedAtUtc = [string]$pr.merged_at
                    headSha = $headSha
                    checks = @($checks)
                }
            }
            catch {
                # A stale file token must not hide a valid authenticated gh session.
                # Fall through to the CLI transport before reporting a remote outage.
            }
        }

        $json = Invoke-Gh -CliArgs @("pr", "view", $PrReference, "--repo", $repoRef, "--json", "state,mergedAt,mergeCommit,headRefOid,statusCheckRollup,url") -UseStoredCredentials
        $pr = $json | ConvertFrom-Json
        $checks = @($pr.statusCheckRollup | ForEach-Object {
                [pscustomobject]@{
                    name = [string]$_.name
                    status = [string]$_.status
                    conclusion = [string]$_.conclusion
                    detailsUrl = [string]$_.detailsUrl
                }
            })
        return [pscustomobject]@{
            exists = $true
            remoteError = ""
            errorCode = ""
            state = [string]$pr.state
            merged = (([string]$pr.state -eq "MERGED") -or -not [string]::IsNullOrWhiteSpace([string]$pr.mergedAt))
            url = [string]$pr.url
            number = [int]$reference.number
            mergeSha = [string]$pr.mergeCommit.oid
            mergedAtUtc = [string]$pr.mergedAt
            headSha = [string]$pr.headRefOid
            checks = @($checks)
        }
    }
    catch {
        $message = [string]$_.Exception.Message
        $errorCode = if ($message -match "OPSXJ_[A-Z_]+") { $Matches[0] } else { "OPSXJ_GITHUB_REMOTE_FAILURE" }
        return [pscustomobject]@{ exists = $false; remoteError = "GitHub reconciliation could not be completed."; errorCode = $errorCode; state = "unknown"; merged = $false; url = $PrReference; number = $null; mergeSha = ""; mergedAtUtc = ""; headSha = ""; checks = @() }
    }
}

function Invoke-OrchestrationValidationRerun {
    param(
        [string]$Repo,
        [string]$RunId
    )

    if ([string]::IsNullOrWhiteSpace($RunId)) {
        throw "OPSXJ_VALIDATION_RERUN_UNAVAILABLE: no GitHub Actions run was found for the dependency update. Next action: trigger the required validation manually and re-run opsxj:orchestrate:publish -Resume."
    }

    $toolConfig = Get-ToolConfig
    $githubToken = [string]$toolConfig.githubToken
    if (-not [string]::IsNullOrWhiteSpace($githubToken)) {
        try {
            Invoke-GitHubApi -Method "Post" -Uri "https://api.github.com/repos/$Repo/actions/runs/$RunId/rerun" -Token $githubToken -Body @{} | Out-Null
            return
        }
        catch {
            # The configured API credential can be stale or have a narrower
            # permission set than the authenticated GitHub CLI session. Fall
            # back to gh; the outer publish flow still blocks if this retry
            # also fails.
        }
    }

    Invoke-Gh -CliArgs @("run", "rerun", $RunId, "--repo", $Repo) | Out-Null
}

function Invoke-OrchestrationAutoMerge {
    param(
        [string]$Repo,
        [int]$PullRequestNumber,
        [string]$PullRequestUrl
    )

    $toolConfig = Get-ToolConfig
    $githubToken = [string]$toolConfig.githubToken
    if (-not [string]::IsNullOrWhiteSpace($githubToken)) {
        return (Invoke-GitHubApi -Method "Put" -Uri "https://api.github.com/repos/$Repo/pulls/$PullRequestNumber/merge" -Token $githubToken -Body @{ merge_method = "merge"; commit_title = "opsxj: publish resume" })
    }

    Invoke-Gh -CliArgs @("pr", "merge", $PullRequestUrl, "--repo", $Repo, "--merge", "--delete-branch=false") | Out-Null
    return [pscustomobject]@{ merged = $true; sha = "" }
}

function Save-OrchestrationResumeProjection {
    param(
        [string]$StatePath,
        [string]$SyncPath,
        [object]$State
    )

    $State.updatedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
    Write-OrchestrationStateAtomically -StatePath $StatePath -State $State
    return (Update-SyncFromOrchestrationState -SyncPath $SyncPath -State $State)
}

function Invoke-OrchestratePublishResumeLegacyMutable {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [switch]$ForceIncompleteTasks,
        [switch]$RequireValidationEvidence,
        [switch]$AutoMerge,
        [string]$Mode = "legacy",
        [ValidateSet("text", "json")]
        [string]$Output = "text"
    )

    $timing = New-OpsxjTimingContext
    $startedUtc = [datetime]::UtcNow
    $issue = Get-JiraIssueData -IssueKey $IssueKey.ToUpperInvariant()
    $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $issue.key
    if ([string]::IsNullOrWhiteSpace($changeName)) {
        throw "OPSXJ_STATE_NOT_FOUND: active change could not be resolved for '$IssueKey'. Next action: run opsxj:orchestrate:new first."
    }

    Invoke-WorkspaceGuardGate -RepoRoot $RepoRoot -IssueKey $issue.key -FlowName "opsxj:orchestrate:publish" -GuardMode "strict" -ChangedOnly -Required -Mode $Mode | Out-Null
    Assert-TasksCompletedForFlow -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -FlowName "opsxj:orchestrate:publish" -ForceIncompleteTasks:$ForceIncompleteTasks
    Assert-OpenSpecReviewGate -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -FlowName "opsxj:orchestrate:publish" -ForceIncompleteTasks:$ForceIncompleteTasks
    Assert-ArchitectureReviewGate -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -FlowName "opsxj:orchestrate:publish"
    $composition = Assert-PrCompositionStrategy -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -Stage "publish"
    if ($RequireValidationEvidence) {
        Assert-ValidationEvidenceGate -RepoRoot $RepoRoot -IssueKey $issue.key -ChangeName $changeName -Composition $composition -Mode $Mode
    }

    $statePath = Get-OrchestrationStatePath -RepoRoot $RepoRoot -ChangeName $changeName
    $syncPath = Join-Path $RepoRoot "openspec\changes\$changeName\sync.md"
    $state = Read-OrchestrationState -StatePath $statePath
    if ($null -eq $state) {
        throw "OPSXJ_STATE_NOT_FOUND: '$statePath' is required for -Resume. Next action: run opsxj:orchestrate:new."
    }
    if ([string]$state.issueKey -ne [string]$issue.key -or [string]$state.changeName -ne $changeName) {
        throw "OPSXJ_STATE_IDENTITY_INVALID: persisted state does not match '$($issue.key)/$changeName'. Next action: repair or regenerate orchestration-state.json."
    }
    [void](Get-PublishAuthorizedImpactEntries -RepoRoot $RepoRoot -ChangeName $changeName)

    $reposByName = @{}
    foreach ($repo in @($state.repos)) {
        Ensure-OrchestrationResumeValidationShape -Repo $repo
        $reposByName[([string]$repo.name).ToLowerInvariant()] = $repo
    }
    $results = New-Object System.Collections.Generic.List[object]
    $changesPersisted = $false
    $autoMergeRejected = New-Object System.Collections.Generic.List[string]
    $state.phase = "publishing"

    try {
        foreach ($repo in @(Get-OrchestrationReposInDependencyOrder -Repos @($state.repos))) {
            $repoStartedUtc = [datetime]::UtcNow
            $repoName = [string]$repo.name
            $repoContext = $null
            $changed = $false
            $action = "tracked"
            $errorCode = ""
            $nextAction = ""
            $impactType = ([string]$repo.impactType).ToLowerInvariant()
            if ($impactType -in @("traceability_only", "no_code_change")) {
                $action = "not_required"
                $nextAction = if ($impactType -eq "traceability_only") { "No functional PR is authorized for this traceability-only repository." } else { "No functional PR is required for this repository." }
            }
            else {
                try {
                    $workspaceRoot = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
                    $targetRepoRoot = Resolve-RepoRootForCatalogName -WorkspaceRoot $workspaceRoot -RepoName $repoName
                    $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $targetRepoRoot
                }
                catch {
                    $repo.pr.state = "blocked"
                    $repo.status = "blocked"
                    $repo.validation.errorCode = "OPSXJ_REPO_CONTEXT_UNAVAILABLE"
                    $repo.validation.nextAction = "Restore the configured repository checkout and retry -Resume."
                    $changed = $true
                    $action = "blocked"
                    $errorCode = [string]$repo.validation.errorCode
                    $nextAction = [string]$repo.validation.nextAction
                }

                if ($null -ne $repoContext) {
                    $remote = Get-OrchestrationPullRequestRemoteSnapshot -PrReference ([string]$repo.pr.url) -Repo ([string]$repoContext.githubRepo)
                    if ($script:OpsxjPublishMeasurement) { Add-OpsxjPublishSnapshotMeasurement -Repository $repoName -Snapshot $remote }
                    if (-not [string]::IsNullOrWhiteSpace([string]$remote.remoteError)) {
                        $repo.pr.state = "blocked"
                        $repo.status = "blocked"
                        $repo.validation.errorCode = [string]$remote.errorCode
                        $repo.validation.nextAction = "Retry -Resume after GitHub is available; do not recreate the PR."
                        $changed = $true
                        $action = "blocked"
                        $errorCode = [string]$remote.errorCode
                        $nextAction = [string]$repo.validation.nextAction
                    }
                    elseif ([bool]$remote.merged) {
                        $repo.impact = "yes"
                        $repo.impactType = "implementation_required"
                        $repo.pr.url = [string]$remote.url
                        $repo.pr.number = $remote.number
                        $repo.pr.state = "merged"
                        $repo.merge.sha = [string]$remote.mergeSha
                        $repo.merge.mergedAtUtc = [string]$remote.mergedAtUtc
                        $repo.validation.conclusion = "success"
                        $repo.validation.errorCode = ""
                        $repo.validation.nextAction = ""
                        $repo.status = "merged"
                        $changed = $true
                        $action = "merged"
                    }
                    else {
                        $dependency = Get-OrchestrationDependencyReadiness -Repo $repo -ReposByName $reposByName
                        if (-not $dependency.ready) {
                            $repo.pr.state = "waiting_dependencies"
                            $repo.status = "waiting_dependencies"
                            $repo.validation.nextAction = "Wait for: " + ($dependency.pending -join "; ")
                            $repo.validation.errorCode = ""
                            $changed = $true
                            $action = "waiting_dependencies"
                            $nextAction = [string]$repo.validation.nextAction
                        }
                        elseif ([bool]$remote.exists) {
                            $repo.pr.url = [string]$remote.url
                            $repo.pr.number = $remote.number
                            $fingerprint = Get-OrchestrationDependencyFingerprint -Repo $repo -ReposByName $reposByName
                            $runId = Get-OrchestrationCheckRunId -Checks @($remote.checks)
                            if (-not [string]::IsNullOrWhiteSpace($fingerprint) -and $fingerprint -ne [string]$repo.validation.dependencySha) {
                                try {
                                    Invoke-OrchestrationValidationRerun -Repo ([string]$repoContext.githubRepo) -RunId $runId
                                    $repo.validation.runId = $runId
                                    $repo.validation.dependencySha = $fingerprint
                                    $repo.validation.conclusion = "pending"
                                    $repo.pr.state = "ci_pending"
                                    $repo.status = "ci_pending"
                                    $repo.validation.errorCode = ""
                                    $repo.validation.nextAction = "CI was restarted for the newly merged dependency SHA."
                                    $changed = $true
                                    $action = "ci_rerun"
                                    $nextAction = [string]$repo.validation.nextAction
                                }
                                catch {
                                    $repo.pr.state = "blocked"
                                    $repo.status = "blocked"
                                    $repo.validation.errorCode = "OPSXJ_VALIDATION_RERUN_UNAVAILABLE"
                                    $repo.validation.nextAction = "Trigger the required validation manually, then retry -Resume."
                                    $changed = $true
                                    $action = "blocked"
                                    $errorCode = [string]$repo.validation.errorCode
                                    $nextAction = [string]$repo.validation.nextAction
                                }
                            }
                            else {
                                $checkSummary = Get-OrchestrationCheckSummary -Checks @($remote.checks)
                                $repo.validation.runId = $runId
                                $repo.validation.conclusion = [string]$checkSummary.conclusion
                                $repo.validation.lastCheckedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
                                $repo.validation.errorCode = ""
                                $repo.validation.nextAction = [string]$checkSummary.nextAction
                                if ($checkSummary.outcome -eq "passed") {
                                    $repo.pr.state = "ready_to_merge"
                                    $repo.status = "ready_to_merge"
                                    $action = "ready_to_merge"
                                    if ($AutoMerge) {
                                        $merge = Invoke-OrchestrationAutoMerge -Repo ([string]$repoContext.githubRepo) -PullRequestNumber ([int]$repo.pr.number) -PullRequestUrl ([string]$repo.pr.url)
                                        $repo.pr.state = "merged"
                                        $repo.merge.sha = [string]$merge.sha
                                        $repo.merge.mergedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
                                        $repo.status = "merged"
                                        $action = "merged"
                                    }
                                }
                                elseif ($checkSummary.outcome -eq "failed") {
                                    $repo.pr.state = "ci_failed"
                                    $repo.status = "ci_failed"
                                    $action = "ci_failed"
                                    if ($AutoMerge) { [void]$autoMergeRejected.Add($repoName) }
                                }
                                else {
                                    $repo.pr.state = "ci_pending"
                                    $repo.status = "ci_pending"
                                    $action = "ci_pending"
                                    if ($AutoMerge) { [void]$autoMergeRejected.Add($repoName) }
                                }
                                $changed = $true
                                $nextAction = [string]$repo.validation.nextAction
                            }
                        }
                        else {
                            $publish = Invoke-OrchestratedRepoPublish -WorkspaceRoot (Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot) -RepoName $repoName -ChangeName $changeName -Issue $issue -CoordinatorRepoRoot $RepoRoot -Mode $Mode
                            if ([bool]$publish.published) {
                                $repo.pr.url = [string]$publish.url
                                $repo.pr.number = Get-PullRequestNumberFromUrl -Url ([string]$publish.url)
                                $repo.pr.state = "pr_created"
                                $repo.status = "in_review"
                                $repo.opsNew = "done"
                                $action = "pr_created"
                                if ($Output -eq "text") {
                                    $label = if ([bool]$publish.created) { "created" } else { "already exists" }
                                    Write-Output ("Satellite PR {0} [{1}]: {2}" -f $label, $repoName, [string]$publish.url)
                                }
                            }
                            else {
                                # An authorized implementation without a functional diff must not
                                # create an empty PR, but its declared impact remains immutable.
                                $repo.pr.url = "n/a"
                                $repo.pr.number = $null
                                $repo.pr.state = "planned"
                                $repo.status = "planned"
                                $action = "no_diff"
                                $nextAction = "Add the declared functional diff before retrying publish."
                            }
                            $changed = $true
                        }
                    }
                }
            }

            if ($changed) {
                $syncChanged = Save-OrchestrationResumeProjection -StatePath $statePath -SyncPath $syncPath -State $state
                $changesPersisted = $true
                Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestrate_publish_resume_transition" -Status "ok" -Message "Persisted publish resume transition." -Data @{ flowRunId = [string]$state.flowRunId; repo = $repoName; pr = [string]$repo.pr.url; sha = [string]$repo.merge.sha; dependency = (Get-OrchestrationDependencyFingerprint -Repo $repo -ReposByName $reposByName); durationMs = [int](([datetime]::UtcNow - $repoStartedUtc).TotalMilliseconds); errorCode = $errorCode; metaStatus = [string]$repo.status; syncChanged = [bool]$syncChanged } -Mode $Mode
            }
            if ($script:OpsxjPublishMeasurement) { Add-OpsxjPublishDecisionMeasurement -Repository $repoName -Action $action }
            [void]$results.Add([pscustomobject]@{ repo = $repoName; action = $action; prState = [string]$repo.pr.state; pr = [string]$repo.pr.url; sha = [string]$repo.merge.sha; errorCode = $errorCode; nextAction = $nextAction })
        }

        if ($changesPersisted) {
            Invoke-OpenSpec -RepoRoot $RepoRoot -CliArgs @("validate", $changeName)
            Push-Location $RepoRoot
            try {
                $coordinatorRepoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
                $commitMessage = "$($issue.key): reconcile resumable publish state"
                $createdCommit = Ensure-CommitForChangeArtifacts -ChangeName $changeName -CommitMessage $commitMessage
                if ($createdCommit -and $env:OPSXJ_TEST_SKIP_GIT_PUSH -ne "1") {
                    Invoke-Git -CliArgs @("push", "--set-upstream", $coordinatorRepoContext.remoteName, $changeName) | Out-Null
                }
            }
            finally {
                Pop-Location
            }
        }

        $pending = @($results | Where-Object { $_.prState -in @("waiting_dependencies", "ci_pending", "ci_failed", "blocked") })
        $result = [pscustomobject]@{
            issueKey = [string]$issue.key
            changeName = $changeName
            resume = $true
            autoMerge = [bool]$AutoMerge
            flowRunId = [string]$state.flowRunId
            status = if ($autoMergeRejected.Count -gt 0) { "blocked" } elseif ($pending.Count -gt 0) { "pending" } else { "ready" }
            nextAction = if ($autoMergeRejected.Count -gt 0) { "OPSXJ_AUTOMERGE_CHECKS_NOT_PASSED: wait for all required checks to pass before retrying -AutoMerge." } elseif ($pending.Count -gt 0) { "Resolve the reported dependency/CI state and run opsxj:orchestrate:publish -Resume." } else { "Merge ready PRs manually, or run -AutoMerge when explicitly authorized." }
            repos = @($results.ToArray())
            durationMs = [int](([datetime]::UtcNow - $startedUtc).TotalMilliseconds)
        }
        if ($Output -eq "json") {
            $result | ConvertTo-Json -Depth 12
        }
        else {
            Write-Output ("OPSXJ Publish Resume: {0} ({1})" -f $issue.key, $result.status)
            $result | ConvertTo-Json -Depth 12
        }
        return $result
    }
    finally {
        Complete-OpsxjTiming -Timing $timing -RepoRoot $RepoRoot -IssueKey $issue.key -FlowName "opsxj:orchestrate:publish" -Mode $Mode
    }
}

function Invoke-OrchestratePublishResume {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [switch]$ForceIncompleteTasks,
        [switch]$RequireValidationEvidence,
        [switch]$AutoMerge,
        [string]$Mode = "legacy",
        [ValidateSet("text", "json")]
        [string]$Output = "text"
    )

    if ($AutoMerge) {
        throw "OPSXJ_RESUME_READ_ONLY: -Resume cannot be combined with -AutoMerge. Next action: run the explicit publish auto-merge operation after reviewing this snapshot."
    }

    $startedUtc = [datetime]::UtcNow
    $issueKeyNormalized = $IssueKey.ToUpperInvariant()
    $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $issueKeyNormalized
    if ([string]::IsNullOrWhiteSpace($changeName)) {
        throw "OPSXJ_STATE_NOT_FOUND: active change could not be resolved for '$IssueKey'. Next action: run opsxj:orchestrate:new first."
    }
    $statePath = Get-OrchestrationStatePath -RepoRoot $RepoRoot -ChangeName $changeName
    $state = Read-OrchestrationState -StatePath $statePath
    if ($null -eq $state -or [string]$state.issueKey -ne $issueKeyNormalized -or [string]$state.changeName -ne $changeName) {
        throw "OPSXJ_STATE_IDENTITY_INVALID: the immutable orchestration plan is unavailable or does not match '$issueKeyNormalized/$changeName'."
    }
    [void](Get-PublishAuthorizedImpactEntries -RepoRoot $RepoRoot -ChangeName $changeName)

    $workspaceRoot = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
    $remoteByName = @{}
    $contextByName = @{}
    foreach ($repo in @($state.repos)) {
        $repoName = [string]$repo.name
        $impactType = ([string]$repo.impactType).ToLowerInvariant()
        if ($impactType -in @("no_code_change", "traceability_only")) {
            $remoteByName[$repoName.ToLowerInvariant()] = [pscustomobject]@{ exists = $false; merged = $false; remoteError = ""; checks = @(); state = "not_required"; headSha = ""; mergeSha = ""; mergedAtUtc = ""; url = [string]$repo.pr.url; number = $repo.pr.number }
            continue
        }
        try {
            $repoRootForContext = Resolve-RepoRootForCatalogName -WorkspaceRoot $workspaceRoot -RepoName $repoName
            $context = Resolve-GitHubRepoForRepoRoot -RepoRoot $repoRootForContext
            $contextByName[$repoName.ToLowerInvariant()] = $context
            $remoteByName[$repoName.ToLowerInvariant()] = Get-OrchestrationPullRequestRemoteSnapshot -PrReference ([string]$repo.pr.url) -Repo ([string]$context.githubRepo)
            if ($script:OpsxjPublishMeasurement) { Add-OpsxjPublishSnapshotMeasurement -Repository $repoName -Snapshot $remoteByName[$repoName.ToLowerInvariant()] }
        }
        catch {
            $remoteByName[$repoName.ToLowerInvariant()] = [pscustomobject]@{ exists = $false; merged = $false; remoteError = "Repository context could not be resolved."; errorCode = "OPSXJ_REPO_CONTEXT_UNAVAILABLE"; checks = @(); state = "unknown"; headSha = ""; mergeSha = ""; mergedAtUtc = ""; url = [string]$repo.pr.url; number = $repo.pr.number }
        }
    }

    $results = New-Object System.Collections.Generic.List[object]
    foreach ($repo in @(Get-OrchestrationReposInDependencyOrder -Repos @($state.repos))) {
        $repoName = [string]$repo.name
        $impactType = ([string]$repo.impactType).ToLowerInvariant()
        $remote = $remoteByName[$repoName.ToLowerInvariant()]
        $action = "tracked"
        $nextAction = ""
        $checkSummary = $null
        if ($impactType -in @("no_code_change", "traceability_only")) {
            $action = "not_required"
            $nextAction = "No functional PR is required for this repository."
        }
        elseif (-not [string]::IsNullOrWhiteSpace([string]$remote.remoteError)) {
            $action = "blocked"
            $nextAction = "Retry -Resume after the remote repository is available; do not recreate the PR."
        }
        elseif ([bool]$remote.merged) {
            $action = "merged"
            $nextAction = "Dependency state is terminal on GitHub."
        }
        elseif (-not [bool]$remote.exists) {
            $action = "pr_missing"
            $nextAction = "Create or recover the functional PR with an explicit publish command."
        }
        else {
            $pendingDependencies = @()
            foreach ($dependencyName in @($repo.dependsOn)) {
                $dependency = $remoteByName[([string]$dependencyName).ToLowerInvariant()]
                if ($null -ne $dependency -and -not [bool]$dependency.merged) {
                    $pendingDependencies += [string]$dependencyName
                }
            }
            if ($pendingDependencies.Count -gt 0) {
                $action = "waiting_dependencies"
                $nextAction = "Wait for merged dependencies: " + ($pendingDependencies -join ", ")
            }
            else {
                $validationMode = if ($null -ne $repo.validation) { [string]$repo.validation.mode } else { "" }
                $checkSummary = Get-OrchestrationCheckSummary -Checks @($remote.checks) -ValidationMode $validationMode
                $action = switch ([string]$checkSummary.outcome) {
                    "passed" { "ready_to_merge" }
                    "pending" { "ci_pending" }
                    "missing" { "ci_missing" }
                    default { "ci_failed" }
                }
                $nextAction = [string]$checkSummary.nextAction
            }
        }
        if ($script:OpsxjPublishMeasurement) { Add-OpsxjPublishDecisionMeasurement -Repository $repoName -Action $action }
        [void]$results.Add([pscustomobject]@{
                repo = $repoName
                action = $action
                pr = [string]$remote.url
                prNumber = $remote.number
                remoteState = [string]$remote.state
                headSha = [string]$remote.headSha
                mergeSha = [string]$remote.mergeSha
                mergedAtUtc = [string]$remote.mergedAtUtc
                validationMode = if ($null -ne $repo.validation) { [string]$repo.validation.mode } else { "" }
                checks = @($remote.checks)
                nextAction = $nextAction
            })
    }

    $actions = @($results.ToArray() | ForEach-Object { [string]$_.action })
    $result = [pscustomobject]@{
        issueKey = $issueKeyNormalized
        changeName = $changeName
        resume = $true
        readOnly = $true
        flowRunId = [string]$state.flowRunId
        operationalSnapshot = [pscustomobject]@{ capturedAtUtc = [datetime]::UtcNow.ToString("o"); repos = @($results.ToArray()) }
        status = if ($actions -contains "blocked" -or $actions -contains "ci_failed" -or $actions -contains "ci_missing") { "blocked" } elseif ($actions -contains "waiting_dependencies" -or $actions -contains "ci_pending" -or $actions -contains "pr_missing") { "pending" } else { "ready" }
        nextAction = "This snapshot is read-only. Use an explicit publish or merge command only after reviewing the reported remote state."
        durationMs = [int](([datetime]::UtcNow - $startedUtc).TotalMilliseconds)
    }
    if ($Output -eq "json") { $result | ConvertTo-Json -Depth 14 } else { Write-Output ("OPSXJ Publish Resume: {0} ({1})" -f $issueKeyNormalized, $result.status); $result | ConvertTo-Json -Depth 14 }
    return $result
}

function Invoke-OrchestratePublish {
    param(
        [string]$RepoRoot, [string]$IssueKey, [switch]$SelectRepos,
        [switch]$ForceIncompleteTasks, [switch]$RequireValidationEvidence,
        [switch]$TemporaryPublicRepos, [switch]$Resume, [switch]$AutoMerge,
        [ValidateSet("text", "json")][string]$Output = "text", [string]$Mode = "legacy",
        [switch]$MeasurePublish, [switch]$MeasurePublishCi
    )
    $arguments = @{}
    foreach ($key in $PSBoundParameters.Keys) { if ($key -notin @('MeasurePublish','MeasurePublishCi')) { $arguments[$key] = $PSBoundParameters[$key] } }
    if (-not ($MeasurePublish -or $MeasurePublishCi)) { Invoke-OrchestratePublishCore @arguments; return }
    $previousMeasurement = $script:OpsxjPublishMeasurement
    $measurement = $null
    try {
        try {
            if (-not (Test-Path -LiteralPath (Join-Path $PSScriptRoot 'publish-measurement.ps1'))) { throw 'OPSXJ_MEASUREMENT_MODULE_NOT_FOUND' }
            . (Join-Path $PSScriptRoot 'publish-measurement.ps1')
            $measurementMode = if ($Resume) { 'resume' } elseif ($AutoMerge) { 'auto_merge' } else { 'publish' }
            $measurement = Start-OpsxjPublishMeasurement -RepoRoot $RepoRoot -IssueKey $IssueKey -Mode $measurementMode
            $script:OpsxjPublishMeasurement = $measurement
        }
        catch {
            $reason = 'OPSXJ_MEASUREMENT_START_FAILED'
            if ($_.Exception.Message -in @('OPSXJ_MEASUREMENT_MODULE_NOT_FOUND','OPSXJ_MEASUREMENT_GIT_TIMEOUT','OPSXJ_MEASUREMENT_ISSUE_INVALID','OPSXJ_MEASUREMENT_PATH_INVALID','OPSXJ_MEASUREMENT_OUTPUT_NOT_IGNORED','OPSXJ_MEASUREMENT_HEAD_UNAVAILABLE','OPSXJ_MEASUREMENT_SESSION_EXISTS')) { $reason = $_.Exception.Message }
            Write-Warning ("OPSXJ_MEASUREMENT_UNAVAILABLE: publish measurement could not start ($reason); the original workflow continues.") -WarningAction Continue
        }
        try { Invoke-OrchestratePublishCore @arguments }
        catch {
            if ($measurement) {
                $measurement.outcome = 'threw'
                if ($_.Exception.Message -match '\bOPSXJ_[A-Z0-9_]{1,96}\b') { $measurement.workflowErrorCode = $Matches[0] }
            }
            throw
        }
    }
    finally {
        try {
            if ($measurement) {
                try {
                    Complete-OpsxjPublishMeasurement -Context $measurement
                    if ($Output -eq 'text') { Write-Host ('Publish measurement: ' + $measurement.relativePath + '/report.json') }
                    try {
                        $summary = Invoke-OpsxjPublishSummary -Context $measurement -CollectCi:$MeasurePublishCi
                        if ($Output -eq 'text') { Write-Host ('Publish summary: ' + $summary + '/summary.md') }
                    }
                    catch { Write-Warning 'OPSXJ_SUMMARY_UNAVAILABLE: consolidated measurement is unavailable; the invocation report and workflow outcome are preserved.' -WarningAction Continue }
                }
                catch {
                    $reason = 'OPSXJ_MEASUREMENT_IO_FAILURE'
                    if ($_.Exception.Message -in @('OPSXJ_MEASUREMENT_PATH_INVALID','OPSXJ_MEASUREMENT_OUTPUT_NOT_IGNORED','OPSXJ_MEASUREMENT_GIT_TIMEOUT')) { $reason = $_.Exception.Message }
                    Write-Warning ("OPSXJ_MEASUREMENT_WRITE_FAILED: local report is unavailable or partial ($reason); the workflow outcome is unchanged.") -WarningAction Continue
                }
            }
        }
        finally { $script:OpsxjPublishMeasurement = $previousMeasurement }
    }
}

function Invoke-OrchestratePublishCore {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [switch]$SelectRepos,
        [switch]$ForceIncompleteTasks,
        [switch]$RequireValidationEvidence,
        [switch]$TemporaryPublicRepos,
        [switch]$Resume,
        [switch]$AutoMerge,
        [ValidateSet("text", "json")]
        [string]$Output = "text",
        [string]$Mode = "legacy"
    )

    if ((Split-Path -Leaf $RepoRoot) -ne "DocuArchiCore") {
        throw "opsxj:orchestrate:publish must run from the DocuArchiCore orchestrator repository."
    }

    # Resume is a remote read-only snapshot. The historical explicit
    # AutoMerge flag keeps its mutation path separate from Resume.
    if ($Resume) {
        return (Invoke-OrchestratePublishResume -RepoRoot $RepoRoot -IssueKey $IssueKey -ForceIncompleteTasks:$ForceIncompleteTasks -RequireValidationEvidence:$RequireValidationEvidence -AutoMerge:$AutoMerge -Mode $Mode -Output $Output)
    }
    if ($AutoMerge) {
        $visibilityRepos = @()
        $visibilityOpened = $false
        try {
            if ($TemporaryPublicRepos) {
                $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $IssueKey.ToUpperInvariant()
                if ([string]::IsNullOrWhiteSpace($changeName)) {
                    throw "Active change could not be resolved for '$IssueKey'. Run opsxj:orchestrate:new first."
                }

                $entries = @(Get-PublishAuthorizedImpactEntries -RepoRoot $RepoRoot -ChangeName $changeName)
                $visibilityRepos = @(Resolve-TemporaryPublicRepoNames -RepoRoot $RepoRoot -ChangeName $changeName -Entries $entries)
                if ($visibilityRepos.Count -gt 0) {
                    Invoke-TemporaryRepositoryVisibility -RepoRoot $RepoRoot -Visibility "public" -Repos $visibilityRepos -IssueKey $IssueKey.ToUpperInvariant() -Mode $Mode
                    $visibilityOpened = $true
                }
            }

            return (Invoke-OrchestratePublishResumeLegacyMutable -RepoRoot $RepoRoot -IssueKey $IssueKey -ForceIncompleteTasks:$ForceIncompleteTasks -RequireValidationEvidence:$RequireValidationEvidence -AutoMerge:$AutoMerge -Mode $Mode -Output $Output)
        }
        finally {
            if ($visibilityOpened) {
                Invoke-TemporaryRepositoryVisibility -RepoRoot $RepoRoot -Visibility "private" -Repos $visibilityRepos -IssueKey $IssueKey.ToUpperInvariant() -Mode $Mode
            }
        }
    }

    $timing = New-OpsxjTimingContext
    $phaseStarted = [datetime]::UtcNow
    $workspaceRoot = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
    $issue = Get-JiraIssueData -IssueKey $IssueKey.ToUpperInvariant()
    $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $issue.key
    if ([string]::IsNullOrWhiteSpace($changeName)) {
        throw "Active change could not be resolved for '$IssueKey'. Run opsxj:orchestrate:new first."
    }
    Invoke-WorkspaceGuardGate -RepoRoot $RepoRoot -IssueKey $issue.key -FlowName "opsxj:orchestrate:publish" -GuardMode "strict" -ChangedOnly -Required -Mode $Mode | Out-Null
    Assert-TasksCompletedForFlow -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -FlowName "opsxj:orchestrate:publish" -ForceIncompleteTasks:$ForceIncompleteTasks
    Assert-OpenSpecReviewGate -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -FlowName "opsxj:orchestrate:publish" -ForceIncompleteTasks:$ForceIncompleteTasks
    Assert-ArchitectureReviewGate -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -FlowName "opsxj:orchestrate:publish"
    $composition = Assert-PrCompositionStrategy -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -Stage "publish"
    if ($RequireValidationEvidence) {
        Assert-ValidationEvidenceGate -RepoRoot $RepoRoot -IssueKey $issue.key -ChangeName $changeName -Composition $composition -Mode $Mode
    }
    Add-OpsxjTimingPhase -Timing $timing -Name "preflightMs" -StartedUtc $phaseStarted

    $phaseStarted = [datetime]::UtcNow
    $entries = @(Get-PublishAuthorizedImpactEntries -RepoRoot $RepoRoot -ChangeName $changeName)
    if ($entries.Count -eq 0) {
        throw "sync.md does not contain impacted repos for '$changeName'."
    }
    $dependencyStatus = Assert-PrCompositionDependenciesReady -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issue.key -Mode $Mode -Composition $composition -Entries $entries -AllowPublishableRoots
    $orderedEntries = if ($dependencyStatus.ready) { @($dependencyStatus.orderedEntries) } else { @($dependencyStatus.publishableEntries) }
    Add-OpsxjTimingPhase -Timing $timing -Name "impactDetectionMs" -StartedUtc $phaseStarted

    $visibilityRepos = @()
    $visibilityOpened = $false
    if ($TemporaryPublicRepos) {
        $visibilityRepos = @(Resolve-TemporaryPublicRepoNames -RepoRoot $RepoRoot -ChangeName $changeName -Entries $entries)
        $visibilityOpened = $true
    }

    try {
        if ($TemporaryPublicRepos) {
            $phaseStarted = [datetime]::UtcNow
            Invoke-TemporaryRepositoryVisibility -RepoRoot $RepoRoot -Visibility "public" -Repos $visibilityRepos -IssueKey $issue.key -Mode $Mode
            Add-OpsxjTimingPhase -Timing $timing -Name "publicPrivateOpenMs" -StartedUtc $phaseStarted
        }

        $phaseStarted = [datetime]::UtcNow
        $repoUpdates = @{}
        $publishedResults = @()
        $trackedResults = @()
        foreach ($entry in $orderedEntries) {
            if ($entry.impact -ne "yes") { continue }

            $repoName = [string]$entry.repo
            if ($repoName -eq "DocuArchiCore") {
                continue
            }

            $impactType = ([string]$entry.impactType).ToLowerInvariant()
            if ($impactType -in @("traceability_only", "no_code_change")) {
                $declaredPr = [string]$entry.declaredPr
                $syncPr = [string]$entry.pr
                $hasDeclaredPr = -not [string]::IsNullOrWhiteSpace($declaredPr) -and $declaredPr.ToLowerInvariant() -notin @("pending", "n/a", "na", "-")
                $hasSyncPr = -not [string]::IsNullOrWhiteSpace($syncPr) -and $syncPr.ToLowerInvariant() -notin @("pending", "n/a", "na", "-")
                if ($impactType -eq "traceability_only" -and ($hasDeclaredPr -or $hasSyncPr)) {
                    Write-Output ("Satellite repo deferred [{0}]: traceability_only (OPSXJ_TRACEABILITY_PR_PRESENT)" -f $repoName)
                    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestrate_publish_traceability_pr_present" -Status "warning" -Message "OPSXJ_TRACEABILITY_PR_PRESENT: a traceability-only satellite has an existing PR and will not be queried, updated or merged." -Data @{ repo = $repoName; impactType = $impactType; declaredPr = $declaredPr; syncPr = $syncPr; nextAction = "Review the existing PR separately; create a new ticket if functional scope is required." } -Mode $Mode
                }
                elseif ($impactType -eq "traceability_only") {
                    Write-Output ("Satellite repo deferred [{0}]: traceability_only (OPSXJ_TRACEABILITY_DIVERGENCE_IGNORED)" -f $repoName)
                    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestrate_publish_traceability_skip" -Status "ok" -Message "OPSXJ_TRACEABILITY_DIVERGENCE_IGNORED: traceability-only satellites are not inspected or published." -Data @{ repo = $repoName; impactType = $impactType; nextAction = "Review any local divergence separately; create a new ticket before changing satellite scope." } -Mode $Mode
                }
                else {
                    Write-Output ("Satellite repo deferred [{0}]: no_code_change" -f $repoName)
                    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestrate_publish_repo_skip" -Status "ok" -Message "Satellite repo skipped by declared impact type." -Data @{ repo = $repoName; impactType = $impactType } -Mode $Mode
                }
                continue
            }

            $result = Invoke-OrchestratedRepoPublish -WorkspaceRoot $workspaceRoot -RepoName $repoName -ChangeName $changeName -Issue $issue -CoordinatorRepoRoot $RepoRoot -Mode $Mode
            if ($script:OpsxjPublishMeasurement) {
                $measurementAction = if (-not $result.published) { 'no_diff' } elseif ($result.created) { 'pr_created' } else { 'pr_exists' }
                Add-OpsxjPublishDecisionMeasurement -Repository $repoName -Action $measurementAction
            }
            if ($result.published) {
                $publishedResults += $result
                $repoUpdates[$repoName] = @{
                    impact = "yes"
                    impactType = "implementation_required"
                    reason = "implementacion publicada desde diff real"
                    opsNew = "done"
                    pr = [string]$result.url
                    opsArchive = "pending"
                    status = "in_review"
                }
                Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestrate_publish_repo_pr" -Status "ok" -Message "Satellite PR published from real implementation diff." -Data @{ repo = $repoName; url = $result.url; created = [bool]$result.created; executionMode = [string]$result.executionMode; executionRoot = [string]$result.executionRoot } -Mode $Mode
            }
            else {
                $trackedResults += $repoName
                $repoUpdates[$repoName] = @{
                    impact = "yes"
                    impactType = "implementation_required"
                    reason = [string]$entry.reason
                    opsNew = [string]$entry.opsNew
                    pr = "n/a"
                    opsArchive = [string]$entry.opsArchive
                    status = [string]$entry.status
                }
                Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "orchestrate_publish_repo_no_diff" -Status "ok" -Message "An implementation-required satellite has no functional diff; no empty PR was created and its declared impact was preserved." -Data @{ repo = $repoName; impactType = $impactType; executionMode = [string]$result.executionMode; executionRoot = [string]$result.executionRoot; baseBranch = [string]$result.baseBranch; hasWorkingChanges = [bool]$result.hasWorkingChanges; hasCommittedDiff = [bool]$result.hasCommittedDiff } -Mode $Mode
            }
        }

        $syncPath = Join-Path $RepoRoot "openspec\changes\$changeName\sync.md"
        $syncChanged = Update-SyncRows -SyncPath $syncPath -RepoUpdates $repoUpdates
        if ($syncChanged) {
            Invoke-OpenSpec -RepoRoot $RepoRoot -CliArgs @("validate", $changeName)
            Push-Location $RepoRoot
            try {
                $coordinatorRepoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
                $commitMessage = "$($issue.key): publish orchestrated repo PRs"
                if ($commitMessage.Length -gt 120) {
                    $commitMessage = $commitMessage.Substring(0, 120)
                }
                $createdCommit = Ensure-CommitForChangeArtifacts -ChangeName $changeName -CommitMessage $commitMessage
                if ($createdCommit -and $env:OPSXJ_TEST_SKIP_GIT_PUSH -ne "1") {
                    Invoke-Git -CliArgs @("push", "--set-upstream", $coordinatorRepoContext.remoteName, $changeName) | Out-Null
                }
            }
            finally {
                Pop-Location
            }
        }

        foreach ($result in $publishedResults) {
            if ($result.created) {
                Write-Output ("Satellite PR created [{0}]: {1}" -f $result.repo, $result.url)
            }
            else {
                Write-Output ("Satellite PR already exists [{0}]: {1}" -f $result.repo, $result.url)
            }
        }
        foreach ($repoName in $trackedResults) {
            Write-Output ("Satellite repo tracked without PR [{0}]: no diff detected" -f $repoName)
        }
        Add-OpsxjTimingPhase -Timing $timing -Name "publishMs" -StartedUtc $phaseStarted
    }
    finally {
        if ($visibilityOpened) {
            $phaseStarted = [datetime]::UtcNow
            Invoke-TemporaryRepositoryVisibility -RepoRoot $RepoRoot -Visibility "private" -Repos $visibilityRepos -IssueKey $issue.key -Mode $Mode
            Add-OpsxjTimingPhase -Timing $timing -Name "publicPrivateCloseMs" -StartedUtc $phaseStarted
        }
        Complete-OpsxjTiming -Timing $timing -RepoRoot $RepoRoot -IssueKey $issue.key -FlowName "opsxj:orchestrate:publish" -Mode $Mode
    }
}

function New-OrchestrateStatusCheck {
    param(
        [string]$Id,
        [ValidateSet("PASS", "WARN", "FAIL", "PENDING", "UNKNOWN")]
        [string]$Status,
        [string]$Message,
        [bool]$Blocking = $false
    )

    return [pscustomobject]@{
        id = $Id
        status = $Status
        message = $Message
        blocking = [bool]$Blocking
    }
}

function Get-OrchestrateStatusPrState {
    param(
        [string]$PrReference,
        [string]$Repo
    )

    if ([string]::IsNullOrWhiteSpace($PrReference) -or $PrReference.Trim().ToLowerInvariant() -in @("n/a", "na", "-", "pending")) {
        return [pscustomobject]@{
            state = "missing"
            url = [string]$PrReference
            merged = $false
            error = ""
        }
    }

    try {
        $status = Get-PullRequestMergeStatus -PrReference $PrReference -Repo $Repo
        $state = if ([bool]$status.merged) { "merged" } elseif ([string]::IsNullOrWhiteSpace([string]$status.state)) { "unknown" } else { ([string]$status.state).ToLowerInvariant() }
        return [pscustomobject]@{
            state = $state
            url = [string]$status.url
            merged = [bool]$status.merged
            error = ""
        }
    }
    catch {
        return [pscustomobject]@{
            state = "unknown"
            url = [string]$PrReference
            merged = $false
            error = $_.Exception.Message
        }
    }
}

function Get-ArchiveJiraStatusSnapshot {
    param([string]$IssueKey)

    $config = Get-ToolConfig
    if ([string]::IsNullOrWhiteSpace([string]$config.jiraBaseUrl) -or
        [string]::IsNullOrWhiteSpace([string]$config.jiraEmail) -or
        [string]::IsNullOrWhiteSpace([string]$config.jiraApiToken)) {
        return [pscustomobject]@{ available = $false; status = "not_configured"; error = "" }
    }
    try {
        $issue = Get-JiraIssueData -IssueKey $IssueKey
        return [pscustomobject]@{ available = $true; status = [string]$issue.status; error = "" }
    }
    catch {
        return [pscustomobject]@{ available = $false; status = "unknown"; error = $_.Exception.Message }
    }
}

function Invoke-OrchestrateStatus {
    param(
        [string]$RepoRoot,
        [string]$IssueOrChange,
        [ValidateSet("text", "json")]
        [string]$Output = "text"
    )

    if ((Split-Path -Leaf $RepoRoot) -ne "DocuArchiCore") {
        throw "opsxj:orchestrate:status must run from the DocuArchiCore orchestrator repository."
    }
    if ([string]::IsNullOrWhiteSpace($IssueOrChange)) {
        throw "Issue key or change name is required for orchestrate:status."
    }

    $issueKey = if ($IssueOrChange -match "^[A-Za-z]+-\d+$") { $IssueOrChange.ToUpperInvariant() } else { Get-IssueKeyFromChangeName -ChangeName $IssueOrChange }
    $changeName = $IssueOrChange
    if ($IssueOrChange -match "^[A-Za-z]+-\d+$") {
        try {
            $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $issueKey
        }
        catch {
            $changeName = ""
        }
        if ([string]::IsNullOrWhiteSpace($changeName)) {
            $archiveRoot = Join-Path $RepoRoot "openspec\changes\archive"
            $issueSlug = To-KebabCase $issueKey
            if (Test-Path -LiteralPath $archiveRoot) {
                $archivedMatches = @(Get-ChildItem -LiteralPath $archiveRoot -Directory -ErrorAction SilentlyContinue | Where-Object {
                        $_.Name -like "*-$issueSlug-*"
                    } | Sort-Object Name -Descending)
                if ($archivedMatches.Count -gt 0 -and $archivedMatches[0].Name -match "^\d{4}-\d{2}-\d{2}-(?<change>.+)$") {
                    $changeName = $Matches["change"]
                }
            }
        }
    }

    $checks = New-Object System.Collections.Generic.List[object]
    $repos = New-Object System.Collections.Generic.List[object]
    $blockers = New-Object System.Collections.Generic.List[string]
    $warnings = New-Object System.Collections.Generic.List[string]
    if ([string]::IsNullOrWhiteSpace($changeName)) {
        $next = "npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- $issueKey -NonInteractive"
        $result = [pscustomobject]@{
            issueKey = $issueKey
            changeName = ""
            status = "NOT_STARTED"
            nextAction = $next
            checks = @((New-OrchestrateStatusCheck -Id "openspec_change" -Status "PENDING" -Message "No active OpenSpec change was found for '$issueKey'." -Blocking $false))
            repos = @()
        }
        if ($Output -eq "json") {
            $result | ConvertTo-Json -Depth 8
            return
        }
        Write-Output ("OPSXJ Orchestrated Status: {0}" -f $issueKey)
        Write-Output "Change: <not started>"
        Write-Output "Status: NOT_STARTED"
        Write-Output ("Next action: {0}" -f $next)
        Write-Output ""
        Write-Output "Checks:"
        Write-Output "[PENDING] OpenSpec change: no active change found"
        return
    }

    if ([string]::IsNullOrWhiteSpace($issueKey)) {
        $issueKey = Get-IssueKeyFromChangeName -ChangeName $changeName
    }

    $changeLocation = Resolve-OpenSpecChangeLocation -RepoRoot $RepoRoot -ChangeName $changeName
    $changeRoot = [string]$changeLocation.changeRoot
    $changeLifecycle = [string]$changeLocation.lifecycle
    $archiveRemoteState = $null
    $flowMetrics = $null
    $archiveState = $null
    $jiraStatus = [pscustomobject]@{ available = $false; status = "not_applicable"; error = "" }
    if ($changeLifecycle -eq "archived") {
        $flowMetrics = Read-FlowMetrics -ChangeRoot $changeRoot
        $archiveState = Get-OrchestratedArchiveState -ArchivePath $changeRoot
        $jiraStatus = Get-ArchiveJiraStatusSnapshot -IssueKey $issueKey
        if (-not [bool]$flowMetrics.exists) {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "flow_metrics" -Status "WARN" -Message "Archived change has no flow-metrics.json." -Blocking $false))
            [void]$warnings.Add("Archived change has no flow metrics.")
        }
        elseif (-not [string]::IsNullOrWhiteSpace([string]$flowMetrics.error)) {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "flow_metrics" -Status "WARN" -Message ("flow-metrics.json is invalid: {0}" -f [string]$flowMetrics.error) -Blocking $false))
            [void]$warnings.Add("Archived flow metrics are invalid.")
        }
        else {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "flow_metrics" -Status "PASS" -Message "Archived flow metrics are available." -Blocking $false))
        }
        try {
            $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
            $archiveRemoteState = Test-ArchivePresentOnRemoteMain -RepoRoot $RepoRoot -RemoteName ([string]$repoContext.remoteName) -BaseBranch ([string]$repoContext.baseBranch) -ChangeName $changeName
            if ($archiveRemoteState.archived -and -not $archiveRemoteState.active) {
                [void]$checks.Add((New-OrchestrateStatusCheck -Id "archive_remote" -Status "PASS" -Message ("Archive verified on origin/{0}." -f [string]$repoContext.baseBranch) -Blocking $false))
            }
            else {
                [void]$checks.Add((New-OrchestrateStatusCheck -Id "archive_remote" -Status "FAIL" -Message "Local OpenSpec archive is not verified on origin/main, or the active change still exists remotely." -Blocking $true))
                [void]$blockers.Add("Archive is local-only or origin/main is not in a completed archive state.")
            }
        }
        catch {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "archive_remote" -Status "UNKNOWN" -Message $_.Exception.Message -Blocking $true))
            [void]$blockers.Add("Remote archive state could not be verified.")
        }
    }
    $requiredArtifacts = @(
        @{ id = "proposal"; path = Join-Path $changeRoot "proposal.md" },
        @{ id = "design"; path = Join-Path $changeRoot "design.md" },
        @{ id = "tasks"; path = Join-Path $changeRoot "tasks.md" },
        @{ id = "sync"; path = Join-Path $changeRoot "sync.md" }
    )
    $missingArtifacts = New-Object System.Collections.Generic.List[string]
    foreach ($artifact in $requiredArtifacts) {
        if (-not (Test-Path -LiteralPath $artifact.path)) {
            [void]$missingArtifacts.Add([string]$artifact.id)
        }
    }
    $specFiles = @(Get-ChildItem -LiteralPath (Join-Path $changeRoot "specs") -Filter "spec.md" -Recurse -ErrorAction SilentlyContinue)
    if ($specFiles.Count -eq 0) {
        [void]$missingArtifacts.Add("specs")
    }
    if ($missingArtifacts.Count -gt 0) {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "openspec_artifacts" -Status "FAIL" -Message ("Missing artifacts: {0}" -f ($missingArtifacts -join ", ")) -Blocking $true))
        [void]$blockers.Add("OpenSpec artifacts are incomplete.")
    }
    else {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "openspec_artifacts" -Status "PASS" -Message "Required OpenSpec artifacts exist." -Blocking $false))
    }

    $pendingTasks = @(Get-OpenSpecPendingTasks -RepoRoot $RepoRoot -ChangeName $changeName)
    if ($pendingTasks.Count -gt 0) {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "tasks" -Status "FAIL" -Message ("tasks.md has {0} pending task(s)." -f $pendingTasks.Count) -Blocking $true))
        [void]$blockers.Add("tasks.md has pending tasks.")
    }
    else {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "tasks" -Status "PASS" -Message "tasks.md has no pending tasks." -Blocking $false))
    }

    $reviewConfirmed = Test-BoolText -Value ([string]$env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED)
    $reviewedBy = [string]$env:OPSXJ_OPENSPEC_REVIEWED_BY
    if ([string]::IsNullOrWhiteSpace($reviewedBy)) { $reviewedBy = [string]$env:USERNAME }
    if ($reviewConfirmed) {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "openspec_review" -Status "PASS" -Message ("OpenSpec review confirmed by {0}." -f $reviewedBy) -Blocking $false))
    }
    elseif ($changeLifecycle -eq "archived") {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "openspec_review" -Status "PASS" -Message "OpenSpec review confirmation is not required for archived status." -Blocking $false))
    }
    else {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "openspec_review" -Status "FAIL" -Message "OpenSpec review confirmation is missing." -Blocking $true))
        [void]$blockers.Add("OpenSpec review confirmation is missing.")
    }

    $compositionStatus = Get-PrCompositionStrategyStatus -RepoRoot $RepoRoot -ChangeName $changeName
    if ($compositionStatus.valid) {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "pr_composition_strategy" -Status "PASS" -Message ("Strategy: {0}" -f [string]$compositionStatus.strategy.strategy) -Blocking $false))
    }
    elseif ($changeLifecycle -eq "archived") {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "pr_composition_strategy" -Status "WARN" -Message ("Archived change does not require active PR Composition Strategy gate. {0}" -f ($compositionStatus.errors -join " ")) -Blocking $false))
        [void]$warnings.Add("Archived change has no active PR Composition Strategy gate.")
    }
    else {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "pr_composition_strategy" -Status "FAIL" -Message ($compositionStatus.errors -join " ") -Blocking $true))
        [void]$blockers.Add("PR Composition Strategy is incomplete or invalid.")
    }

    $validationEvidenceStatus = $null
    if ($compositionStatus.strategy) {
        $validationEvidenceStatus = Get-ValidationEvidenceStatus -RepoRoot $RepoRoot -IssueKey $issueKey -ChangeName $changeName -Composition $compositionStatus.strategy
        if (-not [string]::IsNullOrWhiteSpace([string]$validationEvidenceStatus.error)) {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "validation_evidence" -Status "WARN" -Message ("Validation evidence JSON is invalid: {0}" -f [string]$validationEvidenceStatus.error) -Blocking $false))
            [void]$warnings.Add("Validation evidence JSON is invalid.")
        }
        elseif (@($validationEvidenceStatus.required).Count -eq 0) {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "validation_evidence" -Status "PASS" -Message "No validation evidence is required by PR Composition Strategy." -Blocking $false))
        }
        elseif (-not $validationEvidenceStatus.exists) {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "validation_evidence" -Status "WARN" -Message ("Validation evidence is missing: {0}" -f (@($validationEvidenceStatus.missing) -join ", ")) -Blocking $false))
            [void]$warnings.Add("Validation evidence is missing.")
        }
        elseif ($validationEvidenceStatus.valid) {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "validation_evidence" -Status "PASS" -Message "Required validation evidence is present." -Blocking $false))
        }
        else {
            $problems = @(@($validationEvidenceStatus.missing) + @($validationEvidenceStatus.failed) + @($validationEvidenceStatus.stale) + @($validationEvidenceStatus.mismatched))
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "validation_evidence" -Status "WARN" -Message ("Validation evidence is incomplete: {0}" -f ($problems -join ", ")) -Blocking $false))
            [void]$warnings.Add("Validation evidence is incomplete.")
        }
    }

    $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $changeName)
    if ($entries.Count -eq 0) {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "sync" -Status "FAIL" -Message "sync.md has no repo impact rows." -Blocking $true))
        [void]$blockers.Add("sync.md has no repo impact rows.")
    }
    else {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "sync" -Status "PASS" -Message ("sync.md has {0} repo row(s)." -f $entries.Count) -Blocking $false))
    }

    if ($compositionStatus.valid -and $entries.Count -gt 0) {
        try {
            $dependencyStatus = Get-PrCompositionDependencyStatus -RepoRoot $RepoRoot -ChangeName $changeName -Composition $compositionStatus.strategy -Entries $entries -CheckRemote
            if ($dependencyStatus.ready) {
                [void]$checks.Add((New-OrchestrateStatusCheck -Id "pr_dependency_graph" -Status "PASS" -Message "PR dependencies are resolved or not required." -Blocking $false))
            }
            else {
                $dependencyProblems = @($dependencyStatus.errors + $dependencyStatus.pending)
                [void]$checks.Add((New-OrchestrateStatusCheck -Id "pr_dependency_graph" -Status "PENDING" -Message (($dependencyProblems -join "; ") + (" Next action: {0}" -f [string]$dependencyStatus.nextAction)) -Blocking $true))
                [void]$blockers.Add("PR dependency graph is not ready.")
            }
        }
        catch {
            [void]$checks.Add((New-OrchestrateStatusCheck -Id "pr_dependency_graph" -Status "UNKNOWN" -Message $_.Exception.Message -Blocking $true))
            [void]$blockers.Add("PR dependency graph could not be evaluated.")
        }
    }

    $requiredPrs = New-Object System.Collections.Generic.List[object]
    foreach ($entry in $entries) {
        $impactType = ([string]$entry.impactType).ToLowerInvariant()
        $pr = [string]$entry.pr
        $prState = "not_required"
        $prError = ""
        $merged = $false
        if ([string]$entry.impact -eq "yes" -and $impactType -notin @("traceability_only", "no_code_change")) {
            $prStatus = Get-OrchestrateStatusPrState -PrReference $pr -Repo ""
            $prState = [string]$prStatus.state
            $prError = [string]$prStatus.error
            $merged = [bool]$prStatus.merged
            [void]$requiredPrs.Add([pscustomobject]@{
                    repo = [string]$entry.repo
                    pr = $pr
                    prState = $prState
                    merged = $merged
                })
            if ($prState -eq "unknown") {
                [void]$warnings.Add(("PR state is unknown for {0}: {1}" -f [string]$entry.repo, $prError))
            }
        }

        [void]$repos.Add([pscustomobject]@{
                repo = [string]$entry.repo
                impact = [string]$entry.impact
                impactType = [string]$entry.impactType
                pr = $pr
                prState = $prState
            })
    }

    $unmergedRequired = @($requiredPrs | Where-Object { -not [bool]$_.merged })
    if ($changeLifecycle -eq "archived") {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "required_prs" -Status "PASS" -Message "Archived change already passed PR/archive merge gates." -Blocking $false))
    }
    elseif ($requiredPrs.Count -gt 0 -and $unmergedRequired.Count -eq 0) {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "required_prs" -Status "PASS" -Message "Required implementation PRs are merged." -Blocking $false))
    }
    elseif ($requiredPrs.Count -gt 0) {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "required_prs" -Status "PENDING" -Message ("{0} required PR(s) are not merged or could not be confirmed." -f $unmergedRequired.Count) -Blocking $false))
    }
    else {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "required_prs" -Status "PASS" -Message "No satellite implementation PRs are required." -Blocking $false))
    }

    $localDeliveryStatus = Invoke-LocalDeliveryCheckpoint -RepoRoot $RepoRoot -IssueKey $issueKey -ChangeRoot $changeRoot -Stage final -Operation verify -AllowPending
    if ([string]$localDeliveryStatus.state -eq "verified") {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "local_delivery" -Status "PASS" -Message "Habitual local checkouts and build are verified." -Blocking $false))
    }
    else {
        [void]$checks.Add((New-OrchestrateStatusCheck -Id "local_delivery" -Status "PENDING" -Message "local_delivery_pending: required before final Jira closure." -Blocking $true))
        [void]$blockers.Add("Local delivery is not verified.")
    }
    $nextAction = ""
    if ($changeLifecycle -eq "archived" -and $archiveRemoteState -and (-not $archiveRemoteState.archived -or $archiveRemoteState.active)) {
        $nextAction = "Crear/mergear el PR archive y verificar origin/main; no cerrar Jira todavía."
    }
    elseif ($changeLifecycle -eq "archived") {
        $nextAction = if ([string]$localDeliveryStatus.state -eq "verified") { "Cambio archivado; no hay accion pendiente." } else { "Ejecutar opsxj:orchestrate:local-delivery -- $issueKey -Stage final -NonInteractive." }
    }
    elseif ($missingArtifacts.Count -gt 0) {
        $nextAction = "Completar artefactos OpenSpec faltantes."
    }
    elseif (-not $compositionStatus.valid) {
        $nextAction = "Completar PR Composition Strategy en design.md."
    }
    elseif ($pendingTasks.Count -gt 0) {
        $nextAction = "Completar tasks.md."
    }
    elseif (-not $reviewConfirmed) {
        $nextAction = "Confirmar revision OpenSpec con OPSXJ_OPENSPEC_REVIEW_CONFIRMED=1."
    }
    elseif ($requiredPrs.Count -gt 0 -and $unmergedRequired.Count -gt 0) {
        $nextAction = "Mergear PRs segun PR Plan."
    }
    elseif ([string]$localDeliveryStatus.state -ne "verified") {
        $nextAction = "Ejecutar opsxj:orchestrate:local-delivery -- $issueKey -Stage final -NonInteractive."
    }
    elseif ($entries.Count -gt 0) {
        $archivePending = @($entries | Where-Object { [string]$_.impact -eq "yes" -and [string]$_.opsArchive -ne "done" })
        if ($archivePending.Count -gt 0 -and ($requiredPrs.Count -eq 0 -or $unmergedRequired.Count -eq 0)) {
            $nextAction = "npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- $issueKey -NonInteractive"
        }
        else {
            $nextAction = "npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- $issueKey -NonInteractive"
        }
    }
    else {
        $nextAction = "Revisar sync.md y artefactos OpenSpec."
    }

    $globalStatus = "PASS"
    if ($blockers.Count -gt 0) {
        $globalStatus = "BLOCKED"
    }
    elseif ($warnings.Count -gt 0) {
        $globalStatus = "WARN"
    }

    $reportedLifecycle = $changeLifecycle
    if ($changeLifecycle -eq "archived" -and $archiveRemoteState -and (-not $archiveRemoteState.archived -or $archiveRemoteState.active)) {
        $reportedLifecycle = "archive_local_only"
    }
    $result = [pscustomobject]@{
        issueKey = $issueKey
        changeName = $changeName
        lifecycle = $reportedLifecycle
        archivePath = [string]$changeLocation.archivePath
        status = $globalStatus
        nextAction = $nextAction
        checks = @($checks.ToArray())
        repos = @($repos.ToArray())
        validationEvidence = $validationEvidenceStatus
        localDelivery = $localDeliveryStatus
        archive = if ($archiveState) { $archiveState.archive } else { $null }
        flowMetrics = if ($flowMetrics) { $flowMetrics.data } else { $null }
        jira = $jiraStatus
    }

    if ($Output -eq "json") {
        $result | ConvertTo-Json -Depth 8
        return
    }

    Write-Output ("OPSXJ Orchestrated Status: {0}" -f $issueKey)
    Write-Output ("Change: {0}" -f $changeName)
    Write-Output ("Lifecycle: {0}" -f $reportedLifecycle)
    if ($changeLifecycle -eq "archived") {
        Write-Output ("Archive path: {0}" -f [string]$changeLocation.archivePath)
        if ($flowMetrics -and $flowMetrics.data) {
            Write-Output ("Flow run: {0}" -f [string]$flowMetrics.data.flowRunId)
        }
        Write-Output ("Jira state: {0}" -f [string]$jiraStatus.status)
    }
    Write-Output ("Status: {0}" -f $globalStatus)
    Write-Output ("Next action: {0}" -f $nextAction)
    Write-Output ""
    Write-Output "Checks:"
    foreach ($check in @($checks.ToArray())) {
        Write-Output ("[{0}] {1}: {2}" -f [string]$check.status, [string]$check.id, [string]$check.message)
    }
    Write-Output ""
    Write-Output "Repos:"
    foreach ($repo in @($repos.ToArray())) {
        Write-Output ("- {0}: {1}, PR {2}" -f [string]$repo.repo, [string]$repo.impactType, [string]$repo.prState)
    }
}

function Invoke-New {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [switch]$SelectRepos,
        [switch]$Reopen,
        [switch]$DeferPublication,
        [string]$Mode = "legacy"
    )

    if ($IssueKey -notmatch "^[A-Za-z]+-\d+$") {
        throw "Issue key must match format ABC-123."
    }

    $issue = Get-JiraIssueData -IssueKey $IssueKey.ToUpperInvariant()
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_issue_loaded" -Status "ok" -Message "Jira issue loaded for new." -Data @{ skipJira = $false } -Mode $Mode

    $summarySlug = To-KebabCase $issue.summary
    if (-not $summarySlug) { $summarySlug = "change" }
    if ($summarySlug.Length -gt 40) { $summarySlug = $summarySlug.Substring(0, 40).Trim("-") }

    $changeName = ((To-KebabCase $issue.key) + "-" + $summarySlug).Trim("-")
    $changeRoot = Join-Path $RepoRoot "openspec\\changes\\$changeName"
    $archivedPath = Get-ArchivedChangeDirectory -RepoRoot $RepoRoot -ChangeName $changeName
    if ($archivedPath -and -not $Reopen) {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "new_skipped_archived" -Status "skipped" -Message "Change already archived. Use -Reopen to regenerate artifacts." -Data @{ change = $changeName; archivePath = $archivedPath } -Mode $Mode
        Write-Output "Change '$changeName' is already archived at '$archivedPath'. Use -Reopen to recreate artifacts."
        return
    }
    if ($archivedPath -and $Reopen) {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "new_reopen_archived" -Status "ok" -Message "Reopen requested for archived change." -Data @{ change = $changeName; archivePath = $archivedPath } -Mode $Mode
        Write-Output "Reopen flag detected. Regenerating archived change '$changeName'."
    }

    $selectedRepos = Resolve-ImpactReposForIssue -Issue $issue -RepoCatalog (Get-ImpactRepoCatalog) -SelectRepos:$SelectRepos
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "repo_detection" -Status "ok" -Message "Impacted repositories resolved." -Data @{ repos = @($selectedRepos) } -Mode $Mode
    $configPath = Join-Path $PSScriptRoot ".jira-open.env"
    $migrationFunctionName = Try-ResolveMigrationNetFunctionName -Issue $issue
    $migrationReadOnlyRepoPaths = @()
    if (-not [string]::IsNullOrWhiteSpace($migrationFunctionName)) {
        $migrationReadOnlyRepoPaths = Resolve-MigrationReadOnlyRepoPaths -ConfigPath $configPath
        if ($migrationReadOnlyRepoPaths.Count -gt 0) {
            Write-Output ("Migration read-only repositories enabled for MIGRACION-NET {0}: {1}" -f $migrationFunctionName, ($migrationReadOnlyRepoPaths -join " ; "))
        }
    }
    else {
        Write-Output "Migration read-only repositories disabled (ticket does not include pattern: MIGRACION-NET <NombreFuncion>)."
    }
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "migration_read_only_repos" -Status "ok" -Message "Migration read-only repositories resolved." -Data @{ function = $migrationFunctionName; paths = @($migrationReadOnlyRepoPaths) } -Mode $Mode

    if (-not (Test-Path $changeRoot)) {
        New-Item -ItemType Directory -Path $changeRoot -Force | Out-Null
        $metaPath = Join-Path $changeRoot ".openspec.yaml"
        if (-not (Test-Path $metaPath)) {
            $meta = @(
                "schema: spec-driven",
                "created: $(Get-Date -Format 'yyyy-MM-dd')"
            ) -join "`n"
            $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
            [System.IO.File]::WriteAllText($metaPath, $meta, $utf8NoBom)
        }
    }

    Write-ChangeArtifacts -RepoRoot $RepoRoot -ChangeName $changeName -Issue $issue -SelectedRepos $selectedRepos -MigrationReadOnlyRepoPaths $migrationReadOnlyRepoPaths -MigrationFunctionName $migrationFunctionName
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "openspec_artifacts" -Status "ok" -Message "OpenSpec artifacts generated." -Data @{ change = $changeName } -Mode $Mode
    Invoke-OpenSpec -RepoRoot $RepoRoot -CliArgs @("validate", $changeName)
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "openspec_validate" -Status "ok" -Message "OpenSpec validation passed." -Data @{ change = $changeName } -Mode $Mode

    if ($DeferPublication) {
        return [pscustomobject]@{
            issue = $issue
            changeName = $changeName
            selectedRepos = @($selectedRepos)
        }
    }

    $currentJiraState = [string]$issue.status
    $reviewStates = @("en revision", "en revisión", "in review", "review", "code review", "revision", "revisión")
    $doneStates = @("done", "terminado", "terminada", "hecho", "closed", "cerrado", "cerrada", "resolved", "resuelto", "completado", "completada", "finalizado", "finalizada")

    if (-not (Test-JiraStateMatch -State $currentJiraState -Candidates ($reviewStates + $doneStates))) {
        try {
            $inProgressState = Set-JiraIssueToInProgress -IssueKey $issue.key
            $currentJiraState = $inProgressState
            Write-Output "Jira issue transitioned: $($issue.key) -> $inProgressState"
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_transition_in_progress" -Status "ok" -Message "Jira issue transitioned to in progress after OpenSpec validation." -Data @{ state = $inProgressState; change = $changeName } -Mode $Mode
        }
        catch {
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_transition_in_progress" -Status "error" -Message "Jira in-progress transition failed after OpenSpec validation." -Data @{ error = $_.Exception.Message; change = $changeName } -Mode $Mode
            throw "OpenSpec artifacts were created and validated, but Jira status update to in progress failed for '$($issue.key)'. $($_.Exception.Message)"
        }
    }
    else {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_transition_in_progress" -Status "skipped" -Message "Jira in-progress transition skipped because issue is already in review or done." -Data @{ state = $currentJiraState; change = $changeName } -Mode $Mode
    }

    try {
        $pr = Ensure-GitHubPullRequest -RepoRoot $RepoRoot -ChangeName $changeName -Issue $issue -Mode $Mode
    }
    catch {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "pr_create" -Status "error" -Message "GitHub PR creation failed." -Data @{ error = $_.Exception.Message; change = $changeName } -Mode $Mode
        throw "OpenSpec artifacts were created, but GitHub PR creation failed. $($_.Exception.Message)"
    }
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "pr_create" -Status "ok" -Message "PR ensured for change." -Data @{ url = $pr.url; branch = $pr.branch; created = [bool]$pr.created } -Mode $Mode

    if (-not (Test-JiraStateMatch -State $currentJiraState -Candidates ($reviewStates + $doneStates))) {
        try {
            $reviewState = Set-JiraIssueToReview -IssueKey $issue.key
            $currentJiraState = $reviewState
            Write-Output "Jira issue transitioned: $($issue.key) -> $reviewState"
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_transition_review" -Status "ok" -Message "Jira issue transitioned to review after PR availability." -Data @{ state = $reviewState; url = $pr.url; created = [bool]$pr.created } -Mode $Mode
        }
        catch {
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_transition_review" -Status "error" -Message "Jira review transition failed after PR availability." -Data @{ error = $_.Exception.Message; url = $pr.url; created = [bool]$pr.created } -Mode $Mode
            throw "Pull request is available, but Jira status update to review failed for '$($issue.key)'. $($_.Exception.Message)"
        }
    }
    else {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_transition_review" -Status "skipped" -Message "Jira review transition skipped because issue is already in review or done." -Data @{ state = $currentJiraState; url = $pr.url; created = [bool]$pr.created } -Mode $Mode
    }

    if ($pr.created) {
        $commentText = @(
            "PR creado: $($pr.url)",
            "Merge requerido: manual.",
            "El ticket no debe archivarse ni cerrarse hasta que todos los PR asociados esten en estado MERGED."
        ) -join " "

        try {
            Add-JiraIssueComment -IssueKey $issue.key -CommentText $commentText
            Write-Output "Jira comment added: $($issue.key)"
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_comment_pr" -Status "ok" -Message "Jira comment added after PR creation." -Data @{ url = $pr.url } -Mode $Mode
        }
        catch {
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issue.key -Step "jira_comment_pr" -Status "error" -Message "Jira comment failed after PR creation." -Data @{ error = $_.Exception.Message; url = $pr.url } -Mode $Mode
            throw "Pull request was created, but Jira comment update failed for '$($issue.key)'. $($_.Exception.Message)"
        }
    }

    Write-Output "Created/updated OpenSpec change: $changeName"
    Write-Output "Path: openspec/changes/$changeName"
    Write-Output "Branch: $($pr.branch)"
    if ($pr.created) {
        Write-Output "Pull request created: $($pr.url)"
    }
    else {
        Write-Output "Pull request already exists: $($pr.url)"
    }
}

function Invoke-Archive {
    param(
        [string]$RepoRoot,
        [string]$IssueOrChange,
        [switch]$Yes,
        [switch]$SkipSpecs,
        [switch]$NoValidate,
        [switch]$SkipJira,
        [switch]$ForceIncompleteTasks,
        [string]$Mode = "legacy"
    )

    $issueKey = if ($IssueOrChange -match "^[A-Za-z]+-\d+$") { $IssueOrChange.ToUpperInvariant() } else { $null }
    $changeName = $IssueOrChange
    if ($IssueOrChange -match "^[A-Za-z]+-\d+$") {
        $changeName = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $IssueOrChange.ToUpperInvariant()
    }
    if (-not $issueKey) {
        $issueKey = Get-IssueKeyFromChangeName -ChangeName $changeName
    }
    $orchestratedStatePath = Get-OrchestrationStatePath -RepoRoot $RepoRoot -ChangeName $changeName
    $priorArchive = Get-ArchivedChangeDirectory -RepoRoot $RepoRoot -ChangeName $changeName
    $archivedOrchestration = -not [string]::IsNullOrWhiteSpace($priorArchive) -and (Test-Path -LiteralPath (Join-Path $priorArchive 'orchestration-state.json'))
    if ((Test-Path -LiteralPath $orchestratedStatePath) -or $archivedOrchestration) {
        throw "OPSXJ_ORCHESTRATED_ARCHIVE_REQUIRED: use orchestrate:archive so local delivery and final Jira closure are verified."
    }
    Ensure-ArchiveWorkingBranch -RepoRoot $RepoRoot -ChangeName $changeName
    Assert-TasksCompletedForFlow -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issueKey -Mode $Mode -FlowName "opsxj:archive" -ForceIncompleteTasks:$ForceIncompleteTasks
    Assert-OpenSpecReviewGate -RepoRoot $RepoRoot -ChangeName $changeName -IssueKey $issueKey -Mode $Mode -FlowName "opsxj:archive" -ForceIncompleteTasks:$ForceIncompleteTasks
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "archive_start" -Status "ok" -Message "Archive flow started." -Data @{ change = $changeName; noValidate = [bool]$NoValidate; skipJira = [bool]$SkipJira } -Mode $Mode

    if ($NoValidate) {
        throw "Policy enforced: -NoValidate is not allowed in opsxj:archive."
    }

    if ($SkipJira) {
        throw "Policy enforced: -SkipJira is not allowed in opsxj:archive."
    }

    $baseBranch = Assert-ChangeMergedInGit -RepoRoot $RepoRoot -ChangeName $changeName
    Write-Output "Git merge validation passed: '$changeName' merged into '$baseBranch'."
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "git_merge_validation" -Status "ok" -Message "Local git merge validation passed." -Data @{ change = $changeName; baseBranch = $baseBranch } -Mode $Mode

    try {
        $impactEntries = Assert-AllImpactedPullRequestsMerged -RepoRoot $RepoRoot -ChangeName $changeName
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "pr_merge_validation" -Status "ok" -Message "Impacted PRs merged validation passed." -Data @{ change = $changeName; entries = @($impactEntries) } -Mode $Mode
    }
    catch {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "pr_merge_validation" -Status "error" -Message "Impacted PR merge validation failed." -Data @{ change = $changeName; error = $_.Exception.Message } -Mode $Mode
        throw
    }

    if (-not $issueKey) {
        throw "Cannot archive: Jira issue key could not be resolved from '$IssueOrChange'."
    }

    $issue = Get-JiraIssueData -IssueKey $issueKey
    Assert-IssueHasText -Issue $issue
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "jira_text_validation" -Status "ok" -Message "Jira ticket text validation passed." -Data @{} -Mode $Mode

    try {
        $doneState = Set-JiraIssueToDone -IssueKey $issueKey
    }
    catch {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "jira_transition" -Status "error" -Message "Jira transition failed." -Data @{ error = $_.Exception.Message } -Mode $Mode
        throw "Archive completed but Jira status update failed for '$issueKey'. $($_.Exception.Message)"
    }

    Write-Output "Jira issue transitioned: $issueKey -> $doneState"
    Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "jira_transition" -Status "ok" -Message "Jira issue transitioned." -Data @{ state = $doneState } -Mode $Mode

    # Always run archive in non-interactive mode to prevent CI/terminal prompt blocks.
    $args = @("archive", $changeName, "-y")
    if ($SkipSpecs) { $args += "--skip-specs" }

    $archiveAlreadyExisted = $false
    try {
        Invoke-OpenSpec -RepoRoot $RepoRoot -CliArgs $args
        Write-Output "Archived change: $changeName"
        $changePath = Join-Path $RepoRoot "openspec\\changes\\$changeName"
        if (Test-Path -LiteralPath $changePath) {
            Remove-Item -LiteralPath $changePath -Recurse -Force
            Write-Output "Active change directory removed after archive: openspec/changes/$changeName"
        }
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "archive_local" -Status "ok" -Message "OpenSpec archive completed." -Data @{ change = $changeName } -Mode $Mode
    }
    catch {
        $archiveError = $_.Exception.Message
        $existingArchivePath = Get-ArchivedChangeDirectory -RepoRoot $RepoRoot -ChangeName $changeName
        if ($archiveError -match "already exists" -or (($archiveError -match "not found") -and $existingArchivePath)) {
            $archiveAlreadyExisted = $true
            Write-Output "Archive already exists for '$changeName'. Applying idempotent cleanup."
            $changePath = Join-Path $RepoRoot "openspec\\changes\\$changeName"
            if (Test-Path $changePath) {
                Remove-Item -Path $changePath -Recurse -Force
            }
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "archive_local" -Status "ok" -Message "Archive already existed; active change directory cleaned." -Data @{ change = $changeName } -Mode $Mode
        }
        else {
            throw
        }
    }

    $pushResult = Push-OrchestratorArchive -RepoRoot $RepoRoot -ChangeName $changeName
    if ($pushResult.pushed) {
        Write-Output "Orchestrator push completed: $($pushResult.remote)/$($pushResult.branch)"
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "orchestrator_push" -Status "ok" -Message "Orchestrator archive push completed." -Data $pushResult -Mode $Mode
    }
    else {
        $skipMessage = if ($archiveAlreadyExisted) { "Orchestrator push skipped after idempotent archive handling." } else { "Orchestrator push skipped." }
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $issueKey -Step "orchestrator_push" -Status "skipped" -Message $skipMessage -Data $pushResult -Mode $Mode
    }
}

function Get-ArchiveCheckoutSnapshot {
    param([string]$RepoRoot)

    $rawStatus = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("status", "--porcelain=v1") -IgnoreExitCode
    $statusLines = @()
    if (-not [string]::IsNullOrWhiteSpace($rawStatus)) {
        $statusLines = @($rawStatus -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    }
    return [pscustomobject]@{
        branch = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "--abbrev-ref", "HEAD")
        head = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "HEAD")
        status = (@(Get-EffectiveDirtyLines -DirtyLines $statusLines) -join "`n")
    }
}

function Get-RepositoryVisibilitySnapshot {
    param([string[]]$Repos)

    $snapshot = @{}
    foreach ($repo in @($Repos)) {
        $json = Invoke-Gh -CliArgs @("repo", "view", $repo, "--json", "nameWithOwner,visibility")
        $view = $json | ConvertFrom-Json
        $snapshot[[string]$repo] = [string]$view.visibility
    }
    return $snapshot
}

function Set-RepositoryVisibilityExact {
    param([hashtable]$Snapshot)

    foreach ($repo in $Snapshot.Keys) {
        $visibility = ([string]$Snapshot[$repo]).ToLowerInvariant()
        if ($visibility -notin @("public", "private", "internal")) { throw "Unsupported repository visibility '$visibility' for '$repo'." }
        Invoke-Gh -CliArgs @("repo", "edit", $repo, "--visibility", $visibility, "--accept-visibility-change-consequences") | Out-Null
    }
}

function Assert-ArchiveCheckoutSnapshot {
    param(
        [string]$RepoRoot,
        [pscustomobject]$Snapshot
    )

    $current = Get-ArchiveCheckoutSnapshot -RepoRoot $RepoRoot
    $same = ([string]$current.branch -eq [string]$Snapshot.branch) -and
        ([string]$current.head -eq [string]$Snapshot.head) -and
        ([string]$current.status -eq [string]$Snapshot.status)
    if (-not $same) {
        throw "Archive altered the original checkout. Expected branch '$($Snapshot.branch)' at '$($Snapshot.head)' with status '$($Snapshot.status)'; found '$($current.branch)' at '$($current.head)' with status '$($current.status)'."
    }
    return $true
}

function New-OrchestratedArchiveWorktree {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeName
    )

    $snapshot = Get-ArchiveCheckoutSnapshot -RepoRoot $RepoRoot
    $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
    $remoteName = [string]$repoContext.remoteName
    if ([string]::IsNullOrWhiteSpace($remoteName)) { $remoteName = "origin" }
    $baseBranch = [string]$repoContext.baseBranch
    if ([string]::IsNullOrWhiteSpace($baseBranch)) { $baseBranch = "main" }

    Push-Location $RepoRoot
    try {
        if ($env:OPSXJ_TEST_SKIP_REMOTE_FETCH -ne "1") {
            Invoke-Git -CliArgs @("fetch", $remoteName, $baseBranch) | Out-Null
        }
        $baseRef = "$remoteName/$baseBranch"
        $baseSha = Invoke-Git -CliArgs @("rev-parse", $baseRef) -IgnoreExitCode
        if ([string]::IsNullOrWhiteSpace($baseSha) -or $LASTEXITCODE -ne 0) {
            if ($env:OPSXJ_TEST_SKIP_REMOTE_FETCH -eq "1") {
                $baseSha = Invoke-Git -CliArgs @("rev-parse", $baseBranch)
            }
            else {
                throw "Remote base '$baseRef' is unavailable; archive requires origin/main as source of truth."
            }
        }
        $branch = "archive/$ChangeName"
        $workspaceRoot = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
        $archiveRoot = Join-Path $workspaceRoot ".tmp\opsxj-archive"
        # Keep the managed path short because OpenSpec fixtures and Windows xcopy can hit MAX_PATH.
        $worktreePath = Join-Path $archiveRoot (To-KebabCase $IssueKey)
        $metadataPath = Join-Path $archiveRoot ("metadata\{0}.json" -f $IssueKey.ToLowerInvariant())
        $existing = Read-OrchestratedWorktreeMetadata -MetadataPath $metadataPath
        if ($existing -and (Test-Path -LiteralPath ([string]$existing.worktreePath))) {
            if ([string]$existing.baseSha -ne $baseSha -or [string]$existing.branch -ne $branch) {
                throw "An archive worktree already exists with a different origin/main base. Resolve it before retrying."
            }
            return [pscustomobject]@{ worktreePath = [string]$existing.worktreePath; branch = $branch; baseSha = $baseSha; baseBranch = $baseBranch; remoteName = $remoteName; metadataPath = $metadataPath; snapshot = $snapshot; reused = $true }
        }

        New-Item -ItemType Directory -Path $archiveRoot -Force | Out-Null
        if (Test-Path -LiteralPath $worktreePath) {
            throw "Archive worktree path already exists: $worktreePath"
        }
        Invoke-Git -CliArgs @("show-ref", "--verify", "--quiet", "refs/heads/$branch") -IgnoreExitCode | Out-Null
        $branchExists = $LASTEXITCODE -eq 0
        if ($branchExists) {
            $existingSha = Invoke-Git -CliArgs @("rev-parse", "refs/heads/$branch")
            if ($existingSha -ne $baseSha) {
                if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -eq "1") {
                    Invoke-Git -CliArgs @("branch", "-D", $branch) | Out-Null
                    $branchExists = $false
                }
                else {
                throw "Archive branch '$branch' exists but is not based exactly on $baseRef ($baseSha)."
                }
            }
            if ($branchExists) {
                if (Test-Path -LiteralPath $worktreePath) { throw "Archive worktree path already exists: $worktreePath" }
                Invoke-Git -CliArgs @("worktree", "add", $worktreePath, $branch) | Out-Null
            }
            else {
                Invoke-Git -CliArgs @("worktree", "add", "-b", $branch, $worktreePath, $baseSha) | Out-Null
            }
        }
        else {
            Invoke-Git -CliArgs @("worktree", "add", "-b", $branch, $worktreePath, $baseSha) | Out-Null
        }
        Write-OrchestratedWorktreeMetadata -MetadataPath $metadataPath -Metadata @{
            issueKey = $IssueKey
            changeName = $ChangeName
            repoRoot = $RepoRoot
            worktreePath = $worktreePath
            branch = $branch
            baseBranch = $baseBranch
            baseSha = $baseSha
            remoteName = $remoteName
            createdUtc = [DateTime]::UtcNow.ToString("o")
        }
        return [pscustomobject]@{ worktreePath = $worktreePath; branch = $branch; baseSha = $baseSha; baseBranch = $baseBranch; remoteName = $remoteName; metadataPath = $metadataPath; snapshot = $snapshot; reused = $false }
    }
    finally {
        Pop-Location
    }
}

function Ensure-ArchivePullRequest {
    param(
        [string]$WorktreePath,
        [string]$Branch,
        [string]$BaseBranch,
        [string]$IssueKey,
        [string]$ChangeName,
        [string]$Mode = "legacy"
    )

    $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $WorktreePath
    $githubRepo = [string]$repoContext.githubRepo
    $token = [string](Get-ToolConfig).githubToken
    $fakePrUrl = [string]$env:OPSXJ_TEST_FAKE_ARCHIVE_PR_URL
    if ([string]::IsNullOrWhiteSpace($fakePrUrl) -and $env:OPSXJ_TEST_SKIP_GIT_PUSH -eq "1") {
        $fakePrUrl = "https://github.com/example/DocuArchiCore/pull/999"
    }
    if ($fakePrUrl) { return [pscustomobject]@{ created = $false; url = $fakePrUrl; number = ""; branch = $Branch } }
    $existing = Get-ExistingPullRequest -BranchName $Branch -Repo $githubRepo
    if ($existing) { return [pscustomobject]@{ created = $false; url = [string]$existing.url; number = [string]$existing.number; branch = $Branch } }

    $title = "$IssueKey archive $ChangeName"
    $body = "Generated by opsxj:orchestrate:archive.`n`nOpenSpec change: openspec/changes/$ChangeName/`nSource: $Branch (based on $BaseBranch)."
    Push-Location $WorktreePath
    try {
        if (-not [string]::IsNullOrWhiteSpace($token)) {
            $payload = @{ title = $title; head = $Branch; base = $BaseBranch; body = $body }
            $created = Invoke-GitHubApi -Method "Post" -Uri "https://api.github.com/repos/$githubRepo/pulls" -Token $token -Body $payload
            return [pscustomobject]@{ created = $true; url = [string]$created.html_url; number = [string]$created.number; branch = $Branch }
        }
        $args = @("pr", "create", "--base", $BaseBranch, "--head", $Branch, "--title", $title, "--body", $body)
        if ($githubRepo) { $args += @("--repo", $githubRepo) }
        $url = Invoke-Gh -CliArgs $args
        return [pscustomobject]@{ created = $true; url = $url; number = ""; branch = $Branch }
    }
    finally { Pop-Location }
}

function Invoke-ArchivePullRequestMerge {
    param(
        [string]$PrUrl,
        [string]$Repo,
        [array]$Checks,
        [string]$ValidationMode = "docs_only",
        [string[]]$RequiredCheckNames = @(),
        [string]$Mode = "legacy"
    )

    $checkSummary = Get-OrchestrationCheckSummary -Checks @($Checks) -ValidationMode $ValidationMode -RequiredCheckNames $RequiredCheckNames
    if ($checkSummary.outcome -ne "passed") {
        throw "OPSXJ_ARCHIVE_CHECKS_NOT_PASSED: archive PR checks are '$($checkSummary.outcome)'. Next action: $($checkSummary.nextAction)"
    }

    $token = [string](Get-ToolConfig).githubToken
    $reference = Parse-GitHubPullRequestReference -PrReference $PrUrl
    if (-not $reference) { throw "Cannot resolve archive PR reference '$PrUrl'." }
    if (-not [string]::IsNullOrWhiteSpace($token)) {
        try {
            $uri = "https://api.github.com/repos/$($reference.repo)/pulls/$($reference.number)/merge"
            $payload = @{ merge_method = "squash"; commit_title = "opsxj: archive" }
            $result = Invoke-GitHubApi -Method "Put" -Uri $uri -Token $token -Body $payload
            if (-not [bool]$result.merged) { throw "GitHub did not merge archive PR '$PrUrl'." }
            return $true
        }
        catch {
            # Keep archive finalization available when the file token is stale
            # but the authenticated GitHub CLI session has merge permission.
        }
    }
    Invoke-Gh -CliArgs @("pr", "merge", $PrUrl, "--squash", "--delete-branch") -UseStoredCredentials | Out-Null
    return $true
}

function Complete-JiraIssueAfterArchiveVerification {
    param([string]$IssueKey)

    $issue = Get-JiraIssueData -IssueKey $IssueKey
    Assert-IssueHasText -Issue $issue
    $doneStates = @("done", "terminado", "terminada", "hecho", "closed", "cerrado", "cerrada", "resolved", "resuelto", "completado", "completada", "finalizado", "finalizada")
    if (Test-JiraStateMatch -State ([string]$issue.status) -Candidates $doneStates) {
        return [string]$issue.status
    }
    return (Set-JiraIssueToDone -IssueKey $IssueKey)
}

function Test-ArchivePresentOnRemoteMain {
    param([string]$RepoRoot, [string]$RemoteName, [string]$BaseBranch, [string]$ChangeName)

    if ($env:OPSXJ_TEST_SKIP_REMOTE_FETCH -ne "1") {
        Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("fetch", $RemoteName, $BaseBranch) | Out-Null
    }
    $treeRef = "$RemoteName/$BaseBranch"
    $refExists = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "--verify", $treeRef) -IgnoreExitCode
    if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace([string]$refExists)) {
        if ($env:OPSXJ_TEST_SKIP_REMOTE_FETCH -eq "1") {
            $treeRef = $BaseBranch
        }
        else {
            throw "Remote archive verification requires '$RemoteName/$BaseBranch'."
        }
    }
    $tree = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("ls-tree", "-r", "--name-only", $treeRef)
    $archiveMatch = $tree -split "`r?`n" | Where-Object { $_ -match "^openspec/(changes/archive|archive)/.*$([regex]::Escape($ChangeName))" } | Select-Object -First 1
    $active = $tree -split "`r?`n" | Where-Object { $_ -match "^openspec/changes/$([regex]::Escape($ChangeName))(/|$)" } | Select-Object -First 1
    return [pscustomobject]@{ archived = -not [string]::IsNullOrWhiteSpace($archiveMatch); active = -not [string]::IsNullOrWhiteSpace($active); path = [string]$archiveMatch }
}

function Get-OrchestratedArchiveState {
    param([string]$ArchivePath)

    $statePath = Join-Path $ArchivePath "orchestration-state.json"
    if (-not (Test-Path -LiteralPath $statePath)) { return $null }
    try { return (Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json) }
    catch { throw "OPSXJ_ARCHIVE_STATE_INVALID: archived orchestration-state.json is invalid." }
}

function Test-OrchestratedArchiveMetadataIdentity {
    param(
        [object]$Metadata,
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeName
    )

    if ($null -eq $Metadata) { return $false }
    if (-not ([string]$Metadata.issueKey).Equals($IssueKey, [System.StringComparison]::OrdinalIgnoreCase)) { return $false }
    if (-not ([string]$Metadata.changeName).Equals($ChangeName, [System.StringComparison]::OrdinalIgnoreCase)) { return $false }
    if ([string]::IsNullOrWhiteSpace([string]$Metadata.repoRoot)) { return $false }
    try {
        $metadataRepoRoot = [System.IO.Path]::GetFullPath([string]$Metadata.repoRoot).TrimEnd('\', '/')
        $normalizedRepoRoot = [System.IO.Path]::GetFullPath($RepoRoot).TrimEnd('\', '/')
        return $metadataRepoRoot.Equals($normalizedRepoRoot, [System.StringComparison]::OrdinalIgnoreCase)
    }
    catch {
        return $false
    }
}

function Remove-OrchestratedArchiveTransientWorktreeArtifacts {
    param([string]$WorktreePath)

    $rawStatus = Invoke-GitAtRepoRoot -RepoRoot $WorktreePath -CliArgs @("status", "--porcelain=v1") -IgnoreExitCode
    if ([string]::IsNullOrWhiteSpace($rawStatus)) { return 0 }

    $normalizedWorktree = [System.IO.Path]::GetFullPath($WorktreePath).TrimEnd('\', '/')
    $removed = 0
    foreach ($line in @($rawStatus -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })) {
        if ($line -notmatch '^(?<status>.{2})\s+(?<path>.+)$') { continue }
        $status = [string]$Matches["status"]
        $relativePath = ([string]$Matches["path"]).Trim().Trim('"').Replace('/', '\')
        $isTransient = (
            $relativePath -match '^openspec\\logs(\\|$)' -or
            $relativePath -match '^\.opsxj(\\|$)' -or
            $relativePath -match '^openspec\\changes\\.+\\.opsxj-pr-url\.txt$'
        )
        if (-not $isTransient) { continue }
        try {
            $candidate = [System.IO.Path]::GetFullPath((Join-Path $WorktreePath $relativePath)).TrimEnd('\', '/')
            if (-not $candidate.StartsWith(($normalizedWorktree + [System.IO.Path]::DirectorySeparatorChar), [System.StringComparison]::OrdinalIgnoreCase)) { continue }
            if ($status -eq "??") {
                if (Remove-ItemIfExists -Path $candidate) { $removed++ }
            }
            else {
                Invoke-GitAtRepoRoot -RepoRoot $WorktreePath -CliArgs @("restore", "--source=HEAD", "--staged", "--worktree", "--", $relativePath) | Out-Null
                $removed++
            }
        }
        catch {
            continue
        }
    }

    return $removed
}

function Invoke-OrchestratedArchiveLocalReconciliation {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeName,
        [object]$ArchiveState,
        [string]$RemoteName,
        [string]$BaseBranch,
        [switch]$PrimaryDeliveryVerified
    )

    $actions = New-Object System.Collections.Generic.List[string]
    $pending = New-Object System.Collections.Generic.List[string]
    $workspaceRoot = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
    $archiveRoot = Join-Path $workspaceRoot ".tmp\opsxj-archive"
    $metadataPath = Join-Path $archiveRoot ("metadata\{0}.json" -f $IssueKey.ToLowerInvariant())
    $metadata = Read-OrchestratedWorktreeMetadata -MetadataPath $metadataPath
    $metadataMatches = Test-OrchestratedArchiveMetadataIdentity -Metadata $metadata -RepoRoot $RepoRoot -IssueKey $IssueKey -ChangeName $ChangeName
    $stateWorktreePath = ""
    $expectedBranch = ""
    if ($null -ne $ArchiveState -and $null -ne $ArchiveState.archive) {
        $stateWorktreePath = [string]$ArchiveState.archive.worktreePath
        $expectedBranch = [string]$ArchiveState.archive.branch
    }
    if ([string]::IsNullOrWhiteSpace($expectedBranch) -and $metadataMatches) {
        $expectedBranch = [string]$metadata.branch
    }

    $worktreePath = ""
    $archiveResourceTrustworthy = $true
    if (-not [string]::IsNullOrWhiteSpace($stateWorktreePath)) {
        $worktreePath = Get-SafeArchiveWorktreePath -RepoRoot $RepoRoot -WorktreePath $stateWorktreePath
        if ([string]::IsNullOrWhiteSpace($worktreePath)) {
            $pending.Add("archive_worktree_path_unsafe") | Out-Null
            $archiveResourceTrustworthy = $false
        }
    }
    if ($null -ne $metadata) {
        if (-not $metadataMatches) {
            $pending.Add("archive_metadata_identity_mismatch") | Out-Null
            $archiveResourceTrustworthy = $false
        }
        else {
            $metadataWorktreePath = Get-SafeArchiveWorktreePath -RepoRoot $RepoRoot -WorktreePath ([string]$metadata.worktreePath)
            if ([string]::IsNullOrWhiteSpace($metadataWorktreePath)) {
                $pending.Add("archive_metadata_worktree_path_unsafe") | Out-Null
                $archiveResourceTrustworthy = $false
            }
            elseif ([string]::IsNullOrWhiteSpace($worktreePath)) {
                $worktreePath = $metadataWorktreePath
            }
            elseif (-not $metadataWorktreePath.Equals($worktreePath, [System.StringComparison]::OrdinalIgnoreCase)) {
                $pending.Add("archive_worktree_metadata_mismatch") | Out-Null
                $archiveResourceTrustworthy = $false
            }
        }
    }

    if (-not $archiveResourceTrustworthy) {
        # A stale or malformed state record must never authorize deletion.
        $worktreePath = ""
    }

    $canRemoveMetadata = $metadataMatches
    $worktreeRemovedOrAbsent = $false
    if ([string]::IsNullOrWhiteSpace($worktreePath)) {
        if ($null -eq $metadata) {
            $actions.Add("archive_worktree_not_recorded") | Out-Null
        }
    }
    elseif (-not (Test-Path -LiteralPath $worktreePath)) {
        if (Test-OrchestratedGitWorktreeRegistered -RepoRoot $RepoRoot -WorktreePath $worktreePath) {
            $pending.Add("archive_worktree_missing_on_disk") | Out-Null
        }
        else {
            $worktreeRemovedOrAbsent = $true
            $actions.Add("archive_worktree_already_absent") | Out-Null
        }
    }
    elseif (-not (Test-OrchestratedGitWorktreeRegistered -RepoRoot $RepoRoot -WorktreePath $worktreePath)) {
        $pending.Add("archive_worktree_not_registered") | Out-Null
    }
    else {
        $worktreeSnapshot = Get-ArchiveCheckoutSnapshot -RepoRoot $worktreePath
        $actualBranch = [string]$worktreeSnapshot.branch
        if (-not [string]::IsNullOrWhiteSpace($expectedBranch) -and $actualBranch -ne $expectedBranch) {
            $pending.Add("archive_worktree_branch_mismatch") | Out-Null
        }
        elseif (-not [string]::IsNullOrWhiteSpace([string]$worktreeSnapshot.status)) {
            $pending.Add("archive_worktree_dirty") | Out-Null
        }
        else {
            $transientRemoved = Remove-OrchestratedArchiveTransientWorktreeArtifacts -WorktreePath $worktreePath
            if ($transientRemoved -gt 0) {
                $actions.Add("archive_worktree_transient_artifacts_removed") | Out-Null
            }
            $remainingStatus = Invoke-GitAtRepoRoot -RepoRoot $worktreePath -CliArgs @("status", "--porcelain=v1") -IgnoreExitCode
            $remainingLines = if ([string]::IsNullOrWhiteSpace($remainingStatus)) { @() } else { @($remainingStatus -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }) }
            $remainingEffectiveDirty = @(Get-EffectiveDirtyLines -DirtyLines $remainingLines)
            if ($remainingEffectiveDirty.Count -gt 0) {
                $statusPreview = (($remainingStatus -split "`r?`n" | Select-Object -First 3) -join "; ")
                $pending.Add("archive_worktree_dirty: $statusPreview") | Out-Null
            }
            else {
                try {
                    # A force removal is allowed only after effective user changes
                    # are absent; residual entries are OPSXJ/OpenSpec logs ignored by policy.
                    Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("worktree", "remove", "--force", $worktreePath) | Out-Null
                    if (Test-Path -LiteralPath $worktreePath) {
                        $pending.Add("archive_worktree_remove_incomplete") | Out-Null
                    }
                    else {
                        $worktreeRemovedOrAbsent = $true
                        $actions.Add("archive_worktree_removed") | Out-Null
                    }
                }
                catch {
                    $pending.Add("archive_worktree_remove_failed: $($_.Exception.Message)") | Out-Null
                }
            }
        }
    }

    if ($null -ne $metadata) {
        if (-not $canRemoveMetadata) {
            # The metadata is not proven to belong to this archive, so it must be preserved.
        }
        elseif ($worktreeRemovedOrAbsent) {
            if (Remove-ItemIfExists -Path $metadataPath) {
                $actions.Add("archive_metadata_removed") | Out-Null
                Remove-DirectoryIfEmpty -Path (Split-Path -Parent $metadataPath)
            }
            else {
                $pending.Add("archive_metadata_remove_failed") | Out-Null
            }
        }
    }

    $rootSnapshot = Get-ArchiveCheckoutSnapshot -RepoRoot $RepoRoot
    if ($PrimaryDeliveryVerified) {
        $actions.Add("coordinator_delivery_verified") | Out-Null
    }
    elseif (-not [string]::IsNullOrWhiteSpace([string]$rootSnapshot.status)) {
        $pending.Add("coordinator_checkout_dirty") | Out-Null
    }
    else {
        $localBaseRef = "refs/heads/$BaseBranch"
        $localBaseSha = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "--verify", "$localBaseRef^{commit}") -IgnoreExitCode
        if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($localBaseSha)) {
            $pending.Add("coordinator_base_branch_missing") | Out-Null
        }
        else {
            $remoteBaseRef = "$RemoteName/$BaseBranch"
            $remoteBaseSha = Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("rev-parse", "--verify", "$remoteBaseRef^{commit}") -IgnoreExitCode
            if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($remoteBaseSha)) {
                if ($env:OPSXJ_TEST_SKIP_REMOTE_FETCH -eq "1") {
                    $remoteBaseRef = $BaseBranch
                    $remoteBaseSha = $localBaseSha
                }
                else {
                    $pending.Add("coordinator_remote_base_unavailable") | Out-Null
                }
            }

            if ($pending -notcontains "coordinator_remote_base_unavailable") {
                Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("merge-base", "--is-ancestor", $localBaseRef, $remoteBaseRef) -IgnoreExitCode | Out-Null
                if ($LASTEXITCODE -ne 0) {
                    $pending.Add("coordinator_base_branch_diverged") | Out-Null
                }
                else {
                    try {
                        if ([string]$rootSnapshot.branch -ne $BaseBranch) {
                            Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("switch", $BaseBranch) | Out-Null
                        }
                        if ($localBaseSha -ne $remoteBaseSha) {
                            # --ff-only updates a clean local base without a merge commit or ref overwrite.
                            Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("merge", "--ff-only", $remoteBaseRef) | Out-Null
                        }
                        $actions.Add("coordinator_checkout_on_$BaseBranch") | Out-Null
                    }
                    catch {
                        $pending.Add("coordinator_checkout_normalization_failed: $($_.Exception.Message)") | Out-Null
                    }
                }
            }
        }
    }

    return [pscustomobject]@{
        state = if ($pending.Count -eq 0) { "completed" } else { "pending" }
        actions = @($actions.ToArray())
        pending = @($pending.ToArray())
        worktreePath = $worktreePath
        metadataPath = $metadataPath
        baseBranch = $BaseBranch
    }
}

function Complete-OrchestratedArchiveAfterRemoteVerification {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeName,
        [string]$ArchivePath,
        [object]$ArchiveState,
        [string]$RemoteName,
        [string]$BaseBranch,
        [string]$PrUrl,
        [string]$CompletionMessage = ""
    )

    $localDelivery = Invoke-LocalDeliveryCheckpoint -RepoRoot $RepoRoot -IssueKey $IssueKey -ChangeRoot $ArchivePath -Stage final -Operation deliver
    $localReconciliation = Invoke-OrchestratedArchiveLocalReconciliation -RepoRoot $RepoRoot -IssueKey $IssueKey -ChangeName $ChangeName -ArchiveState $ArchiveState -RemoteName $RemoteName -BaseBranch $BaseBranch -PrimaryDeliveryVerified
    if ([string]$localReconciliation.state -ne "completed") {
        throw ("OPSXJ_LOCAL_DELIVERY_PENDING: local_delivery_pending; archive reconciliation: {0}. Retry orchestrate:archive -Resume after resolving these pending items." -f (@($localReconciliation.pending) -join ", "))
    }
    $doneState = Complete-JiraIssueAfterArchiveVerification -IssueKey $IssueKey
    if (-not [string]::IsNullOrWhiteSpace($CompletionMessage)) {
        Write-Output $CompletionMessage
    }
    Write-Output ("Archive local reconciliation: {0}" -f [string]$localReconciliation.state)
    foreach ($action in @($localReconciliation.actions)) {
        Write-Output ("Archive local reconciliation action: {0}" -f $action)
    }
    foreach ($reason in @($localReconciliation.pending)) {
        Write-Output ("Archive local reconciliation pending: {0}" -f $reason)
    }
    Write-Output ("Jira issue confirmed: {0} -> {1}" -f $IssueKey, $doneState)
    Write-Output "Archive state: completed"
    return [pscustomobject]@{
        state = "completed"
        archivePath = $ArchivePath
        remoteVerified = $true
        prUrl = $PrUrl
        jiraState = $doneState
        localReconciliation = $localReconciliation
        localDelivery = $localDelivery
    }
}

function Invoke-PreparedArchiveResume {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$ChangeName,
        [string]$ArchivePath,
        [switch]$AutoMerge,
        [switch]$Finalize,
        [string]$Mode = "legacy"
    )

    $state = Get-OrchestratedArchiveState -ArchivePath $ArchivePath
    $repoContext = Resolve-GitHubRepoForRepoRoot -RepoRoot $RepoRoot
    $remoteName = if ([string]::IsNullOrWhiteSpace([string]$repoContext.remoteName)) { "origin" } else { [string]$repoContext.remoteName }
    $baseBranch = if ([string]::IsNullOrWhiteSpace([string]$repoContext.baseBranch)) { "main" } else { [string]$repoContext.baseBranch }
    $remoteArchive = Test-ArchivePresentOnRemoteMain -RepoRoot $RepoRoot -RemoteName $remoteName -BaseBranch $baseBranch -ChangeName $ChangeName
    if ($remoteArchive.archived -and -not $remoteArchive.active) {
        $archivedPrUrl = if ($null -ne $state -and $null -ne $state.archive) { [string]$state.archive.prUrl } else { "" }
        return (Complete-OrchestratedArchiveAfterRemoteVerification -RepoRoot $RepoRoot -IssueKey $IssueKey -ChangeName $ChangeName -ArchivePath $ArchivePath -ArchiveState $state -RemoteName $remoteName -BaseBranch $baseBranch -PrUrl $archivedPrUrl -CompletionMessage "Archive already exists on $remoteName/$baseBranch; reconciling managed local archive state.")
    }

    $prUrl = if ($null -ne $state -and $null -ne $state.archive) { [string]$state.archive.prUrl } else { "" }
    if ([string]::IsNullOrWhiteSpace($prUrl)) {
        $archiveBranch = if ($null -ne $state -and $null -ne $state.archive) { [string]$state.archive.branch } else { "" }
        $existing = $null
        if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -eq "1") {
            $fakePrUrl = [string]$env:OPSXJ_TEST_FAKE_ARCHIVE_PR_URL
            if ([string]::IsNullOrWhiteSpace($fakePrUrl)) { $fakePrUrl = "https://github.com/example/DocuArchiCore/pull/999" }
            $existing = [pscustomobject]@{ url = $fakePrUrl; number = "" }
        }
        elseif (-not [string]::IsNullOrWhiteSpace($archiveBranch)) {
            $existing = Get-ExistingPullRequest -BranchName $archiveBranch -Repo ([string]$repoContext.githubRepo)
        }
        if ($null -eq $existing -or [string]::IsNullOrWhiteSpace([string]$existing.url)) {
            Write-Output "Archive state: archive_pr_pending"
            Write-Output "Next action: recover the existing archive PR for branch archive/$ChangeName; active change gates were intentionally not rerun."
            return [pscustomobject]@{ state = "archive_pr_pending"; archivePath = $ArchivePath; remoteVerified = $false; prUrl = "" }
        }
        $prUrl = [string]$existing.url
    }

    $prSnapshot = Get-OrchestrationPullRequestRemoteSnapshot -PrReference $prUrl -Repo ([string]$repoContext.githubRepo)
    if (-not [string]::IsNullOrWhiteSpace([string]$prSnapshot.remoteError)) {
        throw "OPSXJ_ARCHIVE_REMOTE_UNAVAILABLE: archive PR reconciliation failed. Next action: retry without recreating the archive."
    }
    if ([bool]$prSnapshot.merged) {
        $remoteArchive = Test-ArchivePresentOnRemoteMain -RepoRoot $RepoRoot -RemoteName $remoteName -BaseBranch $baseBranch -ChangeName $ChangeName
        if (-not $remoteArchive.archived -or $remoteArchive.active) {
            Write-Output "Archive state: remote_verification_pending"
            Write-Output "Next action: wait for origin/main to expose the archive, then rerun without recreating worktree or PR."
            return [pscustomobject]@{ state = "remote_verification_pending"; archivePath = $ArchivePath; remoteVerified = $false; prUrl = $prUrl }
        }
        return (Complete-OrchestratedArchiveAfterRemoteVerification -RepoRoot $RepoRoot -IssueKey $IssueKey -ChangeName $ChangeName -ArchivePath $ArchivePath -ArchiveState $state -RemoteName $remoteName -BaseBranch $baseBranch -PrUrl $prUrl -CompletionMessage "Archive PR is merged and remote archive verification passed; reconciling managed local archive state.")
    }

    $archiveRequiredChecks = @("Immutable validation gate")
    $checkSummary = Get-OrchestrationCheckSummary -Checks @($prSnapshot.checks) -ValidationMode "docs_only" -RequiredCheckNames $archiveRequiredChecks
    if ($checkSummary.outcome -ne "passed") {
        $resumeState = if ($checkSummary.outcome -eq "pending" -or $checkSummary.outcome -eq "missing") { "ci_pending" } else { "archive_pr_pending" }
        Write-Output ("Archive state: {0}" -f $resumeState)
        Write-Output ("Next action: {0}" -f [string]$checkSummary.nextAction)
        return [pscustomobject]@{ state = $resumeState; archivePath = $ArchivePath; remoteVerified = $false; prUrl = $prUrl; checks = @($prSnapshot.checks) }
    }

    if (-not $AutoMerge -and -not $Finalize) {
        Write-Output "Archive state: ready_to_merge"
        Write-Output "Next action: rerun with -AutoMerge (or -Finalize) after explicit authorization."
        return [pscustomobject]@{ state = "ready_to_merge"; archivePath = $ArchivePath; remoteVerified = $false; prUrl = $prUrl; checks = @($prSnapshot.checks) }
    }
    if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -eq "1") { throw "Cannot finalize archive while OPSXJ_TEST_SKIP_GIT_PUSH=1; remote merge verification is required." }
    Invoke-ArchivePullRequestMerge -PrUrl $prUrl -Repo ([string]$repoContext.githubRepo) -Checks @($prSnapshot.checks) -ValidationMode "docs_only" -RequiredCheckNames $archiveRequiredChecks -Mode $Mode | Out-Null
    $remoteArchive = Test-ArchivePresentOnRemoteMain -RepoRoot $RepoRoot -RemoteName $remoteName -BaseBranch $baseBranch -ChangeName $ChangeName
    if (-not $remoteArchive.archived -or $remoteArchive.active) {
        Write-Output "Archive state: remote_verification_pending"
        Write-Output "Next action: wait for origin/main verification before Jira is updated."
        return [pscustomobject]@{ state = "remote_verification_pending"; archivePath = $ArchivePath; remoteVerified = $false; prUrl = $prUrl }
    }
    return (Complete-OrchestratedArchiveAfterRemoteVerification -RepoRoot $RepoRoot -IssueKey $IssueKey -ChangeName $ChangeName -ArchivePath $ArchivePath -ArchiveState $state -RemoteName $remoteName -BaseBranch $baseBranch -PrUrl $prUrl -CompletionMessage "Archive PR merge and remote verification passed; reconciling managed local archive state.")
}

function Invoke-OrchestrateArchive {
    param(
        [string]$RepoRoot,
        [string]$IssueOrChange,
        [switch]$Yes,
        [switch]$SkipSpecs,
        [switch]$NoValidate,
        [switch]$SkipJira,
        [switch]$ForceIncompleteTasks,
        [switch]$Resume,
        [switch]$AutoMerge,
        [switch]$Finalize,
        [switch]$TemporaryPublicRepos,
        [string]$Mode = "legacy"
    )

    if ((Split-Path -Leaf $RepoRoot) -ne "DocuArchiCore") { throw "opsxj:orchestrate:archive must run from the DocuArchiCore orchestrator repository." }
    if ($NoValidate -or $SkipJira) { throw "Policy enforced: -NoValidate and -SkipJira are not allowed in opsxj:orchestrate:archive." }

    $archiveStartedUtc = [datetime]::UtcNow

    $issueKey = if ($IssueOrChange -match "^[A-Za-z]+-\d+$") { $IssueOrChange.ToUpperInvariant() } else { Get-IssueKeyFromChangeName -ChangeName $IssueOrChange }
    $changeName = if ($IssueOrChange -match "^[A-Za-z]+-\d+$") { Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $issueKey } else { $IssueOrChange }
    if ([string]::IsNullOrWhiteSpace($changeName) -and $IssueOrChange -match "^[A-Za-z]+-\d+$") {
        $changeName = Resolve-ArchivedChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $issueKey
    }
    if ([string]::IsNullOrWhiteSpace($changeName)) {
        throw "OPSXJ_ARCHIVE_CHANGE_NOT_FOUND: no active or archived change was found for '$issueKey'. Next action: run opsxj:orchestrate:new or verify the issue key."
    }
    $existingArchivePath = Get-ArchivedChangeDirectory -RepoRoot $RepoRoot -ChangeName $changeName
    if ($existingArchivePath) {
        # The archive is the source of truth after preparation. Do this before
        # active-change gates so a retry never searches for moved artifacts.
        return (Invoke-PreparedArchiveResume -RepoRoot $RepoRoot -IssueKey $issueKey -ChangeName $changeName -ArchivePath $existingArchivePath -AutoMerge:$AutoMerge -Finalize:$Finalize -Mode $Mode)
    }
    $archiveWorkspaceRoot = Join-Path (Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot) ".tmp\opsxj-archive"
    $preparedMetadataPath = Join-Path $archiveWorkspaceRoot ("metadata\{0}.json" -f $issueKey.ToLowerInvariant())
    $preparedMetadata = Read-OrchestratedWorktreeMetadata -MetadataPath $preparedMetadataPath
    if ($preparedMetadata -and (Test-Path -LiteralPath ([string]$preparedMetadata.worktreePath))) {
        $preparedArchivePath = Get-ArchivedChangeDirectory -RepoRoot ([string]$preparedMetadata.worktreePath) -ChangeName $changeName
        if ($preparedArchivePath) {
            # A prepared worktree is already an archive source of truth. Never
            # rerun active-change gates merely because the caller checkout
            # deliberately keeps the active artifacts until the PR is merged.
            return (Invoke-PreparedArchiveResume -RepoRoot $RepoRoot -IssueKey $issueKey -ChangeName $changeName -ArchivePath $preparedArchivePath -AutoMerge:$AutoMerge -Finalize:$Finalize -Mode $Mode)
        }
    }
    $snapshot = Get-ArchiveCheckoutSnapshot -RepoRoot $RepoRoot
    $archiveCompleted = $false
    $visibilitySnapshot = $null
    try {
        if ($TemporaryPublicRepos) {
            $visibilityRepos = @(Resolve-TemporaryPublicRepoNames -RepoRoot $RepoRoot -ChangeName $changeName)
            if ($visibilityRepos.Count -gt 0) {
                $visibilitySnapshot = Get-RepositoryVisibilitySnapshot -Repos $visibilityRepos
                foreach ($repo in $visibilitySnapshot.Keys) {
                    Invoke-Gh -CliArgs @("repo", "edit", $repo, "--visibility", "public", "--accept-visibility-change-consequences") | Out-Null
                }
            }
        }
        $readyRepos = @(Assert-OrchestratedReposReadyForArchive -RepoRoot $RepoRoot -ChangeName $changeName)
        $archiveWorktree = New-OrchestratedArchiveWorktree -RepoRoot $RepoRoot -IssueKey $issueKey -ChangeName $changeName
        $archivePrepared = $false
        try {
            Assert-TasksCompletedForFlow -RepoRoot $archiveWorktree.worktreePath -ChangeName $changeName -IssueKey $issueKey -Mode $Mode -FlowName "opsxj:orchestrate:archive" -ForceIncompleteTasks:$ForceIncompleteTasks
            Assert-OpenSpecReviewGate -RepoRoot $archiveWorktree.worktreePath -ChangeName $changeName -IssueKey $issueKey -Mode $Mode -FlowName "opsxj:orchestrate:archive" -ForceIncompleteTasks:$ForceIncompleteTasks
            Assert-PrCompositionStrategy -RepoRoot $archiveWorktree.worktreePath -ChangeName $changeName -IssueKey $issueKey -Mode $Mode -Stage "archive" | Out-Null
            # The guard validates the workspace catalog from the coordinator root; running it
            # against the isolated worktree would reinterpret the parent workspace and report
            # every satellite repository as missing.
            Invoke-WorkspaceGuardGate -RepoRoot $RepoRoot -IssueKey $issueKey -FlowName "opsxj:orchestrate:archive" -GuardMode "strict" -Required -Mode $Mode | Out-Null
            $repoUpdates = @{}
            foreach ($repo in $readyRepos) { $repoUpdates[[string]$repo.repo] = @{ impact = "yes"; impactType = [string]$repo.impactType; opsArchive = "done"; status = "archived" } }
            $syncPath = Get-ChangeSyncPath -RepoRoot $archiveWorktree.worktreePath -ChangeName $changeName
            Update-SyncRows -SyncPath $syncPath -RepoUpdates $repoUpdates | Out-Null
            $activeArchivePath = Join-Path $archiveWorktree.worktreePath "openspec\changes\$changeName"
            $sourceArchiveState = $null
            $sourceArchiveStatePath = Join-Path $activeArchivePath "orchestration-state.json"
            if (Test-Path -LiteralPath $sourceArchiveStatePath) {
                $sourceArchiveState = Get-Content -LiteralPath $sourceArchiveStatePath -Raw | ConvertFrom-Json
            }
            if ($null -eq $sourceArchiveState) {
                $sourceArchiveState = [pscustomobject]@{ schemaVersion = "1.1"; issueKey = $issueKey; changeName = $changeName; flowRunId = [guid]::NewGuid().ToString("N") }
            }
            if ($null -eq $sourceArchiveState.archive) {
                $sourceArchiveState | Add-Member -MemberType NoteProperty -Name archive -Value ([pscustomobject]@{}) -Force
            }
            # Persist the archive intent and evidence before moving the change so
            # they are carried by the single archive commit. PR URL and merge
            # status remain remote observations and are recovered by branch on a
            # retry; serializing them afterwards would create an avoidable commit.
            foreach ($property in @{
                    state = "prepared"; worktreePath = (Get-SafeArchiveWorktreePath -RepoRoot $RepoRoot -WorktreePath ([string]$archiveWorktree.worktreePath)); branch = [string]$archiveWorktree.branch
                    prUrl = ""; prNumber = ""; commitSha = ""; archiveCommitSha = ""
                    preparedAtUtc = [datetime]::UtcNow.ToString("o"); remoteVerifiedAtUtc = ""
                }.GetEnumerator()) {
                $sourceArchiveState.archive | Add-Member -MemberType NoteProperty -Name $property.Key -Value $property.Value -Force
            }
            $sourceArchiveState | ConvertTo-Json -Depth 16 | Set-Content -LiteralPath $sourceArchiveStatePath -Encoding UTF8
            [pscustomobject]@{
                schemaVersion = 1; issueKey = $issueKey; changeName = $changeName; capturedAtUtc = [datetime]::UtcNow.ToString("o")
                archive = [pscustomobject]@{ branch = [string]$archiveWorktree.branch; prLookupBranch = [string]$archiveWorktree.branch; baseBranch = [string]$archiveWorktree.baseBranch; prUrl = ""; prNumber = ""; commitSha = "pending_single_archive_commit" }
            } | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path $activeArchivePath "operationalSnapshot.json") -Encoding UTF8
            $flowMetrics = New-ArchiveFlowMetrics -IssueKey $issueKey -ChangeName $changeName -OrchestrationState $sourceArchiveState -ArchiveStartedUtc $archiveStartedUtc
            $flowMetrics | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath (Join-Path $activeArchivePath "flow-metrics.json") -Encoding UTF8
            $existingArchivePath = Get-ArchivedChangeDirectory -RepoRoot $archiveWorktree.worktreePath -ChangeName $changeName
            if (Test-Path -LiteralPath $activeArchivePath) {
                Invoke-OpenSpec -RepoRoot $archiveWorktree.worktreePath -CliArgs @("validate", $changeName)
                Invoke-OpenSpec -RepoRoot $archiveWorktree.worktreePath -CliArgs @("archive", $changeName, "-y")
            }
            elseif ($existingArchivePath) {
                Write-Output "Archive already prepared in the dedicated worktree; reusing it idempotently."
            }
            else {
                throw "Archive worktree does not contain the active change or a prior archive."
            }
            Push-Location $archiveWorktree.worktreePath
            try {
                $archivePaths = @("openspec/changes")
                if (Test-Path -LiteralPath "openspec/archive") { $archivePaths += "openspec/archive" }
                if (Test-Path -LiteralPath "openspec/specs") { $archivePaths += "openspec/specs" }
                $staged = Ensure-CommitForPaths -Paths $archivePaths -CommitMessage "opsxj: archive $changeName"
            }
            finally { Pop-Location }
            if (-not $staged -and -not $archiveWorktree.reused) { throw "Archive worktree produced no commit." }
            Push-Location $archiveWorktree.worktreePath
            try {
                if ($env:OPSXJ_TEST_SKIP_GIT_PUSH -ne "1") { Invoke-Git -CliArgs @("push", "--set-upstream", $archiveWorktree.remoteName, $archiveWorktree.branch) | Out-Null }
            }
            finally { Pop-Location }
            $pr = Ensure-ArchivePullRequest -WorktreePath $archiveWorktree.worktreePath -Branch $archiveWorktree.branch -BaseBranch $archiveWorktree.baseBranch -IssueKey $issueKey -ChangeName $changeName -Mode $Mode
            Write-Output ("Archive PR: {0}" -f [string]$pr.url)
            $archivedChangePath = Get-ArchivedChangeDirectory -RepoRoot $archiveWorktree.worktreePath -ChangeName $changeName
            if (-not $archivedChangePath) { throw "Archive was prepared but its archived change directory could not be resolved." }
            $archivePrepared = $true
            $shouldFinalize = [bool]$AutoMerge -or [bool]$Finalize
            if (-not $shouldFinalize) {
                Write-Output "Archive state: archive_pr_pending"
                Write-Output "Next action: rerun with -AutoMerge (or -Finalize) after required CI checks pass."
                return
            }
            $resumeResult = Invoke-PreparedArchiveResume -RepoRoot $RepoRoot -IssueKey $issueKey -ChangeName $changeName -ArchivePath $archivedChangePath -AutoMerge:$AutoMerge -Finalize:$Finalize -Mode $Mode
            $archiveCompleted = [string]$resumeResult.state -eq "completed"
            return $resumeResult
        }
        finally {
            if (-not $archivePrepared) {
                Invoke-GitAtRepoRoot -RepoRoot $RepoRoot -CliArgs @("worktree", "remove", "--force", $archiveWorktree.worktreePath) -IgnoreExitCode | Out-Null
                Remove-ItemIfExists -Path $archiveWorktree.metadataPath | Out-Null
            }
            if (-not $archiveCompleted -and -not $script:OpsxjLocalDeliveryAttempted) {
                Assert-ArchiveCheckoutSnapshot -RepoRoot $RepoRoot -Snapshot $snapshot | Out-Null
            }
        }
    }
    finally {
        if ($null -ne $visibilitySnapshot) {
            Set-RepositoryVisibilityExact -Snapshot $visibilitySnapshot
        }
        if (-not $archiveCompleted -and -not $script:OpsxjLocalDeliveryAttempted) {
            Assert-ArchiveCheckoutSnapshot -RepoRoot $RepoRoot -Snapshot $snapshot | Out-Null
        }
    }
}

function New-PromptReviewFinding {
    param(
        [ValidateSet("BLOCKER", "MAJOR", "MINOR", "INFO")]
        [string]$Severity,
        [string]$Code,
        [string]$Message,
        [string]$Expected,
        [string]$Evidence
    )

    return [pscustomobject]@{
        severity = $Severity
        code = $Code
        message = $Message
        expected = $Expected
        evidence = $Evidence
    }
}

function Test-PromptContainsAny {
    param(
        [string]$Text,
        [string[]]$Patterns
    )

    foreach ($pattern in @($Patterns)) {
        if ($Text -match $pattern) {
            return $true
        }
    }

    return $false
}

function Add-PromptReviewFinding {
    param(
        [System.Collections.Generic.List[object]]$Findings,
        [ValidateSet("BLOCKER", "MAJOR", "MINOR", "INFO")]
        [string]$Severity,
        [string]$Code,
        [string]$Message,
        [string]$Expected,
        [string]$Evidence
    )

    [void]$Findings.Add((New-PromptReviewFinding -Severity $Severity -Code $Code -Message $Message -Expected $Expected -Evidence $Evidence))
}

function Resolve-PromptReviewInput {
    param(
        [string]$RepoRoot,
        [string]$PromptInput
    )

    if ([string]::IsNullOrWhiteSpace($PromptInput)) {
        throw "Prompt path or SCRUM key is required."
    }

    $trimmed = $PromptInput.Trim()
    if ($trimmed -match "^[A-Za-z]+-\d+$") {
        $promptRoot = Join-Path $RepoRoot "Docs\Architecture\Core\Prompts"
        if (-not (Test-Path -LiteralPath $promptRoot)) {
            throw "Prompt directory not found: Docs/Architecture/Core/Prompts."
        }

        $candidates = @(Get-ChildItem -Path $promptRoot -File -Recurse -Include "*.md", "*.txt" | Where-Object {
                $_.Name -match [regex]::Escape($trimmed) -or ((Get-Content -Path $_.FullName -Raw -ErrorAction SilentlyContinue) -match [regex]::Escape($trimmed))
            })

        if ($candidates.Count -eq 0) {
            throw "No prompt found for '$trimmed'. Provide a prompt file path."
        }
        if ($candidates.Count -gt 1) {
            $paths = ($candidates | ForEach-Object { $_.FullName }) -join "; "
            throw "Multiple prompts found for '$trimmed'. Provide an explicit path. Candidates: $paths"
        }

        return $candidates[0].FullName
    }

    $candidate = if ([System.IO.Path]::IsPathRooted($trimmed)) { $trimmed } else { Join-Path $RepoRoot $trimmed }
    if (-not (Test-Path -LiteralPath $candidate)) {
        throw "Prompt file not found: $trimmed"
    }
    if ((Get-Item -LiteralPath $candidate).PSIsContainer) {
        throw "Prompt path points to a directory: $trimmed"
    }

    $extension = ([System.IO.Path]::GetExtension($candidate)).ToLowerInvariant()
    if ($extension -notin @(".md", ".txt")) {
        throw "Unsupported prompt extension '$extension'. Supported extensions: .md, .txt."
    }

    return (Resolve-Path -LiteralPath $candidate).Path
}

function Read-PromptReviewText {
    param([string]$PromptPath)

    $text = Get-Content -Path $PromptPath -Raw -Encoding UTF8
    if ([string]::IsNullOrWhiteSpace($text)) {
        throw "Prompt file is empty: $PromptPath"
    }

    return $text
}

function ConvertTo-ErrorReviewText {
    param([string]$Text)
    $builder = New-Object System.Text.StringBuilder
    foreach ($character in $Text.Normalize([Text.NormalizationForm]::FormD).ToCharArray()) {
        if ([Globalization.CharUnicodeInfo]::GetUnicodeCategory($character) -ne [Globalization.UnicodeCategory]::NonSpacingMark) {
            [void]$builder.Append($character)
        }
    }
    return (($builder.ToString().ToLowerInvariant() -replace '[`*_]', '') -replace '\r\n?', "`n")
}

function Get-ApiErrorPromptScope {
    param([string]$Text)
    $normalized = ConvertTo-ErrorReviewText $Text
    # Only scope-bearing sections decide applicability. Examples and references
    # elsewhere cannot turn a tooling/documentation request into an API change.
    $sections = [regex]::Matches($normalized, '(?ms)^\s*#{1,6}\s*(objetivo|alcance|aplicabilidad[^\n]*|contrato de errores)\s*\n(.*?)(?=^\s*#{1,6}\s|\z)')
    $scope = (@($sections | ForEach-Object { $_.Groups[2].Value }) -join "`n")
    $newApi = $scope -match '(?m)^\s*(?:[-+]\s*)?(?:tipo\s*:\s*api nueva|(?:crear|implementar|desarrollar)\s+(?:una?\s+)?(?:nuev[oa]\s+)?(?:api|endpoint|controller|controlador)\b)'
    $existing = $scope -match '(?m)^\s*(?:[-+]\s*)?(?:tipo\s*:\s*api existente|(?:modificar|actualizar|corregir|extender|mejorar)\b[^\n]{0,180}(?:manejo|contrato|respuesta|diagnostico)[^\n]{0,80}(?:errores?|fallos?)|(?:modificar|actualizar|corregir|extender)\b[^\n]{0,80}(?:errores?|fallos?)[^\n]{0,80}(?:api|endpoint|http))'
    $existing = $existing -or ($scope -match '(?m)^\s*(?:[-+]\s*)?(?:implementar|corregir|actualizar|extender)\b[^\n]{0,180}\b(?:post|put|patch|delete|get)\s+/api/[^\n]{0,180}(?:fallos?|errores?|diagnostico)')
    $excluded = $scope -match '(?m)^\s*(?:[-+]\s*)?tipo\s*:\s*(?:tooling|documentacion|frontend)\b' -or
        $scope -match '\b(?:no modificar|sin modificar|no implementar ni migrar)\b[^\n]{0,90}(?:apis?|contratos?|manejo de errores)'
    $incidental = $scope -match '(?m)^\s*(?:[-+]\s*)?(?:documentar|revisar|implementar|extender|crear|actualizar)\b[^\n]{0,100}(?:tooling|revisor|prompt-review|documentacion|frontend)'
    $ambiguous = ($excluded -and ($newApi -or $existing)) -or
        (-not ($newApi -or $existing -or $excluded -or $incidental) -and $normalized -match '\b(api|endpoint|controller|controlador)\b')
    return [pscustomobject]@{ applies = ($newApi -or $existing); existing = $existing; ambiguous = $ambiguous; evidence = $scope.Trim(); text = $normalized }
}

function Test-ApiErrorPromptRequirements {
    param([object]$Scope)
    $result = New-Object System.Collections.Generic.List[object]
    $reference = 'Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md'
    if ($Scope.ambiguous) {
        Add-PromptReviewFinding -Findings $result -Severity 'MAJOR' -Code 'API_ERROR_SCOPE_REVIEW_REQUIRED' -Message 'Alcance de errores ambiguo: requiere revision manual; no acredita conformidad semantica.' -Expected "Declarar Tipo y alcance en APLICABILIDAD / CONTRATO DE ERRORES. Ver $reference." -Evidence 'Objetivo/alcance ausente, insuficiente o contradictorio.'
    }
    if (-not $Scope.applies) { return @($result.ToArray()) }

    # Collect instructional paragraphs/bullets, not JSON samples or bare lists.
    # Requirements may be expressed across several instructions in a real prompt.
    $clauses = @([regex]::Split($Scope.text, '\n\s*\n|\n\s*[-+]\s+|\n\s*#{1,6}\s+'))
    $positive = @($clauses | Where-Object {
        $_ -match '\b(debe[n]?|exigir|conservar|preservar|publicar|incluir|registrar|correlacionar|sanitizar|filtrar|verificar|probar|ejecutar|mantener|inspeccionar|revisar|preferir|separar|prohibir|examinar)\b' -and
        $_ -notmatch '\b(?:no\s+(?:(?:se\s+)?debe[n]?\s+)?(?:exigir|verificar|probar|conservar|preservar|sanitizar)|no es necesario|no hace falta|no aplica|es opcional|opcionalmente)\b|\bopcional\s*:'
    })
    $rules = @(
        @{ id='ERR-01/ERR-02'; code='API_ERROR_DIAGNOSTIC_REQUIRED'; severity='BLOCKER'; patterns=@('\b(?:publicar|incluir|debe[n]?|exigir)\b.*(?:respuesta http|respuesta de error|metadata|network)', '(?:stage|etapa).*(?:operation|operacion)|(?:operation|operacion).*(?:stage|etapa)', 'technicalcode|codigo tecnico', 'technicaldetail|detalle', 'sanitizad[oa]', 'separar|distinguir', 'errors\[\]\.code|codigo publico', 'usermessage|mensaje funcional', '(?:conservar|preservar|mantener).*message', 'disponible|no inventar'); expected='Exigir diagnostico publico sanitizado con etapa, operacion, codigo tecnico y detalle disponibles; separar Code/UserMessage y conservar message.' },
        @{ id='ERR-03'; code='API_ERROR_CAUSE_PRESERVATION_REQUIRED'; severity='BLOCKER'; patterns=@('(?:preservar|conservar|debe[n]?).*causa', 'repositorio|repository', 'servicio|service', 'http|frontera', 'resultado.*fall|success\s*=\s*false', 'cadena|innerexception', 'compensacion|rollback', 'principal|primaria'); expected='Exigir preservar causa y cadena entre repositorio, servicio y HTTP, incluyendo resultados fallidos y errores secundarios de compensacion.' },
        @{ id='ERR-04'; code='API_ERROR_SANITIZATION_REQUIRED'; severity='BLOCKER'; patterns=@('(?:sanitiza\w*|filtrar).*antes de truncar', '(?:no (?:exponer|devolver|publicar)|prohibir|no ex\.message).*', 'sql', 'secretos|credenciales|tokens', 'rutas', 'stack trace', 'datos personales|datos sensibles', 'controlad[oa]'); expected='Exigir sanitizacion antes de truncar y prohibir excepcion cruda, SQL, secretos, rutas, stack traces y datos sensibles; usar descripciones controladas.' },
        @{ id='ERR-05'; code='API_ERROR_CORRELATION_REQUIRED'; severity='BLOCKER'; patterns=@('correlacion\w*', 'respuesta', 'logs?', 'requestid', 'stage|etapa', 'operation|operacion', 'errorcode', 'metastatus', 'durationms', 'usuarioid', 'resuelto|pertinente', 'no registrar|prohibir', 'tokens|secretos', 'contenido documental|datos sensibles'); expected='Exigir respuesta/logs correlacionados por RequestId y contexto estructurado; usuarioId cuando resuelto, sin secretos ni contenido documental.' },
        @{ id='ERR-06'; code='API_ERROR_PRODUCTION_REQUIRED'; severity='MAJOR'; patterns=@('(?:debe[n]?|exigir|mantener|verificar).*production', '(?:sin depender|independiente|no depender)', 'stdout', 'development|depuracion', 'network'); expected='Exigir diagnostico seguro en Production visible en Network sin depender de stdout ni Development; Console requiere frontend.' },
        @{ id='ERR-08'; code='API_ERROR_TESTS_REQUIRED'; severity='MAJOR'; patterns=@('(?:ejecutar|exigir|probar|verificar).*pruebas', 'pruebas[^.]{0,180}contrato', 'pruebas[^.]{0,180}sanitizacion', 'propagacion|causa', 'compatibilidad', 'correlacion'); expected='Exigir pruebas de contrato, sanitizacion, propagacion, compatibilidad y correlacion; PASS textual no certifica runtime.' }
    )
    if ($Scope.existing) {
        $rules += @{ id='ERR-07'; code='API_ERROR_COMPATIBILITY_REQUIRED'; severity='BLOCKER'; patterns=@('(?:inspeccionar|revisar|verificar).*consumidor', 'serializ(?:ador|acion|ado)', 'http.*status|estados? http|codigos http', '(?:conservar|preservar|mantener).*message', 'compatibilidad|equivalencia', 'pruebas|evidencia'); expected='Inspeccionar consumidores, serializadores y HTTP status; conservar significado de message y codigos/estados, con evidencia y pruebas de compatibilidad.' }
    }
    foreach ($rule in $rules) {
        $flat = ($positive -join ' ') -replace '\s+', ' '
        $missingPatterns = @($rule.patterns | Where-Object { $flat -notmatch $_ })
        $matched = $missingPatterns.Count -eq 0
        # An affirmative unsafe instruction cannot be excused by a later list
        # of safe words. This is intentionally lexical, not a semantic proof.
        $unsafeInstruction = $rule.id -eq 'ERR-04' -and $Scope.text -match '(?m)^\s*(?:[-+]\s*)?(?:(?:se\s+)?debe\s+)?(?:devolver|publicar|exponer|usar)\s+(?:el\s+)?(?:ex\.message|ex\.tostring\(\))'
        if ($unsafeInstruction) { $matched = $false }
        if (-not $matched) {
            $evidence = if ($unsafeInstruction) { 'Se encontro una instruccion afirmativa de devolver/publicar/exponer/usar ex.Message o ex.ToString hacia el consumidor.' } else { "Patrones de instruccion no acreditados: " + ($missingPatterns -join '; ') + '. Revisar el texto; no es una conclusion sobre runtime.' }
            Add-PromptReviewFinding -Findings $result -Severity $rule.severity -Code $rule.code -Message "$($rule.id): instruccion verificable ausente o insuficiente." -Expected "$($rule.expected) Ver $reference." -Evidence $evidence
        }
    }
    return @($result.ToArray())
}

function Obtener-AlcanceLegibilidadPrompt {
    <# Clasifica instrucciones de implementacion; referencias y ejemplos no fijan alcance. #>
    param([string]$Text)
    $withoutCode = [regex]::Replace($Text, '(?ms)^\s*(```|~~~)[^\n]*\n.*?^\s*\1[^\n]*(?:\n|$)', '')
    $active = ConvertTo-ErrorReviewText $withoutCode
    $lines = New-Object 'System.Collections.Generic.List[string]'
    $skipLevel = 0
    foreach ($line in ($active -split "`n")) {
        if ($line -match '^\s*(#{1,6})\s+(.+)$') {
            $level = $Matches[1].Length
            $title = $Matches[2]
            if ($skipLevel -and $level -le $skipLevel) { $skipLevel = 0 }
            if (-not $skipLevel -and $title -match '^(?:referencias?|ejemplos?|antecedentes)\b') { $skipLevel = $level }
        }
        if (-not $skipLevel) { [void]$lines.Add($line) }
    }
    $active = $lines -join "`n"
    $sections = [regex]::Matches($active, '(?ms)^\s*#{1,6}\s*(?:objetivo|alcance|aplicabilidad[^\n]*)\s*\n(.*?)(?=^\s*#{1,6}\s|\z)')
    $scope = if ($sections.Count) { (@($sections | ForEach-Object { $_.Groups[1].Value }) -join "`n") } else { $active }
    $action = '(?:crear|implementar|desarrollar|agregar|modificar|actualizar|corregir|extender|refactorizar|renombrar|ajustar)'
    $target = '(?:funcion(?:es)?|metodos?|constructores?|firmas?|api|endpoint|controller|controlador|service|servicio|repository|repositorio|backend)'
    $implementation = $scope -match "(?m)(?:^|\.\s+)\s*(?:[-+]\s*)?(?:(?:se\s+)?debe[n]?\s+|el agente debe\s+)?$action\b[^\n]{0,180}\b$target\b"
    $csharp = $active -match '(?:\bc#|\bcsharp\b|\.net\b|\.cs\b|\bbackend\b|docuarchi\.api|miapp\.(?:services|repository|dtos|models))'
    $excluded = $scope -match '(?m)^\s*(?:[-+]\s*)?tipo\s*:\s*(?:documentacion|frontend|tooling)\b' -or $scope -match '\b(?:sin (?:cambios|modificar)|no modificar)\b[^\n]{0,70}(?:codigo|funciones|metodos)'
    $excluded = $excluded -or (-not $implementation -and $scope -match '(?m)^\s*(?:[-+]\s*)?(?:documentar|revisar|analizar|explorar)\b')
    $explicitCsharp = $scope -match '(?:\bc#|\bcsharp\b|\.net\b|\.cs\b)'
    $tooling = $scope -match 'tipo\s*:\s*tooling\b'
    $ambiguous = ($implementation -and $explicitCsharp -and $excluded -and (-not $tooling -or $scope -match '\bproduccion\b')) -or (-not $implementation -and -not $excluded -and $csharp)
    # Tooling C# queda fuera de la norma de produccion salvo declaracion contradictoria de alcance.
    return [pscustomobject]@{ applies = ($implementation -and $csharp -and -not $excluded); ambiguous = $ambiguous; text = $active; evidence = $scope.Trim() }
}

function Test-RequisitosLegibilidadPrompt {
    <# Valida obligaciones textuales LEG; no acredita estructura ni significado del codigo implementado. #>
    param([object]$Scope)
    $result = New-Object 'System.Collections.Generic.List[object]'
    $reference = 'Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md'
    if ($Scope.ambiguous) {
        Add-PromptReviewFinding -Findings $result -Severity 'MAJOR' -Code 'LEG_SCOPE_REVIEW_REQUIRED' -Message 'Alcance C# insuficiente o contradictorio; requiere revision manual.' -Expected 'Declarar en OBJETIVO/ALCANCE si crea o modifica funciones C# de produccion.' -Evidence 'Las referencias o una declaracion de tipo no resuelven el alcance de implementacion.'
    }
    if (-not $Scope.applies) { return @($result.ToArray()) }
    $clauses = @([regex]::Split($Scope.text, '\n\s*\n|\n'))
    $positive = @($clauses | Where-Object {
        $_ -match '\b(?:aplicar|debe[n]?|exigir|nombrar|usar|documentar|incluir|mantener|conservar|justificar|registrar|revisar|validar|verificar|inspeccionar|ejecutar)\b' -and
        $_ -notmatch '\b(?:no\s+(?:(?:se\s+)?debe[n]?\s+)?(?:aplicar|exigir|nombrar|documentar|incluir|mantener|justificar|registrar|revisar|validar|verificar)|no es necesario|no hace falta|no aplica|opcional(?:mente)?|solo (?:como )?ejemplo)\b'
    })
    $flat = ($positive -join ' ') -replace '\s+', ' '
    $negative = @($clauses | Where-Object { $_ -match '\b(?:no\s+(?:(?:se\s+)?debe[n]?\s+)?(?:aplicar|exigir|nombrar|documentar|incluir|mantener|justificar|registrar|revisar|validar|verificar)|no es necesario|no hace falta|no aplica|opcional(?:mente)?)\b' })
    $subjects = @{
        LEG_NORM_REQUIRED = 'leg-01|regla-legibilidad-metodos'
        LEG_NAMES_REQUIRED = 'nombres?|espanol'
        LEG_SCOPE_REQUIRED = 'nuev[oa]s?|modificad[oa]s?|async'
        LEG_XML_REQUIRED = 'xml|summary|param|returns'
        LEG_NAME_EXCEPTIONS_REQUIRED = 'excep|framework|dependencia|contrato compatible'
        LEG_SEMANTIC_REVIEW_REQUIRED = 'revision semantica|codereadabilityreview|sha256|hash'
    }
    $labels = @{ norma='LEG_NORM_REQUIRED'; nombres='LEG_NAMES_REQUIRED'; alcance='LEG_SCOPE_REQUIRED'; xml='LEG_XML_REQUIRED'; excepciones='LEG_NAME_EXCEPTIONS_REQUIRED'; evidencia='LEG_SEMANTIC_REVIEW_REQUIRED' }
    $rules = @(
        @{ code='LEG_NORM_REQUIRED'; patterns=@('(?:aplicar|exigir|debe[n]?).*regla-legibilidad-metodos\.md', 'leg-01.*(?:leg-08|08)'); expected='Aplicar LEG-01 a LEG-08 con enlace a la norma central.' },
        @{ code='LEG_NAMES_REQUIRED'; patterns=@('(?:nombrar|usar|exigir|debe[n]?).*nombres?.*descriptiv', 'espanol', 'verbo', 'objeto|finalidad'); expected='Exigir nombres descriptivos en espanol, con verbo y objeto/finalidad, coherentes con el comportamiento.' },
        @{ code='LEG_SCOPE_REQUIRED'; patterns=@('nuev[oa]s?.*(?:modificad[oa]s?|que se modifiquen)', 'async', 'sin (?:renombrado|migracion).*historic|no (?:renombrar|migrar).*historic'); expected='Aplicar a funciones nuevas y modificadas, conservar Async y excluir renombrado general del historico intacto.' },
        @{ code='LEG_XML_REQUIRED'; patterns=@('(?:documentar|exigir|debe[n]?).*xml', 'summary.*(?:proposito|comportamiento|que hace)', 'param.*real', 'param.*no vaci', 'returns.*(?:cuando aplica|cuando correspon|retorno)', 'no vaci|util|significativ', 'encima|sobre cada', 'public[oa]s?.*privad|privad[oa]s?.*public', 'interfa[cz]', 'constructor', 'primari'); expected='Exigir XML util encima de metodos publicos/privados, interfaces y constructores incluidos primarios; summary, param reales no vacios y returns cuando aplica.' },
        @{ code='LEG_NAME_EXCEPTIONS_REQUIRED'; patterns=@('(?:justificar|exigir|debe[n]?).*excep', 'justific', 'por (?:miembro|metodo|funcion)', 'framework', 'dependencia', 'contrato.*compatib', 'nombre', 'xml.*obligatori|no dispensar.*xml'); expected='Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible; no dispensar XML.' },
        @{ code='LEG_SEMANTIC_REVIEW_REQUIRED'; patterns=@('(?:registrar|exigir|debe[n]?).*revision semantica', 'miembro|metodo|funcion', 'hash|sha256', 'codereadabilityreview', 'codigo|comportamiento'); expected='Exigir inspeccion del codigo y revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; un PASS textual no certifica significado.' }
    )
    foreach ($rule in $rules) {
        $missing = @($rule.patterns | Where-Object { $flat -notmatch $_ })
        $contradiction = @($negative | Where-Object {
            if ($_ -match '\bleg-(norma|nombres|alcance|xml|excepciones|evidencia):') { $labels[$Matches[1]] -eq $rule.code }
            else { ([regex]::Split($_, '\.\s+|;\s*')[0]) -match $subjects[$rule.code] }
        }).Count -gt 0
        if ($missing.Count -or $contradiction) {
            $evidence = if ($contradiction) { 'Existe una dispensa, negacion u obligatoriedad opcional que contradice la regla.' } else { 'Patrones no acreditados: ' + ($missing -join '; ') }
            Add-PromptReviewFinding -Findings $result -Severity 'BLOCKER' -Code $rule.code -Message 'Instruccion LEG ausente, opcional o insuficiente.' -Expected ($rule.expected + " Ver $reference.") -Evidence $evidence
        }
    }
    return @($result.ToArray())
}

function Test-PromptReview {
    param(
        [string]$PromptText
    )

    $findings = New-Object System.Collections.Generic.List[object]
    $text = [string]$PromptText
    $lower = $text.ToLowerInvariant()
    $errorScope = Get-ApiErrorPromptScope -Text $text
    foreach ($finding in @(Test-RequisitosLegibilidadPrompt -Scope (Obtener-AlcanceLegibilidadPrompt -Text $text))) {
        [void]$findings.Add($finding)
    }

    $requiredBlockerSections = @(
        @{ name = "ROL ESPERADO"; pattern = "(?i)\brol\s+esperado\b" },
        @{ name = "OBJETIVO"; pattern = "(?i)\bobjetivo\b" },
        @{ name = "RESTRICCIONES CRITICAS"; pattern = "(?i)\brestricciones?\s+criticas?\b|\brestricciones?\s+cr[ií]ticas?\b" },
        @{ name = "CRITERIOS DE ACEPTACION"; pattern = "(?i)\bcriterios?\s+de\s+aceptaci[oó]n\b|\bcriterios?\s+de\s+aceptacion\b" }
    )
    foreach ($section in $requiredBlockerSections) {
        if ($text -notmatch $section.pattern) {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "ENTERPRISE_SECTION_REQUIRED" -Message "Falta seccion obligatoria: $($section.name)." -Expected $section.name -Evidence $null
        }
    }

    $requiredMajorSections = @(
        @{ name = "CONTEXTO"; pattern = "(?i)\bcontexto\b" },
        @{ name = "PRUEBAS OBLIGATORIAS"; pattern = "(?i)\bpruebas?\s+obligatorias?\b" },
        @{ name = "DOCUMENTACION TECNICA"; pattern = "(?i)\bdocumentaci[oó]n\s+t[eé]cnica\b|\bdocumentacion\s+tecnica\b" },
        @{ name = "ENTREGABLE FINAL"; pattern = "(?i)\bentregable\s+final\b" }
    )
    foreach ($section in $requiredMajorSections) {
        if ($text -notmatch $section.pattern) {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "ENTERPRISE_SECTION_RECOMMENDED" -Message "Falta seccion recomendada: $($section.name)." -Expected $section.name -Evidence $null
        }
    }

    $mentionsComponentCreation = Test-PromptContainsAny -Text $lower -Patterns @(
        "crear\s+(api|endpoint|controller|controlador|dto|modelo|model|service|servicio|repository|repositorio|componente)",
        "implementar\s+(api|endpoint|controller|controlador|dto|modelo|model|service|servicio|repository|repositorio|componente)",
        "nuevo\s+(api|endpoint|controller|controlador|dto|modelo|model|service|servicio|repository|repositorio|componente)"
    )
    if ($mentionsComponentCreation) {
        $hasCanonicalLayerRoute = Test-PromptContainsAny -Text $text -Patterns @(
            "DocuArchi\.Api[\\/]+Controllers[\\/]+<Dominio>[\\/]+<Componente>",
            "MiApp\.DTOs[\\/]+DTOs[\\/]+<Dominio>[\\/]+<Componente>",
            "MiApp\.Models[\\/]+Models[\\/]+<Dominio>[\\/]+<Componente>",
            "MiApp\.Services[\\/]+Service[\\/]+<Dominio>[\\/]+<Componente>",
            "MiApp\.Repository[\\/]+Repositorio[\\/]+<Dominio>[\\/]+<Componente>",
            "Tools[\\/]+jira-open"
        )
        if (-not $hasCanonicalLayerRoute) {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "ROUTES_REQUIRED" -Message "El prompt pide crear componentes pero no define rutas canonicas esperadas." -Expected "Rutas por repo o ruta de tooling explicita." -Evidence $null
        }
    }

    $consultaPreviaRootServiceFiles = [regex]::Matches(
        $text,
        "MiApp\.Services[\\/]+Service[\\/]+Radicacion[\\/]+ConsultaPrevia[\\/]+(?!Core[\\/]|Estructura[\\/]|Query[\\/]|Detalle[\\/]|Documentos[\\/]|Acciones[\\/]|Errors[\\/]|Mapping[\\/]|Validation[\\/]|Options[\\/])[^\\/\s`]+\.cs"
    )
    if ($consultaPreviaRootServiceFiles.Count -gt 0) {
        Add-PromptReviewFinding `
            -Findings $findings `
            -Severity "BLOCKER" `
            -Code "SERVICE_ROOT_CS_FORBIDDEN" `
            -Message "ConsultaPrevia no debe crear archivos .cs directamente en la raiz de services." `
            -Expected "Usar MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ para la fachada o subcarpetas Estructura/Query/Detalle/Documentos/Acciones/Errors/Mapping/Validation/Options/." `
            -Evidence $consultaPreviaRootServiceFiles[0].Value
    }

    if ($text -match "(?i)((?<!blocker si )permite|permitir|sugiere)\s+(documentos?|archivos?)\s+en\s+ra[ií]z|Docs[\\/]+[^\\/]+\.(md|txt)") {
        Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "ROOT_DOCS_FORBIDDEN" -Message "El prompt permite o sugiere documentos en raiz." -Expected "Docs/<Dominio>/<Componente>[/<Subcomponente>]/Core/SCRUM-000-resumen-del-asunto/ o Docs/Architecture/Core/<Tema>/." -Evidence $Matches[0]
    }

    if ($text -notmatch "(?i)Docs[\\/]+<Dominio>[\\/]+<Componente>([\\/]+<Subcomponente>)?[\\/]+Core[\\/]+SCRUM-000-resumen-del-asunto|Docs[\\/]+Architecture[\\/]+Core[\\/]+Opsxj[\\/]+SCRUM-\[ID\]-prompt-review-before-jira") {
        Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "DOCS_REQUIRED" -Message "Falta ruta obligatoria de documentacion tecnica." -Expected "Docs/<Dominio>/<Componente>[/<Subcomponente>]/Core/SCRUM-000-resumen-del-asunto/" -Evidence $null
    }

    foreach ($docName in @("01-Resumen.md", "02-Cambios-Tecnicos.md", "05-Pruebas.md")) {
        if ($text -notmatch [regex]::Escape($docName)) {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "DOCS_FILE_REQUIRED" -Message "Falta documento tecnico esperado: $docName." -Expected $docName -Evidence $null
        }
    }
    if (-not (Test-PromptContainsAny -Text $lower -Patterns @("funciones?.*parametros?.*retorn", "par[aá]metros?.*retorn", "errores?.*funciones?"))) {
        Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "FUNCTION_DOC_REQUIRED" -Message "Falta exigir documentacion de funciones, parametros, retorno y errores." -Expected "Funciones, parametros, retorno y errores." -Evidence $null
    }

    $isFix = Test-PromptContainsAny -Text $lower -Patterns @("fix", "correcci[oó]n|correcion", "actualizaci[oó]n|actualizacion", "deuda\s+t[eé]cnica|deuda\s+tecnica", "refactor")
    if ($isFix -and -not (Test-PromptContainsAny -Text $lower -Patterns @("ubicar\s+documentaci[oó]n\s+existente", "actualizar\s+documentaci[oó]n\s+existente", "solicitar\s+ruta\s+al\s+usuario"))) {
        Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "FIX_DOC_UPDATE_REQUIRED" -Message "FIX/actualizacion debe exigir ubicar y actualizar documentacion existente o solicitar ruta." -Expected "Ubicar documentacion existente, actualizarla y solicitar ruta si no se encuentra." -Evidence $null
    }

    $touchesApi = Test-PromptContainsAny -Text $lower -Patterns @("api\s+nueva", "endpoint\s+nuevo", "controller\s+nuevo", "controlador\s+nuevo", "end\s+to\s+end", "\be2e\b", "flujo\s+completo", "\bapi\b", "controller|controlador")
    if ($touchesApi) {
        if ($text -notmatch "DocuArchi\.Api[\\/]+Controllers[\\/]+<Dominio>[\\/]+<Componente>") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "CONTROLLER_ROUTE_REQUIRED" -Message "API/controller debe exigir ruta fisica canonica." -Expected "DocuArchi.Api/Controllers/<Dominio>/<Componente>/" -Evidence $null
        }
        foreach ($required in @("[ApiController]", "[Authorize]", "AppResponses<T>")) {
            if ($text -notmatch [regex]::Escape($required)) {
                Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "CONTROLLER_CONTRACT_REQUIRED" -Message "Controller debe exigir $required." -Expected $required -Evidence $null
            }
        }
        foreach ($required in @("requestId", "Code", "UserMessage")) {
            if ($text -notmatch $required) {
                Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "API_BASE_ERROR_CONTRACT_REQUIRED" -Message "API debe exigir $required en errores/metadata." -Expected "AppResponses<T> con Code funcional, UserMessage y requestId." -Evidence $null
            }
        }
        if (-not $errorScope.applies -and $text -notmatch "Sanitizacion") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "API_BASE_ERROR_SANITIZATION_REQUIRED" -Message "API debe exigir sanitizacion de errores tecnicos." -Expected "Sanitizacion de SQL, rutas, secretos, stack trace y ex.Message crudo." -Evidence $null
        }
        if (-not $errorScope.applies -and -not (Test-PromptContainsAny -Text $lower -Patterns @("no\s+ex\.message\s+crudo", "no\s+exponer\s+ex\.message", "ex\.message\s+crudo\s+al\s+frontend", "no\s+mostrar\s+ex\.message"))) {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "API_RAW_EXCEPTION_FORBIDDEN_REQUIRED" -Message "API debe prohibir ex.Message crudo hacia frontend." -Expected "No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage." -Evidence $null
        }
        if (-not (Test-PromptContainsAny -Text $lower -Patterns @("no\s+sql", "no\s+acceso\s+directo\s+a\s+repositories|no\s+acceso\s+directo\s+a\s+repositorios", "delegar\s+a\s+service|delegar\s+a\s+use\s+case"))) {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "CONTROLLER_BOUNDARY_REQUIRED" -Message "Controller debe prohibir SQL/acceso directo a repositorios y delegar a service/use case." -Expected "No SQL, no repository directo, delegar a service/use case." -Evidence $null
        }
        if (-not (Test-PromptContainsAny -Text $lower -Patterns @("swagger", "openapi"))) {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "SWAGGER_REQUIRED" -Message "API nueva debe exigir Swagger/OpenAPI." -Expected "Swagger/OpenAPI, request/response, codigos HTTP y AppResponses<T>." -Evidence $null
        }
        foreach ($apiDoc in @("05-Contratos-Api.md", "06-Documento-Tecnico-Frontend.md")) {
            if ($text -notmatch [regex]::Escape($apiDoc)) {
                Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "API_DOC_REQUIRED" -Message "API/end-to-end debe exigir $apiDoc." -Expected $apiDoc -Evidence $null
            }
        }
        foreach ($diagram in @("Diagramas/01-Casos-De-Uso.md", "Diagramas/02-Secuencia.md", "Diagramas/03-Estados.md", "Diagramas/04-Clases.md")) {
            if ($text -notmatch [regex]::Escape($diagram)) {
                Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "API_DIAGRAM_REQUIRED" -Message "API/end-to-end debe exigir diagrama: $diagram." -Expected "$diagram con Mermaid o representacion renderizable." -Evidence $null
            }
        }
    }

    $touchesCriticalApi = $touchesApi -and (Test-PromptContainsAny -Text $lower -Patterns @("api\s+critica|api\s+cr[ií]tica", "almacenamiento", "eliminar\s+documento", "workflow", "radicaci[oó]n|radicacion", "seguridad", "claims", "permisos"))
    if ($touchesCriticalApi) {
        foreach ($required in @("ErrorCatalog", "ErrorDescriptor", "ErrorResponseFactory", "Sanitizacion")) {
            if ($required -eq 'Sanitizacion' -and $errorScope.applies) { continue }
            if ($text -notmatch [regex]::Escape($required)) {
                Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "API_ERROR_PATTERN_REQUIRED" -Message "API critica debe exigir patron de errores: $required." -Expected "ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion." -Evidence $null
            }
        }
        foreach ($required in @("requestId", "Code", "UserMessage")) {
            if ($text -notmatch $required) {
                Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "API_ERROR_CONTRACT_REQUIRED" -Message "API critica debe exigir $required en errores/metadata." -Expected "requestId, Code funcional y UserMessage." -Evidence $null
            }
        }
    }

    $touchesRepository = Test-PromptContainsAny -Text $lower -Patterns @("repository|repositories|repositorio|repositorios|persistencia")
    if ($touchesRepository) {
        if ($text -notmatch "DapperCrudEngine") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "REPOSITORY_DAPPERCRUD_REQUIRED" -Message "Repository debe exigir DapperCrudEngine." -Expected "DapperCrudEngine + QueryOptions." -Evidence $null
        }
        if ($text -notmatch "QueryOptions") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "REPOSITORY_QUERYOPTIONS_REQUIRED" -Message "Repository debe exigir QueryOptions." -Expected "DapperCrudEngine + QueryOptions." -Evidence $null
        }
        if ($lower -match "((?<!blocker si )permite|permitir|sugiere|usar|utilizar)\s+(sql\s+concatenado|concatenar\s+sql)") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "SQL_CONCAT_FORBIDDEN" -Message "El prompt permite SQL concatenado." -Expected "SQL parametrizado." -Evidence $Matches[0]
        }
        if ($lower -match "(?<!blocker si )(?<!no )(permite|permitir|sugiere|usar|utilizar|introducir)\s+entity\s+framework") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "ENTITY_FRAMEWORK_FORBIDDEN" -Message "El prompt introduce Entity Framework." -Expected "No introducir Entity Framework." -Evidence $Matches[0]
        }
    }

    $touchesDi = Test-PromptContainsAny -Text $lower -Patterns @("\bdi\b", "dependency\s+injection", "inyecci[oó]n\s+de\s+dependencias", "addscoped", "addtransient", "addsingleton", "program\.cs")
    if ($touchesDi) {
        if ($text -notmatch "DocuArchi\.Api[\\/]+Infrastructure[\\/]+DependencyInjection[\\/]+<Modulo>ServiceCollectionExtensions\.cs") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "DI_EXTENSION_REQUIRED" -Message "DI debe exigir extension method modular." -Expected "DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs" -Evidence $null
        }
        if ($text -notmatch "builder\.Services\.Add<Modulo>\(builder\.Configuration\)") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "DI_PROGRAM_HIGH_LEVEL_ONLY" -Message "DI debe limitar Program.cs a llamada de alto nivel." -Expected "builder.Services.Add<Modulo>(builder.Configuration)" -Evidence $null
        }
        if ($lower -match "((?<!blocker si )permite|permitir|sugiere|registrar)\s+.*(addscoped|addtransient|addsingleton|addhostedservice).*program\.cs") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "DI_PROGRAM_REGISTRATION_FORBIDDEN" -Message "El prompt permite registros DI directos en Program.cs." -Expected "Solo llamada de alto nivel en Program.cs." -Evidence $Matches[0]
        }
    }

    foreach ($requiredTest in @("build", "unit", "focal")) {
        if ($lower -notmatch $requiredTest) {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "TEST_REQUIRED" -Message "Falta exigir prueba $requiredTest segun impacto." -Expected "build, unit/focal, contract/DI/repository/E2E segun aplique." -Evidence $null
        }
    }
    $requiresE2E = Test-PromptContainsAny -Text $lower -Patterns @("implementaci[oó]n\s+grande|implementacion\s+grande", "end\s+to\s+end", "\be2e\b", "flujo\s+completo")
    if ($requiresE2E -and -not (Test-PromptContainsAny -Text $text -Patterns @("Tools[\\/]+e2e-agent", "justificaci[oó]n|justificacion"))) {
        Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "E2E_REQUIRED" -Message "Implementacion grande/end-to-end debe exigir E2E en Tools/e2e-agent o justificacion formal." -Expected "Tools/e2e-agent/ o justificacion." -Evidence $null
    }
    elseif ($requiresE2E -and -not (Test-PromptContainsAny -Text $lower -Patterns @("e2e:inventory", "inventario\s+(local\s+)?e2e", "exploraci[oó]n\s+e2e"))) {
        Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "E2E_EXPLORATION_REQUIRED" -Message "Implementacion grande/end-to-end debe exigir inventario o exploracion E2E y registrar la evidencia de la decision." -Expected "e2e:inventory o exploracion E2E con evidencia." -Evidence $null
    }

    if ($touchesCriticalApi) {
        foreach ($field in @("requestId", "usuarioId", "durationMs", "errorCode", "metaStatus")) {
            if ($text -notmatch $field) {
                Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "OBSERVABILITY_REQUIRED" -Message "Falta observabilidad requerida: $field." -Expected "requestId, usuarioId, fase/stage, durationMs, errorCode, metaStatus." -Evidence $null
            }
        }
        foreach ($secret in @("tokens", "passwords", "connection strings", "contenido documental", "SQL sensible")) {
            if ($lower -notmatch [regex]::Escape($secret.ToLowerInvariant())) {
                Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "LOG_SANITIZATION_REQUIRED" -Message "Falta prohibir logs de $secret." -Expected "No registrar secretos ni contenido sensible." -Evidence $null
            }
        }
    }

    foreach ($finding in @(Test-ApiErrorPromptRequirements -Scope $errorScope)) { [void]$findings.Add($finding) }
    if ($findings.Count -eq 0) {
        Add-PromptReviewFinding -Findings $findings -Severity "INFO" -Code "MANUAL_REVIEW_RECOMMENDED" -Message "Validacion automatica sin bloqueantes; revisar manualmente coherencia semantica antes de Jira." -Expected "Revision humana del prompt." -Evidence $null
    }

    return @($findings.ToArray())
}

function Write-PromptReviewReport {
    param(
        [string]$RepoRoot,
        [string]$PromptPath,
        [string]$SkillSource,
        [object[]]$Findings
    )

    $blockers = @($Findings | Where-Object { $_.severity -eq "BLOCKER" }).Count
    $major = @($Findings | Where-Object { $_.severity -eq "MAJOR" }).Count
    $minor = @($Findings | Where-Object { $_.severity -eq "MINOR" }).Count
    $info = @($Findings | Where-Object { $_.severity -eq "INFO" }).Count
    $status = if ($blockers -gt 0) { "fail" } else { "pass" }

    $report = [pscustomobject]@{
        status = $status
        promptPath = $PromptPath
        skillSource = $SkillSource
        reviewedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
        summary = [pscustomobject]@{
            blockers = $blockers
            major = $major
            minor = $minor
            info = $info
        }
        findings = @($Findings)
    }

    $reportDir = Join-Path $RepoRoot "Tools\jira-open\.opsxj\reports"
    New-Item -ItemType Directory -Path $reportDir -Force | Out-Null
    $reportPath = Join-Path $reportDir "prompt-review-report.json"
    $report | ConvertTo-Json -Depth 10 | Set-Content -Path $reportPath -Encoding UTF8

    if ($status -eq "pass") {
        Write-Output "PASS prompt-review"
    }
    else {
        Write-Output "FAIL prompt-review"
    }
    Write-Output "Prompt: $PromptPath"
    Write-Output "Skill: $SkillSource"
    Write-Output ("Report: {0}" -f $reportPath)
    Write-Output ("Findings: {0} blockers, {1} major, {2} minor, {3} info" -f $blockers, $major, $minor, $info)

    foreach ($severity in @("BLOCKER", "MAJOR", "MINOR", "INFO")) {
        $items = @($Findings | Where-Object { $_.severity -eq $severity })
        if ($items.Count -eq 0) { continue }
        $heading = if ($severity -eq "INFO") { "INFO" } else { $severity + "S" }
        Write-Output ""
        Write-Output ("{0}:" -f $heading)
        foreach ($item in $items) {
            Write-Output ("- [{0}] {1}" -f $item.code, $item.message)
        }
    }

    return
}

function Invoke-PromptReview {
    param(
        [string]$RepoRoot,
        [string]$PromptInput
    )

    $skillSource = "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md"
    $skillPath = Join-Path $RepoRoot $skillSource

    try {
        if (-not (Test-Path -LiteralPath $skillPath)) {
            $findings = @((New-PromptReviewFinding -Severity "BLOCKER" -Code "SKILL_DRAFT_NOT_FOUND" -Message "Skill draft not found." -Expected $skillSource -Evidence $null))
            Write-PromptReviewReport -RepoRoot $RepoRoot -PromptPath "" -SkillSource $skillSource -Findings $findings
            exit 1
        }

        $promptPath = Resolve-PromptReviewInput -RepoRoot $RepoRoot -PromptInput $PromptInput
        $promptText = Read-PromptReviewText -PromptPath $promptPath
        $findings = @(Test-PromptReview -PromptText $promptText)
        Write-PromptReviewReport -RepoRoot $RepoRoot -PromptPath $promptPath -SkillSource $skillSource -Findings $findings
        $blockers = @($findings | Where-Object { $_.severity -eq "BLOCKER" }).Count
        if ($blockers -gt 0) {
            exit 1
        }

        exit 0
    }
    catch {
        $reportDir = Join-Path $RepoRoot "Tools\jira-open\.opsxj\reports"
        New-Item -ItemType Directory -Path $reportDir -Force | Out-Null
        $reportPath = Join-Path $reportDir "prompt-review-report.json"
        [pscustomobject]@{
            status = "error"
            promptPath = [string]$PromptInput
            skillSource = $skillSource
            reviewedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
            summary = [pscustomobject]@{
                blockers = 0
                major = 0
                minor = 0
                info = 0
            }
            findings = @()
            error = $_.Exception.Message
        } | ConvertTo-Json -Depth 8 | Set-Content -Path $reportPath -Encoding UTF8

        Write-Output "ERROR prompt-review"
        Write-Output "Prompt: $PromptInput"
        Write-Output "Skill: $skillSource"
        Write-Output "Report: $reportPath"
        Write-Output $_.Exception.Message
        exit 2
    }
}

function Resolve-DocsReviewInput {
    param(
        [string]$RepoRoot,
        [string]$DocsInput
    )

    if ([string]::IsNullOrWhiteSpace($DocsInput)) {
        throw "Documentation folder path or SCRUM key is required."
    }

    $trimmed = $DocsInput.Trim()
    if ($trimmed -match "^[A-Za-z]+-\d+$") {
        $docsRoot = Join-Path $RepoRoot "Docs"
        if (-not (Test-Path -LiteralPath $docsRoot)) {
            throw "Docs directory not found."
        }

        $candidates = @(Get-ChildItem -Path $docsRoot -Directory -Recurse | Where-Object {
                $_.Name -match [regex]::Escape($trimmed)
            })

        if ($candidates.Count -eq 0) {
            throw "No documentation folder found for '$trimmed'. Provide a documentation folder path."
        }
        if ($candidates.Count -gt 1) {
            $paths = ($candidates | ForEach-Object { $_.FullName }) -join "; "
            throw "Multiple documentation folders found for '$trimmed'. Provide an explicit path. Candidates: $paths"
        }

        return $candidates[0].FullName
    }

    $candidate = if ([System.IO.Path]::IsPathRooted($trimmed)) { $trimmed } else { Join-Path $RepoRoot $trimmed }
    if (-not (Test-Path -LiteralPath $candidate)) {
        throw "Documentation folder not found: $trimmed"
    }
    if (-not (Get-Item -LiteralPath $candidate).PSIsContainer) {
        throw "Documentation path must be a directory: $trimmed"
    }

    return (Resolve-Path -LiteralPath $candidate).Path
}

function Write-DocsReviewReport {
    param(
        [string]$RepoRoot,
        [string]$DocsPath,
        [string]$StandardSource,
        [object[]]$Findings
    )

    $reportDir = Join-Path $RepoRoot "Tools\jira-open\.opsxj\reports"
    New-Item -ItemType Directory -Path $reportDir -Force | Out-Null
    $reportPath = Join-Path $reportDir "docs-review-report.json"
    $status = "passed"
    if (@($Findings | Where-Object { $_.severity -eq "BLOCKER" }).Count -gt 0) {
        $status = "failed"
    }

    $payload = [pscustomobject]@{
        reviewedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
        docsPath = $DocsPath
        standardSource = $StandardSource
        reference = "Docs/GestorDocumental/AlmacenamientoDocumental/Core and Arquitectura-Final/SCRUM-250-Integracion-Frontend-AnexosRespuesta.md"
        status = $status
        findings = @($Findings)
    }

    $payload | ConvertTo-Json -Depth 8 | Set-Content -Path $reportPath -NoNewline
    return $reportPath
}

function Get-DocsReviewText {
    param(
        [string]$DocsPath,
        [string]$RelativePath
    )

    $path = Join-Path $DocsPath $RelativePath
    if (-not (Test-Path -LiteralPath $path)) {
        return ""
    }

    return Get-Content -Path $path -Raw
}

function Test-DocsReview {
    param(
        [string]$DocsPath
    )

    $findings = New-Object System.Collections.Generic.List[object]
    $normalizedPath = $DocsPath.Replace("\", "/")

    if ($normalizedPath -notmatch "/Docs/[^/]+/[^/]+(/[^/]+)?/Core/SCRUM-[0-9]+-[^/]+$") {
        Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "DOCS_PATH_CANONICAL_REQUIRED" -Message "La carpeta tecnica no sigue la ruta enterprise Core/SCRUM." -Expected "Docs/<Dominio>/<Componente>[/<Subcomponente>]/Core/SCRUM-000-resumen-del-asunto/" -Evidence $normalizedPath
    }

    $requiredFiles = @(
        "01-Resumen.md",
        "02-Modelo-De-Requerimientos.md",
        "03-Cambios-Tecnicos.md",
        "04-Funciones.md",
        "05-Contratos-Api.md",
        "06-Documento-Tecnico-Frontend.md",
        "07-Pruebas.md",
        "08-Observabilidad.md",
        "09-Riesgos-Y-Compatibilidad.md",
        "Diagramas/01-Casos-De-Uso.md",
        "Diagramas/02-Secuencia.md",
        "Diagramas/03-Estados.md",
        "Diagramas/04-Clases.md"
    )

    foreach ($relative in $requiredFiles) {
        $path = Join-Path $DocsPath $relative
        if (-not (Test-Path -LiteralPath $path)) {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "DOCS_FILE_REQUIRED" -Message "Falta documento tecnico enterprise requerido: $relative." -Expected $relative -Evidence $null
        }
    }

    $summary = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "01-Resumen.md"
    foreach ($required in @("SCRUM", "Objetivo", "Repos", "Endpoint")) {
        if ($summary -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "SUMMARY_SECTION_REQUIRED" -Message "01-Resumen.md no documenta '$required'." -Expected $required -Evidence "01-Resumen.md"
        }
    }

    $requirements = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "02-Modelo-De-Requerimientos.md"
    foreach ($required in @("Objetivo", "Actores", "Precondiciones", "Postcondiciones", "Reglas", "Flujo", "Criterios", "Fuera De Alcance")) {
        if ($requirements -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "REQUIREMENTS_SECTION_REQUIRED" -Message "02-Modelo-De-Requerimientos.md no documenta '$required'." -Expected $required -Evidence "02-Modelo-De-Requerimientos.md"
        }
    }

    $technical = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "03-Cambios-Tecnicos.md"
    if ($technical -notmatch "\|\s*Repo\s*\|\s*Ubicacion\s*\|\s*Pieza\s*\|") {
        Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "TECHNICAL_CHANGE_TABLE_REQUIRED" -Message "03-Cambios-Tecnicos.md debe iniciar con tabla enterprise de cambios por repo." -Expected "| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |" -Evidence "03-Cambios-Tecnicos.md"
    }
    foreach ($required in @("Controller", "Service", "Repository", "DTO", "DI")) {
        if ($technical -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "TECHNICAL_LAYER_REQUIRED" -Message "03-Cambios-Tecnicos.md no documenta capa/pieza '$required'." -Expected $required -Evidence "03-Cambios-Tecnicos.md"
        }
    }

    $functions = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "04-Funciones.md"
    foreach ($required in @("Ruta", "Firma", "Responsabilidad", "Parametros", "Retorno", "Errores", "Dependencias", "Observabilidad", "Pruebas")) {
        if ($functions -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "FUNCTION_DETAIL_REQUIRED" -Message "04-Funciones.md debe documentar '$required' por funcion relevante." -Expected $required -Evidence "04-Funciones.md"
        }
    }

    $contracts = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "05-Contratos-Api.md"
    foreach ($required in @("Autentic", "Claim", "Request", "Response", "Codigos HTTP", "Codigos Funcionales", "Compatibilidad", "Sanitizacion")) {
        if ($contracts -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "API_CONTRACT_DETAIL_REQUIRED" -Message "05-Contratos-Api.md no documenta '$required'." -Expected $required -Evidence "05-Contratos-Api.md"
        }
    }

    $frontend = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "06-Documento-Tecnico-Frontend.md"
    foreach ($required in @("Objetivo", "Seguridad", "Tabla De Flujo", "Request", "Response", "Estados UI", "Manejo De Errores", "Valores Que Frontend Debe Conservar", "Checklist")) {
        if ($frontend -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "BLOCKER" -Code "FRONTEND_ENTERPRISE_DETAIL_REQUIRED" -Message "06-Documento-Tecnico-Frontend.md no cumple el nivel enterprise tipo SCRUM-250: falta '$required'." -Expected $required -Evidence "06-Documento-Tecnico-Frontend.md"
        }
    }

    $tests = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "07-Pruebas.md"
    foreach ($required in @("dotnet build", "dotnet test", "E2E", "Resultado", "Evidencia")) {
        if ($tests -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "TEST_EVIDENCE_REQUIRED" -Message "07-Pruebas.md debe incluir comando/evidencia de '$required'." -Expected $required -Evidence "07-Pruebas.md"
        }
    }

    $observability = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "08-Observabilidad.md"
    foreach ($required in @("requestId", "fase", "error", "log")) {
        if ($observability -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "OBSERVABILITY_DETAIL_REQUIRED" -Message "08-Observabilidad.md no documenta '$required'." -Expected $required -Evidence "08-Observabilidad.md"
        }
    }

    $risks = Get-DocsReviewText -DocsPath $DocsPath -RelativePath "09-Riesgos-Y-Compatibilidad.md"
    foreach ($required in @("Compatibilidad", "Riesgos", "Rollback")) {
        if ($risks -notmatch "(?i)$required") {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "RISKS_DETAIL_REQUIRED" -Message "09-Riesgos-Y-Compatibilidad.md no documenta '$required'." -Expected $required -Evidence "09-Riesgos-Y-Compatibilidad.md"
        }
    }

    foreach ($diagram in @("Diagramas/01-Casos-De-Uso.md", "Diagramas/02-Secuencia.md", "Diagramas/03-Estados.md", "Diagramas/04-Clases.md")) {
        $diagramText = Get-DocsReviewText -DocsPath $DocsPath -RelativePath $diagram
        if ($diagramText -and $diagramText -notmatch "```mermaid|@startuml") {
            Add-PromptReviewFinding -Findings $findings -Severity "MAJOR" -Code "DIAGRAM_RENDERABLE_REQUIRED" -Message "$diagram debe contener Mermaid o PlantUML renderizable." -Expected "```mermaid o @startuml" -Evidence $diagram
        }
    }

    return $findings.ToArray()
}

function Invoke-DocsReview {
    param(
        [string]$RepoRoot,
        [string]$DocsInput
    )

    $standardSource = "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md"
    $standardPath = Join-Path $RepoRoot $standardSource

    try {
        if (-not (Test-Path -LiteralPath $standardPath)) {
            $findings = @((New-PromptReviewFinding -Severity "BLOCKER" -Code "STANDARD_NOT_FOUND" -Message "Backend architecture review standard not found." -Expected $standardSource -Evidence $null))
            $reportPath = Write-DocsReviewReport -RepoRoot $RepoRoot -DocsPath "" -StandardSource $standardSource -Findings $findings
            Write-Output "FAIL docs-review"
            Write-Output "Report: $reportPath"
            exit 1
        }

        $docsPath = Resolve-DocsReviewInput -RepoRoot $RepoRoot -DocsInput $DocsInput
        $findings = @(Test-DocsReview -DocsPath $docsPath)
        $localConfig = Join-Path $docsPath 'documentation-local.json'
        if (Test-Path -LiteralPath $localConfig) {
            try {
                . (Join-Path $PSScriptRoot 'documentation-local.ps1')
                $localRepoMap = @{}
                $localTicket = [regex]::Match($docsPath, '(?i)SCRUM-[0-9]+').Value
                if ($localTicket) {
                    try { $localChange = Resolve-ChangeNameFromIssueKey -RepoRoot $RepoRoot -IssueKey $localTicket }
                    catch { $localChange = $null }
                    if ($localChange -and (Test-Path -LiteralPath (Join-Path $RepoRoot "openspec/changes/$localChange"))) {
                        $localRepoMap = Obtener-RepositoriosDocumentacionLocal -RepoRoot $RepoRoot -ChangeName $localChange -IssueKey $localTicket
                    }
                }
                $localReport = Invocar-ValidadorDocumentacionLocal -RepoRoot $RepoRoot -ConfigPath $localConfig -RepoMap $localRepoMap
                Write-Output ('Local documentation report: ' + $localReport.reportPath + '; cached=' + $localReport.cached)
            }
            catch { $findings += New-PromptReviewFinding -Severity 'BLOCKER' -Code 'DOC_LOCAL_FAILED' -Message $_.Exception.Message -Expected 'Contrato documental local vigente y sin pendientes.' -Evidence $localConfig }
        }
        $reportPath = Write-DocsReviewReport -RepoRoot $RepoRoot -DocsPath $docsPath -StandardSource $standardSource -Findings $findings
        $blockers = @($findings | Where-Object { $_.severity -eq "BLOCKER" }).Count
        $majors = @($findings | Where-Object { $_.severity -eq "MAJOR" }).Count

        if ($blockers -eq 0) {
            Write-Output "PASS docs-review"
            Write-Output "Docs: $docsPath"
            Write-Output "Report: $reportPath"
            if ($majors -gt 0) {
                Write-Output "Major findings: $majors"
            }
            exit 0
        }

        Write-Output "FAIL docs-review"
        Write-Output "Docs: $docsPath"
        Write-Output "Report: $reportPath"
        foreach ($finding in $findings) {
            Write-Output ("[{0}] {1}: {2}" -f $finding.severity, $finding.code, $finding.message)
        }
        exit 1
    }
    catch {
        $reportDir = Join-Path $RepoRoot "Tools\jira-open\.opsxj\reports"
        New-Item -ItemType Directory -Path $reportDir -Force | Out-Null
        $reportPath = Join-Path $reportDir "docs-review-report.json"
        [pscustomobject]@{
            reviewedAtUtc = (Get-Date).ToUniversalTime().ToString("o")
            docsInput = $DocsInput
            standardSource = $standardSource
            status = "error"
            error = $_.Exception.Message
        } | ConvertTo-Json -Depth 6 | Set-Content -Path $reportPath -NoNewline

        Write-Output "ERROR docs-review"
        Write-Output "Docs: $DocsInput"
        Write-Output "Report: $reportPath"
        Write-Output $_.Exception.Message
        exit 2
    }
}

function Invoke-DocsReviewAdvisory {
    param(
        [string]$RepoRoot,
        [string]$IssueKey,
        [string]$FlowName,
        [string]$Mode = "legacy"
    )

    $standardSource = "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md"
    $standardPath = Join-Path $RepoRoot $standardSource

    try {
        if (-not (Test-Path -LiteralPath $standardPath)) {
            Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "docs_review" -Status "warning" -Message "Documentation review skipped because the enterprise standard was not found." -Data @{ standardSource = $standardSource } -Mode $Mode
            Write-Output "Docs review skipped: standard not found."
            return
        }

        $docsPath = Resolve-DocsReviewInput -RepoRoot $RepoRoot -DocsInput $IssueKey
        $findings = @(Test-DocsReview -DocsPath $docsPath)
        $reportPath = Write-DocsReviewReport -RepoRoot $RepoRoot -DocsPath $docsPath -StandardSource $standardSource -Findings $findings
        $blockers = @($findings | Where-Object { $_.severity -eq "BLOCKER" }).Count
        $majors = @($findings | Where-Object { $_.severity -eq "MAJOR" }).Count
        $status = if ($blockers -gt 0) { "warning" } else { "ok" }
        $message = if ($blockers -gt 0) { "Technical documentation review found blockers." } else { "Technical documentation review passed." }

        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "docs_review" -Status $status -Message $message -Data @{ flow = $FlowName; docsPath = $docsPath; report = $reportPath; blockers = $blockers; majors = $majors } -Mode $Mode
        Write-Output ("Docs review advisory: blockers={0}, majors={1}, report={2}" -f $blockers, $majors, $reportPath)
    }
    catch {
        Write-OpsxjLog -RepoRoot $RepoRoot -IssueKey $IssueKey -Step "docs_review" -Status "warning" -Message "Documentation review skipped or incomplete." -Data @{ flow = $FlowName; error = $_.Exception.Message } -Mode $Mode
        Write-Output ("Docs review advisory skipped: {0}" -f $_.Exception.Message)
    }
}

function Get-JiraPendingJql {
    param(
        [string]$Scope
    )

    $trimmed = [string]$Scope
    if ($null -eq $trimmed) { $trimmed = "" }
    $trimmed = $trimmed.Trim()

    if ($trimmed -like "jql:*") {
        $rawJql = $trimmed.Substring(4).Trim()
        if ([string]::IsNullOrWhiteSpace($rawJql)) {
            throw "Custom JQL cannot be empty. Use 'jql:<query>'."
        }
        return $rawJql
    }

    $projectKey = ""
    if ($trimmed -match "^[A-Za-z]+-\d+$") {
        $projectKey = ($trimmed.Split("-")[0]).ToUpperInvariant()
    }
    elseif ($trimmed -match "^[A-Za-z][A-Za-z0-9_]*$") {
        $projectKey = $trimmed.ToUpperInvariant()
    }
    else {
        $toolConfig = Get-ToolConfig
        $projectKey = [string]$toolConfig.jiraProjectKey
    }

    if ([string]::IsNullOrWhiteSpace($projectKey)) {
        throw "Project key is required. Pass <PROJECT_KEY>, <ISSUE-KEY>, or set JIRA_PROJECT_KEY."
    }

    return "project = $projectKey AND statusCategory != Done ORDER BY updated DESC"
}

function Invoke-JiraPending {
    param(
        [string]$Scope
    )

    $ctx = Get-JiraAuthContext
    $jql = Get-JiraPendingJql -Scope $Scope
    $encodedJql = [System.Uri]::EscapeDataString($jql)
    $fields = [System.Uri]::EscapeDataString("summary,status,assignee,updated")
    $uri = "$($ctx.baseUrl)/rest/api/3/search/jql?jql=$encodedJql&fields=$fields&maxResults=50"

    $response = Invoke-JiraRestMethod -Method "Get" -Uri $uri -Headers $ctx.headers -Body ""
    $issues = @($response.issues)

    Write-Output ("Pending Jira issues: {0}" -f $issues.Count)
    if ($issues.Count -eq 0) {
        Write-Output "No pending issues found for the selected scope."
        return
    }

    foreach ($issue in $issues) {
        $key = [string]$issue.key
        $status = [string]$issue.fields.status.name
        $summary = [string]$issue.fields.summary
        $assignee = ""
        if ($issue.fields.assignee -and $issue.fields.assignee.displayName) {
            $assignee = [string]$issue.fields.assignee.displayName
        }
        if ([string]::IsNullOrWhiteSpace($assignee)) {
            $assignee = "unassigned"
        }
        $updated = [string]$issue.fields.updated

        Write-Output ("- {0} | {1} | {2} | assignee: {3} | updated: {4}" -f $key, $status, $summary, $assignee, $updated)
    }
}

function Invoke-JiraDone {
    param(
        [string]$IssueKey
    )

    if ($IssueKey -notmatch "^[A-Za-z]+-\d+$") {
        throw "Issue key must match format ABC-123."
    }

    $normalized = $IssueKey.ToUpperInvariant()
    $issue = Get-JiraIssueData -IssueKey $normalized
    Assert-IssueHasText -Issue $issue

    $coordinatorRoot = Get-RepoRoot
    if (Test-Path -LiteralPath (Join-Path $coordinatorRoot "Tools/jira-open/local-delivery.cjs")) {
        Invoke-LocalDeliveryCheckpoint -RepoRoot $coordinatorRoot -IssueKey $normalized -Stage final -Operation close-check | Out-Null
    }
    else {
        $associatedStates = @(Get-ChildItem -LiteralPath (Join-Path $coordinatorRoot "openspec/changes") -Filter orchestration-state.json -Recurse -ErrorAction SilentlyContinue | Where-Object { $_.FullName -match ([regex]::Escape($normalized) + '(?:-|[\\/])') })
        if ($associatedStates.Count -gt 0) { throw "OPSXJ_LOCAL_DELIVERY_HELPER_UNAVAILABLE: cannot close an orchestrated change without verifying local delivery." }
    }

    $doneState = Set-JiraIssueToDone -IssueKey $normalized
    Write-Output "Jira issue transitioned: $normalized -> $doneState"
}

if ($Command -eq 'jira-batch') {
    $previousBatchContext = $env:OPSXJ_BATCH_AUTH_CONTEXT
    try {
        if ($BatchArguments.Count -gt 0 -and $BatchArguments -notcontains '--help') {
            $batchContext = Get-JiraAuthContext
            $batchContext.root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
            $batchContext.project = (Get-ToolConfig).jiraProjectKey
            $batchContext.callerDirectory = if ($env:INIT_CWD) { $env:INIT_CWD } else { (Get-Location).Path }
            $env:OPSXJ_BATCH_AUTH_CONTEXT = $batchContext | ConvertTo-Json -Depth 5 -Compress
        }
        & node (Join-Path $PSScriptRoot 'jira-batch-cli.cjs') @BatchArguments
        $batchExitCode = $LASTEXITCODE
    }
    finally { $env:OPSXJ_BATCH_AUTH_CONTEXT = $previousBatchContext }
    exit $batchExitCode
}

$repoRoot = Get-RepoRoot
$executionMode = Get-ExecutionMode -NonInteractive:$NonInteractive
$lockIssueKey = $null
if (-not [string]::IsNullOrWhiteSpace($IssueOrChange) -and $IssueOrChange -match "^[A-Za-z]+-\d+$") {
    $lockIssueKey = $IssueOrChange.ToUpperInvariant()
}
elseif ($Command -eq "archive" -and -not [string]::IsNullOrWhiteSpace($IssueOrChange)) {
    $lockIssueKey = Get-IssueKeyFromChangeName -ChangeName $IssueOrChange
}
if ([string]::IsNullOrWhiteSpace($lockIssueKey)) {
    if ([string]::IsNullOrWhiteSpace($IssueOrChange)) {
        $lockIssueKey = "OPSXJ-DOCTOR"
    }
    else {
        $lockIssueKey = "OPSXJ-" + (($IssueOrChange -replace "[^A-Za-z0-9]+", "-").Trim("-")).ToUpperInvariant()
    }
}

$usesIssueLock = ($Command -ne "orchestrate:status")
if ($usesIssueLock) {
    Acquire-IssueLock -RepoRoot $repoRoot -IssueKey $lockIssueKey
}
try {
    Invoke-Preflight -RepoRoot $repoRoot -CommandName $Command -IssueOrChange $IssueOrChange -Mode $executionMode
    if (-not ($Command -in @("orchestrate:status", "orchestrate:local-delivery") -and $Output -eq "json")) {
        Write-CodexAgentHint -CommandName $Command -IssueOrChange $IssueOrChange
    }

    if ($Command -eq "new") {
        if ($SkipJira) {
            throw "Policy enforced: -SkipJira is not allowed in opsxj:new."
        }
        Invoke-New -RepoRoot $repoRoot -IssueKey $IssueOrChange -SelectRepos:$SelectRepos -Reopen:$Reopen -Mode $executionMode
    }
    elseif ($Command -eq "orchestrate:new") {
        if ($SkipJira) {
            throw "Policy enforced: -SkipJira is not allowed in opsxj:orchestrate:new."
        }
        Invoke-OrchestrateNew -RepoRoot $repoRoot -IssueKey $IssueOrChange -SelectRepos:$SelectRepos -Reopen:$Reopen -Mode $executionMode
    }
    elseif ($Command -eq "orchestrate:local-delivery") {
        $delivery = Invoke-LocalDeliveryCheckpoint -RepoRoot $repoRoot -IssueKey $IssueOrChange -Stage $Stage -Operation deliver
        if ($Output -eq "json") { $delivery | ConvertTo-Json -Depth 12 }
        else { Write-Output ("Local delivery: {0} ({1}) for {2}" -f $delivery.state, $Stage, $IssueOrChange) }
    }
    elseif ($Command -eq "orchestrate:publish") {
        if ($SkipJira) {
            throw "Policy enforced: -SkipJira is not allowed in opsxj:orchestrate:publish."
        }
        Invoke-OrchestratePublish -RepoRoot $repoRoot -IssueKey $IssueOrChange -SelectRepos:$SelectRepos -ForceIncompleteTasks:$ForceIncompleteTasks -RequireValidationEvidence:$RequireValidationEvidence -TemporaryPublicRepos:$TemporaryPublicRepos -Resume:$Resume -AutoMerge:$AutoMerge -MeasurePublish:$MeasurePublish -MeasurePublishCi:$MeasurePublishCi -Output $Output -Mode $executionMode
    }
    elseif ($Command -eq "orchestrate:status") {
        Invoke-OrchestrateStatus -RepoRoot $repoRoot -IssueOrChange $IssueOrChange -Output $Output
    }
    elseif ($Command -eq "validation:evidence") {
        $effectiveIssueKey = if (-not [string]::IsNullOrWhiteSpace($IssueKey)) { $IssueKey } else { $IssueOrChange }
        Invoke-ValidationEvidence -RepoRoot $repoRoot -IssueKey $effectiveIssueKey -Type $Type -Scope $Scope -Status $Status -Source $Source
    }
    elseif ($Command -eq "orchestrate:status") {
        Invoke-OrchestrateStatus -RepoRoot $repoRoot -IssueOrChange $IssueOrChange -Output $Output
    }
    elseif ($Command -eq "archive") {
        Invoke-Archive -RepoRoot $repoRoot -IssueOrChange $IssueOrChange -Yes:$Yes -SkipSpecs:$SkipSpecs -NoValidate:$NoValidate -SkipJira:$SkipJira -ForceIncompleteTasks:$ForceIncompleteTasks -Mode $executionMode
    }
    elseif ($Command -eq "orchestrate:archive") {
        Invoke-OrchestrateArchive -RepoRoot $repoRoot -IssueOrChange $IssueOrChange -Yes:$Yes -SkipSpecs:$SkipSpecs -NoValidate:$NoValidate -SkipJira:$SkipJira -ForceIncompleteTasks:$ForceIncompleteTasks -Resume:$Resume -AutoMerge:$AutoMerge -Finalize:$Finalize -TemporaryPublicRepos:$TemporaryPublicRepos -Mode $executionMode
    }
    elseif ($Command -eq "jira-done") {
        Invoke-JiraDone -IssueKey $IssueOrChange
    }
    elseif ($Command -eq "jira-blocked") {
        if ([string]::IsNullOrWhiteSpace($IssueOrChange)) { throw "Issue key is required for jira-blocked." }
        $newState = Set-JiraIssueToBlocked -IssueKey $IssueOrChange
        Write-Output "Jira issue $IssueOrChange transitioned to $newState."
    }
    elseif ($Command -eq "jira-review") {
        if ([string]::IsNullOrWhiteSpace($IssueOrChange)) { throw "Issue key is required for jira-review." }
        $newState = Set-JiraIssueToReview -IssueKey $IssueOrChange
        Write-Output "Jira issue $IssueOrChange transitioned to $newState."
    }
    elseif ($Command -eq "jira-pending") {
        Invoke-JiraPending -Scope $IssueOrChange
    }
    elseif ($Command -eq "prompt-review") {
        Invoke-PromptReview -RepoRoot $repoRoot -PromptInput $IssueOrChange
    }
    elseif ($Command -eq "docs-review") {
        Invoke-DocsReview -RepoRoot $repoRoot -DocsInput $IssueOrChange
    }
    elseif ($Command -eq "doctor") {
        Invoke-Doctor -RepoRoot $repoRoot -IssueOrChange $IssueOrChange -Mode $executionMode
    }
}
finally {
    if ($usesIssueLock) {
        Release-IssueLock
    }
}

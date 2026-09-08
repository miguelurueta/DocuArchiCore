param(
    [string]$MetadataPath = ".opsxj/pr-validation.json",
    [string]$EventName = $env:GITHUB_EVENT_NAME,
    [string]$RefName = $env:GITHUB_REF_NAME,
    [string]$ChangedRepo = "",
    [string[]]$ChangedFiles = @(),
    [string]$ChangedFilesPath = "",
    [string]$RangeAvailable = "",
    [string]$ManifestPath = "",
    [string]$BaseSha = "",
    [string]$HeadSha = "",
    [string[]]$PostSnapshotChangedFiles = @(),
    [string]$PostSnapshotChangedFilesPath = "",
    [string]$AttestationPath = "",
    [switch]$ArchiveEvidence,
    [string]$Output = "json",
    [string]$GithubOutputPath = $env:GITHUB_OUTPUT
)

$ErrorActionPreference = "Stop"

function ConvertTo-BoolValue {
    param(
        [object]$Value,
        [string]$Name
    )

    if ($Value -is [bool]) {
        return [bool]$Value
    }

    $text = [string]$Value
    if ([string]::IsNullOrWhiteSpace($text)) {
        return $false
    }

    switch ($text.Trim().ToLowerInvariant()) {
        "true" { return $true }
        "1" { return $true }
        "yes" { return $true }
        "false" { return $false }
        "0" { return $false }
        "no" { return $false }
        default { throw "Invalid boolean '$Name'." }
    }
}

function New-ValidationError {
    param([string]$Message)
    throw "Invalid .opsxj/pr-validation.json: $Message"
}

function Get-BuildTargetForRepo {
    param([string]$Repo)

    switch ($Repo) {
        "DocuArchiCore" { return "DocuArchiCore.sln" }
        "DocuArchi.Api" { return "..\DocuArchi.Api\DocuArchi.Api.csproj" }
        "DocuArchiCore.Abstractions" { return "..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj" }
        "MiApp.DTOs" { return "..\MiApp.DTOs\MiApp.DTOs.csproj" }
        "MiApp.Models" { return "..\MiApp.Models\MiApp.Models.csproj" }
        "MiApp.Repository" { return "..\MiApp.Repository\MiApp.Repository.csproj" }
        "MiApp.Services" { return "..\MiApp.Services\MiApp.Services.csproj" }
        default { return "" }
    }
}

function Get-IncomingChangeDecision {
    param(
        [string[]]$ChangedFiles,
        [string]$ChangedFilesPath,
        [string]$RangeAvailable
    )

    $files = New-Object System.Collections.Generic.List[string]
    foreach ($file in @($ChangedFiles)) {
        $value = ([string]$file).Trim().Replace("\\", "/")
        if (-not [string]::IsNullOrWhiteSpace($value)) { [void]$files.Add($value) }
    }
    if (-not [string]::IsNullOrWhiteSpace($ChangedFilesPath) -and (Test-Path -LiteralPath $ChangedFilesPath)) {
        foreach ($file in @(Get-Content -LiteralPath $ChangedFilesPath)) {
            $value = ([string]$file).Trim().Replace("\\", "/")
            if (-not [string]::IsNullOrWhiteSpace($value)) { [void]$files.Add($value) }
        }
    }

    $rangeKnown = ConvertTo-BoolValue -Value $RangeAvailable -Name "RangeAvailable"
    if (-not $rangeKnown -or $files.Count -eq 0) {
        return [pscustomobject]@{ mode = "full_reconstruct"; reason = "incoming_range_unavailable"; rangeReliable = $false; files = @($files.ToArray()) }
    }

    $hasTooling = $false
    foreach ($file in @($files.ToArray())) {
        # The manifest, topology reconstruction and workflows can change what is
        # compiled. They are never eligible for a lightweight skip.
        if ($file -match "(^|/)build-manifest\.json$" -or
            $file -match "^(Tools/jira-open/(workspace-reconstruct|multirepo-manifest)\.ps1|\.github/workflows/(multirepo-backend-build|reusable-multirepo-backend-build)\.yml)$" -or
            $file -match "^(global\.json|NuGet\.config|Directory\.Build\.(props|targets)|Directory\.Packages\.props|packages\.lock\.json)$" -or
            $file -match "\.(cs|csproj|sln|props|targets)$") {
            return [pscustomobject]@{ mode = "full_reconstruct"; reason = "incoming_build_relevant_change"; rangeReliable = $true; files = @($files.ToArray()) }
        }
        if ($file -like "Tools/jira-open/*") {
            $hasTooling = $true
            continue
        }
        if ($file -like "Docs/*" -or $file -like "docs/*" -or $file -like "openspec/*" -or $file -match "\.(md|png|jpg|jpeg|gif|svg|pdf|drawio)$") {
            continue
        }
        return [pscustomobject]@{ mode = "full_reconstruct"; reason = "incoming_unclassified_change"; rangeReliable = $true; files = @($files.ToArray()) }
    }

    if ($hasTooling) {
        return [pscustomobject]@{ mode = "fast_check"; reason = "incoming_opsxj_tooling_only"; rangeReliable = $true; files = @($files.ToArray()) }
    }
    return [pscustomobject]@{ mode = "docs_only"; reason = "incoming_docs_or_evidence_only"; rangeReliable = $true; files = @($files.ToArray()) }
}

function Get-ValidationDecision {
    param(
        [string]$MetadataPath,
        [string]$EventName,
        [string]$RefName,
        [string]$ChangedRepo
    )

    $allowedStrategies = @("docs_only", "single_repo", "multi_repo_independent", "multi_repo_compatible_sequence", "multi_repo_breaking_sequence")
    $allowedPrTypes = @("coordinator", "bridge", "consumer", "cleanup", "implementation", "final_integration", "documentation")
    $allowedModes = @("docs_only", "fast_check", "repo_build", "architecture_guard", "full_reconstruct")
    $allowedGuards = @("models_no_storage_dtos", "program_no_storage_di", "no_project_reference_missing")

    $isPushMain = ([string]$EventName -eq "push" -and ([string]$RefName -eq "main" -or [string]$env:GITHUB_REF -eq "refs/heads/main"))
    $incoming = Get-IncomingChangeDecision -ChangedFiles $ChangedFiles -ChangedFilesPath $ChangedFilesPath -RangeAvailable $RangeAvailable

    if (-not (Test-Path -LiteralPath $MetadataPath)) {
        $repo = if ([string]::IsNullOrWhiteSpace($ChangedRepo)) { "" } else { $ChangedRepo }
        return [pscustomobject]@{
            metadata_found = $false
            strategy = ""
            repo = $repo
            pr_type = ""
            validation_mode = [string]$incoming.mode
            final_integration = $false
            full_reconstruct_required = ([string]$incoming.mode -eq "full_reconstruct")
            effective_validation_mode = [string]$incoming.mode
            reason = [string]$incoming.reason
            build_target = Get-BuildTargetForRepo -Repo $repo
            guards = @()
            incoming_range_reliable = [bool]$incoming.rangeReliable
            changed_files = @($incoming.files)
        }
    }

    $metadata = $null
    try {
        $metadata = Get-Content -LiteralPath $MetadataPath -Raw | ConvertFrom-Json
    }
    catch {
        New-ValidationError "JSON parse failed."
    }

    $strategy = ([string]$metadata.strategy).Trim()
    $repo = ([string]$metadata.repo).Trim()
    $prType = ([string]$metadata.prType).Trim()
    $validationMode = ([string]$metadata.validationMode).Trim()
    $finalIntegration = ConvertTo-BoolValue -Value $metadata.finalIntegration -Name "finalIntegration"
    $fullReconstructRequired = ConvertTo-BoolValue -Value $metadata.fullReconstructRequired -Name "fullReconstructRequired"

    if ($allowedStrategies -notcontains $strategy) {
        New-ValidationError "Unsupported strategy '$strategy'."
    }
    if ([string]::IsNullOrWhiteSpace($repo)) {
        New-ValidationError "Missing repo."
    }
    if ($allowedPrTypes -notcontains $prType) {
        New-ValidationError "Unsupported prType '$prType'."
    }
    if ($allowedModes -notcontains $validationMode) {
        New-ValidationError "Unsupported validationMode '$validationMode'."
    }

    $guards = @()
    if ($null -ne $metadata.guards) {
        foreach ($guard in @($metadata.guards)) {
            $guardName = ([string]$guard).Trim()
            if ([string]::IsNullOrWhiteSpace($guardName)) { continue }
            if ($allowedGuards -notcontains $guardName) {
                New-ValidationError "Unsupported guard '$guardName'."
            }
            $guards += $guardName
        }
    }

    $effectiveMode = [string]$incoming.mode
    $reason = [string]$incoming.reason
    if (-not [bool]$incoming.rangeReliable) {
        $effectiveMode = "full_reconstruct"
        $reason = "incoming_range_unavailable"
    }
    elseif ($effectiveMode -eq "full_reconstruct") {
        $reason = [string]$incoming.reason
    }

    return [pscustomobject]@{
        metadata_found = $true
        strategy = $strategy
        repo = $repo
        pr_type = $prType
        validation_mode = $validationMode
        final_integration = $finalIntegration
        full_reconstruct_required = $fullReconstructRequired
        effective_validation_mode = $effectiveMode
        reason = $reason
        build_target = Get-BuildTargetForRepo -Repo $repo
        guards = @($guards)
        incoming_range_reliable = [bool]$incoming.rangeReliable
        changed_files = @($incoming.files)
    }
}

if (-not [string]::IsNullOrWhiteSpace($ManifestPath)) {
    $planScript = Join-Path $PSScriptRoot "ci-validation-plan.ps1"
    $planEventName = if ([string]::IsNullOrWhiteSpace($EventName)) { "pull_request" } else { $EventName }
    $arguments = @(
        "-NoProfile",
        "-ExecutionPolicy", "Bypass",
        "-File", $planScript,
        "-ManifestPath", $ManifestPath,
        "-BaseSha", $BaseSha,
        "-HeadSha", $HeadSha,
        "-EventName", $planEventName,
        "-Output", $Output
    )
    if (@($ChangedFiles).Count -gt 0) { $arguments += @("-FullChangedFiles", @($ChangedFiles)) }
    if (-not [string]::IsNullOrWhiteSpace($ChangedFilesPath)) { $arguments += @("-FullChangedFilesPath", $ChangedFilesPath) }
    if (@($PostSnapshotChangedFiles).Count -gt 0) { $arguments += @("-PostSnapshotChangedFiles", @($PostSnapshotChangedFiles)) }
    if (-not [string]::IsNullOrWhiteSpace($PostSnapshotChangedFilesPath)) { $arguments += @("-PostSnapshotChangedFilesPath", $PostSnapshotChangedFilesPath) }
    if (-not [string]::IsNullOrWhiteSpace($AttestationPath)) { $arguments += @("-AttestationPath", $AttestationPath) }
    if ($ArchiveEvidence) { $arguments += "-ArchiveEvidence" }
    if ($Output -eq "github") { $arguments += @("-GithubOutputPath", $GithubOutputPath) }

    & powershell @arguments
    exit $LASTEXITCODE
}

$decision = Get-ValidationDecision -MetadataPath $MetadataPath -EventName $EventName -RefName $RefName -ChangedRepo $ChangedRepo

if ($Output -eq "github") {
    if ([string]::IsNullOrWhiteSpace($GithubOutputPath)) {
        throw "GITHUB_OUTPUT is not available."
    }

    $lines = @(
        "metadata_found=$($decision.metadata_found.ToString().ToLowerInvariant())",
        "strategy=$($decision.strategy)",
        "repo=$($decision.repo)",
        "pr_type=$($decision.pr_type)",
        "validation_mode=$($decision.validation_mode)",
        "final_integration=$($decision.final_integration.ToString().ToLowerInvariant())",
        "full_reconstruct_required=$($decision.full_reconstruct_required.ToString().ToLowerInvariant())",
        "effective_validation_mode=$($decision.effective_validation_mode)",
        "reason=$($decision.reason)",
        "build_target=$($decision.build_target)",
        "guards=$(@($decision.guards) -join ',')"
        "incoming_range_reliable=$($decision.incoming_range_reliable.ToString().ToLowerInvariant())"
        "changed_files_count=$(@($decision.changed_files).Count)"
    )
    $utf8NoBom = [System.Text.UTF8Encoding]::new($false)
    $content = ($lines -join [Environment]::NewLine) + [Environment]::NewLine
    [System.IO.File]::AppendAllText($GithubOutputPath, $content, $utf8NoBom)
}
else {
    $decision | ConvertTo-Json -Depth 8
}

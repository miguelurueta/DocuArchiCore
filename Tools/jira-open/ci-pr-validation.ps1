param(
    [string]$MetadataPath = ".opsxj/pr-validation.json",
    [string]$EventName = $env:GITHUB_EVENT_NAME,
    [string]$RefName = $env:GITHUB_REF_NAME,
    [string]$ChangedRepo = "",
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

    if (-not (Test-Path -LiteralPath $MetadataPath)) {
        $repo = if ([string]::IsNullOrWhiteSpace($ChangedRepo)) { "" } else { $ChangedRepo }
        return [pscustomobject]@{
            metadata_found = $false
            strategy = ""
            repo = $repo
            pr_type = ""
            validation_mode = "full_reconstruct"
            final_integration = $false
            full_reconstruct_required = $true
            effective_validation_mode = "full_reconstruct"
            reason = if ($isPushMain) { "push_main" } else { "metadata_missing_current_behavior" }
            build_target = Get-BuildTargetForRepo -Repo $repo
            guards = @()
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

    $effectiveMode = $validationMode
    $reason = "metadata_validation_mode"
    if ($isPushMain) {
        $effectiveMode = "full_reconstruct"
        $reason = "push_main"
    }
    elseif ($finalIntegration -or $fullReconstructRequired) {
        $effectiveMode = "full_reconstruct"
        $reason = "final_integration_or_full_reconstruct_required"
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
    }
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
    )
    $utf8NoBom = [System.Text.UTF8Encoding]::new($false)
    $content = ($lines -join [Environment]::NewLine) + [Environment]::NewLine
    [System.IO.File]::AppendAllText($GithubOutputPath, $content, $utf8NoBom)
}
else {
    $decision | ConvertTo-Json -Depth 8
}

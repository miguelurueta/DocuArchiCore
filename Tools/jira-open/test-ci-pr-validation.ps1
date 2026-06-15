$ErrorActionPreference = "Stop"

function Assert-Equals {
    param(
        [object]$Actual,
        [object]$Expected,
        [string]$Message
    )

    if ($Actual -ne $Expected) {
        throw "$Message Expected '$Expected'. Actual '$Actual'."
    }
}

function Assert-Contains {
    param(
        [string]$Value,
        [string]$Expected
    )

    if (-not $Value.Contains($Expected)) {
        throw "Expected output to contain '$Expected'. Actual: $Value"
    }
}

function Invoke-Decision {
    param(
        [string]$MetadataPath,
        [string]$EventName = "pull_request",
        [string]$RefName = "feature",
        [string]$ChangedRepo = "DocuArchiCore"
    )

    $scriptPath = Join-Path $PSScriptRoot "ci-pr-validation.ps1"
    $json = & powershell -NoProfile -ExecutionPolicy Bypass -File $scriptPath -MetadataPath $MetadataPath -EventName $EventName -RefName $RefName -ChangedRepo $ChangedRepo
    if ($LASTEXITCODE -ne 0) {
        throw "ci-pr-validation.ps1 failed unexpectedly. $json"
    }
    return ($json | ConvertFrom-Json)
}

function Invoke-ExpectedFailure {
    param(
        [string]$MetadataPath,
        [string]$EventName = "pull_request",
        [string]$RefName = "feature",
        [string]$ChangedRepo = "DocuArchiCore"
    )

    $scriptPath = Join-Path $PSScriptRoot "ci-pr-validation.ps1"
    $previousEap = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    try {
        try {
            return (& powershell -NoProfile -ExecutionPolicy Bypass -File $scriptPath -MetadataPath $MetadataPath -EventName $EventName -RefName $RefName -ChangedRepo $ChangedRepo 2>&1 | Out-String)
        }
        catch {
            return ($_.Exception.Message | Out-String)
        }
    }
    finally {
        $ErrorActionPreference = $previousEap
    }
}

function Write-Metadata {
    param(
        [string]$Path,
        [string]$ValidationMode,
        [string]$Repo = "MiApp.Models",
        [string]$PrType = "implementation",
        [bool]$FinalIntegration = $false,
        [bool]$FullReconstructRequired = $false,
        [string[]]$Guards = @()
    )

    $payload = [ordered]@{
        strategy = "multi_repo_compatible_sequence"
        repo = $Repo
        prType = $PrType
        validationMode = $ValidationMode
        finalIntegration = $FinalIntegration
        fullReconstructRequired = $FullReconstructRequired
    }
    if ($Guards.Count -gt 0) {
        $payload.guards = @($Guards)
    }

    $payload | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $Path -NoNewline
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-ci-pr-validation-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $missingPath = Join-Path $tempRoot "missing.json"
    $missingDecision = Invoke-Decision -MetadataPath $missingPath -ChangedRepo "DocuArchiCore"
    Assert-Equals -Actual ([bool]$missingDecision.metadata_found) -Expected $false -Message "Metadata missing should be reported."
    Assert-Equals -Actual ([string]$missingDecision.effective_validation_mode) -Expected "full_reconstruct" -Message "Missing metadata must keep current behavior."

    $invalidPath = Join-Path $tempRoot "invalid.json"
    Set-Content -LiteralPath $invalidPath -Value "{ not-json" -NoNewline
    $invalidOutput = Invoke-ExpectedFailure -MetadataPath $invalidPath
    Assert-Contains -Value $invalidOutput -Expected "Invalid .opsxj/pr-validation.json"

    $docsPath = Join-Path $tempRoot "docs.json"
    Write-Metadata -Path $docsPath -ValidationMode "docs_only" -Repo "DocuArchiCore" -PrType "documentation"
    $docsDecision = Invoke-Decision -MetadataPath $docsPath
    Assert-Equals -Actual ([string]$docsDecision.effective_validation_mode) -Expected "docs_only" -Message "docs_only should remain docs_only for PR."

    $repoBuildPath = Join-Path $tempRoot "repo-build.json"
    Write-Metadata -Path $repoBuildPath -ValidationMode "repo_build" -Repo "MiApp.Services"
    $repoBuildDecision = Invoke-Decision -MetadataPath $repoBuildPath
    Assert-Equals -Actual ([string]$repoBuildDecision.effective_validation_mode) -Expected "repo_build" -Message "repo_build should remain repo_build for PR."
    Assert-Equals -Actual ([string]$repoBuildDecision.build_target) -Expected "..\MiApp.Services\MiApp.Services.csproj" -Message "repo_build target mismatch."

    $guardPath = Join-Path $tempRoot "guard.json"
    Write-Metadata -Path $guardPath -ValidationMode "architecture_guard" -Repo "MiApp.Models" -PrType "cleanup" -Guards @("models_no_storage_dtos")
    $guardDecision = Invoke-Decision -MetadataPath $guardPath
    Assert-Equals -Actual ([string]$guardDecision.effective_validation_mode) -Expected "architecture_guard" -Message "architecture_guard should remain architecture_guard for PR."
    Assert-Equals -Actual ([string]@($guardDecision.guards)[0]) -Expected "models_no_storage_dtos" -Message "Guard allowlist output mismatch."

    $unknownGuardPath = Join-Path $tempRoot "unknown-guard.json"
    Write-Metadata -Path $unknownGuardPath -ValidationMode "architecture_guard" -Repo "MiApp.Models" -PrType "cleanup" -Guards @("Invoke-Anything")
    $unknownGuardOutput = Invoke-ExpectedFailure -MetadataPath $unknownGuardPath
    Assert-Contains -Value $unknownGuardOutput -Expected "Unsupported guard"

    $finalPath = Join-Path $tempRoot "final.json"
    Write-Metadata -Path $finalPath -ValidationMode "repo_build" -Repo "DocuArchiCore" -PrType "final_integration" -FinalIntegration $true
    $finalDecision = Invoke-Decision -MetadataPath $finalPath
    Assert-Equals -Actual ([string]$finalDecision.effective_validation_mode) -Expected "full_reconstruct" -Message "finalIntegration must force full_reconstruct."

    $pushPath = Join-Path $tempRoot "push.json"
    Write-Metadata -Path $pushPath -ValidationMode "docs_only" -Repo "DocuArchiCore" -PrType "documentation"
    $pushDecision = Invoke-Decision -MetadataPath $pushPath -EventName "push" -RefName "main"
    Assert-Equals -Actual ([string]$pushDecision.effective_validation_mode) -Expected "full_reconstruct" -Message "push main must force full_reconstruct."

    Write-Output "PASS: ci-pr-validation metadata decision rules."
}
finally {
    Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
}

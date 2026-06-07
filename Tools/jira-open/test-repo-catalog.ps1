$ErrorActionPreference = "Stop"

function Add-Failure {
    param(
        [System.Collections.Generic.List[string]]$Failures,
        [string]$Message
    )

    $Failures.Add($Message) | Out-Null
}

function Has-Property {
    param(
        [object]$Object,
        [string]$Name
    )

    return $null -ne $Object -and $Object.PSObject.Properties.Name -contains $Name
}

$failures = [System.Collections.Generic.List[string]]::new()
$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$catalogPath = Join-Path $repoRoot "openspec\context\repo-catalog.json"

if (-not (Test-Path -LiteralPath $catalogPath)) {
    Add-Failure $failures "Missing catalog: openspec/context/repo-catalog.json"
}

$raw = ""
$catalog = $null
if ($failures.Count -eq 0) {
    $raw = Get-Content -LiteralPath $catalogPath -Raw
    try {
        $catalog = $raw | ConvertFrom-Json
    }
    catch {
        Add-Failure $failures "Catalog is not valid JSON. $($_.Exception.Message)"
    }
}

if ($null -ne $catalog) {
    foreach ($field in @("schemaVersion", "catalogVersion", "workspace", "repos", "allowedProjectReferences")) {
        if (-not (Has-Property $catalog $field)) {
            Add-Failure $failures "Catalog missing required field: $field"
        }
    }

    if (Has-Property $catalog "workspace") {
        if ([string]$catalog.workspace.layout -ne "sibling-repositories") {
            Add-Failure $failures "workspace.layout must be sibling-repositories."
        }
        if ([string]$catalog.workspace.coordinatorRepo -ne "DocuArchiCore") {
            Add-Failure $failures "workspace.coordinatorRepo must be DocuArchiCore."
        }
        if ([string]$catalog.workspace.solution -ne "DocuArchiCore.sln") {
            Add-Failure $failures "workspace.solution must be DocuArchiCore.sln."
        }
    }

    $repos = @($catalog.repos)
    $requiredRepos = @(
        "DocuArchiCore",
        "DocuArchi.Api",
        "DocuArchiCore.Abstractions",
        "MiApp.DTOs",
        "MiApp.Models",
        "MiApp.Repository",
        "MiApp.Services",
        "DocuArchiCore.Web"
    )
    $repoNames = @($repos | ForEach-Object { [string]$_.name })

    foreach ($repoName in $requiredRepos) {
        if ($repoNames -notcontains $repoName) {
            Add-Failure $failures "Catalog missing repo: $repoName"
        }
    }

    $requiredRepoFields = @(
        "name",
        "canonicalName",
        "role",
        "relativePath",
        "remoteUrl",
        "projectFile",
        "requiredForBackendBuild",
        "optional",
        "materializeOnlyOnExplicitImpact",
        "allowedBaseBranches",
        "validationCommands"
    )

    foreach ($repo in $repos) {
        foreach ($field in $requiredRepoFields) {
            if (-not (Has-Property $repo $field)) {
                Add-Failure $failures "Repo '$($repo.name)' missing required field: $field"
            }
        }

        if ((Has-Property $repo "relativePath") -and ([string]$repo.relativePath -match "^[A-Za-z]:\\")) {
            Add-Failure $failures "Repo '$($repo.name)' uses local absolute relativePath: $($repo.relativePath)"
        }
    }

    $web = $repos | Where-Object { [string]$_.name -eq "DocuArchiCore.Web" } | Select-Object -First 1
    if ($null -eq $web) {
        Add-Failure $failures "DocuArchiCore.Web repo entry is required."
    }
    else {
        if ([bool]$web.requiredForBackendBuild -ne $false) {
            Add-Failure $failures "DocuArchiCore.Web requiredForBackendBuild must be false."
        }
        if ([bool]$web.optional -ne $true) {
            Add-Failure $failures "DocuArchiCore.Web optional must be true."
        }
        if ([bool]$web.materializeOnlyOnExplicitImpact -ne $true) {
            Add-Failure $failures "DocuArchiCore.Web materializeOnlyOnExplicitImpact must be true."
        }
    }

    $allowedReferences = @($catalog.allowedProjectReferences)
    if ($allowedReferences.Count -eq 0) {
        Add-Failure $failures "allowedProjectReferences must not be empty."
    }

    $repositoryRule = $allowedReferences | Where-Object { [string]$_.from -eq "MiApp.Repository" } | Select-Object -First 1
    if ($null -eq $repositoryRule) {
        Add-Failure $failures "allowedProjectReferences missing rule for MiApp.Repository."
    }
    elseif (@($repositoryRule.to) -contains "MiApp.Services") {
        Add-Failure $failures "MiApp.Repository must not allow MiApp.Services as a dependency."
    }

    $backendRepos = $requiredRepos | Where-Object { $_ -ne "DocuArchiCore.Web" }
    foreach ($rule in $allowedReferences) {
        if (($backendRepos -contains [string]$rule.from) -and (@($rule.to) -contains "DocuArchiCore.Web")) {
            Add-Failure $failures "Backend repo '$($rule.from)' must not allow DocuArchiCore.Web as a dependency."
        }
    }

    if ($raw -match "[A-Za-z]:\\") {
        Add-Failure $failures "Catalog contains a local absolute Windows path."
    }

    $secretPatterns = @(
        "password",
        "token",
        "secret",
        "apikey",
        "api_key",
        "bearer",
        "connectionstring",
        "connection_string",
        "privatekey",
        "private_key",
        "clientsecret",
        "client_secret"
    )
    $compactRaw = $raw.ToLowerInvariant() -replace "\s+", ""
    foreach ($pattern in $secretPatterns) {
        if ($compactRaw.Contains($pattern)) {
            Add-Failure $failures "Catalog contains secret-like text: $pattern"
        }
    }
}

if ($failures.Count -gt 0) {
    Write-Output "FAIL repo-catalog validation"
    foreach ($failure in $failures) {
        Write-Output "- $failure"
    }
    exit 1
}

Write-Output "PASS repo-catalog validation"
Write-Output "Catalog: openspec/context/repo-catalog.json"
Write-Output "Required repos declared: 8"
Write-Output "DocuArchiCore.Web optional: true"
Write-Output "MiApp.Repository -> MiApp.Services allowed: false"

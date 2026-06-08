$ErrorActionPreference = "Stop"

$RepoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$CatalogPath = Join-Path $RepoRoot "openspec\context\config-catalog.json"

function Write-TestStatus {
    param([string]$Name, [string]$Status)
    Write-Host "[$Status] $Name"
}

function Assert-True {
    param([bool]$Condition, [string]$Message)
    if (-not $Condition) {
        throw $Message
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

function Test-CatalogCase {
    param([string]$Name, [scriptblock]$Body)
    try {
        & $Body
        Write-TestStatus $Name "PASS"
    }
    catch {
        Write-TestStatus $Name "FAIL"
        throw
    }
}

Test-CatalogCase "config catalog exists and is valid JSON" {
    Assert-True (Test-Path -LiteralPath $CatalogPath) "config-catalog.json not found."
    $catalog = Get-Content -LiteralPath $CatalogPath -Raw | ConvertFrom-Json
    Assert-True ([string]$catalog.schemaVersion -eq "1.0") "Expected schemaVersion 1.0."
    Assert-True (-not [string]::IsNullOrWhiteSpace([string]$catalog.catalogVersion)) "Expected catalogVersion."
    Assert-True (@($catalog.settings).Count -gt 0) "Expected settings."
}

Test-CatalogCase "config catalog settings have required fields" {
    $catalog = Get-Content -LiteralPath $CatalogPath -Raw | ConvertFrom-Json
    foreach ($setting in @($catalog.settings)) {
        foreach ($field in @("key", "required", "secret", "category", "sources", "exampleValue", "owners")) {
            Assert-True ($setting.PSObject.Properties.Name -contains $field) "Setting '$($setting.key)' missing '$field'."
        }
    }
}

Test-CatalogCase "config catalog does not duplicate keys or env vars" {
    $catalog = Get-Content -LiteralPath $CatalogPath -Raw | ConvertFrom-Json
    $keys = @{}
    $envVars = @{}
    foreach ($setting in @($catalog.settings)) {
        $key = [string]$setting.key
        Assert-True (-not $keys.ContainsKey($key)) "Duplicate key '$key'."
        $keys[$key] = $true
        $envVar = [string]$setting.environmentVariable
        if (-not [string]::IsNullOrWhiteSpace($envVar)) {
            Assert-True (-not $envVars.ContainsKey($envVar)) "Duplicate environmentVariable '$envVar'."
            $envVars[$envVar] = $true
        }
    }
}

Test-CatalogCase "secret examples are placeholders" {
    $catalog = Get-Content -LiteralPath $CatalogPath -Raw | ConvertFrom-Json
    foreach ($setting in @($catalog.settings | Where-Object { [bool]$_.secret })) {
        Assert-True (-not (Test-UnsafeSecretValue ([string]$setting.exampleValue))) "Unsafe exampleValue for '$($setting.key)'."
    }
}

Write-Host "Config catalog tests completed."

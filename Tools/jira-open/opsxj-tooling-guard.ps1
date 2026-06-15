param(
    [string]$RequiredKey = "Maria20230126*",
    [string]$RequiredModeMarker = "opsx:explore"
)

$ErrorActionPreference = "Stop"

function Get-ChangedFiles {
    $eventName = [string]$env:GITHUB_EVENT_NAME
    $eventPath = [string]$env:GITHUB_EVENT_PATH

    if ($eventName -eq "pull_request" -and -not [string]::IsNullOrWhiteSpace([string]$env:GITHUB_BASE_REF)) {
        $baseRef = [string]$env:GITHUB_BASE_REF
        & git fetch origin $baseRef --depth=1 | Out-Null
        $lines = & git diff --name-only "origin/$baseRef...HEAD"
        return @($lines | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
    }

    if ($eventName -eq "push" -and -not [string]::IsNullOrWhiteSpace($eventPath) -and (Test-Path $eventPath)) {
        $payload = Get-Content -Raw -Path $eventPath | ConvertFrom-Json
        $before = [string]$payload.before
        $after = [string]$payload.after
        if (-not [string]::IsNullOrWhiteSpace($before) -and $before -ne "0000000000000000000000000000000000000000") {
            $lines = & git diff --name-only "$before..$after"
            return @($lines | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
        }
    }

    $fallback = & git diff --name-only "HEAD~1..HEAD" 2>$null
    return @($fallback | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
}

function Get-EvidenceText {
    $parts = New-Object System.Collections.Generic.List[string]

    $eventPath = [string]$env:GITHUB_EVENT_PATH
    $eventName = [string]$env:GITHUB_EVENT_NAME
    if (-not [string]::IsNullOrWhiteSpace($eventPath) -and (Test-Path $eventPath)) {
        $payload = Get-Content -Raw -Path $eventPath | ConvertFrom-Json
        if ($eventName -eq "pull_request" -and $payload.pull_request) {
            $parts.Add([string]$payload.pull_request.title)
            $parts.Add([string]$payload.pull_request.body)
        }
    }

    if ($eventName -eq "pull_request" -and -not [string]::IsNullOrWhiteSpace([string]$env:GITHUB_BASE_REF)) {
        $baseRef = [string]$env:GITHUB_BASE_REF
        $logs = & git log --format=%B "origin/$baseRef...HEAD"
        $parts.Add(($logs -join "`n"))
    }
    else {
        $logs = & git log -n 20 --format=%B
        $parts.Add(($logs -join "`n"))
    }

    return (($parts | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }) -join "`n")
}

function Get-RepositoryRoot {
    $root = & git rev-parse --show-toplevel 2>$null
    if ($LASTEXITCODE -eq 0 -and -not [string]::IsNullOrWhiteSpace($root)) {
        return $root.Trim()
    }

    return (Get-Location).Path
}

function Get-ToolingGovernanceEvidence {
    param([string[]]$ChangedFiles)

    $repoRoot = Get-RepositoryRoot
    $candidatePaths = New-Object System.Collections.Generic.List[string]
    foreach ($file in @($ChangedFiles)) {
        if ($file -match "^openspec[\\/]+changes[\\/]+[^\\/]+[\\/]tooling-governance\.json$") {
            [void]$candidatePaths.Add((Join-Path $repoRoot $file))
        }
    }

    $changesRoot = Join-Path $repoRoot "openspec/changes"
    if ($candidatePaths.Count -eq 0 -and (Test-Path -LiteralPath $changesRoot)) {
        $files = Get-ChildItem -Path $changesRoot -Filter "tooling-governance.json" -Recurse -File -ErrorAction SilentlyContinue
        foreach ($file in @($files)) {
            [void]$candidatePaths.Add($file.FullName)
        }
    }

    foreach ($path in @($candidatePaths)) {
        if (-not (Test-Path -LiteralPath $path)) { continue }
        try {
            $json = Get-Content -Raw -Path $path | ConvertFrom-Json
            $mode = [string]$json.mode
            $authorized = [bool]$json.authorized
            $authorizedBy = [string]$json.authorizedBy
            $reason = [string]$json.reason
            if ($authorized -and $mode.ToLowerInvariant() -eq $RequiredModeMarker.ToLowerInvariant() -and -not [string]::IsNullOrWhiteSpace($authorizedBy) -and -not [string]::IsNullOrWhiteSpace($reason)) {
                return @{
                    valid = $true
                    path = $path
                    mode = $mode
                    authorizedBy = $authorizedBy
                }
            }
        }
        catch {
            throw "Guard blocked tooling change: invalid tooling governance evidence '$path'. $($_.Exception.Message)"
        }
    }

    return @{
        valid = $false
        path = ""
    }
}

$changedFiles = Get-ChangedFiles
$toolingTouched = @($changedFiles | Where-Object { $_ -match "^Tools/jira-open/" })
if ($toolingTouched.Count -eq 0) {
    Write-Output "Guard: no changes in Tools/jira-open detected."
    exit 0
}

$evidenceText = Get-EvidenceText
$hasKey = $evidenceText -match [regex]::Escape($RequiredKey)
$hasMode = $evidenceText.ToLowerInvariant() -match [regex]::Escape($RequiredModeMarker.ToLowerInvariant())
$governanceEvidence = Get-ToolingGovernanceEvidence -ChangedFiles $changedFiles

if ($governanceEvidence.valid) {
    Write-Output "Guard passed for Tools/jira-open changes using tooling governance evidence: $($governanceEvidence.path)"
    exit 0
}

if (-not $hasMode) {
    throw "Guard blocked tooling change: include '$RequiredModeMarker' in PR/commit metadata to confirm OpenSpec explore mode."
}

if (-not $hasKey) {
    throw "Guard blocked tooling change: include authorization key '$RequiredKey' in PR/commit metadata."
}

Write-Output "Guard passed for Tools/jira-open changes."

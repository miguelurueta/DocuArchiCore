$ErrorActionPreference = "Stop"

# This fixture builds its own repository without a remote. It must not inherit
# a GitHub Actions PR context, because the guard would then legitimately try
# to fetch origin/<base> from the fixture repository.
$githubEnvironmentNames = @("GITHUB_EVENT_NAME", "GITHUB_EVENT_PATH", "GITHUB_BASE_REF")
$githubEnvironmentSnapshot = @{}
foreach ($name in $githubEnvironmentNames) {
    $githubEnvironmentSnapshot[$name] = [Environment]::GetEnvironmentVariable($name, "Process")
    Remove-Item -Path "Env:$name" -ErrorAction SilentlyContinue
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

function Invoke-ExpectedFailure {
    param([scriptblock]$ScriptBlock)

    $previousEap = $ErrorActionPreference
    $ErrorActionPreference = "Continue"
    try {
        try {
            return (& $ScriptBlock 2>&1 | Out-String)
        }
        catch {
            return ($_.Exception.Message | Out-String)
        }
    }
    finally {
        $ErrorActionPreference = $previousEap
    }
}

function Run-Git {
    param(
        [string]$RepoRoot,
        [string[]]$CliArgs
    )

    Push-Location $RepoRoot
    try {
        $previousEap = $ErrorActionPreference
        $ErrorActionPreference = "Continue"
        $output = & git @CliArgs 2>&1
        $ErrorActionPreference = $previousEap
        if ($LASTEXITCODE -ne 0) {
            $text = ($output | ForEach-Object { "$_" }) -join "`n"
            throw "git $($CliArgs -join ' ') failed. $text"
        }
    }
    finally {
        Pop-Location
    }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("opsxj-tooling-governance-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

try {
    $repoRoot = Join-Path $tempRoot "repo"
    $toolDir = Join-Path $repoRoot "Tools/jira-open"
    $changeDir = Join-Path $repoRoot "openspec/changes/scrum-277-opsxj-merger"
    New-Item -ItemType Directory -Path $toolDir -Force | Out-Null
    New-Item -ItemType Directory -Path $changeDir -Force | Out-Null
    Copy-Item -Path (Join-Path $PSScriptRoot "opsxj-tooling-guard.ps1") -Destination (Join-Path $toolDir "opsxj-tooling-guard.ps1") -Force
    Set-Content -Path (Join-Path $repoRoot "README.md") -Value "guard test" -NoNewline

    Run-Git -RepoRoot $repoRoot -CliArgs @("init")
    Run-Git -RepoRoot $repoRoot -CliArgs @("config", "user.email", "opsxj-test@example.com")
    Run-Git -RepoRoot $repoRoot -CliArgs @("config", "user.name", "opsxj-test")
    Run-Git -RepoRoot $repoRoot -CliArgs @("add", ".")
    Run-Git -RepoRoot $repoRoot -CliArgs @("commit", "-m", "init")

    Push-Location $toolDir
    try {
        Add-Content -Path (Join-Path $repoRoot "Tools/jira-open/opsxj-tooling-guard.ps1") -Value "`n# tooling change without governance"
        Run-Git -RepoRoot $repoRoot -CliArgs @("add", "Tools/jira-open/opsxj-tooling-guard.ps1")
        Run-Git -RepoRoot $repoRoot -CliArgs @("commit", "-m", "tooling change without structured evidence")

        $missingEvidenceOutput = Invoke-ExpectedFailure { & powershell -NoProfile -ExecutionPolicy Bypass -File ".\opsxj-tooling-guard.ps1" }
        Assert-Contains -Value $missingEvidenceOutput -Expected "Guard blocked tooling change"

        Add-Content -Path (Join-Path $repoRoot "Tools/jira-open/opsxj-tooling-guard.ps1") -Value "`n# tooling change with governance"
        Set-Content -Path (Join-Path $repoRoot "openspec/changes/scrum-277-opsxj-merger/tooling-governance.json") -Value @'
{
  "mode": "opsx:explore",
  "authorized": true,
  "authorizedBy": "Codex",
  "reason": "SCRUM-277 hardens OPSXJ archive and tooling guard behavior."
}
'@ -NoNewline
        Run-Git -RepoRoot $repoRoot -CliArgs @("add", "Tools/jira-open/opsxj-tooling-guard.ps1", "openspec/changes/scrum-277-opsxj-merger/tooling-governance.json")
        Run-Git -RepoRoot $repoRoot -CliArgs @("commit", "-m", "tooling change with structured evidence")

        $validOutput = (& powershell -NoProfile -ExecutionPolicy Bypass -File ".\opsxj-tooling-guard.ps1" 2>&1 | Out-String)
        Assert-Contains -Value $validOutput -Expected "Guard passed for Tools/jira-open changes using tooling governance evidence"
    }
    finally {
        Pop-Location
    }
}
finally {
    Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue
    foreach ($name in $githubEnvironmentNames) {
        $value = $githubEnvironmentSnapshot[$name]
        if ($null -eq $value) {
            Remove-Item -Path "Env:$name" -ErrorAction SilentlyContinue
        }
        else {
            Set-Item -Path "Env:$name" -Value $value
        }
    }
}

Write-Output "PASS: opsxj tooling governance guard validates structured evidence."

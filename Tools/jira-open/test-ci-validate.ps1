$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$manifest = Join-Path $root "Tools/jira-open/fixtures/multirepo-contracts/build-manifest.valid.json"
$plan = Join-Path $root "Tools/jira-open/fixtures/multirepo-contracts/validation-plan.valid.json"
$workspace = Join-Path ([IO.Path]::GetTempPath()) ("opsxj-ci-validate-" + [guid]::NewGuid().ToString("N"))
$manifestTemp = Join-Path ([IO.Path]::GetTempPath()) ("build-manifest-" + [guid]::NewGuid().ToString("N") + ".json")
$fakeBin = Join-Path ([IO.Path]::GetTempPath()) ("opsxj-ci-validate-bin-" + [guid]::NewGuid().ToString("N"))
$previousPath = $env:Path

try {
    New-Item -ItemType Directory -Path (Join-Path $workspace "DocuArchiCore") -Force | Out-Null
    New-Item -ItemType Directory -Path $fakeBin -Force | Out-Null
    Set-Content -LiteralPath (Join-Path $workspace "DocuArchiCore\DocuArchiCore.sln") -Value "solution" -NoNewline
    Set-Content -LiteralPath (Join-Path $workspace "DocuArchiCore\NuGet.config") -Value "<configuration />" -NoNewline
    Set-Content -LiteralPath (Join-Path $workspace "DocuArchiCore\packages.lock.json") -Value '{"version":1,"dependencies":{"net10.0":{}}}' -NoNewline
    Set-Content -LiteralPath (Join-Path $fakeBin "dotnet.cmd") -Value '@echo off
if not "%1"=="restore" exit /b 81
if not "%2"=="DocuArchiCore.sln" exit /b 82
if not "%3"=="--locked-mode" exit /b 83
if not "%4"=="--configfile" exit /b 84
if not "%5"=="NuGet.config" exit /b 85
if not "%OPSXJ_TEST_LOCKED_RESTORE_FAILURE%"=="" exit /b 86
exit /b 0
' -NoNewline
    $env:Path = "$fakeBin;$previousPath"
    ((Get-Content $manifest -Raw) -replace "https://example.invalid/", "https://github.com/miguelurueta/") | Set-Content $manifestTemp -Encoding utf8
    $out = & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root "Tools/jira-open/ci-validate.ps1") -ManifestPath $manifestTemp -ValidationPlanPath $plan -WorkspaceRoot $workspace -Output json 2>&1
    if ($LASTEXITCODE -ne 0) { throw "ci-validate fixture failed: $($out -join ' ')" }
    $report = ($out -join "`n") | ConvertFrom-Json
    if ($report.origin -ne "local_preflight") { throw "Expected local_preflight origin." }
    if (@($report.profile).Count -ne 4) { throw "Expected all four declared profiles." }
    if (@($report.commands) -notcontains "dotnet restore DocuArchiCore.sln --locked-mode --configfile NuGet.config") { throw "Expected canonical locked restore command." }
    if (@($report.lockFiles).Count -ne 1 -or [string]$report.lockFiles[0].sha256 -notmatch "^[0-9a-f]{64}$") { throw "Expected one sanitized lock file identity." }
    $env:OPSXJ_TEST_LOCKED_RESTORE_FAILURE = "stale-lock-fixture"
    $failureOutput = ""
    try {
        $failureOutput = (& powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root "Tools/jira-open/ci-validate.ps1") -ManifestPath $manifestTemp -ValidationPlanPath $plan -WorkspaceRoot $workspace -Output json 2>&1 | Out-String)
    }
    catch {
        $failureOutput = $_ | Out-String
    }
    if (-not $failureOutput.Contains("OPSXJ_CI_VALIDATE_LOCKED_RESTORE_FAILED")) { throw "Expected locked restore failure to be visible." }
    Remove-Item Env:OPSXJ_TEST_LOCKED_RESTORE_FAILURE -ErrorAction SilentlyContinue
    $nugetConfig = Get-Content -LiteralPath (Join-Path $root "NuGet.config") -Raw
    if ($nugetConfig -notmatch '<clear\s*/>' -or $nugetConfig -notmatch 'https://api.nuget.org/v3/index.json' -or $nugetConfig -notmatch '<packageSourceMapping>') { throw "Expected explicit authorized NuGet source mapping." }
    if ($nugetConfig -match 'ignore-failed-sources|password|cleartextpassword') { throw "NuGet source policy must not hide failures or carry credentials." }
    Write-Output "PASS ci-validate local contract"
}
finally {
    $env:Path = $previousPath
    Remove-Item Env:OPSXJ_TEST_LOCKED_RESTORE_FAILURE -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $workspace -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $fakeBin -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $manifestTemp -Force -ErrorAction SilentlyContinue
}

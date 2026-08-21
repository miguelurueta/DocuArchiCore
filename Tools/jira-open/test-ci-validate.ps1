$ErrorActionPreference = "Stop"
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$manifest = Join-Path $root "Tools/jira-open/fixtures/multirepo-contracts/build-manifest.valid.json"
$plan = Join-Path $root "Tools/jira-open/fixtures/multirepo-contracts/validation-plan.valid.json"
$workspace = Join-Path ([IO.Path]::GetTempPath()) ("opsxj-ci-validate-" + [guid]::NewGuid().ToString("N"))
$manifestTemp = Join-Path ([IO.Path]::GetTempPath()) ("build-manifest-" + [guid]::NewGuid().ToString("N") + ".json")
((Get-Content $manifest -Raw) -replace "https://example.invalid/", "https://github.com/miguelurueta/") | Set-Content $manifestTemp -Encoding utf8
$out = & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root "Tools/jira-open/ci-validate.ps1") -ManifestPath $manifestTemp -ValidationPlanPath $plan -WorkspaceRoot $workspace -Output json 2>&1
if ($LASTEXITCODE -ne 0) { throw "ci-validate fixture failed: $($out -join ' ')" }
$report = ($out -join "`n") | ConvertFrom-Json
if ($report.origin -ne "local_preflight") { throw "Expected local_preflight origin." }
if (@($report.profile).Count -ne 4) { throw "Expected all four declared profiles." }
Write-Output "PASS ci-validate local contract"

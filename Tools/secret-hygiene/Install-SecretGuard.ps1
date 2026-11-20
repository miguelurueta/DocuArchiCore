param(
    [Parameter(Mandatory=$true)][string]$Repository,
    [Parameter(Mandatory=$true)][string]$Scanner
)
$ErrorActionPreference='Stop'
$repo=(Resolve-Path -LiteralPath $Repository).Path
$scannerPath=(Resolve-Path -LiteralPath $Scanner).Path.Replace('\','/')
$hooks=(Join-Path $PSScriptRoot 'hooks').Replace('\','/')
$existing=& git -C $repo config --local --get core.hooksPath
if ($LASTEXITCODE -notin @(0,1)) { throw 'GIT_CONFIG_READ_FAILED' }
if ($existing -and [string]$existing -ne $hooks) { throw 'EXISTING_HOOKS_PATH_PRESERVED_NO_CHANGE' }
$gitDirectory=(& git -C $repo rev-parse --absolute-git-dir).Trim()
if ($LASTEXITCODE -ne 0) { throw 'NOT_A_GIT_REPOSITORY' }
if (-not $existing -and (Test-Path -LiteralPath (Join-Path $gitDirectory 'hooks/pre-commit'))) { throw 'EXISTING_PRECOMMIT_HOOK_PRESERVED_NO_CHANGE' }
& git -C $repo config --local docuarchi.secretScanner $scannerPath
if ($LASTEXITCODE -ne 0) { throw 'SCANNER_CONFIGURATION_FAILED' }
& git -C $repo config --local core.hooksPath $hooks
if ($LASTEXITCODE -ne 0) { throw 'HOOK_CONFIGURATION_FAILED' }
Write-Output 'SECRET_GUARD_INSTALLED_LOCAL_ONLY'

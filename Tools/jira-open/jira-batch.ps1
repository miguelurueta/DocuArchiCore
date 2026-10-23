# No named parameters: forward CLI flags without PowerShell interpreting them.
$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot 'opsxj.ps1') -Command 'jira-batch' -BatchArguments $args
exit $LASTEXITCODE

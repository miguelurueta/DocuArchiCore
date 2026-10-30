param(
    [Parameter(Mandatory = $true)][string]$ConfigPath,
    [string]$RepoMapPath,
    [string]$ReportPath,
    [string]$ExportPath,
    [switch]$Refresh
)
$ErrorActionPreference = 'Stop'
$coordinator = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
function Resolver-RutaComandoDocumental {
    param([string]$Path)
    if ([IO.Path]::IsPathRooted($Path)) { return [IO.Path]::GetFullPath($Path) }
    return [IO.Path]::GetFullPath((Join-Path $coordinator $Path))
}
$runner = Join-Path $PSScriptRoot '../documentation-tests/validate-local.mjs'
$arguments = @($runner, '--config', (Resolver-RutaComandoDocumental $ConfigPath))
if ($RepoMapPath) { $arguments += @('--repo-map', (Resolver-RutaComandoDocumental $RepoMapPath)) }
if ($ReportPath) { $arguments += @('--report', (Resolver-RutaComandoDocumental $ReportPath)) }
if ($ExportPath) { $arguments += @('--export', (Resolver-RutaComandoDocumental $ExportPath)) }
if ($Refresh) { $arguments += '--refresh' }
& node @arguments
exit $LASTEXITCODE

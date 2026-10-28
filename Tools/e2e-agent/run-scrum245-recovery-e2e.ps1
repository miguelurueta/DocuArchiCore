param([switch]$LocalOnly)
$ErrorActionPreference = 'Stop'
$taskRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$mysqlBin = Join-Path $env:TEMP 'email-mysql-8.0.45/mysql-8.0.45-winx64/bin'
if (!(Test-Path -LiteralPath (Join-Path $mysqlBin 'mysqld.exe'))) { throw 'No se encontro MySQL portatil de pruebas.' }
Write-Host 'Preparando MySQL desechable en un puerto libre. No se modifican las bases existentes.'
$runner = Join-Path $taskRoot 'tests/EmailRepository.Tests/Run-LocalMySql.ps1'
if ($LocalOnly) { & $runner -MySqlBin $mysqlBin -AzureRecoveryProbe -RecoveryLocalOnly }
else { & $runner -MySqlBin $mysqlBin -AzureRecoveryProbe }

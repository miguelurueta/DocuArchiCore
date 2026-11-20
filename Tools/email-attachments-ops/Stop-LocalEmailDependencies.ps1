param([string]$LocalRoot = (Join-Path $PSScriptRoot '../../.local/email-tests'))
$ErrorActionPreference = 'Stop'
$LocalRoot = (Resolve-Path -LiteralPath $LocalRoot).Path
$records = @(Get-Content -LiteralPath (Join-Path $LocalRoot 'dependencies.json') -Raw | ConvertFrom-Json)
foreach ($record in $records) {
    if ($record.name -notin @('clamd','mysql')) { throw 'Unrecognized local dependency.' }
    $expectedExe = if ($record.name -eq 'clamd') { Join-Path $LocalRoot 'clamav/clamav-1.4.6.win.x64/clamd.exe' } else { Join-Path $env:TEMP 'email-mysql-8.0.45/mysql-8.0.45-winx64/bin/mysqld.exe' }
    $process = Get-Process -Id $record.pid -ErrorAction SilentlyContinue
    if ($null -ne $process -and ($process.Path -ne (Resolve-Path -LiteralPath $expectedExe).Path -or $process.StartTime.ToUniversalTime().ToString('o') -ne $record.startedUtc)) {
        throw 'Process identity changed; refusing to stop an unrelated process.'
    }
}
foreach ($record in $records) {
    $process = Get-Process -Id $record.pid -ErrorAction SilentlyContinue
    if ($null -eq $process) { continue }
    if ($record.name -eq 'mysql') {
        $adminExe = Join-Path $env:TEMP 'email-mysql-8.0.45/mysql-8.0.45-winx64/bin/mysqladmin.exe'
        & $adminExe "--defaults-file=$(Join-Path $LocalRoot 'mysql-admin.cnf')" shutdown
        if ($LASTEXITCODE -ne 0) { throw 'Owned MySQL shutdown failed.' }
    } else { Stop-Process -Id $process.Id -ErrorAction Stop }
}
Write-Output 'Stopped only the recorded local Email dependencies.'

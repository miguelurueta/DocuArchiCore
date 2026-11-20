param([string]$LocalRoot = (Join-Path $PSScriptRoot '../../.local/email-tests'))
$ErrorActionPreference = 'Stop'
$LocalRoot = (Resolve-Path -LiteralPath $LocalRoot).Path
$recordPath = Join-Path $LocalRoot 'dependencies.json'
$previous = if (Test-Path -LiteralPath $recordPath) { @(Get-Content -LiteralPath $recordPath -Raw | ConvertFrom-Json) } else { @() }
$definitions = @(
    @{ Name = 'clamd'; Exe = (Join-Path $LocalRoot 'clamav/clamav-1.4.6.win.x64/clamd.exe'); Config = (Join-Path $LocalRoot 'clamd.conf'); Port = 33310 },
    @{ Name = 'mysql'; Exe = (Join-Path $env:TEMP 'email-mysql-8.0.45/mysql-8.0.45-winx64/bin/mysqld.exe'); Config = (Join-Path $LocalRoot 'my.ini'); Port = 33460 }
)
$records = @()
foreach ($definition in $definitions) {
    $exe = (Resolve-Path -LiteralPath $definition.Exe).Path
    $record = $previous | Where-Object { $_.name -eq $definition.Name } | Select-Object -First 1
    $process = if ($null -ne $record) { Get-Process -Id $record.pid -ErrorAction SilentlyContinue } else { $null }
    if ($null -ne $process) {
        if ($process.Path -ne $exe -or $process.StartTime.ToUniversalTime().ToString('o') -ne $record.startedUtc) {
            throw 'Process identity changed; refusing to reuse the recorded PID.'
        }
    } else {
        $probe = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, $definition.Port)
        try { $probe.Start() } finally { $probe.Stop() }
        $argument = if ($definition.Name -eq 'clamd') { '--config-file=' } else { '--defaults-file=' }
        $argument += '"' + $definition.Config + '"'
        $process = Start-Process -FilePath $exe -ArgumentList @($argument) -WindowStyle Hidden -PassThru `
            -RedirectStandardOutput (Join-Path $LocalRoot ('logs/' + $definition.Name + '-stdout.log')) `
            -RedirectStandardError (Join-Path $LocalRoot ('logs/' + $definition.Name + '-stderr.log'))
    }
    $records += [pscustomobject]@{ name = $definition.Name; pid = $process.Id; executable = $exe; startedUtc = $process.StartTime.ToUniversalTime().ToString('o'); port = $definition.Port }
    $records | ConvertTo-Json | Set-Content -LiteralPath $recordPath -Encoding UTF8
}
$records | Select-Object name,pid,port
Write-Output 'Processes started; run --check-db --check-scanner to verify readiness.'

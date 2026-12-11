param(
    [Parameter(Mandatory = $true)]
    [string] $MySqlBin,
    [switch] $AzureRecoveryProbe,
    [switch] $RecoveryLocalOnly,
    [ValidatePattern('^[a-z][a-z0-9_]{0,50}$')]
    [string] $DatabaseName = 'email_idempotency_test',
    [string] $TestFilter = ''
)
$ErrorActionPreference = 'Stop'
$MySqlBin = (Resolve-Path -LiteralPath $MySqlBin).Path
$serverExe = Join-Path $MySqlBin 'mysqld.exe'
$clientExe = Join-Path $MySqlBin 'mysql.exe'
$adminExe = Join-Path $MySqlBin 'mysqladmin.exe'
$runDirectory = Join-Path $env:TEMP ('email-mysql-test-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $runDirectory | Out-Null
$dataDirectory = Join-Path $runDirectory 'data'
$listener = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, 0)
$listener.Start()
$port = $listener.LocalEndpoint.Port
$listener.Stop()
$configPath = Join-Path $runDirectory 'my.ini'
$basePath = (Split-Path $MySqlBin -Parent).Replace('\', '/')
$dataPath = $dataDirectory.Replace('\', '/')
@"
[mysqld]
basedir="$basePath"
datadir="$dataPath"
port=$port
bind-address=127.0.0.1
mysqlx=OFF
innodb_buffer_pool_size=64M
"@ | Set-Content -LiteralPath $configPath -Encoding ASCII
$oldConnection = $env:EMAIL_TEST_MYSQL_CONNECTION
$oldCertifiedIsolation = $env:SCRUM248_MYSQL_DISPOSABLE
$oldIsolation = $env:SCRUM245_MYSQL_ISOLATED
$oldReport = $env:SCRUM245_AZURE_REPORT
$serverProcess = $null
$testExitCode = 1
try {
    $initialize = Start-Process -FilePath $serverExe -ArgumentList @("--defaults-file=`"$configPath`"", '--initialize-insecure', '--console') -WindowStyle Hidden -PassThru -Wait -RedirectStandardError (Join-Path $runDirectory 'initialize.log')
    if ($initialize.ExitCode -ne 0) { throw "MySQL initialization failed; see $runDirectory" }
    $serverProcess = Start-Process -FilePath $serverExe -ArgumentList @("--defaults-file=`"$configPath`"", '--console') -WindowStyle Hidden -PassThru -RedirectStandardError (Join-Path $runDirectory 'server.log')
    $clientArguments = @('--no-defaults', '--protocol=tcp', '--host=127.0.0.1', "--port=$port", '--user=root')
    $ready = $false
    for ($attempt = 0; $attempt -lt 30; $attempt++) {
        if ($serverProcess.HasExited) { throw "MySQL stopped; see $runDirectory" }
        $ping = Start-Process -FilePath $adminExe -ArgumentList ($clientArguments + 'ping') -WindowStyle Hidden -PassThru -Wait -RedirectStandardError (Join-Path $runDirectory 'ping-error.log') -RedirectStandardOutput (Join-Path $runDirectory 'ping.log')
        if ($ping.ExitCode -eq 0) { $ready = $true; break }
        Start-Sleep -Seconds 1
    }
    if (!$ready) { throw "MySQL did not become ready; see $runDirectory" }
    & $clientExe @clientArguments "--execute=CREATE DATABASE $DatabaseName;"
    if ($LASTEXITCODE -ne 0) { throw 'Cannot create disposable test database.' }
    & $clientExe @clientArguments --execute='SELECT VERSION();'
    $env:EMAIL_TEST_MYSQL_CONNECTION = "Server=127.0.0.1;Port=$port;User ID=root;Database=$DatabaseName;SslMode=Disabled;AllowPublicKeyRetrieval=True"
    if ($DatabaseName.StartsWith('email_s248_')) { $env:SCRUM248_MYSQL_DISPOSABLE = '1' }
    if ($AzureRecoveryProbe) {
        $env:SCRUM245_MYSQL_ISOLATED = '1'
        $taskRoot = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
        if ($RecoveryLocalOnly) {
            $env:SCRUM245_AZURE_REPORT = Join-Path $taskRoot 'Tools/e2e-agent/reports/scrum245-recovery-local-latest.json'
            & dotnet (Join-Path $taskRoot 'Tools/e2e-agent/azure-servicebus-probe/bin/Debug/net10.0/AzureServiceBusProbe.dll') --recovery-local
        } else {
            & (Join-Path $taskRoot 'Tools/e2e-agent/run-scrum245-azure-probe.ps1') -Mode recovery
        }
    } else {
        $testArguments = @('test', (Join-Path $PSScriptRoot 'EmailRepository.Tests.csproj'), '--no-restore', '--verbosity', 'minimal', '--logger', 'trx;LogFileName=email-mysql.trx', '--results-directory', (Join-Path $runDirectory 'results'))
        if ($TestFilter) { $testArguments += @('--filter', $TestFilter) }
        & dotnet @testArguments
    }
    $testExitCode = $LASTEXITCODE
}
finally {
    $env:EMAIL_TEST_MYSQL_CONNECTION = $oldConnection
    $env:SCRUM248_MYSQL_DISPOSABLE = $oldCertifiedIsolation
    $env:SCRUM245_MYSQL_ISOLATED = $oldIsolation
    $env:SCRUM245_AZURE_REPORT = $oldReport
    if ($null -ne $serverProcess -and !$serverProcess.HasExited) {
        & $adminExe --no-defaults --protocol=tcp --host=127.0.0.1 "--port=$port" --user=root shutdown 2>$null | Out-Null
        if (!$serverProcess.WaitForExit(10000)) { $serverProcess.Kill(); $serverProcess.WaitForExit() }
    }
    Write-Output "Test logs and disposable data: $runDirectory"
}
exit $testExitCode

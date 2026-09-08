param(
    [Parameter(Mandatory = $true)]
    [string] $MySqlBin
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
    & $clientExe @clientArguments --execute='CREATE DATABASE email_idempotency_test;'
    if ($LASTEXITCODE -ne 0) { throw 'Cannot create disposable test database.' }
    & $clientExe @clientArguments --execute='SELECT VERSION();'
    $env:EMAIL_TEST_MYSQL_CONNECTION = "Server=127.0.0.1;Port=$port;User ID=root;Database=email_idempotency_test;SslMode=Disabled;AllowPublicKeyRetrieval=True"
    & dotnet test (Join-Path $PSScriptRoot 'EmailRepository.Tests.csproj') --no-restore --verbosity minimal --logger 'trx;LogFileName=email-mysql.trx' --results-directory (Join-Path $runDirectory 'results')
    $testExitCode = $LASTEXITCODE
}
finally {
    $env:EMAIL_TEST_MYSQL_CONNECTION = $oldConnection
    if ($null -ne $serverProcess -and !$serverProcess.HasExited) {
        & $adminExe --no-defaults --protocol=tcp --host=127.0.0.1 "--port=$port" --user=root shutdown 2>$null | Out-Null
        if (!$serverProcess.WaitForExit(10000)) { $serverProcess.Kill(); $serverProcess.WaitForExit() }
    }
    Write-Output "Test logs and disposable data: $runDirectory"
}
exit $testExitCode
